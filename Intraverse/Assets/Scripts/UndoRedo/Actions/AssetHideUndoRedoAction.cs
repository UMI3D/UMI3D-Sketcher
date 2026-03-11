using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetHideUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name = null;
        private readonly List<int> ids = new();
        private readonly List<string> names = new();

        #endregion

        #region Constructor

        public AssetHideUndoRedoAction(AbstractAsset asset)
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

            foreach (AbstractAsset a in asset.GetComponentsInChildren<AbstractAsset>())
            {
                if (a != asset && a.IsForcedToHide())
                {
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
                }
            }
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset mainAsset;

            mainAsset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its hiding undo.");

            if (mainAsset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var parentsForcedToHide = new List<AbstractAsset>();

            AbstractAsset asset;

            for (int i = 0; i < this.ids.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.ids[i], this.names[i], "Passing its hiding undo.");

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

            asset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its hiding redo.");

            if (asset != null)
            {
                PlayAPI.Hide(asset);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}