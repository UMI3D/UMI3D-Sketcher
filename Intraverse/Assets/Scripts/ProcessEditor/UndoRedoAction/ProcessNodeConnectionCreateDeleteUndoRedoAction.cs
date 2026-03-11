using DigitalTwinMaker;
using dtm.graph;

namespace dtm.process
{
    public class ProcessNodeConnectionCreateDeleteUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly NodeConnection connection;
        private readonly bool isCreation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeConnection"></param>
        /// <param name="isCreation">If true action for a creation, otherwise for a delete.</param>
        public ProcessNodeConnectionCreateDeleteUndoRedoAction(NodeConnection nodeConnection, bool isCreation)
        {
            this.connection = nodeConnection;
            this.isCreation = isCreation;
        }

        public override void Undo()
        {
            if (isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            if (!isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Create()
        {
            ProcessEditorModel.Instance.ConnectNodeProcess(connection.startPort.Node.Graph.Id,
                connection.startPort.Node.Id, connection.startPort.Id,
                connection.endPort.Node.Id, connection.endPort.Id);
        }

        private void Delete()
        {
            ProcessEditorModel.Instance.RemoveNodeConnection(connection.startPort.Node.Graph.Id, connection.Id);
        }
    }
}
