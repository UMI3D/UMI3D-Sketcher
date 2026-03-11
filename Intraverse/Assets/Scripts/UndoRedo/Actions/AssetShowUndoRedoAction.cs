using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetShowUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name = null;
        private readonly bool isVisible;
        private readonly bool forcedToHide;
        private readonly List<int> ids = new List<int>();
        private readonly List<string> names = new List<string>();
        private readonly List<bool> parentsVisible = new List<bool>();
        private readonly List<bool> parentsForcedToHide = new List<bool>();

        #endregion

        #region Constructor

        public AssetShowUndoRedoAction(AbstractAsset asset)
        {
            if (asset is GenericPart part)
            {
                id = part.Product.id;
                name = part.Name;
            }
            else
            {
                id = asset.id;
                name = null;
            }

            isVisible = asset.IsVisibleForMemory();
            forcedToHide = asset.IsForcedToHide();

            AbstractAsset a = asset;

            while (a.GetParent() != null && !(a.GetParent() as AbstractAsset).IsVisible())
            {
                a = a.GetParent() as AbstractAsset;

                if (a is GenericPart p)
                {
                    ids.Add(p.Product.id);
                    names.Add(p.Name);
                }
                else
                {
                    ids.Add(a.id);
                    names.Add(null);
                }

                parentsVisible.Add(a.IsVisibleForMemory());
                parentsForcedToHide.Add(a.IsForcedToHide());
            }
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset mainAsset;

            mainAsset = UndoRedoManager.GetAsset(id, name, "Passing its Show undo.");

            if (mainAsset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var parents = new List<AbstractAsset>();
            var parentsVisible = new List<bool>();
            var parentsForcedToHide = new List<bool>();

            AbstractAsset asset;

            for (int i = 0; i < ids.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(ids[i], names[i], "Passing its Show undo.");

                if (asset != null)
                {
                    parents.Add(asset);
                    parentsVisible.Add(this.parentsVisible[i]);
                    parentsForcedToHide.Add(this.parentsForcedToHide[i]);
                }
            }

            mainAsset.UndoShow(this.isVisible, this.forcedToHide, parents, parentsVisible, parentsForcedToHide);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset asset;

            asset = UndoRedoManager.GetAsset(id, name, "Passing its Show redo.");

            if (asset != null)
                PlayAPI.Show(asset);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}