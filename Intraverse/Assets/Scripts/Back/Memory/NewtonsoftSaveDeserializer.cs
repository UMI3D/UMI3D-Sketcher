using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using Newtonsoft.Json;
using System.Collections.Generic;
using static DigitalTwinMaker.TwinData;

namespace Intraverse.Back.Memory
{
    public class NewtonsoftSaveDeserializer : ISaveDeserializer
    {
        private JsonSerializerSettings settings;

        public SerializerType SerializerType => SerializerType.Newtonsoft;

        public NewtonsoftSaveDeserializer()
        {
            this.settings = new JsonSerializerSettings()
            {
                TypeNameHandling = TypeNameHandling.All
            };
        }

        public void DeserializeSaveDiffFirstPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            Dictionary<string, object> diffData = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.diffData, this.settings);

            if (diffData.ContainsKey(MemoryField.CONNECTOR_FIELD) && diffData[MemoryField.CONNECTOR_FIELD] is List<RequiredConnector> connectors)
                twinMemoryDiff.connectorToAdd = connectors;
            else
                twinMemoryDiff.connectorToAdd = new List<RequiredConnector>();

            if (diffData.ContainsKey(MemoryField.LOCAL_RESOURCES_FIELD) && diffData[MemoryField.LOCAL_RESOURCES_FIELD] is List<ResourceInformation> resources)
                twinMemoryDiff.resourceToAdd = resources;
            else
                twinMemoryDiff.resourceToAdd = new List<ResourceInformation>();
        }

        public void DeserializeSaveDiffSecondPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            Dictionary<string, object> diffData = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.diffData, this.settings);

            if (diffData.ContainsKey(MemoryField.MATERIAL_FIELD)
                && diffData[MemoryField.MATERIAL_FIELD] is List<AssetMaterialAssetInformation> materials)
                twinMemoryDiff.materialsToAdd = materials;
            else
                twinMemoryDiff.materialsToAdd = new List<AssetMaterialAssetInformation>();

            if (diffData.ContainsKey(MemoryField.SCRIPTABLE_OBJECT_FIELD)
                && diffData[MemoryField.SCRIPTABLE_OBJECT_FIELD] is List<AssetScriptableObjectAssetInformation> scriptables)
                twinMemoryDiff.scriptableObjectsToAdd = scriptables;
            else
                twinMemoryDiff.scriptableObjectsToAdd = new List<AssetScriptableObjectAssetInformation>();

            if (diffData.ContainsKey(MemoryField.ASSET_FIELD)
                && diffData[MemoryField.ASSET_FIELD] is List<AssetInstance> assets)
                twinMemoryDiff.assetToAdd = assets;
            else
                twinMemoryDiff.assetToAdd = new List<AssetInstance>();

            if (diffData.ContainsKey(MemoryField.COMPONENTS_FIELD)
                && diffData[MemoryField.COMPONENTS_FIELD] is List<ComponentDescription> components)
                twinMemoryDiff.componentToAdd = components;
            else
                twinMemoryDiff.componentToAdd = new List<ComponentDescription>();

            if (diffData.ContainsKey(MemoryField.CUSTOM_LAYER_FIELD)
                && diffData[MemoryField.CUSTOM_LAYER_FIELD] is List<LayerDescription> layers)
                twinMemoryDiff.layerToAdd = layers;
            else
                twinMemoryDiff.layerToAdd = new List<LayerDescription>();

            if (diffData.ContainsKey(MemoryField.VIEWS_FIELD)
                && diffData[MemoryField.VIEWS_FIELD] is List<ViewDescription> views)
                twinMemoryDiff.viewToAdd = views;
            else
                twinMemoryDiff.viewToAdd = new List<ViewDescription>();

            if (diffData.ContainsKey(MemoryField.TO_MODIFY_FIELD)
                && diffData[MemoryField.TO_MODIFY_FIELD] is List<TwinMemoryDiffModification> toModify)
                twinMemoryDiff.toModify = toModify;
            else
                twinMemoryDiff.toModify = new List<TwinMemoryDiffModification>();

            if (diffData.ContainsKey(MemoryField.TO_DELETE_FIELD)
                && diffData[MemoryField.TO_DELETE_FIELD] is List<TwinMemoryDiffModification> toDelete)
                twinMemoryDiff.toDelete = toDelete;
            else
                twinMemoryDiff.toDelete = new List<TwinMemoryDiffModification>();
        }

        public void DeserializeSaveFirstPass(TwinData data, TwinMemory twinMemory)
        {
            if (!string.IsNullOrEmpty(data.resourcesData))
            {
                ResourcesData resourcesData = JsonConvert.DeserializeObject<ResourcesData>(data.resourcesData, this.settings);

                twinMemory.requiredConnectors = resourcesData.Connectors;
                twinMemory.resourcesList = resourcesData.Resources;
                twinMemory.Materials = resourcesData.Materials;
                twinMemory.ScriptableObjects = resourcesData.ScriptableObjects;
            }

            if (!string.IsNullOrEmpty(data.frontendData))
            {
                object frontendData = JsonConvert.DeserializeObject(data.frontendData, this.settings);
                if (frontendData is JsonEntity jsonEntity)
                    twinMemory.UISave = jsonEntity;
                else
                    UnityEngine.Debug.LogError("Impossible to read asset explorer hierarchy");
            }

            if (!string.IsNullOrEmpty(data.serverSettings))
            {
                twinMemory.serverSettings = JsonConvert.DeserializeObject<IUMI3DManagementService.UMI3DServerSettings>(data.serverSettings, this.settings);
            }

            twinMemory.graphEditorSave = data.graphEditorData;
            twinMemory.eventModuleData = data.eventModuleData;
        }

        public void DeserializeSaveSecondPass(TwinData data, TwinMemory twinMemory)
        {
            JsonSerializerSettings settings = new()
            {
                TypeNameHandling = TypeNameHandling.All
            };

            if (!string.IsNullOrEmpty(data.sceneData))
            {
                SceneData resourcesData = JsonConvert.DeserializeObject<SceneData>(data.sceneData, settings);

                twinMemory.sceneNode = resourcesData.SceneRoot;
                twinMemory.rootAssetList = resourcesData.SceneObjects;
                twinMemory.projectType = resourcesData.ProjectType;
                twinMemory.layerList = resourcesData.Layers;
            }
        }
    }
}