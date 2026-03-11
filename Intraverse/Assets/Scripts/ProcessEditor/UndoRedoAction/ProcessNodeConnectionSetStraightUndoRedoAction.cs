using DigitalTwinMaker;
using dtm.graph;

namespace dtm.process
{
    public class ProcessNodeConnectionSetStraightUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly NodeConnection connection;
        private readonly bool setStraight = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeConnection"></param>
        /// <param name="isCreation">If true action for a creation, otherwise for a delete.</param>
        public ProcessNodeConnectionSetStraightUndoRedoAction(NodeConnection nodeConnection, bool setStraight)
        {
            this.connection = nodeConnection;
            this.setStraight = setStraight;
        }

        public override void Undo()
        {
            connection.SetIsDisplayedStraight(!setStraight);
            PlayAPI.onProcessConnectionModified?.Invoke(connection.startPort.Node.Graph.Id, connection.Id, connection.GetInformation());

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            connection.SetIsDisplayedStraight(setStraight);
            PlayAPI.onProcessConnectionModified?.Invoke(connection.startPort.Node.Graph.Id, connection.Id, connection.GetInformation());

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}
