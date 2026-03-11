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
            this.id = asset.id;

            if (parent == null)
                this.parentIsNull = true;
            else if (parent is GenericPart part)
            {
                this.parentId = part.Product.id;
                this.childName = part.Name;
            }
            else
                this.parentId = parent.id;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            var asset = (AbstractAsset)TwinPlayer.Instance.GetAsset(this.id);

            if (asset != null)
            {
                PlayAPI.Delete(asset as TwinAsset, false);

                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            asset = TwinPlayer.Instance.GetPart(this.id);

            if (asset == null)
            {
                Console.Log("Couldn't find the Empty Asset of id <b>" + this.id + "</b> to undo its creation. Passing to the next undo.", LOG_SEVERITY.Low);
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

            if (!this.parentIsNull)
            {
                parent = UndoRedoManager.GetAsset(this.parentId, this.childName, "Empty Asset will be created at root on Create New Asset redo.");
            }

            PlayAPI.CreateNewAsset(parent, this.id);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}