using Gfi.Utils.Json;
using Intraverse.Back.Memory;
using Newtonsoft.Json;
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
        private readonly List<string> SEList = new();
        public List<string> SupportedExtension => this.SEList;

        private HashSet<ISaveDeserializer> deserializers;

        public bool IsSupportedExtension(string ext)
        {
            return this.SupportedExtension.Contains(ext);
        }

        public DTMReader()
        {
            this.SEList.Add("dtm");
            this.SEList.Add("xrs");

            this.deserializers = new()
            {
                new OldSaveDeserializer(),
                new NewtonsoftSaveDeserializer(),
            };
        }

        public IEnumerator ReadLocalFile(string pathFile, Action<TwinData> onSuccess, Action<string> onFailure)
        {
            Intraverse.IntraverseStartUpLogger.StartOpeningSave();

            string name = Path.GetFileNameWithoutExtension(pathFile);

            string appRoot = Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);
            string librariesPath = Path.Combine(twinfullPath, MemoryField.LIBRARIES_NAME);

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
            string twinfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);

            bool failed = false;

            yield return UncompressDTMFile(fileData, twinfullPath, resourcesfullPath, modsfullPath, new Progress<float>(percents => PlayAPI.OnLoadingProgress("Uncompressing Sketcher Save", percents)), (error) => { failed = true; onFailure?.Invoke(error); });

            Intraverse.IntraverseStartUpLogger.StopOpeningSave();

            if (failed)
                yield break;

            onSuccess?.Invoke(GetTwinDataFromFile(twinfullPath));
        }

        private TwinData GetTwinDataFromFile(string twinfullPath)
        {
            TwinData data = new();

            string mainTwinPath, graphEditorPath, eventModulePath, gatesPath, parameterPath, librariesPath;

            SerializerType serializerType;

            // we open an old save
            if (File.Exists(Path.Combine(twinfullPath, MemoryField.OLD_TWIN_NAME)))
            {
                mainTwinPath = Path.Combine(twinfullPath, MemoryField.OLD_TWIN_NAME);
                _ = Path.Combine(twinfullPath, MemoryField.LOCALIZED_STRING_NAME);
                graphEditorPath = Path.Combine(twinfullPath, MemoryField.OLD_GRAPH_EDITOR_NAME);
                eventModulePath = Path.Combine(twinfullPath, MemoryField.OLD_EVENT_MODULE_NAME);
                gatesPath = Path.Combine(twinfullPath, MemoryField.GATE_NAME);
                parameterPath = Path.Combine(twinfullPath, MemoryField.PARAMETERS_NAME);
                librariesPath = Path.Combine(twinfullPath, MemoryField.LIBRARIES_NAME);

                serializerType = SerializerType.OldCustomSerializer;

                data.twinData = File.ReadAllText(mainTwinPath);

                var jsonObj = JSONObject.Create(data.twinData);
                data.saveVersion = jsonObj.GetField(MemoryField.VERSION_FIELD).str;
            }
            else
            {
                mainTwinPath = Path.Combine(twinfullPath, MemoryField.TWIN_NAME);
                string resourcesFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.RESOURCES_NAME);
                string diffFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.DIFF_NAME);
                string serverSettingsFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.SERVER_SETTINGS_NAME);
                string processEditorFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.PROCESS_EDITOR_NAME);
                string frontEndDataFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.FRONT_END_NAME);
                _ = Path.Combine(twinfullPath, MemoryField.LOCALIZED_STRING_NAME);
                graphEditorPath = Path.Combine(twinfullPath, MemoryField.GRAPH_EDITOR_NAME);
                eventModulePath = Path.Combine(twinfullPath, MemoryField.EVENT_MODULE_NAME);
                gatesPath = Path.Combine(twinfullPath, MemoryField.GATE_NAME);
                parameterPath = Path.Combine(twinfullPath, MemoryField.PARAMETERS_NAME);
                librariesPath = Path.Combine(twinfullPath, MemoryField.LIBRARIES_NAME);

                serializerType = SerializerType.Newtonsoft;

                if (File.Exists(diffFullPath)) // if this path exist other should not, its a diff, not a real save
                {
                    data.diffData = File.ReadAllText(diffFullPath);

                    try
                    {
                        Dictionary<string, object> diff = JsonConvert.DeserializeObject<Dictionary<string, object>>(data.diffData);
                        if (diff.ContainsKey(MemoryField.VERSION_FIELD))
                        {
                            data.saveVersion = diff[MemoryField.VERSION_FIELD].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("[Save reader] Impossible to read save version : " + ex.Message);
                        data.saveVersion = TwinPlayer.Instance.dTMInOutCreator.currentInOutVersion;
                    }
                }
                else
                {
                    if (File.Exists(mainTwinPath))
                        data.sceneData = File.ReadAllText(mainTwinPath);
                    if (File.Exists(resourcesFullPath))
                        data.resourcesData = File.ReadAllText(resourcesFullPath);
                    if (File.Exists(serverSettingsFullPath))
                        data.serverSettings = File.ReadAllText(serverSettingsFullPath);
                    if (File.Exists(processEditorFullPath))
                        data.processEditorData = File.ReadAllText(processEditorFullPath);
                    if (File.Exists(frontEndDataFullPath))
                        data.frontendData = File.ReadAllText(frontEndDataFullPath);
                    if (File.Exists(frontEndDataFullPath))
                        data.frontendData = File.ReadAllText(frontEndDataFullPath);

                    try
                    {
                        data.saveVersion = JsonConvert.DeserializeObject<TwinData.SceneData>(data.sceneData).Version;
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("[Save reader] Impossible to read save version : " + ex.Message);
                        data.saveVersion = TwinPlayer.Instance.dTMInOutCreator.currentInOutVersion;
                    }
                }
            }

            if (File.Exists(eventModulePath))
                data.eventModuleData = File.ReadAllText(eventModulePath);
            if (File.Exists(graphEditorPath))
                data.graphEditorData = File.ReadAllText(graphEditorPath);
            if (File.Exists(gatesPath))
                data.gateData = File.ReadAllText(gatesPath);
            if (File.Exists(parameterPath))
                data.parametersData = File.ReadAllText(parameterPath);
            if (File.Exists(librariesPath))
                data.librariesData = File.ReadAllText(librariesPath);

            data.serializerType = serializerType;

            return data;
        }

        public void ReadToTwinMemoryFirstPass(TwinData data, TwinMemory twinMemory)
        {
            foreach (ISaveDeserializer deserializer in this.deserializers)
            {
                if (data.serializerType == deserializer.SerializerType)
                {
                    deserializer.DeserializeSaveFirstPass(data, twinMemory);

                    return;
                }
            }

            Debug.LogError("ReadToTwinMemoryFirstPass error");
        }

        public void ReadToTwinMemorySecondPass(TwinData data, TwinMemory twinMemory)
        {
            foreach (ISaveDeserializer deserializer in this.deserializers)
            {
                if (data.serializerType == deserializer.SerializerType)
                {
                    deserializer.DeserializeSaveSecondPass(data, twinMemory);

                    return;
                }
            }

            Debug.LogError("ReadToTwinMemorySecondPass error");
        }

        public void ReadToTwinMemoryDiffFirstPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            foreach (ISaveDeserializer deserializer in this.deserializers)
            {
                if (data.serializerType == deserializer.SerializerType)
                {
                    deserializer.DeserializeSaveDiffFirstPass(data, twinMemoryDiff);

                    return;
                }
            }

            Debug.LogError("ReadToTwinMemoryDiffFirstPass error");
        }

        public void ReadToTwinMemoryDiffSecondPass(TwinData data, TwinMemoryDiff twinMemoryDiff)
        {
            foreach (ISaveDeserializer deserializer in this.deserializers)
            {
                if (data.serializerType == deserializer.SerializerType)
                {
                    deserializer.DeserializeSaveDiffSecondPass(data, twinMemoryDiff);

                    return;
                }
            }

            Debug.LogError("ReadToTwinMemoryDiffSecondPass error");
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
            string dataPath = MemoryField.DATA_PATH + "/";
            string dataPath2 = MemoryField.DATA_PATH + "\\";
            string modPath = MemoryField.MOD_PATH + "/";
            string modPath2 = MemoryField.MOD_PATH + "\\";
            string configPath = MemoryField.CONFIG_PATH + "/";
            string configPath2 = MemoryField.CONFIG_PATH + "\\";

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
                string filePath = e.FullName[zipPath.Length..];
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
    }
}
