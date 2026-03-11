using Newtonsoft.Json;

namespace Dreamtime.Modding
{
    public class ConnectorMod : Mod
    {
        /// <summary>
        /// Connector class name. This class should inherit from AbstractConnector
        /// </summary>
        [JsonRequired]
        public string connectorClass;

        /// <summary>
        /// ConnectorCreateFieldInspector class name for this connector. This field can be null.
        /// </summary>
        [JsonRequired]
        public string ConnectorCreateFieldInspector;
    }
}