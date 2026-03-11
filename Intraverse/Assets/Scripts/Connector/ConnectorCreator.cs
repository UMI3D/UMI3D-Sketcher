using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Connector
{

    public static class ConnectorCreator
    {
        /// <summary>
        /// Create a connector from its name, and automatically add it to the ConnectorManager.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector with the name connectorName could not be found, or that id already exists.</returns>
        public static AbstractConnector CreateConnector(string connectorType, string connectorId, string connectorVersion, IConnectorCreationInfo creationInfo, bool signalPlayApi = true)
        {
            if (string.IsNullOrWhiteSpace(connectorId))
                return null;

            AbstractConnector connector = Create(connectorType, connectorId, connectorVersion, creationInfo);

            if (connector != null)
                if (!ConnectorManager.Instance.AddConnector(connector, signalPlayApi))
                    return null;

            return connector;
        }

        /// <summary>
        /// Private function to create the connector from its name.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector could not be found.</returns>
        private static AbstractConnector Create(string connectorType, string connectorId, string connectorVersion, IConnectorCreationInfo creationInfo)
        {
            List<Type> types = TwinPlayer.GetEnumerableOfInferface(typeof(IConnector));

            foreach (Type type in types)
            {
                if (type.ToString() == connectorType)
                {
                    return (AbstractConnector)Activator.CreateInstance(type, connectorId, connectorVersion, creationInfo);
                }
            }

            Console.Log("The connector of type : <b>" + connectorType + "</b> could not be found. Maybe the script has been removed.", LOG_SEVERITY.High);

            return null;
        }
    }
}