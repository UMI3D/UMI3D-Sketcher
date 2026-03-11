using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class ComponentAddUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new();
        private readonly List<string> name = new();
        private readonly List<int> componentId = new();
        private readonly AssetComponentInformation componentInfo;
        private readonly string componentInfoConnector;

        #endregion

        #region Constructor

        public ComponentAddUndoRedoAction(AssetComponentInformation componentInfo)
        {
            this.componentInfo = componentInfo;
            this.componentInfoConnector = componentInfo.connector?.connectorId ?? null;
        }

        public ComponentAddUndoRedoAction(AbstractAsset asset, AbstractComponent component, AssetComponentInformation componentInfo)
        {
            Add(asset, component);

            this.componentInfo = componentInfo;
            this.componentInfoConnector = componentInfo.connector?.connectorId ?? null;
        }

        #endregion

        #region Functions

        public void Add(AbstractAsset asset, AbstractComponent component)
        {
            if (asset is GenericPart part)
            {
                this.id.Add(part.Product.id);
                this.name.Add(part.Name);
            }
            else
            {
                this.id.Add(asset.id);
                this.name.Add(null);
            }

            this.componentId.Add(component.id);
        }

        public bool HasSomethingToUndoRedo()
        {
            return this.componentId.Count > 0;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            AbstractAsset asset;
            AbstractComponent component;

            for (int i = this.id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Component Add undo.");

                if (asset == null)
                {
                    continue;
                }

                component = TwinPlayer.Instance.GetComponent(this.componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find component of id <b>" + this.componentId[i] + "</b> on asset <b>" + asset.Label + "</b>. Passing its Component Add undo.", LOG_SEVERITY.Low);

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

            for (int i = this.id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Component Add redo.");

                if (asset != null)
                {
                    assets.Add(asset);
                    ids.Add(this.componentId[i]);
                }
            }

            IAssetComponentConnector connector;

            if (this.componentInfo != null)
            {
                connector = ConnectorManager.Instance.GetConnector(this.componentInfoConnector) as IAssetComponentConnector;
            }
            else
                connector = null;

            this.componentInfo.connector = connector;

            if (assets.Count > 0)
                PlayAPI.AddComponent(this.componentInfo, assets, ids);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}