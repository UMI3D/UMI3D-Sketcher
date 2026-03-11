using Gfi.Utils.Json;
using System;

namespace DigitalTwinMaker
{
    [Serializable]
    public class ComponentDescription : JsonEntity
    {
        public int componentId = -1;
        public string connectorId = "";
        public Connector.AssetComponentInformation information;

        public string componentName = "";
        public int parentAssetId = -1;
        public string parentAssetName = "";
        public AbstractComponentMessage componentInformation;

        public ComponentDescription() { }
    }
}
