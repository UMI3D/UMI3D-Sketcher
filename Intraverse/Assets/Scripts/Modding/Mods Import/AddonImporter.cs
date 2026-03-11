using DigitalTwinMaker;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using umi3d.edk;
using UnityEngine;
using UnityEngine.Networking;
using Path = System.IO.Path;

namespace Dreamtime.Modding.Import
{
    public class AddonImporter : inetum.unityUtils.SingleBehaviour<AddonImporter>
    {
        private static readonly List<Addon> addonsLoaded = new();

        private static readonly Dictionary<string, Assembly> assembliesLoaded = new();

        /// <summary>
        /// After this number of days, if the addon was not used, it will be deleted.
        /// </summary>
        private const int ADDON_TEMP_LIFETIME_DAYS = 30;

        private void Start()
        {
            try
            {
                ClearOldAddons();
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to clear temp addon files");
                Debug.LogException(ex);
            }
        }

        /// <summary>
        /// Deletes all addons which 
        /// </summary>
        private void ClearOldAddons()
        {
            string tmpFolder = AddonAndModConst.dowloadedtmpFolder;

            if (!Directory.Exists(tmpFolder))
                return;

            foreach (string file in Directory.GetFiles(tmpFolder, "*" + AddonAndModConst.AddonZipExtension))
            {
                FileInfo info = new(file);
                TimeSpan time = DateTime.Now - info.LastWriteTime;

                if (time.TotalDays > ADDON_TEMP_LIFETIME_DAYS)
                {
                    File.Delete(file);
                }
            }
        }

        public static Addon GetAddon(string id)
        {
            return addonsLoaded?.FirstOrDefault(a => a?.addonInfo?.addonId == id);
        }

        /// <summary>
        /// Reset Importer
        /// </summary>
        public static void ResetImporter()
        {
            try
            {
                foreach (Addon addon in addonsLoaded)
                {
                    addon.Unload();
                }

                PlayAPI.componentInspectorMap.Clear();
                DigitalTwinMaker.ComponentInspector.ComponentInspectorManager.Instance.AddonComponentsUI.Clear();
                addonsLoaded.Clear();
                ResourcesUpdater.ResourceFilesUpdated.Clear();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        public static string DownloadFileInTmp(DigitalTwinMaker.Factory.Addon.AddonMemory data)
        {
            Modding.Addon addon = ReadAddon(data.localPath);

            if (addon == null)
                return null;

            try
            {
                FileInfo addonFile = new(data.localPath);
                addonFile.LastWriteTime = DateTime.Now;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            string folderPath = AddonAndModConst.dowloadedtmpFolder;

            FilesUtils.CreateDirectory(folderPath + "/");

            string name = $"{addon.addonId}_{addon.addonVersion}.dtmod";
            string localPath = inetum.unityUtils.systemIO.Path.Combine(folderPath, name);
            string path = Path.GetFullPath(localPath);

            if (data.localPath != localPath && data.localPath != path)
                System.IO.File.Copy(data.localPath, path, true);

            return localPath;
        }

        public static string DownloadFileInTmp(byte[] data)
        {
            Modding.Addon addon = ReadAddon(data);

            if (addon == null)
                return null;

            string folderPath = AddonAndModConst.dowloadedtmpFolder;

            FilesUtils.CreateDirectory(folderPath + "/");

            string name = $"{addon.addonId}_{addon.addonVersion}.dtmod";
            string localPath = inetum.unityUtils.systemIO.Path.Combine(folderPath, name);
            string path = Path.GetFullPath(localPath);

            System.IO.File.WriteAllBytes(path, data);

            return localPath;
        }

        public static List<DigitalTwinMaker.Factory.Addon.AddonMemory> GetAddonInTmp()
        {
            string path = Path.GetFullPath(AddonAndModConst.dowloadedtmpFolder);
            var res = new List<DigitalTwinMaker.Factory.Addon.AddonMemory>();

            if (Directory.Exists(path))
                foreach (string filePath in Directory.GetFiles(path))
                {
                    res.Add(new DigitalTwinMaker.Factory.Addon.AddonMemory(ReadAddon(filePath, out long size), filePath, size));
                }

            return res;
        }

        public static IEnumerator DownloadFileAndInit(string path, Addon addon, Action onSuccess, Action onFailure)
        {
            ReadAddon(path, addon, out long size);
            addon.size = size;

            string folderPath = AddonAndModConst.dowloadedModFolder;

            FilesUtils.CreateDirectory(folderPath + "/");

            if (!path.StartsWith(folderPath))
            {
                PlayAPI.OnLoadStarted("AddonImporter.DownloadFileAndInit");

                yield return null;

                string name = addon.addonInfo.addonId + ".dtmod";
                string localPath = inetum.unityUtils.systemIO.Path.Combine(folderPath, name);

                long fileLength = new FileInfo(path).Length;

                yield return TwinPlayer.CopyFile(path, localPath, true, new Progress<long>((count) => PlayAPI.OnLoadingProgress($"Downloading and initializing addon {addon.GetName()}", count * 100f / fileLength)), () =>
                {
                    if (!(TwinPlayer.Instance.IsSceneLoading() || DigitalTwinMaker.TwinPlayer.Instance.IsSceneDiffLoading()))
                        TwinMemoryDiff.Instance.modPathToZip.Add(name);

                    addon.AddonCreatorInfo.path = localPath;
                    onSuccess?.Invoke();

                    PlayAPI.OnLoadFinished("AddonImporter.DownloadFileAndInit");
                },
                    (error) =>
                    {
                        onFailure?.Invoke();
                        PlayAPI.OnLoadFinished("AddonImporter.DownloadFileAndInit");
                    });

            }
            else
                onSuccess?.Invoke();
        }

        private static void ReadAddon(string path, Addon addon, out long size)
        {
            addon.addonInfo = ReadAddon(path, out size);
        }

        public static void ReadAddon(List<string> paths, Action<List<DigitalTwinMaker.Factory.Addon.AddonMemory>> onSuccess, Action<string> onFailure)
        {
            try
            {
                onSuccess?.Invoke(
                paths?.Select(
                        p =>
                        {
                            Modding.Addon a = ReadAddon(p, out long size);
                            if (a == null) return null;
                            return new DigitalTwinMaker.Factory.Addon.AddonMemory(a, p, size);
                        })
                    .Where(p => p != null)
                    .Distinct()
                    .ToList()
                );
            }
            catch (Exception e) { onFailure?.Invoke(e.Message); }
        }

        private static Modding.Addon ReadAddon(string path, out long size)
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(Path.Combine(Application.dataPath, ".."));
            path = Path.GetFullPath(path);

            if (File.Exists(path))
            {
                if (path.EndsWith(AddonAndModConst.AddonZipExtension, StringComparison.Ordinal))
                {
                    size = (new System.IO.FileInfo(path)).Length;
                    using (ZipArchive archive = ZipFile.OpenRead(path))
                    {
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            if (entry.FullName.EndsWith(AddonAndModConst.AddonExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var reader = new StreamReader(entry.Open()))
                                {
                                    string s = reader.ReadToEnd();
                                    return JsonConvert.DeserializeObject<Dreamtime.Modding.Addon>(s);
                                }
                            }
                        }
                    }
                }
            }
            else
                Debug.Log($"file do not exist {path}");

            size = -1;

            Directory.SetCurrentDirectory(currentDirectory);

            return null;
        }

        private static Modding.Addon ReadAddon(string path)
        {
            return ReadAddon(path, out _);
        }

        private static Modding.Addon ReadAddon(byte[] data)
        {
            using (var stream = new MemoryStream(data))
            using (var archive = new ZipArchive(stream))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(AddonAndModConst.AddonExtension, StringComparison.OrdinalIgnoreCase))
                    {
                        using (var reader = new StreamReader(entry.Open()))
                        {
                            string s = reader.ReadToEnd();
                            return JsonConvert.DeserializeObject<Dreamtime.Modding.Addon>(s);
                        }
                    }
                }
            }

            return null;
        }

        public static IEnumerator Import(string path, Addon addon)
        {
            PlayAPI.OnLoadStarted("AddonImporter.Importer");

            string currentDirectory = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(Path.Combine(Application.dataPath, ".."));
            path = Path.GetFullPath(path);

            float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            if (File.Exists(path))
            {
                if (path.EndsWith(AddonAndModConst.AddonZipExtension, StringComparison.Ordinal))
                {
                    var dlls = new List<ZipArchiveEntry>();
                    var pdbs = new List<ZipArchiveEntry>();
                    var bundle = new List<ZipArchiveEntry>();
                    var data = new List<ZipArchiveEntry>();

                    PlayAPI.OnLoadingProgress($"Importing addon {addon.GetName()}", 0f);

                    string bundleEntry = AddonAndModConst.BundleEntry + "/";
                    string dataEntry = AddonAndModConst.DataEntry + "/";

                    using (ZipArchive archive = ZipFile.OpenRead(path))
                    {
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            if (entry.FullName.EndsWith(AddonAndModConst.modExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var reader = new StreamReader(entry.Open()))
                                {
                                    string s = reader.ReadToEnd();
                                    Mod m = JsonConvert.DeserializeObject<Dreamtime.Modding.Mod>(s, new JsonSerializerSettings
                                    {
                                        TypeNameHandling = TypeNameHandling.All
                                    });

                                    addon.mods.Add(m);
                                }
                            }
                            else if (entry.FullName.EndsWith(AddonAndModConst.dllExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                dlls.Add(entry);
                            }
                            else if (entry.FullName.EndsWith(AddonAndModConst.pdbExtension, StringComparison.OrdinalIgnoreCase))
                            {
                                pdbs.Add(entry);
                            }
                            else if (entry.FullName.StartsWith(bundleEntry))
                            {
                                if (!entry.FullName.EndsWith(AddonAndModConst.manifestExtension, StringComparison.OrdinalIgnoreCase) && !entry.FullName.EndsWith("/bundle", StringComparison.OrdinalIgnoreCase) && !entry.FullName.EndsWith("/", StringComparison.OrdinalIgnoreCase))
                                {
                                    bundle.Add(entry);
                                }
                            }
                            else if (entry.FullName.StartsWith(dataEntry))
                            {
                                data.Add(entry);
                            }
                        }

                        if (addon.addonInfo != null)
                        {
                            long dllsCount = dlls.Select(entry => entry.Length).Sum();
                            long pdbsCount = pdbs.Select(entry => entry.Length).Sum();
                            long bundlesCount = bundle.Select(entry => entry.Length).Sum();
                            long dataCount = data.Select(entry => entry.Length).Sum();

                            long totalCount = dllsCount + bundlesCount + dataCount + pdbsCount;

                            string folderPath = AddonAndModConst.importedModFolder + "/" + addon.addonInfo.addonId + "/";

                            try
                            {
                                FilesUtils.ClearOrCreateDirectory(folderPath + "/");
                            }
                            catch (Exception e)
                            {
                                Debug.LogWarning("previous dlls are still in this folder " + folderPath + " " + e);
                            }

                            addon.baseDataPath = inetum.unityUtils.systemIO.Path.Combine(umi3d.edk.UMI3DServer.privateDataPath, addon.addonInfo.addonId);

                            string dataPath = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, umi3d.edk.UMI3DServer.dataPath, addon.baseDataPath);

                            dataPath = System.IO.Path.GetFullPath(dataPath);

                            IProgress<long> dataProgress = new Progress<long>(count =>
                            {
                                PlayAPI.OnLoadingProgress($"Importing addon {addon.GetName()} (data)", (float)count * 100 / totalCount);
                            });

                            yield return FilesUtils.UnzipEntries(data, path, dataPath, dataProgress, null, null, nextTimeCheck, false, true, dataEntry.Length);

                            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                            IProgress<long> dllProgress = new Progress<long>(count =>
                            {
                                PlayAPI.OnLoadingProgress($"Importing addon {addon.GetName()} (dll)", (float)(count + dataCount) * 100 / totalCount);
                            });

                            yield return FilesUtils.UnzipEntries(dlls, path, folderPath, dllProgress, (lst) => addon.dlls = lst, () => Debug.LogWarning("previous dlls are still in this folder"), nextTimeCheck, false);

                            yield return FilesUtils.UnzipEntries(pdbs, path, folderPath, dllProgress, null, () => Debug.LogWarning("previous pdbs are still in this folder"), nextTimeCheck, false);

                            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);

                            IProgress<long> bundleProgress = new Progress<long>(count =>
                            {
                                PlayAPI.OnLoadingProgress($"Importing addon {addon.GetName()} (bundles)", (float)(count + dataCount + dllsCount) * 100 / totalCount);
                            });

                            yield return FilesUtils.UnzipEntries(bundle, path, folderPath, bundleProgress, (lst) => addon.bundles = lst, null, nextTimeCheck, false);
                        }
                    }
                }
            }
            else
                Debug.Log($"file do not exist {path}");

            Directory.SetCurrentDirectory(currentDirectory);
            PlayAPI.OnLoadFinished("AddonImporter.Importer");
        }

        public static void Clear(Addon addon)
        {
            string addonDir = AddonAndModConst.importedModFolder + "/" + addon.addonInfo.addonId + "/";
            FilesUtils.ClearDir(addonDir);

            string addonPath = Path.Combine(AddonAndModConst.dowloadedModFolder, addon.addonInfo.addonId + AddonAndModConst.AddonZipExtension);
            if (File.Exists(addonPath))
                File.Delete(addonPath);

            Debug.Log("Clear directory " + addonDir + " and file " + addonPath);
        }

        /// <summary>
        /// Compare two addon version. 
        /// </summary>
        /// <param name="A">version A</param>
        /// <param name="B">version B</param>
        /// <param name="result">set to 0 if A == B; 1 if A > B; -1 if A < B </param>
        /// <returns>state if the comparison succeeds</returns>
        public static bool VersionComparator(string A, string B, out int result)
        {
            if (A == B)
            {
                result = 0;
                return true;
            }

            IEnumerable<(int, int)> l = A.Split('.').Merge(B.Split('.'), (a, b) => (TryParse(a, -1), TryParse(b, -1)));

            if (l.Any(c => { return c.Item1 == -1 || c.Item2 == -1; }))
            {
                result = 0;
                return false;
            }

            return l.FirstTo(c => { int dif = c.Item1.CompareTo(c.Item2); return (dif != 0, dif); }, out result);
        }

        private static int TryParse(string s, int defaultValue)
        {

            if (s != null && int.TryParse(s, out int res))
                return res;

            return defaultValue;
        }

        public static IEnumerator LoadCoroutine(Addon addon, Action Loaded, Action<string> failed)
        {
            float nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            if (addonsLoaded.Any(a => a.addonInfo.addonId == addon.addonInfo.addonId))
            {
                failed?.Invoke("Already loaded");

                yield break;
            }

            foreach (AddonDependency dep in addon.addonInfo.dependencies)
            {
                Addon loadedAddon = addonsLoaded.FirstOrDefault(a => a.addonInfo.addonId == dep.addonId);

                if (loadedAddon == default)
                {
                    DigitalTwinMaker.Console.Log($"Impossible to load addon, missing dependency {dep.addonId}", LOG_SEVERITY.High);
                    failed?.Invoke($"Missing dependency {dep.addonId}");

                    yield break;
                }

                if (VersionComparator(dep.addonMinVersion, loadedAddon.addonInfo.addonVersion, out int result))
                {
                    if (result > 0)
                    {
                        DigitalTwinMaker.Console.Log($"Error with dependency {dep.addonId} for {addon.addonInfo.addonId}. Min version {dep.addonMinVersion} is greater than loaded version {loadedAddon.addonInfo.addonVersion}", LOG_SEVERITY.High);
                        failed?.Invoke($"Min version {dep.addonMinVersion} is greater than loaded version {loadedAddon.addonInfo.addonVersion}");

                        yield break;
                    }

                    if (dep.addonMaxVersion != null && dep.addonMaxVersion != "")
                    {
                        if (VersionComparator(dep.addonMaxVersion, loadedAddon.addonInfo.addonVersion, out result))
                        {
                            if (result < 1)
                            {
                                DigitalTwinMaker.Console.Log($"Error with dependency {dep.addonId} for {addon.addonInfo.addonId}. Max version {dep.addonMaxVersion} is smaller than loaded version {loadedAddon.addonInfo.addonVersion}", LOG_SEVERITY.High);
                                failed?.Invoke($"Max version {dep.addonMaxVersion} is smaller than loaded version {loadedAddon.addonInfo.addonVersion}");

                                yield break;
                            }
                        }
                        else
                        {
                            DigitalTwinMaker.Console.Log($"Error with dependency {dep.addonId} for {addon.addonInfo.addonId}. Error in version comparison between max version {dep.addonMaxVersion} and loaded version {loadedAddon.addonInfo.addonVersion}", LOG_SEVERITY.High);
                            failed?.Invoke($"Error in version comparison between max version {dep.addonMaxVersion} and loaded version {loadedAddon.addonInfo.addonVersion}");

                            yield break;
                        }
                    }
                }
                else
                {
                    DigitalTwinMaker.Console.Log($"Error with dependency {dep.addonId} for {addon.addonInfo.addonId}. Error in version comparison between min version {dep.addonMinVersion} and loaded version {loadedAddon.addonInfo.addonVersion}", LOG_SEVERITY.High);
                    failed?.Invoke($"Error in version comparison between min version {dep.addonMinVersion} and loaded version {loadedAddon.addonInfo.addonVersion}");

                    yield break;
                }
            }

            addonsLoaded.Add(addon);

            try
            {
                addon.assemblies = new List<Assembly>();

                foreach (string dll in addon.dlls)
                {
                    addon.assemblies.Add(LoadAssembly(dll, addon));
                }
            }
            catch (Exception e)
            {
                Unload(addon);

                DigitalTwinMaker.Console.Log($"Couldn't load a DLL from the add-on <b>{addon.GetName()}</b>. Reason : <i>{e.Message}\n\n{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                failed?.Invoke($"Couldn't load a DLL from the add-on <b>{addon.GetName()}</b>.");

                yield break;
            }

            if (addon.mods.Any(m => m is ConnectorMod))
                PlayAPI.OnConnectorTypeModified();

            foreach (string b in addon.bundles)
            {
                using (UnityWebRequest uwr = UnityWebRequestAssetBundle.GetAssetBundle(b))
                {
                    yield return uwr.SendWebRequest();

                    if (uwr.result == UnityWebRequest.Result.ConnectionError)
                    {
                        failed?.Invoke($"Error in loading bundle {uwr.error}");

                        yield break;
                    }

                    AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(uwr);
                    AssetBundleRequest request = bundle.LoadAllAssetsAsync<GameObject>();

                    yield return request;

                    foreach (UnityEngine.Object o in request.allAssets)
                    {
                        if (Time.realtimeSinceStartup >= nextTimeCheck)
                        {
                            yield return null;

                            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;
                        }

                        try
                        {
                            if (o is GameObject go)
                            {
                                // Must be call before ResourcesUpdater.UpdateResources
                                addon.ReadDefaultNodeProperties(bundle.name, go.GetComponent<AbstractRenderedNode>());

                                if (go.TryGetComponent(out ResourcesUpdater updater))
                                    updater.UpdateResources(addon.baseDataPath);
                            }
                        }
                        catch (FileNotFoundException fe)
                        {
                            Unload(addon);

                            DigitalTwinMaker.Console.Log($"Couldn't load a file or assembly from the add-on <b>{addon.GetName()}</b>\nThis happens when the add-on was built with a different version of the .net or some other assembly.\nReason : <i>{fe.Message}\n\n{fe.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                            failed?.Invoke($"Couldn't load a file or assembly from the add-on <b>{addon.GetName()}</b>.");

                            yield break;
                        }
                        catch (Exception e)
                        {
                            Unload(addon);

                            DigitalTwinMaker.Console.Log($"Couldn't load a bundle from the add-on <b>{addon.GetName()}</b>. Reason : <i>{e.Message}\n\n{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                            failed?.Invoke($"Couldn't load a bundle from the add-on <b>{addon.GetName()}</b>.");

                            yield break;
                        }
                    }

                    addon.loadedBundles.Add(b, bundle);
                }
            }

            addon.Init();

            Loaded?.Invoke();
        }

        public static void Load(Addon addon, Action loaded, Action<string> failed)
        {
            StartCoroutine(LoadCoroutine(addon, loaded, failed));
        }

        private static byte[] LoadFile(string filename)
        {
            var fs = new FileStream(filename, FileMode.Open);
            byte[] buffer = new byte[(int)fs.Length];

            fs.Read(buffer, 0, buffer.Length);
            fs.Close();

            return buffer;
        }

        private static Assembly LoadAssembly(string path, Addon addon)
        {
            if (!assembliesLoaded.ContainsKey(path))
            {
                try
                {
                    string pdbPath = path.Replace(AddonAndModConst.dllExtension, AddonAndModConst.pdbExtension);

                    if (File.Exists(pdbPath))
                    {
                        byte[] dllBytes = File.ReadAllBytes(path);
                        byte[] pdbBytes = File.ReadAllBytes(pdbPath);

                        assembliesLoaded[path] = Assembly.Load(dllBytes, pdbBytes);
                    }
                    else
                    {
                        assembliesLoaded[path] = Assembly.LoadFrom(path);
                    }
                }
                catch (Exception)
                {
                    try
                    {
                        IntPtr pDll = NativeMethods.LoadLibrary(path);

                        assembliesLoaded[path] = null;
                        addon.dllDependencies.Add((pDll, path));
                    }
                    catch (Exception ex)
                    {
                        Debug.Log("Error while loading dll" + ex);
                    }
                }
            }

            return assembliesLoaded[path];
        }

        public static void Unload(Addon addon)
        {
            addonsLoaded.Remove(addon);
            addon.Unload();
        }
    }

    static class NativeMethods
    {
        [DllImport("kernel32.dll")]
        public static extern IntPtr LoadLibrary(string dllToLoad);

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

        [DllImport("kernel32.dll")]
        public static extern bool FreeLibrary(IntPtr hModule);
    }
}