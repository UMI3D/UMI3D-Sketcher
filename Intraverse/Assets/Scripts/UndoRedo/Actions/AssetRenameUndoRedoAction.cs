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
                id = part.Product.id;
                name = part.Name;
            }
            else
            {
                id = asset.id;
                name = null;
            }

            label = asset.Label;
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

            asset = UndoRedoManager.GetAsset(id, name, "Passing its Rename " + undoOrRedo + ".");

            if (asset != null)
            {
                string str = asset.Label;

                PlayAPI.Rename(asset, label);

                label = str;
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}