using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class AssetMoveUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int parentId;
        private readonly string parentName;
        private readonly List<int> position = new List<int>();
        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();
        private readonly List<int> parentIds = new List<int>();
        private readonly List<string> parentNames = new List<string>();
        private readonly List<int> childPosition = new List<int>();

        #endregion

        #region Constructor

        public AssetMoveUndoRedoAction(AbstractAsset parent)
        {
            if (parent is GenericPart part)
            {
                parentId = part.Product.id;
                parentName = part.Name;
            }
            else
            {
                parentId = parent.id;
                parentName = null;
            }
        }

        #endregion

        #region Functions

        public void AddMoveToUndo(AbstractAsset asset, int position)
        {
            if (asset is GenericPart part)
            {
                id.Add(part.Product.id);
                name.Add(part.Name);
            }
            else
            {
                id.Add(asset.id);
                name.Add(null);
            }

            childPosition.Add(asset.GetPositionAsChild());

            if (asset.GetParent() is GenericPart p)
            {
                parentIds.Add(p.Product.id);
                parentNames.Add(p.Name);
            }
            else
            {
                parentIds.Add((asset.GetParent() as AbstractAsset).id);
                parentNames.Add(null);
            }

            this.position.Add(position);
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset;
            AbstractAsset parent;

            for (int i = id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Move undo.");

                if (asset == null)
                {
                    continue;
                }

                parent = UndoRedoManager.GetAsset(parentIds[i], parentNames[i], "Can't move back <b>" + asset.Label + "</b> back on this Move undo.");

                if (parent != null)
                    PlayAPI.Move(asset, parent, false, false, childPosition[i]);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset parent;

            parent = UndoRedoManager.GetAsset(parentId, parentName, "Passing the Move redo, because the moved assets should go under this asset.");

            if (parent == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var assets = new List<AbstractAsset>();
            AbstractAsset asset;

            for (int i = 0; i < id.Count; i++)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Move redo.");

                if (asset != null)
                    assets.Add(asset);
            }

            for (int i = 0; i < assets.Count; i++)
            {
                PlayAPI.Move(assets[i], parent, false, false, position[i]);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}