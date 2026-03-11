using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class SetFunctionUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly GraphFunction oldValue, newValue;

        private readonly ulong graphId;

        public SetFunctionUndoRedoAction(ulong graphId, GraphFunction oldValue, GraphFunction newValue)
        {
            this.graphId = graphId;

            this.oldValue = new GraphFunction(oldValue);
            this.newValue = new GraphFunction(newValue);
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.oldValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetGraphFunction(this.graphId, this.newValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}