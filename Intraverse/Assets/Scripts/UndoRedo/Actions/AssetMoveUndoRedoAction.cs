using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetMoveUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int parentId;
        private readonly string parentName;
        private readonly List<int> position = new();
        private readonly List<int> id = new();
        private readonly List<string> name = new();
        private readonly List<int> parentIds = new();
        private readonly List<string> parentNames = new();
        private readonly List<int> childPosition = new();

        #endregion

        #region Constructor

        public AssetMoveUndoRedoAction(AbstractAsset parent)
        {
            if (parent is GenericPart part)
            {
                this.parentId = part.Product.id;
                this.parentName = part.Name;
            }
            else
            {
                this.parentId = parent.id;
                this.parentName = null;
            }
        }

        #endregion

        #region Functions

        public void AddMoveToUndo(AbstractAsset asset, int position)
        {
            if (asset is GenericPart part)
            {
                this.id.Add(part.Product.id);
                this.name.Add(part.Name);
            }
            else
            {
                this.id.Add(asset.id);
                this.name.Add(null);
            }

            this.childPosition.Add(asset.GetPositionAsChild());

            if (asset.GetParent() is GenericPart p)
            {
                this.parentIds.Add(p.Product.id);
                this.parentNames.Add(p.Name);
            }
            else
            {
                this.parentIds.Add((asset.GetParent() as AbstractAsset).id);
                this.parentNames.Add(null);
            }

            this.position.Add(position);
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset;
            AbstractAsset parent;

            for (int i = this.id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Move undo.");

                if (asset == null)
                {
                    continue;
                }

                parent = UndoRedoManager.GetAsset(this.parentIds[i], this.parentNames[i], "Can't move back <b>" + asset.Label + "</b> back on this Move undo.");

                if (parent != null)
                    PlayAPI.Move(asset, parent, false, false, this.childPosition[i]);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset parent;

            parent = UndoRedoManager.GetAsset(this.parentId, this.parentName, "Passing the Move redo, because the moved assets should go under this asset.");

            if (parent == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < this.id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Move redo.");

                if (asset != null)
                    assets.Add(asset);
            }

            for (int i = 0; i < assets.Count; i++)
            {
                PlayAPI.Move(assets[i], parent, false, false, this.position[i]);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}