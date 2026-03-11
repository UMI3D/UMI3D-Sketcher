using Gfi.Utils.Json;
using System;

namespace DigitalTwinMaker
{
    [Serializable]
    public class RequiredConnector : JsonEntity
    {
        public string connectorType;
        public string id;

        public string ConnectorVersion;
        public DigitalTwinMaker.Connector.IConnectorCreationInfo CreationInfo;
    }
}
