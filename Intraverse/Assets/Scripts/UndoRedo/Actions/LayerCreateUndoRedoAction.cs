using DigitalTwinMaker.Scene;

namespace DigitalTwinMaker
{
    public class LayerCreateUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name;

        #endregion

        #region Constructor

        public LayerCreateUndoRedoAction(Layer layer)
        {
            this.id = layer.id;
            this.name = layer.name;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            Layer layer = TwinPlayer.Instance.GetLayer(this.id);

            if (layer == null)
            {
                Console.Log("Couldn't find the Layer of id <b>" + this.id + "</b> and named <b>" + this.name + "</b> to undo its Creation. Passing to the next undo.", LOG_SEVERITY.Low);
            }
            else
            {
                layer.GetDeleted();
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            Layer layer = TwinPlayer.Instance.GetLayer(this.id);

            if (layer == null)
            {
                PlayAPI.CreateLayer(this.name, this.id);
            }
            else
            {
                Console.Log("A Layer with id <b>" + this.id + "</b> and named <b>" + this.name + "</b> already exists, can't Create it back. Passing to the next redo.", LOG_SEVERITY.Low);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}