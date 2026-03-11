using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class ComponentAddUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();
        private readonly List<int> componentId = new List<int>();
        private readonly AssetComponentInformation componentInfo;
        private readonly string componentInfoConnector;

        #endregion

        #region Constructor

        public ComponentAddUndoRedoAction(AssetComponentInformation componentInfo)
        {
            this.componentInfo = componentInfo;
            componentInfoConnector = componentInfo.connector?.connectorId ?? null;
        }

        public ComponentAddUndoRedoAction(AbstractAsset asset, AbstractComponent component, AssetComponentInformation componentInfo)
        {
            Add(asset, component);

            this.componentInfo = componentInfo;
            componentInfoConnector = componentInfo.connector?.connectorId ?? null;
        }

        #endregion

        #region Functions

        public void Add(AbstractAsset asset, AbstractComponent component)
        {
            if (asset is GenericPart part)
            {
                id.Add(part.Product.id);
                name.Add(part.Name);
            }
            else
            {
                id.Add(asset.id);
                name.Add(null);
            }

            componentId.Add(component.id);
        }

        public bool HasSomethingToUndoRedo()
        {
            return componentId.Count > 0;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset;
            AbstractComponent component;

            for (int i = id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Component Add undo.");

                if (asset == null)
                {
                    continue;
                }

                component = TwinPlayer.Instance.GetComponent(componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find component of id <b>" + componentId[i] + "</b> on asset <b>" + asset.Label + "</b>. Passing its Component Add undo.", LOG_SEVERITY.Low);

                    continue;
                }

                PlayAPI.RemoveComponent(component, asset);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            var assets = new List<AbstractAsset>();
            var ids = new List<int>();
            AbstractAsset asset;

            for (int i = id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Component Add redo.");

                if (asset != null)
                {
                    assets.Add(asset);
                    ids.Add(componentId[i]);
                }
            }

            IAssetComponentConnector connector;

            if (componentInfo != null)
            {
                connector = ConnectorManager.Instance.GetConnector(componentInfoConnector) as IAssetComponentConnector;
            }
            else
                connector = null;

            componentInfo.connector = connector;

            if (assets.Count > 0)
                PlayAPI.AddComponent(componentInfo, assets, ids);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}