using DigitalTwinMaker.Scene;

namespace DigitalTwinMaker
{
    public class NewAssetCreateUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly bool parentIsNull = false;
        private readonly int parentId;
        private readonly string childName = null;

        #endregion

        #region Constructor

        public NewAssetCreateUndoRedoAction(AbstractAsset asset, AbstractAsset parent)
        {
            id = asset.id;

            if (parent == null)
                parentIsNull = true;
            else if (parent is GenericPart part)
            {
                parentId = part.Product.id;
                childName = part.Name;
            }
            else
                parentId = parent.id;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            var asset = (AbstractAsset)TwinPlayer.Instance.GetAsset(id);

            if (asset != null)
            {
                PlayAPI.Delete(asset as TwinAsset, false);

                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            asset = TwinPlayer.Instance.GetPart(id);

            if (asset == null)
            {
                Console.Log("Couldn't find the Empty Asset of id <b>" + id + "</b> to undo its creation. Passing to the next undo.", LOG_SEVERITY.Low);
            }
            else
            {
                asset.GetDeleted();
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset parent = null;

            if (!parentIsNull)
            {
                parent = UndoRedoManager.GetAsset(parentId, childName, "Empty Asset will be created at root on Create New Asset redo.");
            }

            PlayAPI.CreateNewAsset(parent, id);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}