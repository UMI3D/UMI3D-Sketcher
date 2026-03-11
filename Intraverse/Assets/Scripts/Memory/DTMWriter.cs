using DigitalTwinMaker.Connector;
using dtm.process.localization;
using Gfi.Utils.Json;
using Intraverse.EventModule;
using Intraverse.GraphEditor.Common.Model;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker
{
    public class DTMWriter : ITwinWriter
    {
        protected List<Stream> openedStreams = new List<Stream>();

        public DTMWriter() { }

        public List<string> GetSupportedExtension()
        {
            throw new System.NotImplementedException();
        }

        public void CloseAllStreams()
        {
            foreach (Stream stream in openedStreams)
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

            openedStreams.Clear();
        }

        public IEnumerator WriteLocalFile(string path, TwinMemory twinMemory, string progressInfo, Action onSuccess, Action<string> onFailure)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinfullPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LocalizedStringName);
            string eventModulePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.EventModuleName);
            string graphEditorPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GraphEditorName);
            string gatePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GateName);
            string parametersPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.ParametersName);
            string librariesPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LibrariesName);

            TwinData data = WriteFileAsString(twinMemory);

            try
            {
                File.WriteAllText(mainTwinfullPath, data.twinData);

                if (data.eventModuleData != null)
                    File.WriteAllText(eventModulePath, data.eventModuleData);

                if (data.localizedStringData != null)
                    File.WriteAllText(localizedStringPath, data.localizedStringData);

                if (data.graphEditorData != null)
                    File.WriteAllText(graphEditorPath, data.graphEditorData);

                if (data.gateData != null)
                    File.WriteAllText(gatePath, data.gateData);

                if (data.parametersData != null)
                    File.WriteAllText(parametersPath, data.parametersData);

                if (data.librariesData != null)
                    File.WriteAllText(librariesPath, data.librariesData);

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

            // Create Progress function

            IProgress<float> progress = new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Get Resources to zip

            var resourcesToZip = new List<FileInfo>();

            resourcesToZip.AddRange(LocalLibrary.Instance.GetResourcesToSave());

            resourcesToZip.AddRange(ResourcesToSave.GetResourcesToSave());

            // Create Count for progress purpose

            long twinsCount = Directory.GetFiles(twinfullPath, "*", SearchOption.AllDirectories).Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f.Length).Sum();
            long modsCount = Directory.GetFiles(modsfullPath, "*", SearchOption.AllDirectories).Select(s => new FileInfo(s).Length).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            // Zip

            using (var fs = new FileStream(path, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                progress.Report(0);

                float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

                // WRITE TWINS
                IProgress<long> twinProgress = new Progress<long>(count =>
                {
                    progress.Report((float)count * 100 / totalCount);
                });

                yield return WriteDirInZipArchive(zip, twinfullPath, MemoryField.ConfigPath, twinProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE RESOURCES
                IProgress<long> resourcesProgress = new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount) * 100 / totalCount);
                });

                yield return WriteFilesInZipArchive(zip, resourcesfullPath, resourcesToZip, MemoryField.DataPath, resourcesProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE MODS
                IProgress<long> modsProgress = new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount + resourcesCount) * 100 / totalCount);
                });

                yield return WriteDirInZipArchive(zip, modsfullPath, MemoryField.ModPath, modsProgress, nextTimeCheck);

                success = true;
            }

            if (success)
                onSuccess?.Invoke();
            else
                onFailure?.Invoke("Something wrong happened while writing the DTM file.");
        }

        public IEnumerator WriteLocalFile(string path, TwinMemoryDiff twinMemoryDiff, string progressInfo, Action onSuccess, Action<string> onFailure)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinfullPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LocalizedStringName);

            TwinData data = WriteFileAsString(twinMemoryDiff);

            try
            {
                File.WriteAllText(mainTwinfullPath, data.twinData);

                if (data.localizedStringData != null)
                    File.WriteAllText(localizedStringPath, data.localizedStringData);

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
                var f = new FileInfo(inetum.unityUtils.Path.Combine(modsfullPath, s));
                if (File.Exists(f.FullName))
                    return f;
                else
                    return null;
            }));
            var resourcesToZip = new List<FileInfo>(twinMemoryDiff.pathToZip.ConvertAll((string s) =>
            {
                var f = new FileInfo(inetum.unityUtils.Path.Combine(resourcesfullPath, s));
                if (File.Exists(f.FullName))
                    return f;
                else
                    return null;
            }));

            // Create Progress function

            IProgress<float> progress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Create Count for progress purpose

            long twinsCount = Directory.GetFiles(twinfullPath, "*", SearchOption.AllDirectories).Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f?.Length ?? 0).Sum();
            long modsCount = modsToZip.Select((f) => f?.Length ?? 0).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            // Zip

            using (var fs = new FileStream(path, FileMode.Create))
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                openedStreams.Add(fs);

                progress?.Report(0);

                float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

                // WRITE TWINS
                IProgress<long> twinProgress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<long>(count =>
                {
                    progress.Report((float)count * 100 / totalCount);
                });

                yield return WriteDirInZipArchive(zip, twinfullPath, MemoryField.ConfigPath, twinProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE RESOURCES
                IProgress<long> resourcesProgress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount) * 100 / totalCount);
                });

                yield return WriteFilesInZipArchive(zip, resourcesfullPath, resourcesToZip, MemoryField.DataPath, resourcesProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE MODS
                IProgress<long> modsProgress = (string.IsNullOrWhiteSpace(progressInfo)) ? null : new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount + resourcesCount) * 100 / totalCount);
                });

                yield return WriteFilesInZipArchive(zip, modsfullPath, modsToZip, MemoryField.ModPath, modsProgress, nextTimeCheck);

                success = true;

                openedStreams.Remove(fs);
            }

            if (success)
                onSuccess?.Invoke();
            else
                onFailure?.Invoke("Something wrong happened while writing the DTM file diff.");
        }

        public IEnumerator WriteFileAsBytes(TwinMemory twinMemory, string progressInfo, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            TwinData data = WriteFileAsString(twinMemory);
            yield return WriteFileAsBytes(data, progressInfo, onSuccess, onFailure);   
        }

        public IEnumerator WriteFileAsBytes(TwinData data, string progressInfo, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinfullPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LocalizedStringName);
            string graphEditorPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GraphEditorName);
            string eventModulePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.EventModuleName);
            string gatePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GateName);
            string parametersPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.ParametersName);
            string librariesPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LibrariesName);

            try
            {
                File.WriteAllText(mainTwinfullPath, data.twinData);

                if (data.eventModuleData != null)
                    File.WriteAllText(eventModulePath, data.eventModuleData);

                if (data.localizedStringData != null)
                    File.WriteAllText(localizedStringPath, data.localizedStringData);

                if (data.graphEditorData != null)
                    File.WriteAllText(graphEditorPath, data.graphEditorData);

                if (data.gateData != null)
                    File.WriteAllText(gatePath, data.gateData);

                if (data.parametersData != null)
                    File.WriteAllText(parametersPath, data.parametersData);

                if (data.librariesData != null)
                    File.WriteAllText(librariesPath, data.librariesData);
            }
            catch (Exception e)
            {
                Console.Log("There was a problem while parsing the DTM File : <b>" + e.Message + "</b>", LOG_SEVERITY.High);
                onFailure?.Invoke("There was a problem while parsing the DTM File : <b>" + e.Message + "</b>");

                yield break;
            }

            bool success = false;

            // Create Progress function

            IProgress<float> progress = new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Get Resources to zip

            var resourcesToZip = new List<FileInfo>();

            resourcesToZip.AddRange(LocalLibrary.Instance.GetResourcesToSave());

            resourcesToZip.AddRange(ResourcesToSave.GetResourcesToSave());

            // Create Count for progress purpose

            long twinsCount = Directory.GetFiles(twinfullPath, "*", SearchOption.AllDirectories).Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f?.Length??0).Sum();
            long modsCount = Directory.GetFiles(modsfullPath, "*", SearchOption.AllDirectories).Select(s => new FileInfo(s).Length).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;

            // Zip

            using (var ms = new MemoryStream())
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create))
            {
                progress.Report(0);

                float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

                // WRITE TWINS
                IProgress<long> twinProgress = new Progress<long>(count =>
                {
                    progress.Report((float)count * 100 / totalCount);
                });

                yield return WriteDirInZipArchive(zip, twinfullPath, MemoryField.ConfigPath, twinProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE RESOURCES
                IProgress<long> resourcesProgress = new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount) * 100 / totalCount);
                });

                yield return WriteFilesInZipArchive(zip, resourcesfullPath, resourcesToZip, MemoryField.DataPath, resourcesProgress, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                // WRITE MODS
                IProgress<long> modsProgress = new Progress<long>(count =>
                {
                    progress.Report((float)(count + twinsCount + resourcesCount) * 100 / totalCount);
                });

                yield return WriteDirInZipArchive(zip, modsfullPath, MemoryField.ModPath, modsProgress, nextTimeCheck);

                zip.Dispose();

                onSuccess?.Invoke(ms.ToArray());

                success = true;
            }

            if (!success)
                onFailure?.Invoke("Something wrong happened while writing the DTM file.");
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
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinfullPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LocalizedStringName);
            string graphEditorPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GraphEditorName);
            string eventModulePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.EventModuleName);
            string gatePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GateName);
            string parametersPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.ParametersName);
            string librariesPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LibrariesName);

            TwinData data = WriteFileAsString(twinMemory);

            try
            {
                File.WriteAllText(mainTwinfullPath, data.twinData);

                if (data.eventModuleData != null)
                    File.WriteAllText(eventModulePath, data.eventModuleData);

                if (data.localizedStringData != null)
                    File.WriteAllText(localizedStringPath, data.localizedStringData);

                if (data.graphEditorData != null)
                    File.WriteAllText(graphEditorPath, data.graphEditorData);

                if (data.gateData != null)
                    File.WriteAllText(gatePath, data.gateData);

                if (data.parametersData != null)
                    File.WriteAllText(parametersPath, data.parametersData);

                if (data.librariesData != null)
                    File.WriteAllText(librariesPath, data.librariesData);
            }
            catch (Exception e)
            {
                Console.Log("There was a problem while parsing the DTM File : <b>" + e.Message + "</b>", LOG_SEVERITY.High);
                onFailure?.Invoke("There was a problem while parsing the DTM File : <b>" + e.Message + "</b>");

                yield break;
            }
            bool success = false;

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

            FileListToUpload files = new FileListToUpload();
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

            success = true;

            if (!success)
                onFailure?.Invoke("Something wrong happened while writing the DTM file.");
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
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinfullPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LocalizedStringName);
            string gatePath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.GateName);
            string parametersPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.ParametersName);

            bool success = false;

            // Create Progress function

            IProgress<float> progress = new Progress<float>(percents => PlayAPI.OnLoadingProgress(progressInfo, percents));

            // Get Resources to zip
            List<string> resourcesPaths = Directory.GetFiles(resourcesfullPath, "*", SearchOption.AllDirectories).ToList();
            List<FileInfo> resourcesToZip = resourcesPaths.Select(s => new FileInfo(s)).ToList();


            // Create Count for progress purpose
            List<string> twinsPaths = Directory.GetFiles(twinfullPath, "*", SearchOption.AllDirectories).ToList();
            long twinsCount = twinsPaths.Select(s => new FileInfo(s).Length).Sum();
            long resourcesCount = resourcesToZip.Select((f) => f.Length).Sum();
            List<string> modsPaths = Directory.GetFiles(modsfullPath, "*", SearchOption.AllDirectories).ToList();
            long modsCount = modsPaths.Select(s => new FileInfo(s).Length).Sum();

            long totalCount = twinsCount + resourcesCount + modsCount;


            //creates list of files to upload
            FileListToUpload files = new FileListToUpload();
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

            success = true;

            if (!success)
                onFailure?.Invoke("Something wrong happened while writing the DTM file.");

            yield return null;
        }


        public IEnumerator WriteFileAsBytes(TwinMemoryDiff twinMemoryDiff, Action<byte[]> onSuccess, Action<string> onFailure)
        {
            string appRoot = Path.GetFullPath(Application.dataPath + "/../");
            string twinfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.twinPath);
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);
            string modsfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.modsPath);
            string mainTwinfullPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.MainTwinName);
            string localizedStringPath = inetum.unityUtils.Path.Combine(twinfullPath, MemoryField.LocalizedStringName);

            TwinData data = WriteFileAsString(twinMemoryDiff);

            try
            {
                File.WriteAllText(mainTwinfullPath, data.twinData);

                if (data.localizedStringData != null)
                    File.WriteAllText(localizedStringPath, data.localizedStringData);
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
                openedStreams.Add(ms);
                float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

                yield return WriteDirInZipArchive(zip, twinfullPath, MemoryField.ConfigPath, null, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                yield return WriteLstInZipArchive(zip, resourcesfullPath, twinMemoryDiff.pathToZip, MemoryField.DataPath, null, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                yield return WriteLstInZipArchive(zip, modsfullPath, twinMemoryDiff.modPathToZip, MemoryField.ModPath, null, nextTimeCheck);

                zip.Dispose();

                onSuccess?.Invoke(ms.ToArray());

                success = true;

                openedStreams.Remove(ms);
            }

            if (!success)
                onFailure?.Invoke("Something wrong happened while writing the DTM file.");
        }

        public TwinData WriteFileAsString(TwinMemory twinMemory)
        {
            var twinData = new TwinData();

            var data = new JSONObject();
            string version = TwinPlayer.Instance.dTMInOutCreator.currentInOutVersion;

            data.AddField(MemoryField.VersionField, version);

            data.AddField(MemoryField.TypeField, twinMemory.projectType.ToString());

            data.AddField(MemoryField.ConnectorField, JSONFromRequiredConnector(twinMemory.requiredConnectors));
            data.AddField(MemoryField.SceneNodeField, JSONFromSceneNode(twinMemory.sceneNode));
            data.AddField(MemoryField.AssetField, JSONFromAssets(twinMemory.rootAssetList));
            data.AddField(MemoryField.LocalResourcesField, JSONFromResources(twinMemory.resourcesList));
            data.AddField(MemoryField.CustomLayerField, JSONFromLayers(twinMemory.layerList));
            data.AddField(MemoryField.ProcessEditorField, Gfi.Utils.Json.JsonUtility.PreSerialize(twinMemory.processEditorSave));
            data.AddField(MemoryField.MaterialField, JSONFromMaterialInformation(twinMemory.Materials));
            data.AddField(MemoryField.ScriptableObjectField, JSONFromScriptableObjectInformation(twinMemory.ScriptableObjects));

            data.AddField(MemoryField.NameField, twinMemory.nameUMI3D);
            data.AddField(MemoryField.HttpField, twinMemory.httpPortUMI3D);
            data.AddField(MemoryField.OpenToLanField, twinMemory.openToLan);
            data.AddField(MemoryField.UDPField, twinMemory.udpPortUMI3D);
            data.AddField(MemoryField.NatPortField, twinMemory.natPort);
            data.AddField(MemoryField.NatUrlField, twinMemory.natUrl);
            data.AddField(MemoryField.MasterPortField, twinMemory.masterPort);
            data.AddField(MemoryField.MasterUrlField, twinMemory.masterUrl);
            data.AddField(MemoryField.WorldControllerUrlField, twinMemory.worldControllerUrl);
            data.AddField(MemoryField.WSField, twinMemory.websocketPortUMI3D);
            data.AddField(MemoryField.DomainField, twinMemory.serverDomain);

            data.AddField(MemoryField.MumbleIp, twinMemory.mumbleIp);
            data.AddField(MemoryField.MumbleHttpIp, twinMemory.mumbleHttpIp);
            data.AddField(MemoryField.MumbleRequest, twinMemory.requestMumble);

            data.AddField(MemoryField.ProxyIp, twinMemory.proxyIp);
            data.AddField(MemoryField.ProxyRequest, twinMemory.requestProxyIp);

            if (twinMemory.UISave != null)
                data.AddField(MemoryField.UISaveField, Gfi.Utils.Json.JsonUtility.PreSerialize(twinMemory.UISave));

            twinData.twinData = data.ToString();

            twinData.localizedStringData = FileStringFromLocalizedString(twinMemory.localizedStrings);

            twinData.graphEditorData = twinMemory.graphEditorSave;

            twinData.eventModuleData = twinMemory.eventModuleData;

            twinData.gateData = ComponentGate.GetJsonDescription();

            twinData.parametersData = ParametersManager.Instance.GetJsonDescription();

            var libraries = new List<LibraryJsonObject>();
            foreach (AssetLibrary assetLibrary in UMI3DEnvironment.Instance.globalLibraries)
            {
                var assetDto = assetLibrary.ToDto();
                libraries.Add(new LibraryJsonObject()
                {
                    Id = assetLibrary.id,
                    Version = assetLibrary.version,
                    Variants = JsonConvert.SerializeObject(assetDto.variants)
                });
            }

            twinData.librariesData = JsonConvert.SerializeObject(libraries);

            twinData.saveVersion = version;

            return twinData;
        }

        public TwinData WriteFileAsString(TwinMemoryDiff twinMemoryDiff)
        {
            var twinData = new TwinData();

            var data = new JSONObject();
            string version = TwinPlayer.Instance.dTMInOutCreator.currentInOutVersion;

            data.AddField(MemoryField.VersionField, version);

            if (twinMemoryDiff.assetToAdd.Count > 0)
                data.AddField(MemoryField.AssetField, JSONFromAssets(twinMemoryDiff.assetToAdd));

            if (twinMemoryDiff.connectorToAdd.Count > 0)
                data.AddField(MemoryField.ConnectorField, JSONFromRequiredConnector(twinMemoryDiff.connectorToAdd));

            if (twinMemoryDiff.resourceToAdd.Count > 0)
                data.AddField(MemoryField.LocalResourcesField, JSONFromResources(twinMemoryDiff.resourceToAdd));

            if (twinMemoryDiff.componentToAdd.Count > 0)
                data.AddField(MemoryField.ComponentsField, JSONFromComponents(twinMemoryDiff.componentToAdd));

            if (twinMemoryDiff.layerToAdd.Count > 0)
                data.AddField(MemoryField.CustomLayerField, JSONFromLayers(twinMemoryDiff.layerToAdd));

            if (twinMemoryDiff.viewToAdd.Count > 0)
                data.AddField(MemoryField.ViewsField, JSONFromViews(twinMemoryDiff.viewToAdd));

            if (twinMemoryDiff.materialsToAdd.Count > 0)
                data.AddField(MemoryField.MaterialField, JSONFromMaterialInformation(twinMemoryDiff.materialsToAdd));

            if (twinMemoryDiff.scriptableObjectsToAdd.Count > 0)
                data.AddField(MemoryField.ScriptableObjectField, JSONFromScriptableObjectInformation(twinMemoryDiff.scriptableObjectsToAdd));

            if (twinMemoryDiff.toModify.Count > 0)
                data.AddField(MemoryField.ToModifyField, JSONFromJSONObject(twinMemoryDiff.toModify));

            if (twinMemoryDiff.toDelete.Count > 0)
                data.AddField(MemoryField.ToDeleteField, JSONFromJSONObject(twinMemoryDiff.toDelete));

            twinData.twinData = data.ToString();

            twinData.localizedStringData = FileStringFromLocalizedString(twinMemoryDiff.localizedStrings);

            return twinData;
        }

        private IEnumerator WriteDirInZipArchive(ZipArchive zip, string fullpath, string dest, IProgress<long> progress, float nextTimeCheck)
        {
            if (Directory.Exists(fullpath))
            {
                var di = new DirectoryInfo(fullpath);

                long count = 0;
                byte[] bytes = new byte[10240];
                int numbytes;

                foreach (FileInfo file in di.EnumerateFiles("*", SearchOption.AllDirectories))
                {
                    string path = dest + file.FullName.Remove(0, di.FullName.Length);

                    using (FileStream fileStream = File.OpenRead(file.FullName))
                    using (Stream zipEntryStream = zip.CreateEntry(path).Open())
                    {
                        openedStreams.Add(fileStream);
                        openedStreams.Add(zipEntryStream);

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

                        openedStreams.Remove(fileStream);
                        openedStreams.Remove(zipEntryStream);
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
                string path = inetum.unityUtils.Path.Combine(fullpath, p);

                if (File.Exists(path))
                {
                    var file = new FileInfo(path);
                    string entry = inetum.unityUtils.Path.Combine(dest, p);

                    using (FileStream fileStream = File.OpenRead(file.FullName))
                    using (Stream zipEntryStream = zip.CreateEntry(entry).Open())
                    {
                        openedStreams.Add(fileStream);
                        openedStreams.Add(zipEntryStream);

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

                        openedStreams.Remove(fileStream);
                        openedStreams.Remove(zipEntryStream);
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
                    string entry = inetum.unityUtils.Path.Combine(dest, f.FullName.Remove(0, fullPath.Length));

                    using (FileStream fileStream = File.OpenRead(f.FullName))
                    using (Stream zipEntryStream = zip.CreateEntry(entry).Open())
                    {
                        openedStreams.Add(fileStream);
                        openedStreams.Add(zipEntryStream);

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

                        openedStreams.Remove(fileStream);
                        openedStreams.Remove(zipEntryStream);
                    }
                }
                else
                    Console.LogError($"<b>{f?.FullName}</b> not found when saving imported asset.", LOG_SEVERITY.Medium);
            }

            progress?.Report(count);
        }

        private JSONObject JSONFromRequiredConnector(List<RequiredConnector> requiredConnector)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (RequiredConnector item in requiredConnector)
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));

            return res;
        }

        private JSONObject JSONFromMaterialInformation(List<AssetMaterialAssetInformation> materialInformation)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (AssetMaterialAssetInformation item in materialInformation)
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));

            return res;
        }

        private JSONObject JSONFromScriptableObjectInformation(List<AssetScriptableObjectAssetInformation> scriptableObjectInformation)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);
            foreach(AssetScriptableObjectAssetInformation so_info in scriptableObjectInformation)
            {
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(so_info));
            }

            return res;
        }

        private JSONObject JSONFromAssets(List<AssetInstance> assetInstances)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (AssetInstance item in assetInstances)
            {
                ParseLabel(item.label, out string parsedLabel);
                item.label = parsedLabel;

                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));
            }
               
            return res;
        }

        private void ParseLabel(string label, out string parsedLabel)
        {
            parsedLabel = label;
            if (parsedLabel.Contains("\""))
            {
                parsedLabel = label.Replace("\"", "_");
            }
            if (parsedLabel.Contains(";"))
            {
                parsedLabel = label.Replace(";", "_");
            }
            if (parsedLabel.Contains("{"))
            {
                parsedLabel = label.Replace("{", "_");
            }
            if (parsedLabel.Contains("}"))
            {
                parsedLabel = label.Replace("}", "_");
            }
            if (parsedLabel.Contains("["))
            {
                parsedLabel = label.Replace("[", "_");
            }
            if (parsedLabel.Contains("]"))
            {
                parsedLabel = label.Replace("]", "_");
            }
            if (parsedLabel.Contains(","))
            {
                parsedLabel = label.Replace(",", "_");
            }
            if (parsedLabel.Contains(":"))
            {
                parsedLabel = label.Replace(":", "_");
            }
        }

        private JSONObject JSONFromResources(List<ResourceInformation> resources)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (ResourceInformation item in resources)
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));

            return res;
        }

        private JSONObject JSONFromLayers(List<LayerDescription> layers)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (LayerDescription item in layers)
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));

            return res;
        }

        private JSONObject JSONFromSceneNode(AssetInstance assetInstance)
        {
            JSONObject res = Gfi.Utils.Json.JsonUtility.PreSerialize(assetInstance);

            return res;
        }

        private JSONObject JSONFromComponents(List<ComponentDescription> components)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (ComponentDescription item in components)
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));

            return res;
        }

        private JSONObject JSONFromViews(List<ViewDescription> views)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (ViewDescription item in views)
                res.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(item));

            return res;
        }

        private JSONObject JSONFromJSONObject(List<JSONObject> jsons)
        {
            var res = JSONObject.Create(JSONObject.Type.ARRAY);

            foreach (JSONObject item in jsons)
                res.Add(item);

            return res;
        }

        public static char quote = '\"';
        public static char comma = ',';
        public static char ret = '\n';
        private string FileStringFromLocalizedString(List<LocalizedStringInformation> localizedStrings)
        {
            if (localizedStrings == null || localizedStrings.Count == 0)
                return null;

            var data = new StringBuilder($"{quote}ID{quote}{comma}{quote}Name{quote}");
            var languages = new List<Language>();

            foreach (object value in Enum.GetValues(typeof(Language)))
            {
                data.Append($"{comma}{quote}{value}{quote}");
                languages.Add((Language)value);
            }

            foreach (LocalizedStringInformation localizedString in localizedStrings)
            {
                data.Append($"{ret}{quote}{localizedString.id}{quote}{comma}{quote}{localizedString.name.Replace("\"", "\"\"").Replace("\n", "\\n")}{quote}");

                foreach (Language language in languages)
                {
                    if (!localizedString.values.TryGetValue(language, out string str))
                        str = "";

                    if (str == null)
                        str = "";

                    data.Append($"{comma}{quote}{str.Replace("\"", "\"\"").Replace("\n", "\\n")}{quote}");
                }
            }

            return data.ToString();
        }
    }
}