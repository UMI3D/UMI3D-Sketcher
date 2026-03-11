using DigitalTwinMaker.Scene;

namespace DigitalTwinMaker
{
    public class LayerRenameUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private string lastName;

        #endregion

        #region Constructor

        public LayerRenameUndoRedoAction(Layer layer)
        {
            this.id = layer.id;
            this.lastName = layer.name;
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

        public void Do(string undoRedo)
        {
            Layer layer = TwinPlayer.Instance.GetLayer(this.id);

            if (layer == null)
            {
                Console.Log("Couldn't find the Layer of id <b>" + this.id + "</b> and last named <b>" + this.lastName + "</b> to " + undoRedo + " its Rename. Passing to the next " + undoRedo + ".", LOG_SEVERITY.Low);
            }
            else
            {
                string name = layer.name;
                PlayAPI.RenameLayer(layer, this.lastName);
                this.lastName = name;
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}