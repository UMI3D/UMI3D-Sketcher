using DigitalTwinMaker.Connector;
using Intraverse.Back.Memory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class DTMWriter : ITwinWriter
    {
        protected List<Stream> openedStreams = new();

        private ISaveSerializer serializer;

        /// <summary>
        /// Old files in twin folder to delete.
        /// </summary>
        private HashSet<string> oldFilesToIgnore = new()
        {
            MemoryField.OLD_GRAPH_EDITOR_NAME,
            MemoryField.OLD_TWIN_NAME,
            MemoryField.OLD_EVENT_MODULE_NAME,
        };

        public DTMWriter()
        {
            this.serializer = new NewtonsoftSaveSerializer(TwinPlayer.Instance);
        }

        #region ITwinWriter

        public List<string> GetSupportedExtension()
        {
            throw new System.NotImplementedException();
        }

        public void CloseAllStreams()
        {
            foreach (Stream stream in this.openedStreams)
            {
                if (stream != null)
                {
                    try
                    {
                        stream.Close();
                    }
                    catch (Exception)
                    {

                    }
                }
            }

            this.openedStreams.Clear();
        }

        /// <summary>
        /// Write current save to local files and zip them into a save file.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="twinMemory"></param>
        /// <param name="progressInfo"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        public IEnumerator WriteLocalFile(string path, TwinMemory twinMemory, string progressInfo, Action onSuccess, Action<string> onFailure)
        {
            TwinData data = this.serializer.WriteSaveAsString(twinMemory);

            if (!WriteDataToFiles(data, onFailure))
            {
                yield break;
            }

            if (!Directory.Exists(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));

            using (var fs = new FileStream(path, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                yield return WriteGeneratedFilesToSaveZip(progressInfo, zip, onSuccess);
            }
        }

        public IEnumerator WriteDiffLocalFile(string path, TwinMemoryDiff twinMemoryDiff, string progressInfo, Action onSuccess, Action<string> onFailure)
        {
            TwinData data = this.serializer.WriteDiffSaveAsString(twinMemoryDiff);

            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);
            string diffFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.DIFF_NAME);
            string localizedStringPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.LOCALIZED_STRING_NAME);

            try
            {
                File.WriteAllText(diffFullPath, data.diffData);

                if (!Directory.Exists(Path.GetDirectoryName(path)))
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
            }
            catch (DirectoryNotFoundException)
            {
                Console.Log("The save directory was not found. Please save the file again on a valid directory.", LOG_SEVERITY.High, true);
                onFailure?.Invoke("The save directory was not found. Please save the file again on a valid directory.");

                yield break;
            }
            catch (Exception e)
            {
                Console.Log("There was a problem while creating files for the " + Application.productName + " save : <b>" + e.Message + "</b>\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.High, true);
                onFailure?.Invoke("There was a problem while creating files for the " + Application.productName + " save : <b>" + e.Message + "</b>");

                yield break;
            }

            bool success = false;

            // Need to copy stuff from TwinMemoryDiff because it is cleaned next frame)
            var modsToZip = new List<FileInfo>(twinMemoryDiff.modPathToZip.ConvertAll((string s) =>
            {
                var f = new FileInfo(inetum.unityUtils.systemIO.Path.Combine(modsfullPath, s));
                if (File.Exists(f.FullName))
                    return f;
                else
                    return null;
            }));
            var resourcesToZip = new List<FileInfo>(twinMemoryDiff.pathToZip.ConvertAll((string s) =>
            {
                var f = new FileInfo(inetum.unityUtils.systemIO.Path.Combine(resourcesfullPath, s));
                if (File.Exists(f.FullName))
                    return f;
                else
                    return null;
            }));

            // Create Progress function

            IProgress<float> progress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Create Count for progress purpose

            long twinsCount = Directory.GetFiles(twinfullPath, "*", SearchOption.AllDirectories)
                .Where(filePath => !this.oldFilesToIgnore.Contains(Path.GetFileName(filePath)))
                .Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f?.Length ?? 0).Sum();
            long modsCount = modsToZip.Select((f) => f?.Length ?? 0).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            // Zip

            using (var fs = new FileStream(path, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                this.openedStreams.Add(fs);

                progress?.Report(0);

                float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

                // WRITE TWINS
                IProgress<long> twinProgress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<long>(count =>
                {
                    progress.Report((float)count * 100 / totalCount);
                });

                yield return WriteDirInZipArchive(zip, twinfullPath, MemoryField.CONFIG_PATH, twinProgress, nextTimeCheck, this.oldFilesToIgnore);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE RESOURCES
                IProgress<long> resourcesProgress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount) * 100 / totalCount);
                });

                yield return WriteFilesInZipArchive(zip, resourcesfullPath, resourcesToZip, MemoryField.DATA_PATH, resourcesProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE MODS
                IProgress<long> modsProgress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount + resourcesCount) * 100 / totalCount);
                });

                yield return WriteFilesInZipArchive(zip, modsfullPath, modsToZip, MemoryField.MOD_PATH, modsProgress, nextTimeCheck);

                success = true;

                this.openedStreams.Remove(fs);
            }

            if (success)
                onSuccess?.Invoke();
            else
                onFailure?.Invoke("Something wrong happened while writing the DTM file diff.");
        }

        /// <summary>
        /// Write current save to local files and zip them into a save file.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="twinMemory"></param>
        /// <param name="progressInfo"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        public IEnumerator WriteFileAsBytes(TwinMemory twinMemory, string progressInfo, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            TwinData data = this.serializer.WriteSaveAsString(twinMemory);
            yield return WriteFileAsBytes(data, progressInfo, onSuccess, onFailure);
        }

        public IEnumerator WriteFileAsBytes(TwinData data, string progressInfo, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            if (!WriteDataToFiles(data, onFailure))
            {
                yield break;
            }

            using var ms = new MemoryStream() { Position = 0 };

            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create))
            {
                yield return WriteGeneratedFilesToSaveZip(progressInfo, zip, null);
            }

            //zip must be disposed to get memory stream data.
            byte[] zipBytes = ms.ToArray();

            onSuccess?.Invoke(zipBytes);
        }

        /// <summary>
        /// Creates a list of files to send to the factory and the resources server from a loaded save
        /// </summary>
        /// <param name="twinMemory"></param>
        /// <param name="progressInfo"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        public IEnumerator WritePathsForFactory(TwinMemory twinMemory, string progressInfo, Action<FileListToUpload> onSuccess, Action<string> onFailure)
        {
            TwinData data = this.serializer.WriteSaveAsString(twinMemory);

            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string modsfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);

            // Create Progress function

            IProgress<float> progress = new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Get Resources to zip
            var resourcesToZip = new List<FileInfo>();

            resourcesToZip.AddRange(LocalLibrary.Instance.GetResourcesToSave());

            resourcesToZip.AddRange(ResourcesToSave.GetResourcesToSave());

            // Create Count for progress purpose
            List<string> twinsPaths = Directory.GetFiles(twinfullPath, "*", SearchOption.AllDirectories).ToList();
            long twinsCount = twinsPaths.Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f.Length).Sum();
            List<string> modsPaths = Directory.GetFiles(modsfullPath, "*", SearchOption.AllDirectories).ToList();
            long modsCount = modsPaths.Select(s => new FileInfo(s).Length).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            FileListToUpload files = new();
            files.gatesFile = data.gateData;
            files.parametersFile = data.parametersData;
            files.librariesFile = data.librariesData;
            files.saveVersion = data.saveVersion;

            files.baseFolder = appRoot;

            files.resourcesPaths = resourcesToZip.Select(s => s.FullName).ToList();
            files.modsPaths = modsPaths;
            files.twinPaths = twinsPaths;

            yield return WriteFileAsBytes(twinMemory, progressInfo, b => files.bytes = b, onFailure);

            onSuccess?.Invoke(files);
        }

        /// <summary>
        /// Creates a list of files to send to the factory and the resources server from a save that is not already loaded in the project
        /// </summary>
        /// <param name="data"></param>
        /// <param name="progressInfo"></param>
        /// <param name="path"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onFailure"></param>
        /// <returns></returns>
        public IEnumerator WritePathsForFactoryNotLoaded(TwinData data, string progressInfo, string path, Action<FileListToUpload> onSuccess, Action<string> onFailure)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinFullPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.TWIN_NAME);
            string localizedStringPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.LOCALIZED_STRING_NAME);
            string gatePath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.GATE_NAME);
            string parametersPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.PARAMETERS_NAME);

            // Get Resources to zip
            List<string> resourcesPaths = Directory.GetFiles(resourcesFullPath, "*", SearchOption.AllDirectories).ToList();

            // Create Count for progress purpose
            List<string> twinsPaths = Directory.GetFiles(twinFullPath, "*", SearchOption.AllDirectories).ToList();
            List<string> modsPaths = Directory.GetFiles(modsFullPath, "*", SearchOption.AllDirectories).ToList();

            //creates list of files to upload
            FileListToUpload files = new();
            files.gatesFile = data.gateData;
            files.parametersFile = data.parametersData;
            files.librariesFile = data.librariesData;
            files.saveVersion = data.saveVersion;
            files.baseFolder = appRoot;
            files.resourcesPaths = resourcesPaths;
            files.modsPaths = modsPaths;
            files.twinPaths = twinsPaths;
            files.bytes = File.ReadAllBytes(path);

            onSuccess?.Invoke(files);

            yield return null;
        }

        public IEnumerator WriteDiffFileAsBytes(TwinMemoryDiff twinMemoryDiff, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            TwinData data = this.serializer.WriteDiffSaveAsString(twinMemoryDiff);

            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);
            string diffFullPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.DIFF_NAME);
            string localizedStringPath = inetum.unityUtils.systemIO.Path.Combine(twinfullPath, MemoryField.LOCALIZED_STRING_NAME);

            try
            {
                File.WriteAllText(diffFullPath, data.diffData);
            }
            catch (Exception e)
            {
                Console.Log("There was a problem while parsing the DTM File : <b>" + e.Message + "</b>", LOG_SEVERITY.High);
                onFailure?.Invoke("There was a problem while parsing the DTM File : <b>" + e.Message + "</b>");

                yield break;
            }

            bool success = false;

            using (var ms = new MemoryStream())
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create))
            {
                this.openedStreams.Add(ms);
                float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

                yield return WriteDirInZipArchive(zip, twinfullPath, MemoryField.CONFIG_PATH, null, nextTimeCheck, this.oldFilesToIgnore);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                yield return WriteLstInZipArchive(zip, resourcesfullPath, twinMemoryDiff.pathToZip, MemoryField.DATA_PATH, null, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                yield return WriteLstInZipArchive(zip, modsfullPath, twinMemoryDiff.modPathToZip, MemoryField.MOD_PATH, null, nextTimeCheck);

                zip.Dispose();

                onSuccess?.Invoke(ms.ToArray());

                success = true;

                this.openedStreams.Remove(ms);
            }

            if (!success)
                onFailure?.Invoke("Something wrong happened while writing the DTM file.");
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Write all serialized data to files.
        /// </summary>
        /// <param name="data"></param>
        private bool WriteDataToFiles(TwinData data, Action<string> onFailure)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string mainTwinFullPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.TWIN_NAME);
            string resourcesFullPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.RESOURCES_NAME);
            string serverSettingsFullPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.SERVER_SETTINGS_NAME);
            string processEditorFullPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.PROCESS_EDITOR_NAME);
            string frontEndDataFullPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.FRONT_END_NAME);
            string localizedStringPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.LOCALIZED_STRING_NAME);
            string eventModulePath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.EVENT_MODULE_NAME);
            string graphEditorPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.GRAPH_EDITOR_NAME);
            string gatePath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.GATE_NAME);
            string parametersPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.PARAMETERS_NAME);
            string librariesPath = inetum.unityUtils.systemIO.Path.Combine(twinFullPath, MemoryField.LIBRARIES_NAME);

            try
            {
                File.WriteAllText(mainTwinFullPath, data.sceneData);

                File.WriteAllText(resourcesFullPath, data.resourcesData);

                File.WriteAllText(serverSettingsFullPath, data.serverSettings);

                File.WriteAllText(processEditorFullPath, data.processEditorData);

                if (data.frontendData != null)
                    File.WriteAllText(frontEndDataFullPath, data.frontendData);

                if (data.eventModuleData != null)
                    File.WriteAllText(eventModulePath, data.eventModuleData);

                if (data.graphEditorData != null)
                    File.WriteAllText(graphEditorPath, data.graphEditorData);

                if (data.gateData != null)
                    File.WriteAllText(gatePath, data.gateData);

                if (data.parametersData != null)
                    File.WriteAllText(parametersPath, data.parametersData);

                if (data.librariesData != null)
                    File.WriteAllText(librariesPath, data.librariesData);
            }
            catch (DirectoryNotFoundException)
            {
                Console.Log("The save directory was not found. Please save the file again on a valid directory.", LOG_SEVERITY.High, true);
                onFailure?.Invoke("The save directory was not found. Please save the file again on a valid directory.");

                return false;
            }
            catch (Exception e)
            {
                Console.Log("There was a problem while creating files for the " + Application.productName + " save : <b>" + e.Message + "</b>\n<i>" + e.StackTrace + "</i>", LOG_SEVERITY.High, true);
                onFailure?.Invoke("There was a problem while creating files for the " + Application.productName + " save : <b>" + e.Message + "</b>");

                return false;
            }

            return true;
        }

        /// <summary>
        /// Write files generated by <see cref="WriteDataToFiles(TwinData, Action{string})"/> to a zip archive.
        /// </summary>
        /// <param name="progressInfo"></param>
        /// <param name="zip"></param>
        /// <param name="onSuccess"></param>
        /// <returns></returns>
        private IEnumerator WriteGeneratedFilesToSaveZip(string progressInfo, ZipArchive zip, Action onSuccess)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.twinPath);
            string modsFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.modsPath);
            string resourcesFullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);

            // Create Progress function

            IProgress<float> progress = new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Get Resources to zip

            var resourcesToZip = new List<FileInfo>();

            resourcesToZip.AddRange(LocalLibrary.Instance.GetResourcesToSave());

            resourcesToZip.AddRange(ResourcesToSave.GetResourcesToSave());

            // Create count for progress purpose

            long twinsCount = Directory.GetFiles(twinFullPath, "*", SearchOption.AllDirectories)
                .Where(fileInfo => !this.oldFilesToIgnore.Contains(System.IO.Path.GetFileName(fileInfo)))
                .Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f.Length).Sum();
            long modsCount = Directory.GetFiles(modsFullPath, "*", SearchOption.AllDirectories).Select(s => new FileInfo(s).Length).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            // Zip
            progress.Report(0);

            float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            // WRITE TWINS
            IProgress<long> twinProgress = new Progress<long>(count =>
            {
                progress.Report((float)count * 100 / totalCount);
            });

            HashSet<string> filesToIgnore = new(this.oldFilesToIgnore);
            filesToIgnore.Add(MemoryField.DIFF_NAME);

            yield return WriteDirInZipArchive(zip, twinFullPath, MemoryField.CONFIG_PATH, twinProgress, nextTimeCheck, filesToIgnore);

            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

            // WRITE RESOURCES
            IProgress<long> resourcesProgress = new Progress<long>(count =>
            {
                progress.Report((float)(count + twinsCount) * 100 / totalCount);
            });

            yield return WriteFilesInZipArchive(zip, resourcesFullPath, resourcesToZip, MemoryField.DATA_PATH, resourcesProgress, nextTimeCheck);

            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

            // WRITE MODS
            IProgress<long> modsProgress = new Progress<long>(count =>
            {
                progress.Report((float)(count + twinsCount + resourcesCount) * 100 / totalCount);
            });

            yield return WriteDirInZipArchive(zip, modsFullPath, MemoryField.MOD_PATH, modsProgress, nextTimeCheck, null);

            onSuccess?.Invoke();
        }

        private IEnumerator WriteDirInZipArchive(ZipArchive zip, string fullpath, string dest, IProgress<long> progress, float nextTimeCheck, HashSet<string> filesToIgnore)
        {
            if (Directory.Exists(fullpath))
            {
                var di = new DirectoryInfo(fullpath);

                long count = 0;
                byte[] bytes = new byte[10240];
                int numbytes;

                foreach (FileInfo file in di.EnumerateFiles("*", SearchOption.AllDirectories))
                {
                    if (filesToIgnore != null && filesToIgnore.Contains(file.Name))
                    {
                        continue;
                    }

                    string path = dest + file.FullName[di.FullName.Length..];

                    using (FileStream fileStream = File.OpenRead(file.FullName))
                    using (Stream zipEntryStream = zip.CreateEntry(path).Open())
                    {
                        this.openedStreams.Add(fileStream);
                        this.openedStreams.Add(zipEntryStream);

                        while ((numbytes = fileStream.Read(bytes, 0, 10240)) > 0)
                        {
                            zipEntryStream.Write(bytes, 0, numbytes);

                            count += numbytes;

                            if (Time.realtimeSinceStartup >= nextTimeCheck)
                            {
                                progress?.Report(count);

                                yield return null;

                                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                            }
                        }

                        this.openedStreams.Remove(fileStream);
                        this.openedStreams.Remove(zipEntryStream);
                    }
                }

                progress?.Report(count);
            }
        }

        private IEnumerator WriteLstInZipArchive(ZipArchive zip, string fullpath, List<string> paths, string dest, IProgress<long> progress, float nextTimeCheck)
        {
            long count = 0;
            byte[] bytes = new byte[10240];
            int numbytes;

            foreach (string p in paths)
            {
                string path = inetum.unityUtils.systemIO.Path.Combine(fullpath, p);

                if (File.Exists(path))
                {
                    var file = new FileInfo(path);
                    string entry = inetum.unityUtils.systemIO.Path.Combine(dest, p);

                    using (FileStream fileStream = File.OpenRead(file.FullName))
                    using (Stream zipEntryStream = zip.CreateEntry(entry).Open())
                    {
                        this.openedStreams.Add(fileStream);
                        this.openedStreams.Add(zipEntryStream);

                        while ((numbytes = fileStream.Read(bytes, 0, 10240)) > 0)
                        {
                            zipEntryStream.Write(bytes, 0, numbytes);

                            count += numbytes;

                            if (Time.realtimeSinceStartup >= nextTimeCheck)
                            {
                                progress?.Report(count);

                                yield return null;

                                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                            }
                        }

                        this.openedStreams.Remove(fileStream);
                        this.openedStreams.Remove(zipEntryStream);
                    }
                }
                else
                {
                    Console.LogError($"<b>{path}</b> not found when saving imported asset.", LOG_SEVERITY.Medium);
                }
            }

            progress?.Report(count);
        }

        private IEnumerator WriteFilesInZipArchive(ZipArchive zip, string fullPath, List<FileInfo> paths, string dest, IProgress<long> progress, float nextTimeCheck)
        {
            long count = 0;
            byte[] bytes = new byte[10240];
            int numbytes;

            foreach (FileInfo f in paths)
            {
                if (f != null && File.Exists(f.FullName))
                {
                    string entry = inetum.unityUtils.systemIO.Path.Combine(dest, f.FullName[fullPath.Length..]);

                    using (FileStream fileStream = File.OpenRead(f.FullName))
                    using (Stream zipEntryStream = zip.CreateEntry(entry).Open())
                    {
                        this.openedStreams.Add(fileStream);
                        this.openedStreams.Add(zipEntryStream);

                        while ((numbytes = fileStream.Read(bytes, 0, 10240)) > 0)
                        {
                            zipEntryStream.Write(bytes, 0, numbytes);

                            count += numbytes;

                            if (Time.realtimeSinceStartup >= nextTimeCheck)
                            {
                                progress?.Report(count);

                                yield return null;

                                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                            }
                        }

                        this.openedStreams.Remove(fileStream);
                        this.openedStreams.Remove(zipEntryStream);
                    }
                }
                else
                    Console.LogError($"<b>{f?.FullName}</b> not found when saving imported asset.", LOG_SEVERITY.Medium);
            }

            progress?.Report(count);
        }

        #endregion

        public static char quote = '\"';
        public static char comma = ',';
        public static char ret = '\n';
    }
}