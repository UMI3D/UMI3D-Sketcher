using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class SetGraphPropertiesUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly Graph oldValue, newValue;

        public SetGraphPropertiesUndoRedoAction(Graph oldValue, Graph newValue)
        {
            this.oldValue = oldValue;
            this.newValue = newValue;
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetGraphProperties(this.oldValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetGraphProperties(this.newValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}