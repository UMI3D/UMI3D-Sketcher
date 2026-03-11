using DigitalTwinMaker.Connector;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.MaterialAsset
{
    public static class MaterialAssetCreator
    {
        /// <summary>
        /// Create a connector from its name, and automatically add it to the ConnectorManager.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector with the name connectorName could not be found, or that id already exists.</returns>
        public static MaterialAsset CreateMaterialAsset(Type type, string pathInExplorer, AssetMaterialAssetInformation assetInformation)
        {

            MaterialAsset material = Create(type);

            material.id = $"{type.Name}_{Guid.NewGuid()}";
            material.pathInExplorer = pathInExplorer;

            if (assetInformation != null)
            {
                material.Information = assetInformation;
                material.Information.id = material.id;
                if (assetInformation.memory != null)
                    material.ReceiveMessage(assetInformation.memory);
            }
            else
                material.Information = new Connector.AssetMaterialAssetInformation(null, material.id);
            material.Information.materialType = type.FullName;
            material.Information.pathInExplorer = pathInExplorer;

            if (material != null)
                if (!MaterialAssetManager.Instance.AddMaterial(material))
                    return null;

            return material;
        }

        /// <summary>
        /// Create a connector from its name, and automatically add it to the ConnectorManager.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector with the name connectorName could not be found, or that id already exists.</returns>
        public static MaterialAsset CreateMaterialAsset(AssetMaterialAssetInformation assetInformation)
        {
            if (assetInformation == null)
            {
                return null;
            }

            string materialType = assetInformation.materialType;

            if (string.IsNullOrEmpty(materialType))
            {
                return null;
            }

            var type = Type.GetType(materialType);

            MaterialAsset material = Create(type);

            material.id = assetInformation?.id ?? $"{type.Name}_{Guid.NewGuid()}";
            material.pathInExplorer = assetInformation.pathInExplorer;

            if (assetInformation != null)
            {
                material.Information = assetInformation;
                if (assetInformation.memory != null)
                    material.ReceiveMessage(assetInformation.memory);
            }
            else
                material.Information = new Connector.AssetMaterialAssetInformation(null, material.id);
            material.Information.materialType = type.FullName;
            material.Information.pathInExplorer = assetInformation.pathInExplorer;

            if (material != null)
                if (!MaterialAssetManager.Instance.AddMaterial(material))
                    return null;

            return material;
        }
        public static MaterialAsset DuplicateMaterialAsset(MaterialAsset baseMaterial, string name)
        {
            MaterialAsset material = baseMaterial.Clone();
            material.id = $"{baseMaterial.id.Split('_').FirstOrDefault()}_{Guid.NewGuid()}";
            material.pathInExplorer = baseMaterial.pathInExplorer;
            material.Information.name = name;

            if (material != null)
                if (!MaterialAssetManager.Instance.AddMaterial(material))
                    return null;

            return material;
        }

        /// <summary>
        /// Private function to create the connector from its name.
        /// </summary>
        /// <param name="connectorType">ClassName of the connector to create.</param>
        /// <returns>The created connector, or null if the connector could not be found.</returns>
        private static MaterialAsset Create(Type type)
        {
            List<Type> types = TwinPlayer.GetEnumerableOfMaterialAssetType();

            foreach (Type t in types)
            {
                if (t == type)
                {
                    return (MaterialAsset)Activator.CreateInstance(type);
                }
            }

            Console.Log("The material of type : <b>" + type.Name + "</b> could not be found. Maybe the script has been removed.", LOG_SEVERITY.High);

            return null;
        }
    }
}