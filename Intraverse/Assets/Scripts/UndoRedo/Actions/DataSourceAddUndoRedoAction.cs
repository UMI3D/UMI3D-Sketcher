using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;

namespace DigitalTwinMaker
{
    public class DataSourceAddUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name = null;
        private readonly string connectorId;
        private readonly string dataSourceName;

        #endregion

        #region Constructor

        public DataSourceAddUndoRedoAction(AbstractAsset asset, DataSource dataSource)
        {
            if (asset is GenericPart part)
            {
                this.id = part.Product.id;
                this.name = part.Name;
            }
            else
            {
                this.id = asset.id;
                this.name = null;
            }

            this.connectorId = dataSource.connector.connectorId;
            this.dataSourceName = dataSource.name;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its Add DataSource undo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            if (ConnectorManager.Instance.GetConnector(this.connectorId) is not IDataSourceConnector connector)
            {
                Console.Log("Couldn't find Connector of id <b>" + this.connectorId + "</b>. Passing its Add DataSource to <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            TwinPlayer.StartCoroutine(connector.GetDataSources((lst) =>
            {
                foreach (DataSource dataSource in lst)
                {
                    if (dataSource.name == this.dataSourceName)
                    {
                        PlayAPI.RemoveDataSource(asset, dataSource);

                        UndoRedoManager.CanUndoOrRedo = true;

                        return;
                    }
                }

                Console.Log("Couldn't find DataSource named <b>" + this.dataSourceName + "</b> while pulling DataSources from Connector. Passing its Add DataSource to <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }, (error) =>
            {
                Console.Log("Error \"<b>" + error.ToString() + "</b>\" while pulling DataSources from Connector. Passing its Add DataSource to <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }));
        }

        public override void Redo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(this.id, this.name, "Passings its Add DataSource redo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            if (ConnectorManager.Instance.GetConnector(this.connectorId) is not IDataSourceConnector connector)
            {
                Console.Log("Couldn't find Connector of id <b>" + this.connectorId + "</b>. Passing its Add DataSource to <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            TwinPlayer.StartCoroutine(connector.GetDataSources((lst) =>
            {
                foreach (DataSource dataSource in lst)
                {
                    if (dataSource.name == this.dataSourceName)
                    {
                        PlayAPI.AddDataSource(asset, dataSource);

                        UndoRedoManager.CanUndoOrRedo = true;

                        return;
                    }
                }

                Console.Log("Couldn't find DataSource named <b>" + this.dataSourceName + "</b> while pulling DataSources from Connector. Passing its Add DataSource to <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }, (error) =>
            {
                Console.Log("Error \"<b>" + error.ToString() + "</b>\" while pulling DataSources from connector. Passing its Add DataSource to <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }));
        }

        #endregion
    }
}