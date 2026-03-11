
using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker
{
    public class ConnectorDeletionUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly AbstractConnector connector;

        #endregion

        #region Constructor

        public ConnectorDeletionUndoRedoAction(AbstractConnector connector)
        {
            this.connector = connector;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            ConnectorManager.Instance.AddConnector(this.connector);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            ConnectorManager.Instance.DeleteConnector(this.connector);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}