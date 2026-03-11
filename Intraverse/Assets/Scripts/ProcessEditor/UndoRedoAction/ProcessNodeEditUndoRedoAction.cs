using DigitalTwinMaker;
using dtm.process.nodes;

namespace dtm.process
{
    public class ProcessNodeEditUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly AbstractProcessNode node;
        private readonly ProcessNodeInformation previousInformation;
        private ProcessNodeInformation newInformation;

        public ProcessNodeEditUndoRedoAction(AbstractProcessNode node)
        {
            this.node = node;
            this.previousInformation = node.GetInformationForUI() as ProcessNodeInformation;
        }

        public override void Undo()
        {
            newInformation = node.GetInformationForUI() as ProcessNodeInformation;
            node.SetParametersFromInformation(previousInformation);
            PlayAPI.onProcessNodeModified.Invoke(node.Graph.Id, node.GetInformationForUI() as ProcessNodeInformation);

            UndoRedoManager.CanUndoOrRedo = true;
        }


        public override void Redo()
        {
            node.SetParametersFromInformation(newInformation);
            PlayAPI.onProcessNodeModified.Invoke(node.Graph.Id, node.GetInformationForUI() as ProcessNodeInformation);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}