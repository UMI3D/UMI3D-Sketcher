using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class DataSourceRemoveUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name = null;
        private readonly string connectorId;
        private readonly string dataSourceName;
        private readonly List<int> componentId = new List<int>();
        private readonly List<JSONObject> componentSaves = new List<JSONObject>();

        #endregion

        #region Constructor

        public DataSourceRemoveUndoRedoAction(AbstractAsset asset, DataSource dataSource)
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

            var comps = new HashSet<AbstractComponent>();

            if (dataSource.entries != null)
                foreach (DataEntry dataEntry in dataSource.entries.Values)
                    foreach (AbstractComponent comp in dataEntry.DataComponents)
                        comps.Add(comp);

            ICollection<Listable> toCheck = asset.GetChildsRecursive();

            foreach (Listable listable in toCheck)
            {
                if (listable is AbstractAsset)
                {
                    foreach (AbstractComponent component in (listable as AbstractAsset).Components)
                        if (comps.Contains(component))
                        {
                            componentId.Add(component.id);
                            componentSaves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));
                        }
                }
            }
        }

        #endregion

        #region Functions

        public void ParentHadSameDataSource()
        {
            componentId.Clear();
            componentSaves.Clear();
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(id, name, "Passing its Remove DataSource undo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var connector = ConnectorManager.Instance.GetConnector(connectorId) as IDataSourceConnector;

            if (connector == null)
            {
                Console.Log("Couldn't find Connector of id <b>" + connectorId + "</b>. Passing its Remove DataSource from <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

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

                        UndoComponents();

                        UndoRedoManager.CanUndoOrRedo = true;

                        return;
                    }
                }

                Console.Log("Couldn't find DataSource named <b>" + dataSourceName + "</b> while pulling DataSources from Connector. Passing its Remove DataSource from <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }, (error) =>
            {
                Console.Log("Error \"<b>" + error.ToString() + "</b>\" while pulling datasources from connector. Passing its DataSource remove from <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }));
        }

        public void UndoComponents()
        {
            AbstractComponent component;

            for (int i = 0; i < componentId.Count; i++)
            {
                component = TwinPlayer.Instance.GetComponent(componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find Component with id <b>" + componentId[i] + "</b> while undoing a Remove DataSource action. Passing this Component.", LOG_SEVERITY.Low);

                    continue;
                }

                var message = Gfi.Utils.Json.JsonUtility.Deserialize(componentSaves[i]) as AbstractComponentMessage;

                if (message == null)
                {
                    Console.Log("Couldn't Deserialize Component Message while undoing a Remove DataSource action for the Component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this component. Message : \n<i>" + componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

                    continue;
                }

                component.ReceiveMessage(message);
            }
        }

        public override void Redo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(id, name, "Passing its Remove DataSource redo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            var connector = ConnectorManager.Instance.GetConnector(connectorId) as IDataSourceConnector;

            if (connector == null)
            {
                Console.Log("Couldn't find Connector of id <b>" + connectorId + "</b>. Passing its Remove DataSource from <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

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

                Console.Log("Couldn't find DataSource named <b>" + dataSourceName + "</b> while pulling DataSources from Connector. Passing its Remove DataSource from <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }, (error) =>
            {
                Console.Log("Error \"<b>" + error.ToString() + "</b>\" while pulling DataSources from Connector. Passing its Remove DataSource from <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

                UndoRedoManager.CanUndoOrRedo = true;
            }));
        }

        #endregion
    }
}