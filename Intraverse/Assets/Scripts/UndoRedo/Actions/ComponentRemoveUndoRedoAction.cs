using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class ComponentRemoveUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new();
        private readonly List<string> name = new();
        private readonly List<int> componentId = new();
        private readonly List<string> componentNames = new();
        private readonly List<AssetComponentInformation> componentInformations = new();
        private readonly List<string> componentInformationConnectors = new();
        private readonly List<JSONObject> componentSaves = new();

        #endregion

        #region Constructor

        public ComponentRemoveUndoRedoAction()
        {

        }

        public ComponentRemoveUndoRedoAction(AbstractAsset asset, AbstractComponent component)
        {
            Add(asset, component);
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
            this.componentSaves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));
            this.componentNames.Add(component.GetType().ToString());
            this.componentInformations.Add(component.Information);
            this.componentInformationConnectors.Add(component.Information?.connector?.connectorId ?? null);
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
            IAssetComponentConnector connector;

            for (int i = this.id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Remove Component undo.");

                if (asset == null)
                    continue;

                if (this.componentInformationConnectors[i] != null)
                {
                    connector = ConnectorManager.Instance.GetConnector(this.componentInformationConnectors[i]) as IAssetComponentConnector;
                }
                else
                    connector = null;

                if (this.componentInformations[i] == null)
                    this.componentInformations[i] = new AssetComponentInformation("", this.componentNames[i]);
                else
                    this.componentInformations[i].connector = connector;

                component = PlayAPI.AddComponent(this.componentInformations[i], asset, this.componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't add component <b>" + this.componentNames[i] + "</b> to asset named <b>" + asset.Label + "</b>. Passing its Remove Component undo.", LOG_SEVERITY.Low);

                    continue;
                }

                if (Gfi.Utils.Json.JsonUtility.Deserialize(this.componentSaves[i]) is not AbstractComponentMessage message)
                {
                    Console.Log("Couldn't Deserialize component message while undoing a Remove Component action for the component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this component. Message : \n<i>" + this.componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

                    continue;
                }

                component.ReceiveMessage(message);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            AbstractAsset asset;
            AbstractComponent component;

            for (int i = this.id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(this.id[i], this.name[i], "Passing its Remove Component redo.");

                if (asset == null)
                    continue;

                component = TwinPlayer.Instance.GetComponent(this.componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find component of id <b>" + this.componentId[i] + "</b> on asset <b>" + asset.Label + "</b>. Passing its Remove Component redo.", LOG_SEVERITY.Low);

                    continue;
                }

                PlayAPI.RemoveComponent(component, asset);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}