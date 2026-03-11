using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using umi3d.cdk;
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
            if (newName != this.name)
            {
                this.name = newName;

                PlayAPI.OnResourceModified(this);
            }
        }

        public void ChangeType(RESOURCETYPE newType)
        {
            if (newType != this.type)
            {
                this.type = newType;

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
                    if (!this.formatPaths.ContainsKey(key))
                    {
                        modified = true;
                        this.formatPaths.Add(key, info.formatPaths[key]);
                    }
                }

                if (modified)
                    PlayAPI.OnResourceModified(this);
            }
        }

        public void SetupMemory()
        {
            if (this.formatKeysForMemory != null)
                this.formatKeysForMemory.Clear();
            else
                this.formatKeysForMemory = new List<string>();

            if (this.formatValuesForMemory != null)
                this.formatValuesForMemory.Clear();
            else
                this.formatValuesForMemory = new List<string>();

            foreach (KeyValuePair<string, string> pair in this.formatPaths)
            {
                this.formatKeysForMemory.Add(pair.Key);
                this.formatValuesForMemory.Add(pair.Value);
            }
        }

        public void SetupFromMemory()
        {
            this.formatPaths = new Dictionary<string, string>();

            if (this.formatKeysForMemory != null && this.formatValuesForMemory != null && this.formatKeysForMemory.Count == this.formatValuesForMemory.Count)
            {
                for (int i = 0; i < this.formatKeysForMemory.Count; i++)
                {
                    //Old save may have .umi3dpose in default folder.
                    //They are now in /other which is not in a library
                    if (
                        (this.type == RESOURCETYPE.Hidden && this.formatKeysForMemory[i] == LocalLibrary.defaultFormat && this.formatValuesForMemory[i].EndsWith(".umi3dpose"))
                        || (this.type == RESOURCETYPE.Pose && this.formatKeysForMemory[i] == LocalLibrary.defaultFormat)
                        )
                    {
                        string newPath = this.formatValuesForMemory[i].Replace(LocalLibrary.defaultFormat, LocalLibrary.otherFormat);
                        string oldFull = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, this.formatValuesForMemory[i]);
                        string newFull = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, newPath);

                        if (!Directory.Exists(Path.GetDirectoryName(newFull)))
                            Directory.CreateDirectory(Path.GetDirectoryName(newFull));

                        File.Move(oldFull, newFull);

                        this.formatPaths.Add(LocalLibrary.otherFormat, newPath);
                    }
                    else
                        this.formatPaths.Add(this.formatKeysForMemory[i], this.formatValuesForMemory[i]);
                }
            }
        }

        public ProductInformation ToProductInformation(IConnector connector)
        {
            return new ProductInformation(connector, this.filePath, this.name, connector.connectorId + "§" + this.filePath);
        }

        public AssetInformation ToAssetInformation(IConnector connector)
        {
            return new AssetInformation(connector, this.filePath, this.name, connector.connectorId + "§" + this.filePath);
        }

        #region Diff

        [Newtonsoft.Json.JsonIgnore]
        public TwinMemoryDiffModification currentState = null;

        [Newtonsoft.Json.JsonIgnore]
        public TwinMemoryDiffModification CurrentState => this.currentState;

        [Newtonsoft.Json.JsonIgnore]
        public bool needDeleteDiff = false;

        [Newtonsoft.Json.JsonIgnore]
        public bool NeedDeleteDiff { get => this.needDeleteDiff; set => this.needDeleteDiff = value; }

        public virtual TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                UnityEngine.Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new TwinMemoryDiffModification { Type = DiffType.Resource };
            int diffs = 0;

            diffJson.SetField("resourceId", this.id);

            if (this.currentState.GetField<string>("name") != this.name && ++diffs >= 0)
                diffJson.SetField("name", this.name);

            if (this.currentState.GetField<string>("resourceType") != this.type.ToString() && ++diffs >= 0)
                diffJson.SetField("resourceType", this.type.ToString());

            var keys = new List<string>();
            var values = new List<string>();

            foreach (string str in this.currentState.GetField<List<string>>("formatKeys"))
                keys.Add(str);

            foreach (string str in this.currentState.GetField<List<string>>("formatValues"))
                values.Add(str);

            if (keys.Count != this.formatPaths.Count && ++diffs >= 0)
            {
                var formatKeys = new List<string>();
                var formatValues = new List<string>();

                foreach (KeyValuePair<string, string> pair in this.formatPaths)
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

                diffJson.SetField("addedFormatKeys", formatKeys);
                diffJson.SetField("addedFormatValues", formatValues);
            }

            return (diffs > 0) ? diffJson : null;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff)
            {
                deleteJson = new TwinMemoryDiffModification() { Type = DiffType.Resource };
                deleteJson.SetField("resourceId", this.id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("name"))
                Rename(diff.GetField<string>("name"));

            if (diff.HasField("resourceType"))
            {
                ChangeType(diff.GetField<RESOURCETYPE>("resourceType"));
            }

            if (diff.HasField("addedFormatKeys") && diff.HasField("addedFormatValues"))
            {
                var keys = new List<string>();
                var values = new List<string>();

                foreach (string str in diff.GetField<List<string>>("addedFormatKeys"))
                    keys.Add(str);

                foreach (string str in diff.GetField<List<string>>("addedFormatValues"))
                    values.Add(str);

                if (keys.Count != values.Count)
                    UnityEngine.Debug.LogError("Shouldn't pass by here. We have " + keys.Count + " keys and " + values.Count + " values for a Resource diff.");

                for (int i = 0; i < Mathf.Min(keys.Count, values.Count); i++)
                    this.formatPaths.Add(keys[i], values[i]);

                PlayAPI.OnResourceModified(this);
            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification() { Type = DiffType.Resource };

            this.currentState.SetField("name", this.name);
            this.currentState.SetField("resourceType", this.type.ToString());

            var formatKeys = new List<string>();
            var formatValues = new List<string>();

            SetupMemory();

            foreach (string str in this.formatKeysForMemory)
                formatKeys.Add(str);

            foreach (string str in this.formatValuesForMemory)
                formatValues.Add(str);

            this.currentState.SetField("formatKeys", formatKeys);
            this.currentState.SetField("formatValues", formatValues);

            this.needDeleteDiff = true;
        }

        #endregion

        public async Task<UMI3DResource> ToResourceAsync()
        {
            var resource = new UMI3DResource();

            List<UMI3DResourceFile> variants = new();

            bool isBundle = false;

            foreach (KeyValuePair<string, string> pair in this.formatPaths)
            {
                var variant = new UMI3DResourceFile();
                variant.format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value));
                variant.isLocalFile = true;

                variant.path = pair.Value;

                variant.extension = System.IO.Path.GetExtension(pair.Value);
                isBundle = Path.GetExtension(pair.Value) == ".bundle";

                variants.Add(variant);
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
            }

            resource.variants = variants;

            if (isBundle)
            {
                string bundlePath = await GetBundlePathAsync(resource);

                foreach (UMI3DResourceFile item in resource.variants)
                {
                    item.isInBundle = true;
                    item.pathIfInBundle = bundlePath;
                }
            }

            return resource;
        }

        public async static Task<string> GetBundlePathAsync(UMI3DResource resource)
        {
            IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(".bundle");

            if (loader is null)
                return string.Empty;

            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(resource.variants.Select(
                v =>
                {
                    FileDto dto = v.ToDto();
                    if (v.isLocalFile)
                        dto.url = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);

                    return dto;
                }
            ).ToList());

            object result = await UMI3DResourcesManager.LoadFile(0, fileToLoad, loader);

            if (result is AssetBundle bundle)
            {
                foreach (string assetPath in bundle.GetAllAssetNames())
                    return assetPath;

                foreach (string scenePath in bundle.GetAllScenePaths())
                    return scenePath;
            }

            Debug.LogError($"{nameof(ResourceInformation)}.{nameof(GetBundlePathAsync)} impossible to find bundle asset path");

            return string.Empty;
        }
    }

    public class LocalLibrary : inetum.unityUtils.SingleBehaviour<LocalLibrary>
    {
        public static readonly string importedFolder = "imported";
        public static string defaultFormat = "default";
        public static string otherFormat = "other";

        public Dictionary<string, ResourceInformation> resources = new();
        private readonly List<ILocalLoader> loaders = new();

        private string uniqueID = null;
        public string UniqueID
        {
            get
            {
                if (this.uniqueID == null)
                    this.uniqueID = GenerateUniqueId();
                return this.uniqueID;
            }
            set => this.uniqueID = value;
        }

        [Serializable]
        public class Directories
        {
            public string name;
            public List<UMI3DLocalAssetDirectory> variants = new();
        }

        [SerializeField]
        public List<Directories> importedAssetDirectories = new();
        //ajouter une autre liste avec une lib pour tout ce qui n'est pas un bundle, ajouter un variant 
        //faire un ctrf sur les UMI3DVariant pour l'ajouter
        // ajouter/sauvegarder le guid de la lib 

        public List<AssetLibrary> AssetLibraries { get; private set; } = new();
        private List<AssetLibrary> assetLibrariesToInclude = new();

        #region Reset

        public static string GenerateUniqueId()
        {
            return $"{SystemInfo.deviceUniqueIdentifier}{Guid.NewGuid().ToString("N")}";
        }

        public void ResetTwin()
        {
            this.resources.Clear();

            this.assetLibrariesToInclude.Clear();
            this.AssetLibraries.ForEach(a =>
            {
                if (a != null)
                {
                    UMI3DCollaborationEnvironment.Instance.globalLibraries.Remove(a);
                    Destroy(a);
                }
            });

            UMI3DCollaborationEnvironment.Instance.globalLibraries.RemoveAll(a => a == null);
            this.UniqueID = null;

            this.AssetLibraries.Clear();

            foreach (Directories directories in this.importedAssetDirectories)
            {
                string id = $"com.inetum.sketcher_{directories.name}";

                AssetLibrary lib = this.AssetLibraries.FirstOrDefault(i => i.libraryId == id);
                if (lib is null)
                {
                    lib = ScriptableObject.CreateInstance<AssetLibrary>();
                    lib.name = id;
                    lib.variants = directories.variants;
                    this.AssetLibraries.Add(lib);
                }

                lib.libraryId = id;
                lib.version = lib.IsNameTooLongForGuidInVersion ? DateTime.Now.ToString("yyMMddHHmm") : $"{this.UniqueID}_{DateTime.Now.ToString("yyMMddHHmm")}";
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

            this.loaders.Clear();
            this.loaders.AddRange(ConnectorManager.Instance.GetConnectors().Select((c) => c as ILocalLoader).Where((c) => c != null));
        }

        #endregion

        #region Asset Library Utility

        public void TryAddLibraryToVariant(UMI3DResourceFile variant)
        {
            foreach (AssetLibrary assetLibrary in this.AssetLibraries)
            {

                if (assetLibrary.variants.Any(v => variant.path.StartsWith(v.path) && v.formats.Contains(variant.format)))
                {
                    variant.isInLibrary = true;
                    variant.libraryKey = assetLibrary;

                    if (!this.assetLibrariesToInclude.Contains(assetLibrary))
                        this.assetLibrariesToInclude.Add(assetLibrary);
                    if (!UMI3DCollaborationEnvironment.Instance.globalLibraries.Contains(assetLibrary))
                        UMI3DCollaborationEnvironment.Instance.globalLibraries.Add(assetLibrary);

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
            string resourcesfullPath = inetum.unityUtils.systemIO.Path.Combine(appRoot, TwinPlayer.resourcesPath);

            foreach (ResourceInformation resource in this.resources.Values)
            {
                fileInfos.AddRange(resource.formatPaths.Values.Select(str => new FileInfo(inetum.unityUtils.systemIO.Path.Combine(resourcesfullPath, str))));
            }

            foreach (AbstractConnector connector in ConnectorManager.Instance.connectorDictionary.Values)
                if (connector is ILocalResources i)
                    fileInfos.AddRange(i.GetResourcesToSave());

            return fileInfos;
        }

        public void AddResource(ResourceInformation info)
        {
            if (this.resources.ContainsKey(info.filePath))
            {
                this.resources[info.filePath].Integrate(info);

                return;
            }

            this.resources.Add(info.filePath, info);

            PlayAPI.OnResourceAdded(info);
        }

        /// <summary>
        /// Removes the resource without deleting the files.
        /// </summary>
        /// <param name="info"></param>
        public void RemoveResource(ResourceInformation info)
        {
            if (this.resources.ContainsKey(info.filePath))
            {
                if (this.resources[info.filePath].NeedDeleteDiff)
                    TwinMemoryDiff.Instance.AddToDeleteDiff(this.resources[info.filePath].GetDiffDelete());

                this.resources.Remove(info.filePath);

                PlayAPI.OnResourceDeleted(info);
            }
        }

        public void CheckResourcesWithoutDefault()
        {
            var lst = new List<ResourceInformation>();

            foreach (ResourceInformation res in this.resources.Values)
                if (!res.formatPaths.ContainsKey(defaultFormat) && !res.formatPaths.ContainsKey(otherFormat))
                    lst.Add(res);

            if (lst.Count > 0)
            {
                string consoleLog = $"You have <b>{lst.Count} local resources</b> without a default format set." +
                    $"\nWhen no default format is set, there might be some problem when loading the resource on " + Application.productName + " or on any device using the default format" +
                    $" to load the environment.\nThe most common problem is that the object may appear purple, or doesn't show at all.\n\n<b>The following resources have no default format set :</b>\n";

                foreach (ResourceInformation res in lst)
                    consoleLog += $"\n{res.filePath[(importedFolder.Length + 1)..]}";

                Console.Log(consoleLog, LOG_SEVERITY.Medium, true);
            }
        }

        #endregion

        #region Diff Utility

        public void ReplaceResourceAndRemoveUnnecessaryFiles(ResourceInformation resourceToReplace, ResourceInformation resource)
        {
            foreach (KeyValuePair<string, string> pair in resourceToReplace.formatPaths)
                if (!resource.formatPaths.ContainsValue(pair.Value))
                    File.Delete(inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, pair.Value));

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
            if (infos == null)
            {
                Console.Log("Impossible to import a null list", LOG_SEVERITY.High);
                onFailure?.Invoke();
                yield break;
            }

            foreach (ImportFileInfo info in infos)
            {
                if (!File.Exists(info.path))
                {
                    Console.Log("Impossible to import files. " + info.path + " do not exist.", LOG_SEVERITY.High);
                    onFailure?.Invoke();
                    yield break;
                }
            }

            this.nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine;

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
            if (formatFolder == ImporterItem.formats[0])
            {
                string ext = Path.GetExtension(path);
                if (ext == ".bundle")
                {
                    pathFolder = "standalone";
                }
            }

            string p = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, (isPublic) ? UMI3DServer.publicDataPath : UMI3DServer.privateDataPath, pathFolder, importedFolder, fileDestination);
            string name = GetName(path);

            string file = inetum.unityUtils.systemIO.Path.Combine((isPublic) ? UMI3DServer.publicDataPath : UMI3DServer.privateDataPath, pathFolder, importedFolder, fileDestination, name);

            int i = 1;
            string nameSave = Path.GetFileNameWithoutExtension(name);
            while (this.resources.ContainsKey(file) || File.Exists(p + name))
            {
                name = nameSave + "(" + i + ")" + Path.GetExtension(name);
                file = inetum.unityUtils.systemIO.Path.Combine((isPublic) ? UMI3DServer.publicDataPath : UMI3DServer.privateDataPath, pathFolder, importedFolder, fileDestination, name);

                i++;
            }

            Directory.CreateDirectory(p);

            yield return CopyFile(path, inetum.unityUtils.systemIO.Path.Combine(p, name), progress);

            var formats = new Dictionary<string, string>
            {
                { formatFolder, file }
            };

            string fileWithoutFormat = inetum.unityUtils.systemIO.Path.Combine(importedFolder, fileDestination, name);

            var info = new ResourceInformation(name, fileWithoutFormat, type, fileWithoutFormat, formats);

            AddResource(info);

            foreach (AssetLibrary lib in this.AssetLibraries)
            {
                lib.version = lib.IsNameTooLongForGuidInVersion ? DateTime.Now.ToString("yyMMddHHmm") : $"{this.UniqueID}_{DateTime.Now.ToString("yyMMddHHmm")}";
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

        public IEnumerator UpdateResourceFile(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null)
        {
            // ===== Delete Old file
            DeleteFile(inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, pResourceInformation.formatPaths[pFormat]));

            // ===== Copy New file
            IProgress<long> progress = new Progress<long>((count) =>
            {
                PlayAPI.OnLoadingProgress($"Importing file ({pResourceInformation.name})", 0);
            });

            yield return CopyFile(pNewResourcePath, 
                inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, pResourceInformation.formatPaths[pFormat]),
                progress);

            PlayAPI.onAssetUpdated?.Invoke(pResourceInformation);

            foreach (AssetLibrary lib in this.AssetLibraries)
            {
                lib.version = DateTime.Now.ToString("yyMMdd");
            }

            pOnSuccess?.Invoke();
        }

        public async void AreResourceFileCompatible(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null, Action<string> pOnVerificationFailed = null)
        {
            if (pResourceInformation.type == ResourceInformation.RESOURCETYPE.Product)
            {
                foreach (TwinAsset item in TwinPlayer.Instance.GetAllAssets())
                {
                    var product = item as GenericProduct;
                    if (product == null)
                        continue;

                    if (product.productInformation.id != pResourceInformation.ToProductInformation(product.Connector).id)
                        return;

                    if (!await VerifyProductCompatibility(pResourceInformation, pNewResourcePath, pFormat))
                    {
                        pOnVerificationFailed?.Invoke(pResourceInformation.name + "(" + pFormat + ")");
                        return;
                    }
                }
            }

            pOnSuccess?.Invoke();
        }

        public IEnumerator AreResourceFileCompatibleFbx(ResourceInformation pResourceInformation, string pNewResourcePath, string pFormat, Action pOnSuccess = null, Action<string> pOnVerificationFailed = null)
        {
            // ===== Copy New file
            IProgress<long> progress = new Progress<long>((count) =>
            {
                PlayAPI.OnLoadingProgress($"Importing file ({pResourceInformation.name})", 0);
            });

            List<string> pathSplit = pResourceInformation.formatPaths[pFormat].Split("/").ToList();
            string path = String.Join("/", pathSplit.GetRange(0, pathSplit.Count - 1)) + "/" + Path.GetFileNameWithoutExtension(pNewResourcePath) + "_temp.glb";

            yield return CopyFile(pNewResourcePath, inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, path), progress);
            if (pResourceInformation.type == ResourceInformation.RESOURCETYPE.Product)
            {
                foreach (TwinAsset item in TwinPlayer.Instance.GetAllAssets())
                {
                    var product = item as GenericProduct;
                    if (product == null)
                        continue;

                    if (product.productInformation.id != pResourceInformation.ToProductInformation(product.Connector).id)
                        yield break;

                    Task<bool> verification = VerifyProductCompatibility(pResourceInformation, path, pFormat, true);
                    yield return verification.IsCompleted;
                    if (!verification.Result)
                    {
                        DeleteFile(inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, Path.GetFileNameWithoutExtension(pNewResourcePath) + "_temp.glb"));
                        pOnVerificationFailed?.Invoke(pResourceInformation.name + "(" + pFormat + ")");
                        yield break;
                    }
                }
            }

            DeleteFile(inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, Path.GetFileNameWithoutExtension(pNewResourcePath) + "_temp.glb"));
            pOnSuccess?.Invoke();
        }

        protected async Task<bool> VerifyProductCompatibility(ResourceInformation resourceInfo, string newResourcePath, string format, bool isNewResourceLocal = false)
        {
            // Load both old and new GameObjects
            GameObject oldObject = await GetGameObject(resourceInfo.formatPaths[format], format);
            GameObject newObject = await GetGameObject(newResourcePath, format, isNewResourceLocal);

            // Compare hierarchies
            bool isCompatible = PlayAPI.AreHierarchiesEqual(oldObject, newObject);

            // Clean up loaded objects
            DestroyIfActive(oldObject);
            DestroyIfActive(newObject);

            return isCompatible;
        }

        private void DestroyIfActive(GameObject obj)
        {
            if (obj != null && obj.activeInHierarchy)
                GameObject.Destroy(obj);
        }

        protected async Task<GameObject> GetGameObject(string path, string format, bool isLocalFile = true)
        {
            // Prepare resource file
            UMI3DResourceFile resourceFile = CreateResourceFile(path, format, isLocalFile);
            FileDto fileToLoad = resourceFile.ToDto();

            // Set URL
            fileToLoad.url = isLocalFile
                ? inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, resourceFile.path)
                : path;

            // Select loader
            string extension = fileToLoad.extension ?? Path.GetExtension(path);
            IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(extension);
            if (loader == null)
                return null;

            // Load object
            object loadedAsset = await UMI3DResourcesManager.LoadFile(0, fileToLoad, loader);

            // Try cast to GameObject
            if (loadedAsset is GameObject go)
                return GameObject.Instantiate(go);

            // Try load from bundle
            if (loadedAsset is BundleDtoLoader.BundleCacheData cache)
            {
                GameObject sceneRoot;
                sceneRoot = await TryLoadFromBundle(cache, resourceFile);
                if (sceneRoot != null)
                    return sceneRoot;
            }

            return null;
        }

        private UMI3DResourceFile CreateResourceFile(string path, string format, bool isLocalFile)
        {
            return new UMI3DResourceFile
            {
                format = TwinPlayer.GetFormat(format, Path.GetExtension(path)),
                isLocalFile = isLocalFile,
                path = path,
                extension = Path.GetExtension(path),
                metrics = new AssetMetric { resolution = 100 }
            };
        }

        private async Task<GameObject> TryLoadFromBundle(BundleDtoLoader.BundleCacheData cache, UMI3DResourceFile resourceFile)
        {
            // Try load asset
            if (cache.assets.Count > 0)
            {
                object obj = cache.assets.First().Value;
                if (obj is GameObject go)
                    return GameObject.Instantiate(go);
            }

            // Try load scene
            if (cache.scenes.Count > 0)
                return await LoadSceneBundle(cache, resourceFile);

            return null;
        }

        private async Task<GameObject> LoadSceneBundle(BundleDtoLoader.BundleCacheData bundleCacheData, UMI3DResourceFile resourceFile)
        {
            if (bundleCacheData.scenes.Count == 0)
                return null;

            (string sceneName, (GameObject rootObject, _)) = bundleCacheData.scenes.First();

            GameObject instance = GameObject.Instantiate(rootObject);

            resourceFile.isInBundle = true;
            resourceFile.pathIfInBundle = sceneName;

            // Disable all cameras in the instantiated object
            foreach (Camera cam in instance.GetComponentsInChildren<Camera>())
                cam.gameObject.SetActive(false);

            await UMI3DAsyncManager.Yield();

            return instance;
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
                yield return TwinPlayer.ExecuteCommand("\"" + inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, "..", TwinPlayer.stdAssetPath, TwinPlayer.stdAssetConverterPath, "ConverterFBXToGLTF", "FBX2glTF-windows-x64.exe") + "\"", ((isGlb) ? "--binary " : "") + "--input \"" + path + "\" --output \"" + target + "\" --embed");
            }
            else
            {
                yield return TwinPlayer.CopyFile(path, target, false, progress, null, null, this.nextTimeCheck);

                this.nextTimeCheck = Time.realtimeSinceStartup + TwinPlayer.timeStuckOnCoroutine - ((Time.realtimeSinceStartup - this.nextTimeCheck) % TwinPlayer.timeStuckOnCoroutine);
            }
        }

        #endregion

        #region Removing Files

        public void RemoveFile(ResourceInformation resource)
        {
            if (this.resources.ContainsKey(resource.filePath))
            {
                foreach (string key in resource.formatPaths.Keys)
                {
                    string path = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, resource.formatPaths[key]);

                    File.Delete(path);

                    //Clean Cache
                    try
                    {
                        umi3d.cdk.UMI3DResourcesManager.ClearCache(inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, resource.formatPaths[key]));
                    }
                    catch { }
                }

                RemoveResource(resource);
            }
        }

        public void DeleteFile(string pPath)
        {
            File.Delete(pPath);

            //Clean Cache
            try
            {
                umi3d.cdk.UMI3DResourcesManager.ClearCache(pPath);
            }
            catch { }
        }

        #endregion

        #region Load Utility

        public void LoadResource(Transform parent, ResourceInformation information, Action<AbstractAsset> onSuccess, Action<AbstractAsset> onError, int id = -1)
        {
            if (information.type == ResourceInformation.RESOURCETYPE.Product)
            {
                string extension = Path.GetExtension(information.filePath);
                foreach (ILocalLoader connector in this.loaders)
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
                foreach (ILocalLoader connector in this.loaders)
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
            foreach (ILocalLoader connector in this.loaders)
                if (connector.CanLoadExtension(extension))
                    return true;

            if (extension.CompareTo(".fbx") == 0)
                return true;
            return false;
        }

        #endregion
    }
}