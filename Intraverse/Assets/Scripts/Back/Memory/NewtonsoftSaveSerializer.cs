using DigitalTwinMaker;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Reflection;
using umi3d.common;
using umi3d.edk;

namespace Intraverse.Back.Memory
{
    public class NewtonsoftSaveSerializer : ISaveSerializer
    {
        private TwinPlayer twinPlayer;

        private JsonSerializerSettings serializationSettings;

        public JsonSerializerSettings SerializationSettings => this.serializationSettings;

        public NewtonsoftSaveSerializer(TwinPlayer twinPlayer)
        {
            this.twinPlayer = twinPlayer;
            this.serializationSettings = new()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                ContractResolver = new IgnoreSerializationTypeResolver(),
                TypeNameHandling = TypeNameHandling.All
            };
        }

        TwinData ISaveSerializer.WriteSaveAsString(TwinMemory memory)
        {
            TwinData twinData = new();

            TwinData.SceneData sceneData = new()
            {
                SketcherVersion = Common.SketcherVersion.VERSION,
                Version = this.twinPlayer.dTMInOutCreator.currentInOutVersion,
                ProjectType = memory.projectType,
                SceneRoot = memory.sceneNode,
                SceneObjects = memory.rootAssetList,
                Layers = memory.layerList
            };

            try
            {
                twinData.sceneData = JsonConvert.SerializeObject(sceneData, Formatting.Indented, this.serializationSettings);
            }
            catch (Exception ex)
            {
                DigitalTwinMaker.Console.Log("Impossible to save scene", LOG_SEVERITY.High, true);
                UnityEngine.Debug.LogException(ex);
            }

            TwinData.ResourcesData resourcesData = new()
            {
                Connectors = memory.requiredConnectors,
                Resources = memory.resourcesList,
                Materials = memory.Materials,
                ScriptableObjects = memory.ScriptableObjects,
            };

            try
            {
                twinData.resourcesData = JsonConvert.SerializeObject(resourcesData, Formatting.Indented, this.serializationSettings);
            }
            catch (Exception ex)
            {
                DigitalTwinMaker.Console.Log("Impossible to save resources", LOG_SEVERITY.High, true);
                UnityEngine.Debug.LogException(ex);
            }

            try
            {
                twinData.serverSettings = JsonConvert.SerializeObject(memory.serverSettings, Formatting.Indented, this.serializationSettings);
            }
            catch (Exception ex)
            {
                DigitalTwinMaker.Console.Log("Impossible to save server settings", LOG_SEVERITY.High, true);
                UnityEngine.Debug.LogException(ex);
            }

            if (memory.UISave != null)
            {
                try
                {
                    twinData.frontendData = JsonConvert.SerializeObject(memory.UISave, Formatting.Indented, this.serializationSettings);
                }
                catch (Exception ex)
                {
                    DigitalTwinMaker.Console.Log("Impossible to save asset explorer hierarchy", LOG_SEVERITY.High, true);
                    UnityEngine.Debug.LogException(ex);
                }
            }

            twinData.graphEditorData = memory.graphEditorSave;

            twinData.eventModuleData = memory.eventModuleData;

            twinData.gateData = ComponentGate.GetJsonDescription();

            twinData.parametersData = ParametersManager.Instance.GetJsonDescription();

            var libraries = new List<LibraryJsonObject>();
            foreach (AssetLibrary assetLibrary in UMI3DEnvironment.Instance.globalLibraries)
            {
                AssetLibraryDto assetDto = assetLibrary.ToDto();
                libraries.Add(new LibraryJsonObject()
                {
                    Id = assetLibrary.libraryId,
                    Version = assetLibrary.version,
                    Variants = JsonConvert.SerializeObject(assetDto.variants)
                });
            }

            twinData.librariesData = JsonConvert.SerializeObject(libraries);

            twinData.saveVersion = sceneData.Version;

            return twinData;
        }

        TwinData ISaveSerializer.WriteDiffSaveAsString(TwinMemoryDiff memoryDiff)
        {
            var twinData = new TwinData();

            var data = new Dictionary<string, object>();
            string version = TwinPlayer.Instance.dTMInOutCreator.currentInOutVersion;

            data[MemoryField.VERSION_FIELD] = version;

            if (memoryDiff.assetToAdd.Count > 0)
                data[MemoryField.ASSET_FIELD] = memoryDiff.assetToAdd;

            if (memoryDiff.connectorToAdd.Count > 0)
                data[MemoryField.CONNECTOR_FIELD] = memoryDiff.connectorToAdd;

            if (memoryDiff.resourceToAdd.Count > 0)
                data[MemoryField.LOCAL_RESOURCES_FIELD] = memoryDiff.resourceToAdd;

            if (memoryDiff.componentToAdd.Count > 0)
                data[MemoryField.COMPONENTS_FIELD] = memoryDiff.componentToAdd;

            if (memoryDiff.layerToAdd.Count > 0)
                data[MemoryField.CUSTOM_LAYER_FIELD] = memoryDiff.layerToAdd;

            if (memoryDiff.viewToAdd.Count > 0)
                data[MemoryField.VIEWS_FIELD] = memoryDiff.viewToAdd;

            if (memoryDiff.materialsToAdd.Count > 0)
                data[MemoryField.MATERIAL_FIELD] = memoryDiff.materialsToAdd;

            if (memoryDiff.scriptableObjectsToAdd.Count > 0)
                data[MemoryField.SCRIPTABLE_OBJECT_FIELD] = memoryDiff.scriptableObjectsToAdd;

            if (memoryDiff.toModify.Count > 0)
                data[MemoryField.TO_MODIFY_FIELD] = memoryDiff.toModify;

            if (memoryDiff.toDelete.Count > 0)
                data[MemoryField.TO_DELETE_FIELD] = memoryDiff.toDelete;

            twinData.diffData = JsonConvert.SerializeObject(data, Formatting.Indented, this.serializationSettings);

            return twinData;
        }

        public static char quote = '\"';
        public static char comma = ',';
        public static char ret = '\n';

        public class IgnoreSerializationTypeResolver : DefaultContractResolver
        {
            private List<string> typesToIgnore = new()
            {
                "DigitalTwinMaker.Assets.ResourceItem",
                typeof(UnityEngine.Color).FullName,
                typeof(UnityEngine.Texture2D).FullName,
                typeof(UnityEngine.UIElements.VisualElement).FullName,
                typeof(UnityEngine.UIElements.VisualTreeAsset).FullName,
            };

            protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
            {
                JsonProperty prop = base.CreateProperty(member, memberSerialization);

                if (this.typesToIgnore.Contains(prop.PropertyType.FullName))
                {
                    prop.Ignored = true;
                }

                return prop;
            }
        }
    }
}

