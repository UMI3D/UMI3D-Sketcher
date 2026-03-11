using Gfi.Utils.Json;
using System;

namespace DigitalTwinMaker
{
    [Serializable]
    public class LayerDescription : JsonEntity
    {
        public int id;
        public string name;

        public LayerDescription() { }
    }

    [Serializable]
    public class ConnectorLayerDescription : LayerDescription
    {
        public string connectorId;
    }
}
