using DigitalTwinMaker.Connector;
using dtm.process.localization;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class DTMReader : ITwinReader
    {
        private readonly List<string> SEList = new List<string>();
        public List<string> SupportedExtension => SEList;

        public bool IsSupportedExtension(string ext)
        {
            return SupportedExtension.Contains(ext);
        }

        public DTMReader() { SEList.Add("dtm"); SEList.Add("xrs"); }

        public IEnumerator ReadLocalFile(string pathFile, Action<TwinData> onSuccess, Action<string> onFailure)
        {
            Intraverse.IntraverseStartUpLogger.StartOpeningSave();

            string name = Path.GetFileNameWithoutExtension(pathFile);

            string appRoot = Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string librariesPath = Path.Combine(twinfullPath, MemoryField.LibrariesName);

            bool failed = false;

            yield return UncompressDTMFile(pathFile, twinfullPath, resourcesfullPath, modsfullPath, new Progress<float>(percents => PlayAPI.OnLoadingProgress("Uncompressing Sketcher Save", percents)), (error) => { failed = true; onFailure?.Invoke(error); });

            Intraverse.IntraverseStartUpLogger.StopOpeningSave();

            if (failed)
                yield break;

            onSuccess?.Invoke(GetTwinDataFromFile(twinfullPath));
        }

        public IEnumerator ReadFile(byte[] fileData, Action<TwinData> onSuccess, Action<string> onFailure)
        {
            Intraverse.IntraverseStartUpLogger.StartOpeningSave();

            string appRoot = Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);

            bool failed = false;

            yield return UncompressDTMFile(fileData, twinfullPath, resourcesfullPath, modsfullPath, new Progress<float>(percents => PlayAPI.OnLoadingProgress("Uncompressing Sketcher Save", percents)), (error) => { failed = true; onFailure?.Invoke(error); });

            Intraverse.IntraverseStartUpLogger.StopOpeningSave();

            if (failed)
                yield break;

            onSuccess?.Invoke(GetTwinDataFromFile(twinfullPath));
        }

        private TwinData GetTwinDataFromFile(string twinfullPath)
        {
            string mainTwinPath = Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = Path.Combine(twinfullPath, MemoryField.LocalizedStringName);
            string graphEditorPath = Path.Combine(twinfullPath, MemoryField.GraphEditorName);
            string eventModulePath = Path.Combine(twinfullPath, MemoryField.EventModuleName);
            string gatesPath = Path.Combine(twinfullPath, MemoryField.GateName);
            string parameterPath = Path.Combine(twinfullPath, MemoryField.ParametersName);
            string librariesPath = Path.Combine(twinfullPath, MemoryField.LibrariesName);

            var data = new TwinData
            {
                twinData = File.ReadAllText(mainTwinPath)
            };

            if (File.Exists(eventModulePath))
                data.eventModuleData = File.ReadAllText(eventModulePath);
            if (File.Exists(graphEditorPath))
                data.graphEditorData = File.ReadAllText(graphEditorPath);
            if (File.Exists(localizedStringPath))
                data.localizedStringData = File.ReadAllText(localizedStringPath);
            if (File.Exists(gatesPath))
                data.gateData = File.ReadAllText(gatesPath);
            if (File.Exists(parameterPath))
                data.parametersData = File.ReadAllText(parameterPath);
            if (File.Exists(librariesPath))
                data.librariesData = File.ReadAllText(librariesPath);

            var jsonObj = JSONObject.Create(data.twinData);
            data.saveVersion = jsonObj.GetField(MemoryField.VersionField).str;

            return data;
        }

        public void ReadToTwinMemoryFirstPass(TwinData data, TwinMemory twinMemory)
        {
            var jsonObj = JSONObject.Create(data.twinData);
            string version = jsonObj.GetField(MemoryField.VersionField).str;

            if (version == "0.1")
            {
                data.twinData = data.twinData.Replace("Modding.Inport", "Modding.Import");

                jsonObj = JSONObject.Create(data.twinData);
            }

            // change loader if loader version is not the current version 

            twinMemory.requiredConnectors = LoadConnectorsFromJSON(jsonObj.GetField(MemoryField.ConnectorField));
            twinMemory.resourcesList = LoadResourcesFromJSON(jsonObj.GetField(MemoryField.LocalResourcesField));

            if (jsonObj.GetField(MemoryField.TypeField) != null)
                twinMemory.projectType = (Enum.TryParse<ProjectType>(jsonObj.GetField(MemoryField.TypeField).str, out ProjectType type)) ? type : ProjectType.VR;
            else
                twinMemory.projectType = ProjectType.VR;

            if (jsonObj.GetField(MemoryField.NameField) != null)
                twinMemory.nameUMI3D = jsonObj.GetField(MemoryField.NameField).str;
            else
                twinMemory.nameUMI3D = "New Media";

            if (jsonObj.GetField(MemoryField.HttpField) != null)
                twinMemory.httpPortUMI3D = (int)jsonObj.GetField(MemoryField.HttpField).i;
            else
                twinMemory.httpPortUMI3D = -1;

            if (jsonObj.GetField(MemoryField.OpenToLanField) != null)
                twinMemory.openToLan = (bool)jsonObj.GetField(MemoryField.OpenToLanField).b;
            else
                twinMemory.openToLan = true;

            if (jsonObj.GetField(MemoryField.UDPField) != null)
                twinMemory.udpPortUMI3D = (int)jsonObj.GetField(MemoryField.UDPField).i;
            else
                twinMemory.udpPortUMI3D = -1;

            if (jsonObj.GetField(MemoryField.NatPortField) != null)
                twinMemory.natPort = (int)jsonObj.GetField(MemoryField.NatPortField).i;
            else
                twinMemory.natPort = -1;

            if (jsonObj.GetField(MemoryField.NatUrlField) != null)
                twinMemory.natUrl = jsonObj.GetField(MemoryField.NatUrlField).str;
            else
                twinMemory.natUrl = "";

            if (jsonObj.GetField(MemoryField.MasterPortField) != null)
                twinMemory.masterPort = (int)jsonObj.GetField(MemoryField.MasterPortField).i;
            else
                twinMemory.masterPort = -1;

            if (jsonObj.GetField(MemoryField.MasterUrlField) != null)
                twinMemory.masterUrl = jsonObj.GetField(MemoryField.MasterUrlField).str;
            else
                twinMemory.masterUrl = "";

            if (jsonObj.GetField(MemoryField.WorldControllerUrlField) != null)
                twinMemory.worldControllerUrl = jsonObj.GetField(MemoryField.WorldControllerUrlField).str;
            else
                twinMemory.worldControllerUrl = "";

            if (jsonObj.GetField(MemoryField.WSField) != null)
                twinMemory.websocketPortUMI3D = (int)jsonObj.GetField(MemoryField.WSField).i;
            else
                twinMemory.websocketPortUMI3D = -1;

            if (jsonObj.GetField(MemoryField.DomainField) != null)
                twinMemory.serverDomain = jsonObj.GetField(MemoryField.DomainField).str;
            else
                twinMemory.serverDomain = "";

            if (jsonObj.GetField(MemoryField.MumbleIp) != null)
                twinMemory.mumbleIp = jsonObj.GetField(MemoryField.MumbleIp).str;
            else
                twinMemory.mumbleIp = "";

            if (jsonObj.GetField(MemoryField.MumbleHttpIp) != null)
                twinMemory.mumbleHttpIp = jsonObj.GetField(MemoryField.MumbleHttpIp).str;
            else
                twinMemory.mumbleHttpIp = "";

            if (jsonObj.GetField(MemoryField.MumbleRequest) != null)
                twinMemory.requestMumble = jsonObj.GetField(MemoryField.MumbleRequest).b;
            else
                twinMemory.requestMumble = false;

            if (jsonObj.GetField(MemoryField.ProxyIp) != null)
                twinMemory.proxyIp = jsonObj.GetField(MemoryField.ProxyIp).str;
            else
                twinMemory.proxyIp = "";

            if (jsonObj.GetField(MemoryField.ProxyRequest) != null)
                twinMemory.requestProxyIp = jsonObj.GetField(MemoryField.ProxyRequest).b;
            else
                twinMemory.requestProxyIp = false;

            if (jsonObj.GetField(MemoryField.UISaveField) != null)
                twinMemory.UISave = Gfi.Utils.Json.JsonUtility.Deserialize(jsonObj.GetField(MemoryField.UISaveField)) as JsonEntity;
            else
                twinMemory.UISave = null;

            twinMemory.graphEditorSave = data.graphEditorData;
            twinMemory.eventModuleData = data.eventModuleData;

            // Localized String

            if (string.IsNullOrWhiteSpace(data.localizedStringData))
            {
                twinMemory.localizedStrings = null;
                return;
            }

            twinMemory.localizedStrings = LoadLocalizedString(data.localizedStringData);
        }

        public void ReadToTwinMemorySecondPass(TwinData data, TwinMemory twinMemory)
        {
            var jsonObj = JSONObject.Create(data.twinData);

            // change loader if loader version is not the current version 

            twinMemory.rootAssetList = LoadAssetsFromJSON(jsonObj.GetField(MemoryField.AssetField));
            twinMemory.layerList = LoadLayersFromJSON(jsonObj.GetField(MemoryField.CustomLayerField));

            if (jsonObj.GetField(MemoryField.SceneNodeField) != null)
                twinMemory.sceneNode = LoadSceneNodeFromJSON(jsonObj.GetField(MemoryField.SceneNodeField));
            else
                twinMemory.sceneNode = null;

            if (jsonObj.GetField(MemoryField.MaterialField) != null)
                twinMemory.Materials = LoadAssetMaterialAssetInformationFromJSON(jsonObj.GetField(MemoryField.MaterialField));
            else
                twinMemory.Materials = null;

            if (jsonObj.GetField(MemoryField.ScriptableObjectField) != null)
                twinMemory.ScriptableObjects = LoadAssetScritableObjectAssetInformationFromJSON(jsonObj.GetField(MemoryField.ScriptableObjectField));
            else
                twinMemory.ScriptableObjects = null;

            if (jsonObj.GetField(MemoryField.ProcessEditorField) != null)
                twinMemory.processEditorSave = Gfi.Utils.Json.JsonUtility.Deserialize(jsonObj.GetField(MemoryField.ProcessEditorField)) as JsonEntity;
            else
                twinMemory.processEditorSave = null;
        }

        public void ReadToTwinMemoryDiffFirstPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            var jsonObj = JSONObject.Create(data.twinData);
            string version = jsonObj.GetField(MemoryField.VersionField).str;

            if (version == "0.1")
            {
                data.twinData = data.twinData.Replace("Modding.Inport", "Modding.Import");

                jsonObj = JSONObject.Create(data.twinData);
            }

            // change loader if loader version is not the current version 

            if (jsonObj.HasField(MemoryField.ConnectorField))
                twinMemoryDiff.connectorToAdd = LoadConnectorsFromJSON(jsonObj.GetField(MemoryField.ConnectorField));
            else
                twinMemoryDiff.connectorToAdd = new List<RequiredConnector>();

            if (jsonObj.HasField(MemoryField.LocalResourcesField))
                twinMemoryDiff.resourceToAdd = LoadResourcesFromJSON(jsonObj.GetField(MemoryField.LocalResourcesField));
            else
                twinMemoryDiff.resourceToAdd = new List<ResourceInformation>();

            // Localized String

            if (string.IsNullOrWhiteSpace(data.localizedStringData))
            {
                twinMemoryDiff.localizedStrings = null;
                return;
            }
            twinMemoryDiff.localizedStrings = LoadLocalizedString(data.localizedStringData);
        }

        public void ReadToTwinMemoryDiffSecondPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            var jsonObj = JSONObject.Create(data.twinData);

            // change loader if loader version is not the current version 

            if (jsonObj.HasField(MemoryField.MaterialField))
                twinMemoryDiff.materialsToAdd = LoadAssetMaterialAssetInformationFromJSON(jsonObj.GetField(MemoryField.MaterialField));
            else
                twinMemoryDiff.materialsToAdd = new List<AssetMaterialAssetInformation>();

            if (jsonObj.HasField(MemoryField.ScriptableObjectField))
                twinMemoryDiff.scriptableObjectsToAdd = LoadAssetScritableObjectAssetInformationFromJSON(jsonObj.GetField(MemoryField.ScriptableObjectField));
            else
                twinMemoryDiff.scriptableObjectsToAdd = new List<AssetScriptableObjectAssetInformation>();

            if (jsonObj.HasField(MemoryField.AssetField))
                twinMemoryDiff.assetToAdd = LoadAssetsFromJSON(jsonObj.GetField(MemoryField.AssetField));
            else
                twinMemoryDiff.assetToAdd = new List<AssetInstance>();

            if (jsonObj.HasField(MemoryField.ComponentsField))
                twinMemoryDiff.componentToAdd = LoadComponentsFromJSON(jsonObj.GetField(MemoryField.ComponentsField));
            else
                twinMemoryDiff.componentToAdd = new List<ComponentDescription>();

            if (jsonObj.HasField(MemoryField.CustomLayerField))
                twinMemoryDiff.layerToAdd = LoadLayersFromJSON(jsonObj.GetField(MemoryField.CustomLayerField));
            else
                twinMemoryDiff.layerToAdd = new List<LayerDescription>();

            if (jsonObj.HasField(MemoryField.ViewsField))
                twinMemoryDiff.viewToAdd = LoadViewsFromJSON(jsonObj.GetField(MemoryField.ViewsField));
            else
                twinMemoryDiff.viewToAdd = new List<ViewDescription>();

            if (jsonObj.HasField(MemoryField.ToModifyField))
                twinMemoryDiff.toModify = LoadJsonObjectsFromJSON(jsonObj.GetField(MemoryField.ToModifyField));
            else
                twinMemoryDiff.toModify = new List<JSONObject>();

            if (jsonObj.HasField(MemoryField.ToDeleteField))
                twinMemoryDiff.toDelete = LoadJsonObjectsFromJSON(jsonObj.GetField(MemoryField.ToDeleteField));
            else
                twinMemoryDiff.toDelete = new List<JSONObject>();
        }

        private IEnumerator UncompressDTMFile(byte[] data, string tempTwinDir, string tempResourcesDir, string tempModDir, IProgress<float> progress, Action<string> onFailure)
        {
            //Reset temp dir
            using (var archive = new ZipArchive(new MemoryStream(data)))
            {
                yield return _UncompressDTMFile(archive, tempTwinDir, tempResourcesDir, tempModDir, progress);
            }
        }

        private IEnumerator UncompressDTMFile(string pathFile, string tempTwinDir, string tempResourcesDir, string tempModDir, IProgress<float> progress, Action<string> onFailure)
        {
            // Test file before trying to read it
            try
            {
                using (FileStream stream = new FileInfo(pathFile).Open(FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed) (not if file come from cmd)

                onFailure?.Invoke("File <b>" + pathFile + "</b> already in use");

                yield break;
            }

            //Reset temp dir
            using (ZipArchive archive = ZipFile.OpenRead(pathFile))
            {
                yield return _UncompressDTMFile(archive, tempTwinDir, tempResourcesDir, tempModDir, progress);
            }
        }

        private IEnumerator _UncompressDTMFile(ZipArchive archive, string tempTwinDir, string tempResourcesDir, string tempModDir, IProgress<float> progress)
        {
            string dataPath = MemoryField.DataPath + "/";
            string dataPath2 = MemoryField.DataPath + "\\";
            string modPath = MemoryField.ModPath + "/";
            string modPath2 = MemoryField.ModPath + "\\";
            string configPath = MemoryField.ConfigPath + "/";
            string configPath2 = MemoryField.ConfigPath + "\\";

            IEnumerable<ZipArchiveEntry> twins = (from e in archive.Entries where (e.FullName).StartsWith(configPath) || (e.FullName).StartsWith(configPath2) select e);
            IEnumerable<ZipArchiveEntry> resources = (from e in archive.Entries where (e.FullName).StartsWith(dataPath) || (e.FullName).StartsWith(dataPath2) select e);
            IEnumerable<ZipArchiveEntry> mods = (from e in archive.Entries where (e.FullName).StartsWith(modPath) || (e.FullName).StartsWith(modPath2) select e);

            long twinsCount = twins.Select(entry => entry.Length).Sum();
            long resourcesCount = resources.Select(entry => entry.Length).Sum();
            long modsCount = mods.Select(entry => entry.Length).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            progress.Report(0);

            float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            //READ TWINS
            IProgress<long> twinProgress = new Progress<long>(count =>
            {
                progress.Report((float)count * 100 / totalCount);
            });

            yield return UnzipEntries(twins, configPath, tempTwinDir, twinProgress, nextTimeCheck);

            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

            //READ RESOURCES
            IProgress<long> resourcesProgress = new Progress<long>(count =>
            {
                progress.Report((float)(count + twinsCount) * 100 / totalCount);
            });

            yield return UnzipEntries(resources, dataPath, tempResourcesDir, resourcesProgress, nextTimeCheck);

            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

            //READ MODS
            IProgress<long> modsProgress = new Progress<long>(count =>
            {
                progress.Report((float)(count + twinsCount + resourcesCount) * 100 / totalCount);
            });

            yield return UnzipEntries(mods, modPath, tempModDir, modsProgress, nextTimeCheck);
        }

        private IEnumerator UnzipEntries(IEnumerable<ZipArchiveEntry> entries, string zipPath, string dest, IProgress<long> progress, float nextTimeCheck)
        {
            long count = 0;
            byte[] bytes = new byte[10240];
            int numbytes;

            foreach (ZipArchiveEntry e in entries)
            {
                string filePath = e.FullName.Substring(zipPath.Length);
                string fileFullPath = Path.GetFullPath(Path.Combine(dest, filePath));
                // get the file attributes for file or directory
                string ext = Path.GetExtension(fileFullPath);

                if (ext == null || ext.Length == 0)
                {
                    Directory.CreateDirectory(fileFullPath);
                }
                else
                {
                    DirectoryInfo di = Directory.CreateDirectory(Path.GetDirectoryName(fileFullPath));

                    using (FileStream fileStream = File.Create(fileFullPath))
                    using (var writer = new BinaryWriter(fileStream))
                    using (Stream zipEntryStream = e.Open())
                    {
                        while ((numbytes = zipEntryStream.Read(bytes, 0, 10240)) > 0)
                        {
                            writer.Write(bytes, 0, numbytes);

                            count += numbytes;

                            if (Time.realtimeSinceStartup >= nextTimeCheck)
                            {
                                progress.Report(count);

                                yield return null;

                                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                            }
                        }
                    }
                }
            }

            progress.Report(count);
        }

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

        private List<LocalizedStringInformation> LoadLocalizedString(string data)
        {
            var localizedStrings = new List<LocalizedStringInformation>();

            string[] lines = data.Split('\n');

            if (lines.Length < 2)
                return localizedStrings;

            List<string> cells = SeparateLineAndFormatString(lines[0]);

            if (cells.Count < 3)
                return localizedStrings;

            var languages = new List<Language>();

            for (int i = 2; i < cells.Count; i++)
            {
                if (Enum.TryParse<Language>(cells[i], out Language l))
                    languages.Add(l);
                else
                    Console.Log($"Couldn't find the Language <b>{cells[i]}</b> in the Localized Languages. The <b>lang.csv</b> file might have been wrongly modified.", LOG_SEVERITY.Medium, true);
            }

            LocalizedStringInformation info;
            for (int i = 1; i < lines.Length; i++)
            {
                cells = SeparateLineAndFormatString(lines[i]);

                if (cells.Count < 2)
                    continue;

                info = new LocalizedStringInformation
                {
                    id = int.Parse(cells[0]),
                    name = cells[1]
                };

                for (int j = 2; j < cells.Count; j++)
                {
                    if (j - 2 < languages.Count)
                        info.values.Add(languages[j - 2], cells[j]);
                }

                localizedStrings.Add(info);
            }

            return localizedStrings;
        }

        private List<string> SeparateLineAndFormatString(string line)
        {
            var strs = new List<string>();

            int countQuote = 0;
            string str = "";
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == DTMWriter.comma && countQuote % 2 == 0)
                {
                    strs.Add(FormatString(str));
                    str = "";

                    continue;
                }

                if (line[i] == DTMWriter.quote)
                    countQuote++;

                str += line[i];
            }

            strs.Add(FormatString(str));

            return strs;
        }

        private string FormatString(string str)
        {
            if (str.First() == DTMWriter.quote && str.Last() == DTMWriter.quote)
            {
                str = str.Substring(1, str.Length - 2);
            }

            return str.Replace("\"\"", "\"").Replace("\\n", "\n");
        }
    }
}
