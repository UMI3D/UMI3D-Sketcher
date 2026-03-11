using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Back.Memory
{
    public class OldSaveDeserializer : ISaveDeserializer
    {
        #region ISaveDeserializer

        public SerializerType SerializerType => SerializerType.OldCustomSerializer;

        void ISaveDeserializer.DeserializeSaveDiffFirstPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            UnityEngine.Debug.LogError("Old diff not supported, should not be there");
        }

        void ISaveDeserializer.DeserializeSaveDiffSecondPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
        }

        void ISaveDeserializer.DeserializeSaveFirstPass(TwinData data, TwinMemory twinMemory)
        {
            var jsonObj = JSONObject.Create(data.twinData);
            string version = jsonObj.GetField(MemoryField.VERSION_FIELD).str;

            if (version == "0.1")
            {
                data.twinData = data.twinData.Replace("Modding.Inport", "Modding.Import");

                jsonObj = JSONObject.Create(data.twinData);
            }

            // change loader if loader version is not the current version 

            twinMemory.requiredConnectors = LoadConnectorsFromJSON(jsonObj.GetField(MemoryField.CONNECTOR_FIELD));
            twinMemory.resourcesList = LoadResourcesFromJSON(jsonObj.GetField(MemoryField.LOCAL_RESOURCES_FIELD));

            if (jsonObj.GetField(MemoryField.TYPE_FIELD) != null)
                twinMemory.projectType = (Enum.TryParse<ProjectType>(jsonObj.GetField(MemoryField.TYPE_FIELD).str, out ProjectType type)) ? type : ProjectType.VR;
            else
                twinMemory.projectType = ProjectType.VR;

            if (jsonObj.GetField(MemoryField.NAME_FIELD) != null)
                twinMemory.serverSettings.name = jsonObj.GetField(MemoryField.NAME_FIELD).str;
            else
                twinMemory.serverSettings.name = "New Media";

            if (jsonObj.GetField(MemoryField.HTTP_FIELD) != null)
                twinMemory.serverSettings.httpPort = (int)jsonObj.GetField(MemoryField.HTTP_FIELD).i;
            else
                twinMemory.serverSettings.httpPort = -1;

            if (jsonObj.GetField(MemoryField.OPEN_TO_LAN_FIELD) != null)
                twinMemory.serverSettings.openToLan = (bool)jsonObj.GetField(MemoryField.OPEN_TO_LAN_FIELD).b;
            else
                twinMemory.serverSettings.openToLan = true;

            if (jsonObj.GetField(MemoryField.UDP_FIELD) != null)
                twinMemory.serverSettings.udpPort = (int)jsonObj.GetField(MemoryField.UDP_FIELD).i;
            else
                twinMemory.serverSettings.udpPort = -1;

            if (jsonObj.GetField(MemoryField.NAT_PORT_FIELD) != null)
                twinMemory.serverSettings.natPort = (int)jsonObj.GetField(MemoryField.NAT_PORT_FIELD).i;
            else
                twinMemory.serverSettings.natPort = -1;

            if (jsonObj.GetField(MemoryField.NAT_URL_FIELD) != null)
                twinMemory.serverSettings.natUrl = jsonObj.GetField(MemoryField.NAT_URL_FIELD).str;
            else
                twinMemory.serverSettings.natUrl = "";

            if (jsonObj.GetField(MemoryField.MASTER_PORT_FIELD) != null)
                twinMemory.serverSettings.masterPort = (int)jsonObj.GetField(MemoryField.MASTER_PORT_FIELD).i;
            else
                twinMemory.serverSettings.masterPort = -1;

            if (jsonObj.GetField(MemoryField.MASTER_URL_FIELD) != null)
                twinMemory.serverSettings.masterUrl = jsonObj.GetField(MemoryField.MASTER_URL_FIELD).str;
            else
                twinMemory.serverSettings.masterUrl = "";

            if (jsonObj.GetField(MemoryField.WORLD_CONTROLLER_URL_FIELD) != null)
                twinMemory.serverSettings.worldControllerUrl = jsonObj.GetField(MemoryField.WORLD_CONTROLLER_URL_FIELD).str;
            else
                twinMemory.serverSettings.worldControllerUrl = "";

            if (jsonObj.GetField(MemoryField.WS_FIELD) != null)
                twinMemory.serverSettings.websocketPort = (int)jsonObj.GetField(MemoryField.WS_FIELD).i;
            else
                twinMemory.serverSettings.websocketPort = -1;

            if (jsonObj.GetField(MemoryField.DOMAIN_FIELD) != null)
                twinMemory.serverSettings.domain = jsonObj.GetField(MemoryField.DOMAIN_FIELD).str;
            else
                twinMemory.serverSettings.domain = "";

            if (jsonObj.GetField(MemoryField.MUMBLE_IP) != null)
                twinMemory.serverSettings.mumbleIp = jsonObj.GetField(MemoryField.MUMBLE_IP).str;
            else
                twinMemory.serverSettings.mumbleIp = "";

            if (jsonObj.GetField(MemoryField.MUMBLE_HTTP_IP) != null)
                twinMemory.serverSettings.mumbleHttpIp = jsonObj.GetField(MemoryField.MUMBLE_HTTP_IP).str;
            else
                twinMemory.serverSettings.mumbleHttpIp = "";

            if (jsonObj.GetField(MemoryField.MUMBLE_REQUEST) != null)
                twinMemory.serverSettings.requestMumble = jsonObj.GetField(MemoryField.MUMBLE_REQUEST).b;
            else
                twinMemory.serverSettings.requestMumble = false;

            if (jsonObj.GetField(MemoryField.PROXY_IP) != null)
                twinMemory.serverSettings.proxyIp = jsonObj.GetField(MemoryField.PROXY_IP).str;
            else
                twinMemory.serverSettings.proxyIp = "";

            if (jsonObj.GetField(MemoryField.PROXY_REQUEST) != null)
                twinMemory.serverSettings.requestProxy = jsonObj.GetField(MemoryField.PROXY_REQUEST).b;
            else
                twinMemory.serverSettings.requestProxy = false;

            if (jsonObj.GetField(MemoryField.UI_SAVE_FIELD) != null)
                twinMemory.UISave = Gfi.Utils.Json.JsonUtility.Deserialize(jsonObj.GetField(MemoryField.UI_SAVE_FIELD)) as JsonEntity;
            else
                twinMemory.UISave = null;

            twinMemory.graphEditorSave = data.graphEditorData;
            twinMemory.eventModuleData = data.eventModuleData;
        }

        void ISaveDeserializer.DeserializeSaveSecondPass(TwinData data, TwinMemory twinMemory)
        {
            var jsonObj = JSONObject.Create(data.twinData);

            // change loader if loader version is not the current version 

            twinMemory.rootAssetList = LoadAssetsFromJSON(jsonObj.GetField(MemoryField.ASSET_FIELD));
            twinMemory.layerList = LoadLayersFromJSON(jsonObj.GetField(MemoryField.CUSTOM_LAYER_FIELD));

            if (jsonObj.GetField(MemoryField.SCENE_NODE_FIELD) != null)
                twinMemory.sceneNode = LoadSceneNodeFromJSON(jsonObj.GetField(MemoryField.SCENE_NODE_FIELD));
            else
                twinMemory.sceneNode = null;

            if (jsonObj.GetField(MemoryField.MATERIAL_FIELD) != null)
                twinMemory.Materials = LoadAssetMaterialAssetInformationFromJSON(jsonObj.GetField(MemoryField.MATERIAL_FIELD));
            else
                twinMemory.Materials = null;

            if (jsonObj.GetField(MemoryField.SCRIPTABLE_OBJECT_FIELD) != null)
                twinMemory.ScriptableObjects = LoadAssetScritableObjectAssetInformationFromJSON(jsonObj.GetField(MemoryField.SCRIPTABLE_OBJECT_FIELD));
            else
                twinMemory.ScriptableObjects = null;
        }

        #endregion

        #region 

        private List<AssetMaterialAssetInformation> LoadAssetMaterialAssetInformationFromJSON(JSONObject jObj)
        {
            var res = new List<AssetMaterialAssetInformation>();

            if (jObj != null)
                foreach (JSONObject jsonConnector in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonConnector) as AssetMaterialAssetInformation);

            return res;
        }

        private List<AssetScriptableObjectAssetInformation> LoadAssetScritableObjectAssetInformationFromJSON(JSONObject jObj)
        {
            var res = new List<AssetScriptableObjectAssetInformation>();

            if (jObj != null)
                foreach (JSONObject jsonConnector in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonConnector) as AssetScriptableObjectAssetInformation);

            return res;
        }

        private List<RequiredConnector> LoadConnectorsFromJSON(JSONObject jObj)
        {
            var res = new List<RequiredConnector>();

            if (jObj != null)
                foreach (JSONObject jsonConnector in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonConnector) as RequiredConnector);

            return res;
        }

        private List<AssetInstance> LoadAssetsFromJSON(JSONObject jObj)
        {
            var res = new List<AssetInstance>();

            if (jObj != null)
                foreach (JSONObject jsonAsset in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonAsset) as AssetInstance);

            return res;
        }

        private List<ResourceInformation> LoadResourcesFromJSON(JSONObject jObj)
        {
            var res = new List<ResourceInformation>();

            if (jObj != null)
                foreach (JSONObject jsonResource in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonResource) as ResourceInformation);

            return res;
        }

        private List<LayerDescription> LoadLayersFromJSON(JSONObject jObj)
        {
            var res = new List<LayerDescription>();

            if (jObj != null)
                foreach (JSONObject jsonLayer in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonLayer) as LayerDescription);

            return res;
        }

        private List<ComponentDescription> LoadComponentsFromJSON(JSONObject jObj)
        {
            var res = new List<ComponentDescription>();

            if (jObj != null)
                foreach (JSONObject jsonComponent in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonComponent) as ComponentDescription);

            return res;
        }

        private List<ViewDescription> LoadViewsFromJSON(JSONObject jObj)
        {
            var res = new List<ViewDescription>();

            if (jObj != null)
                foreach (JSONObject jsonView in jObj.list)
                    res.Add(Gfi.Utils.Json.JsonUtility.Deserialize(jsonView) as ViewDescription);

            return res;
        }

        private List<JSONObject> LoadJsonObjectsFromJSON(JSONObject jObj)
        {
            var res = new List<JSONObject>();

            if (jObj != null)
                foreach (JSONObject json in jObj.list)
                    res.Add(json);

            return res;
        }

        private AssetInstance LoadSceneNodeFromJSON(JSONObject jObj)
        {
            AssetInstance res = null;

            if (jObj != null)
                res = Gfi.Utils.Json.JsonUtility.Deserialize(jObj) as AssetInstance;

            return res;
        }

        private static string FormatString(string str)
        {
            if (str.First() == DTMWriter.quote && str.Last() == DTMWriter.quote)
            {
                str = str[1..^1];
            }

            return str.Replace("\"\"", "\"").Replace("\\n", "\n");
        }

        #endregion
    }
}