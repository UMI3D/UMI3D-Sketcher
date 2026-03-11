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
                id = part.Product.id;
                name = part.Name;
            }
            else
            {
                id = asset.id;
                name = null;
            }

            connectorId = dataSource.connector.connectorId;
            dataSourceName = dataSource.name;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(id, name, "Passing its Add DataSource undo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var connector = ConnectorManager.Instance.GetConnector(connectorId) as IDataSourceConnector;

            if (connector == null)
            {
                Console.Log("Couldn't find Connector of id <b>" + connectorId + "</b>. Passing its Add DataSource to <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            TwinPlayer.StartCoroutine(connector.GetDataSources((lst) =>
            {
                foreach (DataSource dataSource in lst)
                {
                    if (dataSource.name == dataSourceName)
                    {
                        PlayAPI.RemoveDataSource(asset, dataSource);

                        UndoRedoManager.CanUndoOrRedo = true;

                        return;
                    }
                }

                Console.Log("Couldn't find DataSource named <b>" + dataSourceName + "</b> while pulling DataSources from Connector. Passing its Add DataSource to <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }, (error) =>
            {
                Console.Log("Error \"<b>" + error.ToString() + "</b>\" while pulling DataSources from Connector. Passing its Add DataSource to <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }));
        }

        public override void Redo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(id, name, "Passings its Add DataSource redo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var connector = ConnectorManager.Instance.GetConnector(connectorId) as IDataSourceConnector;

            if (connector == null)
            {
                Console.Log("Couldn't find Connector of id <b>" + connectorId + "</b>. Passing its Add DataSource to <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            TwinPlayer.StartCoroutine(connector.GetDataSources((lst) =>
            {
                foreach (DataSource dataSource in lst)
                {
                    if (dataSource.name == dataSourceName)
                    {
                        PlayAPI.AddDataSource(asset, dataSource);

                        UndoRedoManager.CanUndoOrRedo = true;

                        return;
                    }
                }

                Console.Log("Couldn't find DataSource named <b>" + dataSourceName + "</b> while pulling DataSources from Connector. Passing its Add DataSource to <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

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