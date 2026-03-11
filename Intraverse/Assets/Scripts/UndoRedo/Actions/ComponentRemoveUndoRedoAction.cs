using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class ComponentRemoveUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> id = new List<int>();
        private readonly List<string> name = new List<string>();
        private readonly List<int> componentId = new List<int>();
        private readonly List<string> componentNames = new List<string>();
        private readonly List<AssetComponentInformation> componentInformations = new List<AssetComponentInformation>();
        private readonly List<string> componentInformationConnectors = new List<string>();
        private readonly List<JSONObject> componentSaves = new List<JSONObject>();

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
                id.Add(part.Product.id);
                name.Add(part.Name);
            }
            else
            {
                id.Add(asset.id);
                name.Add(null);
            }

            componentId.Add(component.id);
            componentSaves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));
            componentNames.Add(component.GetType().ToString());
            componentInformations.Add(component.Information);
            componentInformationConnectors.Add(component.Information?.connector?.connectorId ?? null);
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
            IAssetComponentConnector connector;

            for (int i = id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Remove Component undo.");

                if (asset == null)
                    continue;

                if (componentInformationConnectors[i] != null)
                {
                    connector = ConnectorManager.Instance.GetConnector(componentInformationConnectors[i]) as IAssetComponentConnector;
                }
                else
                    connector = null;

                if (componentInformations[i] == null)
                    componentInformations[i] = new AssetComponentInformation("", componentNames[i]);
                else
                    componentInformations[i].connector = connector;

                component = PlayAPI.AddComponent(componentInformations[i], asset, componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't add component <b>" + componentNames[i] + "</b> to asset named <b>" + asset.Label + "</b>. Passing its Remove Component undo.", LOG_SEVERITY.Low);

                    continue;
                }

                var message = Gfi.Utils.Json.JsonUtility.Deserialize(componentSaves[i]) as AbstractComponentMessage;

                if (message == null)
                {
                    Console.Log("Couldn't Deserialize component message while undoing a Remove Component action for the component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this component. Message : \n<i>" + componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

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

            for (int i = id.Count - 1; i >= 0; i--)
            {
                asset = UndoRedoManager.GetAsset(id[i], name[i], "Passing its Remove Component redo.");

                if (asset == null)
                    continue;

                component = TwinPlayer.Instance.GetComponent(componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find component of id <b>" + componentId[i] + "</b> on asset <b>" + asset.Label + "</b>. Passing its Remove Component redo.", LOG_SEVERITY.Low);

                    continue;
                }

                PlayAPI.RemoveComponent(component, asset);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}