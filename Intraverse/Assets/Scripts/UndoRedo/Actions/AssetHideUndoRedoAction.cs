using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetHideUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name = null;
        private readonly List<int> ids = new List<int>();
        private readonly List<string> names = new List<string>();

        #endregion

        #region Constructor

        public AssetHideUndoRedoAction(AbstractAsset asset)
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

            foreach (AbstractAsset a in asset.GetComponentsInChildren<AbstractAsset>())
            {
                if (a != asset && a.IsForcedToHide())
                {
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
                }
            }
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset mainAsset;

            mainAsset = UndoRedoManager.GetAsset(id, name, "Passing its hiding undo.");

            if (mainAsset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var parentsForcedToHide = new List<AbstractAsset>();

            AbstractAsset asset;

            for (int i = 0; i < ids.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(ids[i], names[i], "Passing its hiding undo.");

                if (asset == null)
                {
                    continue;
                }

                parentsForcedToHide.Add(asset);
            }

            mainAsset.UndoHide(parentsForcedToHide);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset asset;

            asset = UndoRedoManager.GetAsset(id, name, "Passing its hiding redo.");

            if (asset != null)
            {
                PlayAPI.Hide(asset);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}