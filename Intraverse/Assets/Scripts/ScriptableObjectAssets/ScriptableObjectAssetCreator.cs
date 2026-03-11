using DigitalTwinMaker.Connector;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.ScriptableObjectAsset
{

    public static class ScriptableObjectAssetCreator
    {
        /// <summary>
        /// Create a connector from its name, and automatically add it to the ConnectorManager.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector with the name connectorName could not be found, or that id already exists.</returns>
        public static ScriptableObjectAsset CreateScriptableObjectAsset(Type type, string pathInExplorer, AssetScriptableObjectAssetInformation assetInformation)
        {

            ScriptableObjectAsset scriptableObject = Create(type);

            scriptableObject.id = $"{type.Name}_{Guid.NewGuid()}";
            scriptableObject.pathInExplorer = pathInExplorer;

            if (assetInformation != null)
            {
                scriptableObject.Information = assetInformation;
                scriptableObject.Information.id = scriptableObject.id;
                if (assetInformation.memory != null)
                    scriptableObject.ReceiveMessage(assetInformation.memory);
            }
            else
                scriptableObject.Information = new Connector.AssetScriptableObjectAssetInformation(null, scriptableObject.id);
            scriptableObject.Information.scriptableObjectType = type.FullName;
            scriptableObject.Information.pathInExplorer = pathInExplorer;

            if (scriptableObject != null)
                if (!ScriptableObjectAssetManager.Instance.AddScriptableObject(scriptableObject))
                    return null;

            return scriptableObject;
        }

        /// <summary>
        /// Create a connector from its name, and automatically add it to the ConnectorManager.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector with the name connectorName could not be found, or that id already exists.</returns>
        public static ScriptableObjectAsset CreateScriptableObjectAsset(AssetScriptableObjectAssetInformation assetInformation)
        {
            var type = Type.GetType(assetInformation.scriptableObjectType);

            ScriptableObjectAsset scriptableObject = Create(type);

            scriptableObject.id = assetInformation?.id ?? $"{type.Name}_{Guid.NewGuid()}";
            scriptableObject.pathInExplorer = assetInformation.pathInExplorer;

            if (assetInformation != null)
            {
                scriptableObject.Information = assetInformation;
                if (assetInformation.memory != null)
                    scriptableObject.ReceiveMessage(assetInformation.memory);
            }
            else
                scriptableObject.Information = new Connector.AssetScriptableObjectAssetInformation(null, scriptableObject.id);
            scriptableObject.Information.scriptableObjectType = type.FullName;
            scriptableObject.Information.pathInExplorer = assetInformation.pathInExplorer;

            if (scriptableObject != null)
                if (!ScriptableObjectAssetManager.Instance.AddScriptableObject(scriptableObject))
                    return null;

            return scriptableObject;
        }

        public static ScriptableObjectAsset DuplicateScriptableObjectAsset(ScriptableObjectAsset baseScriptableObject, string name)
        {
            ScriptableObjectAsset scriptableObject = baseScriptableObject.Clone();
            scriptableObject.id = $"{baseScriptableObject.id.Split('_').FirstOrDefault()}_{Guid.NewGuid()}";
            scriptableObject.pathInExplorer = baseScriptableObject.pathInExplorer;
            scriptableObject.Information.name = name;

            if (scriptableObject != null)
                if (!ScriptableObjectAssetManager.Instance.AddScriptableObject(scriptableObject))
                    return null;

            return scriptableObject;
        }

        /// <summary>
        /// Private function to create the connector from its name.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector could not be found.</returns>
        private static ScriptableObjectAsset Create(Type type)
        {
            List<Type> types = TwinPlayer.GetEnumerableOfScriptableObjectAssetType();

            foreach (Type t in types)
            {
                if (t == type)
                {
                    return (ScriptableObjectAsset)Activator.CreateInstance(type);
                }
            }

            Console.Log("The scriptableObject of type : <b>" + type.Name + "</b> could not be found. Maybe the script has been removed.", LOG_SEVERITY.High);

            return null;
        }
    }

}