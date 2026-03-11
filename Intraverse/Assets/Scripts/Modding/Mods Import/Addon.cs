using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using umi3d.common;
using umi3d.edk;
using UnityEngine;
using UnityEngine.UIElements;
using Console = DigitalTwinMaker.Console;

namespace Dreamtime.Modding.Import
{
    [ConnectorCreateField(typeof(Addon))]
    public class AddonInspector : ConnectorCreateFieldInspector
    {
        private VisualElement fields;

        public AddonInspector()
        {
        }

        public override void Clear()
        {
            base.Clear();
            this.fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith1StringField").CloneTree();
        }

        public override (bool, IConnectorCreationInfo) GetInfo(out string error)
        {
            if (this.fields != null)
            {
                string field = this.fields.Q<TextField>("FieldOneInput")?.value;
                if (string.IsNullOrEmpty(field))
                {
                    error = "Path should not be Null nor Empty";
                    return (false, null);
                }

                error = "Ok";
                return (true, new AddonCreatorInfo(field));
            }

            error = "Visual Element should have been set";
            return (false, null);
        }

        public override VisualElement GetInspector()
        {
            if (this.fields == null)
                this.fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith1StringField").CloneTree();
            Label name = this.fields.Q<Label>("FieldOneName");
            name.text = "Local Path";
            return this.fields;
        }
    }

    public class AddonCreatorInfo : IConnectorCreationInfo
    {
        public AddonCreatorInfo()
        { }

        public AddonCreatorInfo(string path)
        {
            this.path = path;
        }

        public string path = string.Empty;
    }

    [Connector("Addon", hideInCreationMenu: true)]
    public class Addon : AbstractConnector, IPlmConnector, IAssetComponentConnector
    {
        public Dreamtime.Modding.Addon addonInfo;
        private bool loaded = false;
        private bool loading = false;
        private bool Unloaded = false;
        private bool fileDownloadedAndInited = false;

        public List<string> dlls;
        public List<Assembly> assemblies;
        public List<(IntPtr, string)> dllDependencies = new();

        public List<string> bundles;
        public Dictionary<string, AssetBundle> loadedBundles;

        public List<Mod> mods;
        public List<AssetInformation> modAssets;
        public List<ProductInformation> modProducts;
        public List<AssetComponentInformation> compAssets;
        private List<ComponentMod> modComponents;

        public string baseDataPath = "";
        public string localPath => this.AddonCreatorInfo?.path;
        public long size = 0;
        private readonly Dictionary<string, Resources> ResourcesMap;
        private HashSet<Intraverse.Addons.IAddonStartUp> startUps = new();

        public override string GetName()
        {
            return this.addonInfo?.addonName;
        }

        public Addon(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
        {
            this.addonInfo = null;
            this.dlls = new List<string>();
            this.assemblies = new List<Assembly>();
            this.bundles = new List<string>();
            this.loadedBundles = new Dictionary<string, AssetBundle>();
            this.mods = new List<Mod>();
            this.modAssets = new List<AssetInformation>();
            this.modProducts = new List<ProductInformation>();
            this.compAssets = new List<AssetComponentInformation>();
            this.modComponents = new List<ComponentMod>();
            this.ResourcesMap = new Dictionary<string, Resources>();

            this.subscriptions = new List<AbstractSubscription>();
            ConnectorManager.StartCoroutine(
                AddonImporter.DownloadFileAndInit(this.AddonCreatorInfo.path,
                this,
                () => this.fileDownloadedAndInited = true,
                null));
        }

        public void Init()
        {
            IEnumerable<Type> startupsTypes = this.assemblies.SelectMany(a =>
            {
                try
                {
                    return a.GetTypes();
                }
                catch
                {
                    return Enumerable.Empty<Type>();
                }
            })
            .Where(t =>
            {
                return typeof(Intraverse.Addons.IAddonStartUp).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract;
            });

            HashSet<Intraverse.Addons.IAddonStartUp> startUpInstances = new();
            foreach (Type type in startupsTypes)
            {
                try
                {
                    if (Activator.CreateInstance(type) is Intraverse.Addons.IAddonStartUp instance)
                    {
                        startUpInstances.Add(instance);
                        instance.Start();
                    }
                    else
                    {
                        throw new Exception($"Activator.CreateInstance returned null or an invalid type {type.FullName}");
                    }
                }
                catch (Exception e)
                {
                    Console.LogError($"Impossible to create an addon startup {type.Name}", LOG_SEVERITY.High);
                    Debug.LogException(e);
                }
            }

            this.startUps = startUpInstances;
            foreach (Intraverse.Addons.IAddonStartUp startup in this.startUps)
            {
                (Intraverse.GraphEditor.Common.GraphEditor.controller as IInternalGraphEditorController).GraphUpdater.AddConversionFromModule(startup);
                (TwinPlayer.Instance as IComponentManager).AddComponentConversionModule(startup);
            }
        }

        public AddonCreatorInfo AddonCreatorInfo => this.info as AddonCreatorInfo;

        public override List<AbstractSubscription> subscriptions { get; set; }

        public static Addon GetAddon(string id)
        {
            return Dreamtime.Modding.Import.AddonImporter.GetAddon(id);
        }

        private void ComputeMods()
        {
            _ = new List<AssetComponentMod>();
            foreach (Mod mod in this.mods)
            {
                switch (mod)
                {
                    case ComponentMod component:
                        {
                            this.modComponents.Add(component);
                            var ui = new DigitalTwinMaker.ComponentInspector.ComponentInspectorManager.ComponentsUI
                            {
                                componentUIName = component.modId
                            };
                            PlayAPI.componentInspectorMap.Add(component.modId, component.InspectorClass);
                            foreach (KeyValuePair<string, AssetBundle> kbundle in this.loadedBundles)
                            {
                                AssetBundle bundle = kbundle.Value;
                                if (bundle.Contains(component.iconBundle.assetName))
                                {
                                    UnityEngine.Object obj = bundle.LoadAsset(component.iconBundle.assetName);
                                    if (obj is Texture2D Cicon)
                                        ui.componentIcon = Cicon;
                                }

                                if (bundle.Contains(component.inspectorBundle.assetName))
                                {
                                    UnityEngine.Object obj = bundle.LoadAsset(component.inspectorBundle.assetName);
                                    if (obj is VisualTreeAsset treeAsset)
                                        ui.inspectorUI = treeAsset;
                                }
                            }

                            DigitalTwinMaker.ComponentInspector.ComponentInspectorManager.Instance.AddonComponentsUI.Add(ui);
                            continue;
                        }

                    case ConnectorMod _:
                        continue;
                    case ResourcesMod resourcesMod:
                        this.ResourcesMap[resourcesMod.modId] = new Resources(this, resourcesMod);
                        continue;
                }

                Texture2D icon = null;
                if (mod is AbstractAssetMod aMod)
                {
                    foreach (KeyValuePair<string, AssetBundle> kbundle in this.loadedBundles)
                    {
                        AssetBundle bundle = kbundle.Value;
                        if (bundle.Contains(aMod.iconBundle.assetName))
                        {
                            UnityEngine.Object obj = bundle.LoadAsset(aMod.iconBundle.assetName);
                            if (obj is Texture2D texture)
                            {
                                icon = texture;
                                break;
                            }
                        }
                    }
                }

                if (mod is GenericAssetMod genericAsset)
                {
                    if (genericAsset.isAssembly)
                    {
                        this.modProducts.Add(new ModProduct(this, mod, icon));
                    }
                    else
                    {
                        this.modAssets.Add(new ModAsset(this, mod, icon));
                    }
                }
                else if (mod is AssetComponentMod comp)
                    this.compAssets.Add(new ComponentModAsset(this, comp));
            }

            try
            {
                PullGenericComponents();
            }
            catch (ReflectionTypeLoadException ex)
            {
                PlayAPI.Log("Impossible to list all the components available in the project. This may be due to an addon that is not compatible with the current version of the Sketcher.",
                    LOG_SEVERITY.High, true);
                Debug.LogException(ex);
            }
            catch (Exception ex)
            {
                PlayAPI.Log("Impossible to list all the components available in the project.", LOG_SEVERITY.High, true);
                Debug.LogException(ex);
            }
        }

        private void PullGenericComponents()
        {
            IEnumerable<Type> componentTypes = this.assemblies.Where(x => x != null).SelectMany(a => a.GetTypes()).Where(IsGenericComponent);

            foreach (Type componentType in componentTypes)
            {
                ComponentMod componentMod = new() { addonId = this.addonInfo.addonId, modId = componentType.FullName };
                AssetComponentMod assetMod = new()
                {
                    addonId = this.addonInfo.addonId,
                    modId = componentMod.modId,
                    configuredComponent = componentMod.modId,
                    componentReadOnly = string.Empty,
                    assetLabel = string.Empty,
                    assetDescription = string.Empty,
                    assetPath = string.Empty,
                };

                foreach (Attribute attribute in componentType.GetCustomAttributes(true))
                {
                    switch (attribute)
                    {
                        case ComponentLabel labelAttribute:
                            assetMod.assetLabel = labelAttribute.Label;
                            componentMod.modName = componentType.Name;
                            assetMod.modName = componentMod.modName + ".Asset";
                            break;
                        case AssetPathAttribute pathAttribute:
                            assetMod.assetPath = pathAttribute.Path;
                            break;
                        case ComponentIconAttribute iconAttribute:
                            LoadIcon(componentType.FullName, iconAttribute.IconKey);
                            break;
                    }
                }

                this.modComponents.Add(componentMod);
                this.compAssets.Add(new ComponentModAsset(this, assetMod));
            }
        }

        private void LoadIcon(string componentFullName, string iconKey)
        {
            Texture2D icon = GetResource(iconKey) as Texture2D;

            if (!icon)
                Console.Log($"Impossible to load icon {iconKey} for component {componentFullName}", LOG_SEVERITY.Medium);
            else
            {
                // should not be done like this but kept for now as it as done like this in this class
                DigitalTwinMaker.ComponentInspector.ComponentInspectorManager.Instance.AddonComponentsUI.Add(new()
                {
                    componentIcon = icon,
                    componentUIName = componentFullName,
                    inspectorUI = null
                });
            }
        }

        private static bool IsGenericComponent(Type type)
        {
            if (!typeof(AbstractGenericComponent).IsAssignableFrom(type))
                return false;

            if (type.IsAbstract)
                return false;

            foreach (Attribute attribute in type.GetCustomAttributes(true))
            {
                if (attribute is HiddenComponent hiddenAttribute && hiddenAttribute.HideAddToAsset)
                    return false;
            }

            return true;
        }

        public class Resources
        {
            private class bundleObject
            {
                private readonly BundleAssetPath path;
                private readonly AssetBundle bundle;

                public bundleObject(Addon addon, BundleAssetPath path)
                {
                    this.path = path;
                    foreach (KeyValuePair<string, AssetBundle> kbundle in addon.loadedBundles)
                    {
                        AssetBundle bundle = kbundle.Value;
                        if (bundle.Contains(path.assetName))
                        {
                            this.bundle = bundle;
                            break;
                        }
                    }

                    if (this.bundle == null)
                        DigitalTwinMaker.Console.Log($"No bundle For {path.assetName}", LOG_SEVERITY.Medium);
                }

                public UnityEngine.Object LoadObject()
                {
                    if (this.bundle != null)
                        return this.bundle.LoadAsset(this.path.assetName);
                    DigitalTwinMaker.Console.Log($"No bundle For {this.path.assetName}", LOG_SEVERITY.High);
                    return null;
                }
            }

            private readonly Dictionary<string, bundleObject> map;
            public Addon addon { get; }

            public Resources(Addon addon, ResourcesMod mod)
            {
                this.addon = addon;
                this.map = new Dictionary<string, bundleObject>();
                mod.Resources.ForEach(r => this.map[r.id] = new bundleObject(addon, r.resource));
            }

            public UnityEngine.Object this[string index] => this.map[index].LoadObject();

            public bool Contains(string index)
            {
                return this.map.ContainsKey(index);
            }
        }

        /// <summary>
        /// Get a Resources with the ResourcesMod id;
        /// </summary>
        /// <param name="modId"></param>
        /// <returns></returns>
        public Resources GetResources(string modId)
        {
            if (this.ResourcesMap.ContainsKey(modId))
            {
                return this.ResourcesMap[modId];
            }

            return null;
        }

        /// <summary>
        /// Get an Object in a ResourcesMod with the ResourcesMod id and the Resource Id;
        /// </summary>
        /// <param name="modId"></param>
        /// <param name="resourceId"></param>
        /// <returns></returns>
        public UnityEngine.Object GetResource(string modId, string resourceId)
        {
            Resources r = GetResources(modId);
            if (r?.Contains(resourceId) ?? false)
                return r[resourceId];
            return null;
        }

        /// <summary>
        /// Return The first Resource with a matching id;
        /// </summary>
        /// <param name="resourceId"></param>
        /// <returns></returns>
        public UnityEngine.Object GetResource(string resourceId)
        {
            return this.ResourcesMap.Values.FirstOrDefault(r => r.Contains(resourceId))?[resourceId];
        }

        #region Connector

        private struct UMI3DNodeProperties
        {
            public bool hasCollider;

            public ColliderType colliderType;

            public bool partOfNavmesh;

            public bool traversable;
        }

        public IEnumerator GetAssets(Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
        {
            if (!this.loaded && !this.loading)
            {
                PlayAPI.OnLoadStarted("Addon.GetAssets");

                this.loading = true;

                while (!this.fileDownloadedAndInited)
                    yield return null;

                yield return AddonImporter.Import(this.AddonCreatorInfo.path, this);

                PlayAPI.OnLoadingProgress("Load assets from " + GetName(), 50);

                AddonImporter.Load(this, () =>
                {
                    ComputeMods();

                    this.loaded = true;
                    this.loading = false;

                    PlayAPI.OnLoadFinished("Addon.GetAssets");

                    onSuccess.Invoke(this.modAssets);

                    PlayAPI.OnAddonAdded(this);

                }, (s) =>
                {
                    Debug.LogWarning("Failed to GetAssets on Addon : " + s);
                    PlayAPI.OnLoadFinished("Addon.GetAssets");

                    this.loaded = true;
                    this.loading = false;
                    onError.Invoke(WebRequestError.FailedToAnalyze);
                });
            }
            else
            {
                while (this.loading)
                    yield return null;

                onSuccess.Invoke(this.modAssets);
            }

            yield break;
        }

        public IEnumerator GetComponents(Action<List<AssetComponentInformation>> onSuccess, Action<WebRequestError> onError)
        {
            if (!this.loaded && !this.loading)
            {
                PlayAPI.OnLoadStarted("Addon.GetComponents");

                this.loading = true;

                while (!this.fileDownloadedAndInited)
                    yield return null;

                yield return AddonImporter.Import(this.AddonCreatorInfo.path, this);

                PlayAPI.OnLoadingProgress("Load components from " + GetName(), 50);

                AddonImporter.Load(this, () =>
                {
                    ComputeMods();

                    this.loaded = true;
                    this.loading = false;
                    PlayAPI.OnLoadFinished("Addon.GetComponents");

                    onSuccess.Invoke(this.compAssets);
                    PlayAPI.OnAddonAdded(this);
                }, (s) =>
                {
                    PlayAPI.OnLoadFinished("Addon.GetComponents");
                    this.loaded = true;
                    this.loading = false;
                    onError.Invoke(WebRequestError.FailedToAnalyze);
                });
            }
            else
            {
                while (this.loading)
                    yield return null;

                onSuccess.Invoke(this.compAssets);
            }
        }

        public IEnumerator LoadAsset(Transform parent, AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, int id = -1)
        {
            if (information is ModAsset mod)
            {
                switch (mod.info)
                {
                    case GenericAssetMod assetMod:
                        BundleAssetPath bundlePath = assetMod.previewBundlePath;
                        TwinAsset twinAsset = null;

                        foreach (KeyValuePair<string, AssetBundle> kbundle in this.loadedBundles)
                        {
                            AssetBundle bundle = kbundle.Value;
                            this.objectDefaultProperties.TryGetValue(bundle.name, out BundleObjectProperties bundleObjectProperties);

                            if (bundle.Contains(assetMod.bundle.assetName))
                            {
                                UnityEngine.Object obj = bundle.LoadAsset(assetMod.bundle.assetName, typeof(GameObject));
                                if (obj is GameObject g)
                                {
                                    var asset = GameObject.Instantiate(g, parent);
                                    string rootAssetName = g.name;
                                    bool hasDefaultProperties = bundleObjectProperties?.assetProperties.ContainsKey(rootAssetName) ?? false;

                                    twinAsset = AbstractAsset.CreateOn<TwinAsset>(asset, parent, id, assetMod.bundle.assetName);
                                    if (hasDefaultProperties)
                                        ApplyUMI3DNodeProperties(twinAsset, bundleObjectProperties.GetProperties(rootAssetName));

                                    twinAsset.Connector = this;
                                    twinAsset.assetInformation = information;

                                    DigitalTwinMaker.AbstractAssetPrefab assetPrefab = asset.GetComponent<DigitalTwinMaker.AbstractAssetPrefab>();
                                    if (assetPrefab != null)
                                    {
                                        assetPrefab.GenerateComponents(twinAsset);
                                    }

                                    onAssetLoaded?.Invoke(twinAsset.GetComponent<TwinAsset>());
                                    yield break;
                                }
                            }
                        }

                        onLoadFailed?.Invoke(twinAsset);
                        yield break;

                    case ComponentMod component:

                    case AssetComponentMod assetComponent:
                    case MaterialMod material:
                    default:
                        onLoadFailed?.Invoke(null);
                        throw new NotImplementedException();
                }
            }
            else
                onLoadFailed?.Invoke(null);
            yield break;
        }

        public override void OnSubscription(AbstractSubscription subscription)
        {
            throw new NotImplementedException();
        }

        public override void OnUnsubscription(AbstractSubscription subscription)
        {
            throw new NotImplementedException();
        }

        #region Plm connector

        public IEnumerator GetProducts(Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
        {
            if (!this.loaded && !this.loading)
            {
                PlayAPI.OnLoadStarted("Addon.GetProducts");

                this.loading = true;

                if (!this.fileDownloadedAndInited)
                    yield return null;

                yield return AddonImporter.Import(this.AddonCreatorInfo.path, this);

                PlayAPI.OnLoadingProgress("Load components from " + GetName(), 50);

                AddonImporter.Load(this, () =>
                {
                    ComputeMods();

                    this.loaded = true;
                    this.loading = false;
                    PlayAPI.OnLoadFinished("Addon.GetProducts");

                    onSuccess.Invoke(this.modProducts);

                    PlayAPI.OnAddonAdded(this);
                }, (s) =>
                {
                    PlayAPI.OnLoadFinished("Addon.GetProducts");
                    Debug.LogWarning("Failed to GetProducts on Addon : " + s);
                    this.loaded = true;
                    this.loading = false;
                    onError.Invoke(WebRequestError.FailedToAnalyze);
                });
            }
            else
            {
                while (this.loading)
                    yield return null;

                onSuccess.Invoke(this.modProducts);
            }

            yield break;
        }

        public IEnumerator GetModels(ProductInformation information, Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
        {
            var model = new ModProduct(this, (information as ModProduct).info, null)
            {
                id = information.id + "§Model_0"
            };

            var lst = new List<ProductInformation>
            {
               model
            };

            onSuccess.Invoke(lst);

            yield return null;
        }

        public IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
        {
            if (information is ModProduct mod)
            {
                switch (mod.info)
                {
                    case GenericAssetMod assetMod:

                        BundleAssetPath bundlePath = assetMod.previewBundlePath;
                        foreach (KeyValuePair<string, AssetBundle> kbundle in this.loadedBundles)
                        {
                            AssetBundle bundle = kbundle.Value;
                            this.objectDefaultProperties.TryGetValue(bundle.name, out BundleObjectProperties bundleObjectProperties);

                            if (bundle.Contains(assetMod.bundle.assetName))
                            {
                                UnityEngine.Object obj = bundle.LoadAsset(assetMod.bundle.assetName, typeof(GameObject));
                                if (obj is GameObject g)
                                {
                                    var go = (GameObject)UnityEngine.Object.Instantiate(g, parent);

                                    string rootAssetName = g.name;
                                    bool hasDefaultProperties = bundleObjectProperties?.assetProperties.ContainsKey(rootAssetName) ?? false;

                                    GenericProduct product = AbstractAsset.CreateOn<GenericProduct>(go, parent, id, information.name);
                                    if (hasDefaultProperties)
                                    {
                                        ApplyUMI3DNodeProperties(product, bundleObjectProperties.GetProperties(rootAssetName));
                                    }

                                    product.Connector = this;
                                    product.productInformation = information;

                                    IEnumerable<Transform> childTransforms = go.GetComponentsInChildren<Transform>().Where(t => t != go.transform);

                                    foreach (Transform child in childTransforms)
                                    {
                                        bool hasUMI3DSubModel = bundleObjectProperties?.HasPropertiesFor(rootAssetName, child.name) ?? false;
                                        var part = GenericPart.CreateOn<GenericPart>(child.gameObject, child.transform.parent, id);
                                        part.Product = product;

                                        part.SetOriginPropertiesToCurrentState();

                                        part.SetCurrentStateWithoutDelete();

                                        if (hasUMI3DSubModel)
                                        {
                                            ApplyUMI3DNodeProperties(part, bundleObjectProperties.GetProperties(rootAssetName, child.name));
                                        }
                                        else if (hasDefaultProperties) // if subobjects do not have an UMI3DSubmodel we use properties from root if it exists
                                        {
                                            ApplyUMI3DNodeProperties(part, bundleObjectProperties.GetProperties(rootAssetName));
                                        }
                                    }

                                    AbstractHierarchicalAssetPrefab hierarchicalPrefab = go.GetComponent<AbstractHierarchicalAssetPrefab>();
                                    if (hierarchicalPrefab != null)
                                    {
                                        hierarchicalPrefab.GenerateComponents(product);

                                        PlayAPI.OnProductFullyLoaded(product);

                                        onProductLoaded?.Invoke(product);
                                    }
                                    else
                                    {
                                        DigitalTwinMaker.Console.Log("The developer forgot to add the MonoBehaviour <b>" + information.file + "</b> to the prefab of the same name.", LOG_SEVERITY.High);

                                        product.FailedToLoad = true;

                                        onLoadFailed?.Invoke(product);
                                    }

                                    yield break;
                                }
                            }
                        }

                        Console.Log($"Impossible to load {assetMod.bundle.assetName}, the prefab was not found in the addon bundles.", LOG_SEVERITY.High, true);
                        onLoadFailed?.Invoke(null);

                        yield break;

                    case ComponentMod component:

                    case AssetComponentMod assetComponent:
                    case MaterialMod material:
                    default:
                        onLoadFailed?.Invoke(null);
                        throw new NotImplementedException();
                }
            }
            else
                onLoadFailed?.Invoke(null);
            yield break;
        }

        public IEnumerator DownloadProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed)
        {
            throw new NotImplementedException();
        }

        public IEnumerator UpdateProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed)
        {
            throw new NotImplementedException();
        }

        public IEnumerator DeleteProduct(DownloadableProductInformation information, Action onProductDeleted, Action onDeletionFailed)
        {
            throw new NotImplementedException();
        }

        UMI3DNodeProperties ReadDefaultNodeProperties(AbstractRenderedNode node)
        {
            UMI3DNodeProperties properties = new()
            {
                colliderType = node.objectColliderType.GetValue(),
                hasCollider = node.objectHasCollider.GetValue(),
            };

            if (node is UMI3DModel m)
            {
                properties.partOfNavmesh = m.isPartOfNavmesh;
                properties.traversable = m.isTraversable;
            }
            else if (node is UMI3DSubModel s)
            {
                properties.partOfNavmesh = s.isPartOfNavmesh;
                properties.traversable = s.isTraversable;
            }

            return properties;
        }

        void ApplyUMI3DNodeProperties(AbstractAsset asset, UMI3DNodeProperties properties)
        {
            asset.SetTraversable(properties.traversable);
            asset.SetPartOfNavMesh(properties.partOfNavmesh);

            if (asset.object3D is AbstractRenderedNode node)
            {
                node.objectHasCollider.SetValue(properties.hasCollider);
                node.objectColliderType.SetValue(properties.colliderType);
            }
        }

        Dictionary<string, BundleObjectProperties> objectDefaultProperties = new();

        internal void ReadDefaultNodeProperties(string bundleName, AbstractRenderedNode node)
        {
            if (node == null)
                return;

            if (!this.objectDefaultProperties.ContainsKey(bundleName))
                this.objectDefaultProperties.Add(bundleName, new());

            BundleObjectProperties bundleProperties = this.objectDefaultProperties[bundleName];

            ObjectProperties objectProperties = new()
            {
                rootNodeName = node.name
            };

            // Must check subModels before root model
            UMI3DSubModel[] subModels = node.GetComponentsInChildren<UMI3DSubModel>();

            foreach (UMI3DSubModel sub in subModels)
            {
                objectProperties.objectProperties[sub.name] = ReadDefaultNodeProperties(sub);
            }

            if (node is UMI3DModel model)
            {
                objectProperties.objectProperties[node.name] = ReadDefaultNodeProperties(model);
            }

            bundleProperties.assetProperties[node.name] = objectProperties;
        }

        private class BundleObjectProperties
        {
            public Dictionary<string, ObjectProperties> assetProperties = new();

            public bool HasPropertiesFor(string rootObjectName)
            {
                if (!this.assetProperties.ContainsKey(rootObjectName))
                    return false;

                ObjectProperties properties = this.assetProperties[rootObjectName];

                return properties.objectProperties.ContainsKey(rootObjectName);
            }

            public UMI3DNodeProperties GetProperties(string rootObjectName)
            {
                if (!HasPropertiesFor(rootObjectName))
                    return default;

                return this.assetProperties[rootObjectName].objectProperties[rootObjectName];
            }

            public bool HasPropertiesFor(string rootObjectName, string childObjectName)
            {
                if (!this.assetProperties.ContainsKey(rootObjectName))
                    return false;

                ObjectProperties properties = this.assetProperties[rootObjectName];

                return properties.objectProperties.ContainsKey(childObjectName);
            }

            public UMI3DNodeProperties GetProperties(string rootObjectName, string childObjectName)
            {
                if (!HasPropertiesFor(rootObjectName, childObjectName))
                    return default;

                return this.assetProperties[rootObjectName].objectProperties[childObjectName];
            }
        }

        private class ObjectProperties
        {
            public string rootNodeName;

            public Dictionary<string, UMI3DNodeProperties> objectProperties = new();
        }

        #endregion

        #endregion

        public override void OnDelete()
        {
            foreach (Intraverse.Addons.IAddonStartUp startup in this.startUps)
            {
                try
                {
                    startup.Clean();
                }
                catch (Exception e)
                {
                    Console.LogError($"Impossible to clean addon {GetName()} : " + e.Message, LOG_SEVERITY.High);
                    Debug.LogException(e);
                }
            }

            foreach (Intraverse.Addons.IAddonStartUp startup in this.startUps)
            {
                (Intraverse.GraphEditor.Common.GraphEditor.controller as IInternalGraphEditorController).GraphUpdater.RemoveConversionFromModule(startup);
                (TwinPlayer.Instance as IComponentManager).RemoveComponentConversionModule(startup);
            }

            this.startUps.Clear();

            base.OnDelete();

            Unload();
        }

        public void Unload()
        {
            if (this.loaded && !this.Unloaded)
            {
                this.loadedBundles.Values.ToList().ForEach(b => b.Unload(true));
                this.Unloaded = true;

                // Free all dll dependencies loaded
                foreach ((IntPtr, string) pDll in this.dllDependencies)
                {
                    try
                    {
                        bool res = NativeMethods.FreeLibrary(pDll.Item1);
                        Debug.Log("Lib unloaded : " + pDll.Item2 + " ? " + res);
                    }
                    catch
                    {
                        Console.LogError("Impossible unload dll.", LOG_SEVERITY.High);
                    }
                }

                //
                try
                {
                    AddonImporter.Clear(this);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    Debug.LogError("Impossible to clear addon files " + e.Message);
                }
            }
        }

        public override TwinMemoryDiffModification CurrentState => (this.fileDownloadedAndInited) ? base.CurrentState : new TwinMemoryDiffModification() { Type = DiffType.Connector };

        public override TwinMemoryDiffModification GetDiffSave()
        {
            if (this.fileDownloadedAndInited)
                return base.GetDiffSave();
            else
                return null;
        }

        public bool IsComponentFromAddon(AbstractComponent component)
        {
            return this.modComponents.Find(mod => mod.modId == component.GetType().ToString()) != null;
        }
    }
}