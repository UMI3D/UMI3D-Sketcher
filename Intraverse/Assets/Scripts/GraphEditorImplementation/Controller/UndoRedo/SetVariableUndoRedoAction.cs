using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class SetVariableUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly GraphVariable oldValue, newValue;

        private readonly ulong graphId;

        public SetVariableUndoRedoAction(ulong graphId, GraphVariable oldValue, GraphVariable newValue)
        {
            this.graphId = graphId;

            this.oldValue = new GraphVariable(oldValue);
            this.newValue = new GraphVariable(newValue);
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetVariable(this.graphId, this.oldValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetVariable(this.graphId, this.newValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}