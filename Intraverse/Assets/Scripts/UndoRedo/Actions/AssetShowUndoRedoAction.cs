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
        private readonly List<int> ids = new();
        private readonly List<string> names = new();
        private readonly List<bool> parentsVisible = new();
        private readonly List<bool> parentsForcedToHide = new();

        #endregion

        #region Constructor

        public AssetShowUndoRedoAction(AbstractAsset asset)
        {
            if (asset is GenericPart part)
            {
                this.id = part.Product.id;
                this.name = part.Name;
            }
            else
            {
                this.id = asset.id;
                this.name = null;
            }

            this.isVisible = asset.IsVisibleForMemory();
            this.forcedToHide = asset.IsForcedToHide();

            AbstractAsset a = asset;

            while (a.GetParent() != null && !(a.GetParent() as AbstractAsset).IsVisible())
            {
                a = a.GetParent() as AbstractAsset;

                if (a is GenericPart p)
                {
                    this.ids.Add(p.Product.id);
                    this.names.Add(p.Name);
                }
                else
                {
                    this.ids.Add(a.id);
                    this.names.Add(null);
                }

                this.parentsVisible.Add(a.IsVisibleForMemory());
                this.parentsForcedToHide.Add(a.IsForcedToHide());
            }
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset mainAsset;

            mainAsset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its Show undo.");

            if (mainAsset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var parents = new List<AbstractAsset>();
            var parentsVisible = new List<bool>();
            var parentsForcedToHide = new List<bool>();

            AbstractAsset asset;

            for (int i = 0; i < this.ids.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.ids[i], this.names[i], "Passing its Show undo.");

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

            asset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its Show redo.");

            if (asset != null)
                PlayAPI.Show(asset);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}