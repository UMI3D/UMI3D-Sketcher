using DigitalTwinMaker.Scene;

namespace DigitalTwinMaker
{
    public class AssetRenameUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name = null;
        private string label;

        #endregion

        #region Constructor

        public AssetRenameUndoRedoAction(AbstractAsset asset)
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

            this.label = asset.Label;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            Do("undo");
        }

        public override void Redo()
        {
            Do("redo");
        }

        private void Do(string undoOrRedo)
        {
            AbstractAsset asset;

            asset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its Rename " + undoOrRedo + ".");

            if (asset != null)
            {
                string str = asset.Label;

                PlayAPI.Rename(asset, this.label);

                this.label = str;
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}