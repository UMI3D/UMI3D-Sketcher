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
            id = layer.id;
            name = layer.name;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            Layer layer = TwinPlayer.Instance.GetLayer(id);

            if (layer == null)
            {
                Console.Log("Couldn't find the Layer of id <b>" + id + "</b> and named <b>" + name + "</b> to undo its Creation. Passing to the next undo.", LOG_SEVERITY.Low);
            }
            else
            {
                layer.GetDeleted();
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            Layer layer = TwinPlayer.Instance.GetLayer(id);

            if (layer == null)
            {
                PlayAPI.CreateLayer(name, id);
            }
            else
            {
                Console.Log("A Layer with id <b>" + id + "</b> and named <b>" + name + "</b> already exists, can't Create it back. Passing to the next redo.", LOG_SEVERITY.Low);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}