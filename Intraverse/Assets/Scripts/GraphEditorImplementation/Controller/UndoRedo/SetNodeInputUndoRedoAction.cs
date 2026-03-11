using DigitalTwinMaker;

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class SetNodeInputUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ulong graphId, anchorId, nodeId;

        private readonly string oldValue, newValue;

        public SetNodeInputUndoRedoAction(ulong graphId, ulong anchorId, ulong nodeId, string oldValue, string newValue)
        {
            this.graphId = graphId;
            this.anchorId = anchorId;
            this.oldValue = oldValue;
            this.newValue = newValue;
            this.nodeId = nodeId;
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetNodeInputValue(this.graphId, this.nodeId, this.anchorId, this.oldValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.SetNodeInputValue(this.graphId, this.nodeId, this.anchorId, this.newValue);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}