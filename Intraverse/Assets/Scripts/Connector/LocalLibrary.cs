using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using inetum.unityUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;
using Path = System.IO.Path;

namespace DigitalTwinMaker.Connector
{
    public class ResourceInformation : JsonEntity, IDiffSave
    {
        public enum RESOURCETYPE { Product = 0, TwinAsset = 1, Resource = 2, Hidden = 3, Material = 4, ScriptableObject = 5, Pose = 6 };

        public string name;
        public string filePath;
        [NonSerialized] public Dictionary<string, string> formatPaths;
        public List<string> formatKeysForMemory;
        public List<string> formatValuesForMemory;
        public RESOURCETYPE type;
        public string id;

        public ResourceInformation()
            : base()
        {

        }

        public ResourceInformation(string name, string filePath, RESOURCETYPE type, string id, Dictionary<string, string> formatPaths)
            : base()
        {
            this.name = name;
            this.filePath = filePath;
            this.type = type;
            this.id = id;
            this.formatPaths = formatPaths;
        }


        public void Rename(string newName)
        {
            if (newName != name)
            {
                name = newName;

                PlayAPI.OnResourceModified(this);
            }
        }

        public void ChangeType(RESOURCETYPE newType)
        {
            if (newType != type)
            {
                type = newType;

                PlayAPI.OnResourceModified(this);
            }
        }

        /// <summary>
        /// Try to integrate formats of another ResourceInformation.
        /// </summary>
        /// <param name="info">The ResourceInformation to be integrated.</param>
        public void Integrate(ResourceInformation info)
        {
            if (this != info)
            {
                bool modified = false;

                foreach (string key in info.formatPaths.Keys)
                {
                    if (!formatPaths.ContainsKey(key))
                    {
                        modified = true;
                        formatPaths.Add(key, info.formatPaths[key]);
                    }
                }

                if (modified)
                    PlayAPI.OnResourceModified(this);
            }
        }

        public void SetupMemory()
        {
            if (formatKeysForMemory != null)
                formatKeysForMemory.Clear();
            else
                formatKeysForMemory = new List<string>();

            if (formatValuesForMemory != null)
                formatValuesForMemory.Clear();
            else
                formatValuesForMemory = new List<string>();

            foreach (KeyValuePair<string, string> pair in formatPaths)
            {
                formatKeysForMemory.Add(pair.Key);
                formatValuesForMemory.Add(pair.Value);
            }
        }

        public void SetupFromMemory()
        {
            formatPaths = new Dictionary<string, string>();

            if (formatKeysForMemory != null && formatValuesForMemory != null && formatKeysForMemory.Count == formatValuesForMemory.Count)
            {
                for (int i = 0; i < formatKeysForMemory.Count; i++)
                {
                    formatPaths.Add(formatKeysForMemory[i], formatValuesForMemory[i]);
                }
            }
        }


        public ProductInformation ToProductInformation(IConnector connector)
        {
            return new ProductInformation(connector, filePath, name, connector.connectorId + "§" + filePath);
        }

        public AssetInformation ToAssetInformation(IConnector connector)
        {
            return new AssetInformation(connector, filePath, name, connector.connectorId + "§" + filePath);
        }

        #region Diff

        public Gfi.Utils.Json.JSONObject currentState = null;
        public Gfi.Utils.Json.JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }

        public virtual Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                UnityEngine.Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new Gfi.Utils.Json.JSONObject();
            int diffs = 0;

            diffJson.AddField("type", DiffType.Resource.ToString());
            diffJson.AddField("resourceId", id);

            if (currentState.GetField("name").str != name && ++diffs >= 0)
                diffJson.AddField("name", name);

            if (currentState.GetField("resourceType").str != type.ToString() && ++diffs >= 0)
                diffJson.AddField("resourceType", type.ToString());

            var keys = new List<string>();
            var values = new List<string>();

            foreach (Gfi.Utils.Json.JSONObject json in currentState.GetField("formatKeys").list)
                keys.Add(json.str);

            foreach (Gfi.Utils.Json.JSONObject json in currentState.GetField("formatValues").list)
                values.Add(json.str);

            if (keys.Count != formatPaths.Count && ++diffs >= 0)
            {
                var formatKeys = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);
                var formatValues = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                foreach (KeyValuePair<string, string> pair in formatPaths)
                {
                    if (keys.Contains(pair.Key))
                    {
                        keys.Remove(pair.Key);
                    }
                    else
                    {
                        formatKeys.Add(pair.Key);
                        formatValues.Add(pair.Value);
                    }
                }

                diffJson.AddField("addedFormatKeys", formatKeys);
                diffJson.AddField("addedFormatValues", formatValues);
            }

            return (diffs > 0) ? diffJson : null;
        }

        public virtual Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.Resource.ToString());
                deleteJson.AddField("resourceId", id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("name"))
                Rename(diff.GetField("name").str);

            if (diff.HasField("resourceType"))
            {
                if (Enum.TryParse(diff.GetField("resourceType").str, out RESOURCETYPE t))
                    ChangeType(t);
            }

            if (diff.HasField("addedFormatKeys") && diff.HasField("addedFormatValues"))
            {
                var keys = new List<string>();
                var values = new List<string>();

                foreach (Gfi.Utils.Json.JSONObject json in diff.GetField("addedFormatKeys").list)
                    keys.Add(json.str);

                foreach (Gfi.Utils.Json.JSONObject json in diff.GetField("addedFormatValues").list)
                    values.Add(json.str);

                if (keys.Count != values.Count)
                    UnityEngine.Debug.LogError("Shouldn't pass by here. We have " + keys.Count + " keys and " + values.Count + " values for a Resource diff.");

                for (int i = 0; i < Mathf.Min(keys.Count, values.Count); i++)
                    formatPaths.Add(keys[i], values[i]);

                PlayAPI.OnResourceModified(this);
            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new Gfi.Utils.Json.JSONObject();

            currentState.SetField("name", name);
            currentState.SetField("resourceType", type.ToString());

            var formatKeys = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);
            var formatValues = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

            SetupMemory();

            foreach (string str in formatKeysForMemory)
                formatKeys.Add(str);

            foreach (string str in formatValuesForMemory)
                formatValues.Add(str);

            currentState.SetField("formatKeys", formatKeys);
            currentState.SetField("formatValues", formatValues);

            needDeleteDiff = true;
        }

        #endregion
    }

    public class LocalLibrary : inetum.unityUtils.SingleBehaviour<LocalLibrary>
    {
        public static readonly string importedFolder = "imported";
        public static string defaultFormat = "default";

        public Dictionary<string, ResourceInformation> resources = new Dictionary<string, ResourceInformation>();
        private readonly List<ILocalLoader> loaders = new List<ILocalLoader>();

        private string _uniqueID = null;
        public string UniqueID
        {
            get
            {
                if (this._uniqueID == null)
                    this._uniqueID = GenerateUniqueId();
                return this._uniqueID;
            }
            set => this._uniqueID = value;
        }

        [Serializable]
        public class Directories
        {
            public List<UMI3DLocalAssetDirectory> variants = new();
        }

        [SerializeField]
        public List<Directories> ImportedAssetDirectories = new List<Directories>();
        //ajouter une autre liste avec une lib pour tout ce qui n'est pas un bundle, ajouter un variant 
        //faire un ctrf sur les UMI3DVariant pour l'ajouter
        // ajouter/sauvegarder le guid de la lib 

        public List<AssetLibrary> assetLibraries { get; private set; } = new() ;
        private List<AssetLibrary> assetLibrariesToInclude = new();


        #region Reset

        public static string GenerateUniqueId()
        {
            return $"{SystemInfo.deviceUniqueIdentifier}{Guid.NewGuid().ToString("N")}";
        }

        public void ResetTwin()
        {
            resources.Clear();

            assetLibrariesToInclude.Clear();
            assetLibraries.ForEach(a =>
            {
                if (a != null)
                    UMI3DCollaborationEnvironment.Instance.globalLibraries.Remove(a);
            });

            UniqueID = null;

            assetLibraries.Clear();

            foreach (var directories in ImportedAssetDirectories)
            {
                var id = "com.inetum.sketcher_" + UniqueID;

                var lib = assetLibraries.FirstOrDefault(i => i.id == id);
                if (lib is null)
                {
                    lib = ScriptableObject.CreateInstance<AssetLibrary>();
                    lib.name = id;
                    lib.variants = directories.variants;
                    assetLibraries.Add(lib);
                }
                lib.id = id;
                lib.version = DateTime.Now.ToString("yyMMdd");
            }
        }

        public void OnReset()
        {
            List<Type> types = TwinPlayer.GetEnumerableOfInferface(typeof(ILocalLoader));
            foreach (Type type in types)
            {
                if (!type.IsAbstract && type.IsSubclassOf(typeof(AbstractConnector)))
                    ConnectorCreator.CreateConnector(type.ToString(), type.ToString(), "", null, false);
            }
            loaders.Clear();
            loaders.AddRange(ConnectorManager.Instance.GetConnectors().Select((c) => c as ILocalLoader).Where((c) => c != null));
        }

        #endregion

        #region Asset Library Utility

        public void TryAddLibraryToVariant(UMI3DResourceFile variant)
        {
            foreach(var assetLibrary in assetLibraries)
            {
                if(assetLibrary.variants.Any(v => variant.path.StartsWith(v.path) && v.formats.Contains(variant.format)))
                {
                    variant.isInLibrary = true;
                    variant.libraryKey = assetLibrary;

                    if(!assetLibrariesToInclude.Contains(assetLibrary))
                        assetLibrariesToInclude.Add(assetLibrary);
                    if (!UMI3DCollaborationEnvironment.Instance.globalLibraries.Contains(assetLibrary))
                        UMI3DCollaborationEnvironment.Instance.globalLibraries.Add(assetLibrary);

                    //UMI3DResourcesManager.Instance.

                    //if()

                    return;
                }
            }
        }
        #endregion

        #region Resource

        public List<FileInfo> GetResourcesToSave()
        {
            var fileInfos = new List<FileInfo>();

            string appRoot = Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string resourcesfullPath = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);

            foreach (ResourceInformation resource in resources.Values)
            {
                fileInfos.AddRange(resource.formatPaths.Values.Select(str => new FileInfo(inetum.unityUtils.Path.Combine(resourcesfullPath, str))));
            }

            foreach (AbstractConnector connector in ConnectorManager.Instance.connectorDictionary.Values)
                if (connector is ILocalResources i)
                    fileInfos.AddRange(i.GetResourcesToSave());

            return fileInfos;
        }

        public void AddResource(ResourceInformation info)
        {
            if (resources.ContainsKey(info.filePath))
            {
                resources[info.filePath].Integrate(info);

                return;
            }

            resources.Add(info.filePath, info);

            PlayAPI.OnResourceAdded(info);
        }

        /// <summary>
        /// Removes the resource without deleting the files.
        /// </summary>
        /// <param name="info"></param>
        public void RemoveResource(ResourceInformation info)
        {
            if (resources.ContainsKey(info.filePath))
            {
                if (resources[info.filePath].NeedDeleteDiff)
                    TwinMemoryDiff.Instance.AddToDeleteDiff(resources[info.filePath].GetDiffDelete());

                resources.Remove(info.filePath);

                PlayAPI.OnResourceDeleted(info);
            }
        }


        public void CheckResourcesWithoutDefault()
        {
            var lst = new List<ResourceInformation>();

            foreach (ResourceInformation res in resources.Values)
                if (!res.formatPaths.ContainsKey(defaultFormat))
                    lst.Add(res);

            if (lst.Count > 0)
            {
                string consoleLog = $"You have <b>{lst.Count} local resources</b> without a default format set." +
                    $"\nWhen no default format is set, there might be some problem when loading the resource on " + Application.productName + " or on any device using the default format" +
                    $" to load the environment.\nThe most common problem is that the object may appear purple, or doesn't show at all.\n\n<b>The following resources have no default format set :</b>\n";

                foreach (ResourceInformation res in lst)
                    consoleLog += $"\n{res.filePath.Substring(importedFolder.Length + 1)}";

                Console.Log(consoleLog, LOG_SEVERITY.Medium, true);
            }
        }

        #endregion

        #region Diff Utility

        public void ReplaceResourceAndRemoveUnnecessaryFiles(ResourceInformation resourceToReplace, ResourceInformation resource)
        {
            foreach (KeyValuePair<string, string> pair in resourceToReplace.formatPaths)
                if (!resource.formatPaths.ContainsValue(pair.Value))
                    File.Delete(inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, pair.Value));

            resourceToReplace.formatPaths.Clear();
            resourceToReplace.formatKeysForMemory.Clear();
            resourceToReplace.formatValuesForMemory.Clear();

            resourceToReplace.Integrate(resource);
        }

        #endregion

        #region Importing Files

        private float nextTimeCheck;
        public IEnumerator ImportFiles(List<ImportFileInfo> infos, Action onSuccess, Action onFailure)
        {
            nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

            int i = 0;
            var fileInfos = infos.Select(info => new FileInfo(info.path)).ToList();
            long totalCount = fileInfos.Select(info => info.Length).Sum();
            long doneCount = 0;

            IProgress<long> progress = new Progress<long>((count) =>
            {
                if (i < fileInfos.Count) // Fix Mystical bug of Quentin
                    PlayAPI.OnLoadingProgress($"Importing file ({fileInfos[i].Name})", (float)(count + doneCount) / totalCount * 100);
                else
                    PlayAPI.OnLoadingProgress($"Importing file", (float)(count + doneCount) / totalCount * 100);
            });

            for (i = 0; i < infos.Count; i++)
            {
                yield return ImportFile(infos[i].path, infos[i].type, infos[i].isPublic, infos[i].formatFolder, infos[i].fileDestination, progress);

                doneCount += fileInfos[i].Length;
            }

            PlayAPI.OnLoadingProgress("Done Importing Files", -1f);

            CheckResourcesWithoutDefault();

            onSuccess?.Invoke();
        }

        protected IEnumerator ImportFile(string path, ResourceInformation.RESOURCETYPE type, bool isPublic, string formatFolder, string fileDestination, IProgress<long> progress)
        {
            string pathFolder = formatFolder;
            if(formatFolder == ImporterItem.formats[0])
            {
                string ext = Path.GetExtension(path);
                if(ext == ".bundle")
                {
                    pathFolder = "standalone";
                }
            }
            string p = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, (isPublic) ? UMI3DServer.publicDataPath : UMI3DServer.privateDataPath, pathFolder, importedFolder, fileDestination);
            string name = GetName(path);

            string file = inetum.unityUtils.Path.Combine((isPublic) ? UMI3DServer.publicDataPath : UMI3DServer.privateDataPath, pathFolder, importedFolder, fileDestination, name);

            int i = 1;
            string nameSave = Path.GetFileNameWithoutExtension(name);
            while (resources.ContainsKey(file) || File.Exists(p + name))
            {
                name = nameSave + "(" + i + ")" + Path.GetExtension(name);
                file = inetum.unityUtils.Path.Combine((isPublic) ? UMI3DServer.publicDataPath : UMI3DServer.privateDataPath, pathFolder, importedFolder, fileDestination, name);

                i++;
            }

            Directory.CreateDirectory(p);

            yield return CopyFile(path, p + name, progress);

            var formats = new Dictionary<string, string>
            {
                { formatFolder, file }
            };

            string fileWithoutFormat = inetum.unityUtils.Path.Combine(importedFolder, fileDestination, name);

            var info = new ResourceInformation(name, fileWithoutFormat, type, fileWithoutFormat, formats);

            AddResource(info);

            foreach(var lib in assetLibraries)
            {
                lib.version = DateTime.Now.ToString("yyMMdd");
            }

            //if(Path.GetExtension(name.ToLower()).Contains("bundle"))
            //{
            //    ImportedAssetBundleLibrary.version = DateTime.Now.ToString("yyMMdd");
            //    ImportedAssetBundleLibrary.id = GenerateLibraryId();
            //}
            //else
            //{
            //    ImportedAssetOtherResourceLibrary.version = DateTime.Now.ToString("yyMMdd");
            //    ImportedAssetOtherResourceLibrary.id = GenerateLibraryId();
            //}
            
        }

        #endregion

        #region Importing Files Utility

        /// <summary>
        /// Return the name of the copied file. Changes the extension when we convert the file before copying it.
        /// </summary>
        /// <param name="path">Path of the file before copy.</param>
        /// <returns>The name + extension of the copied file.</returns>
        private string GetName(string path)
        {
            string nameWithoutExtension = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path).ToLower();

            if (extension.CompareTo(".fbx") == 0)
                extension = ".glb";

            return nameWithoutExtension + extension;
        }

        /// <summary>
        /// Copy a file from path to target. Takes care of the converting.
        /// </summary>
        /// <param name="path">Path to copy.</param>
        /// <param name="target">Path target to copy to.</param>
        private IEnumerator CopyFile(string path, string target, IProgress<long> progress)
        {
            string extPath = Path.GetExtension(path);
            string extTarget = Path.GetExtension(target);

            if ((extPath.CompareTo(".fbx") == 0) && ((extTarget.CompareTo(".gltf") == 0) || (extTarget.CompareTo(".glb") == 0)))
            {
                bool isGlb = (extTarget.CompareTo(".glb") == 0);
                yield return TwinPlayer.ExecuteCommand("\"" + inetum.unityUtils.Path.Combine(Application.dataPath, "..", TwinPlayer.stdAssetPath, TwinPlayer.stdAssetConverterPath, "ConverterFBXToGLTF", "FBX2glTF-windows-x64.exe") + "\"", ((isGlb) ? "--binary " : "") + "--input \"" + path + "\" --output \"" + target + "\" --embed");
            }
            else
            {
                yield return TwinPlayer.Instance.CopyFile(path, target, false, progress, null, null, nextTimeCheck);

                nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);
            }
        }

        #endregion

        #region Removing Files

        public void RemoveFile(ResourceInformation resource)
        {
            if (resources.ContainsKey(resource.filePath))
            {
                string path;

                foreach (string key in resource.formatPaths.Keys)
                {
                    path = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, resource.formatPaths[key]);

                    File.Delete(path);

                    //Clean Cache
                    try
                    {
                        umi3d.cdk.UMI3DResourcesManager.ClearCache(inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, resource.formatPaths[key]));
                    }
                    catch { }
                }

                RemoveResource(resource);
            }
        }

        #endregion

        #region Load Utility

        public void LoadResource(Transform parent, ResourceInformation information, Action<AbstractAsset> onSuccess, Action<AbstractAsset> onError, int id = -1)
        {
            if (information.type == ResourceInformation.RESOURCETYPE.Product)
            {
                string extension = Path.GetExtension(information.filePath);
                foreach (ILocalLoader connector in loaders)
                    if (connector.CanLoadExtension(extension))
                    {
                        StartCoroutine(((IPlmConnector)connector).LoadProduct(parent, information.ToProductInformation((IPlmConnector)connector), onSuccess, onError, id));
                        return;
                    }

                Console.Log("Couldn't find any loader able to load the extension : <b>" + extension + "</b>", LOG_SEVERITY.Medium);
            }
            else if (information.type == ResourceInformation.RESOURCETYPE.TwinAsset)
            {
                string extension = Path.GetExtension(information.filePath);
                foreach (ILocalLoader connector in loaders)
                    if (connector.CanLoadExtension(extension))
                    {
                        StartCoroutine(((IAssetConnector)connector).LoadAsset(parent, information.ToAssetInformation((IAssetConnector)connector), onSuccess, onError, id));
                        return;
                    }

                Console.Log("Couldn't find any loader able to load the extension : <b>" + extension + "</b>", LOG_SEVERITY.Medium);
            }
            else
                Console.Log("The Resource is not a Product nor a TwinAsset, and cannot be loaded.", LOG_SEVERITY.Medium);
        }

        public bool CanLoadExtension(string extension)
        {
            foreach (ILocalLoader connector in loaders)
                if (connector.CanLoadExtension(extension))
                    return true;

            if (extension.CompareTo(".fbx") == 0)
                return true;
            return false;
        }

        #endregion
    }
}