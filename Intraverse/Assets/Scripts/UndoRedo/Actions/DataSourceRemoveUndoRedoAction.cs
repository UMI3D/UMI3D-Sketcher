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
        private readonly List<int> componentId = new();
        private readonly List<JSONObject> componentSaves = new();

        #endregion

        #region Constructor

        public DataSourceRemoveUndoRedoAction(AbstractAsset asset, DataSource dataSource)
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
                            this.componentId.Add(component.id);
                            this.componentSaves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));
                        }
                }
            }
        }

        #endregion

        #region Functions

        public void ParentHadSameDataSource()
        {
            this.componentId.Clear();
            this.componentSaves.Clear();
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its Remove DataSource undo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            if (ConnectorManager.Instance.GetConnector(this.connectorId) is not IDataSourceConnector connector)
            {
                Console.Log("Couldn't find Connector of id <b>" + this.connectorId + "</b>. Passing its Remove DataSource from <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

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

                        UndoComponents();

                        UndoRedoManager.CanUndoOrRedo = true;

                        return;
                    }
                }

                Console.Log("Couldn't find DataSource named <b>" + this.dataSourceName + "</b> while pulling DataSources from Connector. Passing its Remove DataSource from <b>" + asset.Label + "</b> undo.", LOG_SEVERITY.Low);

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

            for (int i = 0; i < this.componentId.Count; i++)
            {
                component = TwinPlayer.Instance.GetComponent(this.componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find Component with id <b>" + this.componentId[i] + "</b> while undoing a Remove DataSource action. Passing this Component.", LOG_SEVERITY.Low);

                    continue;
                }

                if (Gfi.Utils.Json.JsonUtility.Deserialize(this.componentSaves[i]) is not AbstractComponentMessage message)
                {
                    Console.Log("Couldn't Deserialize Component Message while undoing a Remove DataSource action for the Component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this component. Message : \n<i>" + this.componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

                    continue;
                }

                component.ReceiveMessage(message);
            }
        }

        public override void Redo()
        {
            AbstractAsset asset = UndoRedoManager.GetAsset(this.id, this.name, "Passing its Remove DataSource redo.");

            if (asset == null)
            {
                UndoRedoManager.CanUndoOrRedo = true;

                return;
            }

            if (ConnectorManager.Instance.GetConnector(this.connectorId) is not IDataSourceConnector connector)
            {
                Console.Log("Couldn't find Connector of id <b>" + this.connectorId + "</b>. Passing its Remove DataSource from <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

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

                Console.Log("Couldn't find DataSource named <b>" + this.dataSourceName + "</b> while pulling DataSources from Connector. Passing its Remove DataSource from <b>" + asset.Label + "</b> redo.", LOG_SEVERITY.Low);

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