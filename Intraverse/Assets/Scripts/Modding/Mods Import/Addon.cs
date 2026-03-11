using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
            fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith1StringField").CloneTree();
        }

        public override (bool, IConnectorCreationInfo) GetInfo(out string error)
        {
            if (fields != null)
            {
                string field = fields.Q<TextField>("FieldOneInput")?.value;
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
            if (fields == null)
                fields = Resources.Load<VisualTreeAsset>("ConnectorInspector/ConnectorCreatorInspectorWith1StringField").CloneTree();
            Label name = fields.Q<Label>("FieldOneName");
            name.text = "Local Path";
            return fields;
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
        public List<(IntPtr, string)> dllDependencies = new List<(IntPtr, string)>();

        public List<string> bundles;
        public Dictionary<string, AssetBundle> loadedBundles;

        public List<Mod> mods;
        public List<AssetInformation> modAssets;
        public List<ProductInformation> modProducts;
        public List<AssetComponentInformation> compAssets;
        private List<ComponentMod> modComponents;

        public string baseDataPath = "";
        public string localPath => AddonCreatorInfo?.path;
        public long size = 0;
        private readonly Dictionary<string, Resources> ResourcesMap;

        public override string GetName()
        {
            return addonInfo?.addonName;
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

            subscriptions = new List<AbstractSubscription>();
            ConnectorManager.StartCoroutine(AddonImporter.DownloadFileAndInit(AddonCreatorInfo.path, this, () => fileDownloadedAndInited = true, null));
        }

        public AddonCreatorInfo AddonCreatorInfo => info as AddonCreatorInfo;
        public override List<AbstractSubscription> subscriptions { get; set; }

        public static Addon GetAddon(string id)
        {
            return Dreamtime.Modding.Import.AddonImporter.GetAddon(id);
        }

        private void ComputeMods()
        {
            //assemblies.SelectMany(a => a.GetTypes()).ToList().ForEach(a => Debug.Log(a));
            var tmpCompModAsset = new List<AssetComponentMod>();
            foreach (Mod mod in mods)
            {
                switch (mod)
                {
                    case ComponentMod component:
                        {
                            modComponents.Add(component);
                            var ui = new DigitalTwinMaker.ComponentInspector.ComponentInspectorManager.ComponentsUI
                            {
                                componentUIName = component.modId
                            };
                            PlayAPI.ComponentInspectorMap.Add(component.modId, component.InspectorClass);
                            foreach (KeyValuePair<string, AssetBundle> kbundle in loadedBundles)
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
                        ResourcesMap[resourcesMod.modId] = new Resources(this, resourcesMod);
                        continue;
                }
                Texture2D icon = null;
                if (mod is AbstractAssetMod aMod)
                {
                    foreach (KeyValuePair<string, AssetBundle> kbundle in loadedBundles)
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
                        modProducts.Add(new ModProduct(this, mod, icon));
                    }
                    else
                    {
                        modAssets.Add(new ModAsset(this, mod, icon));
                    }
                }
                else if (mod is AssetComponentMod comp)
                    compAssets.Add(new ComponentModAsset(this, comp));
            }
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
                    if (bundle != null)
                        return bundle.LoadAsset(path.assetName);
                    DigitalTwinMaker.Console.Log($"No bundle For {path.assetName}", LOG_SEVERITY.High);
                    return null;
                }

            }

            private readonly Dictionary<string, bundleObject> map;
            public Addon addon { get; }

            public Resources(Addon addon, ResourcesMod mod)
            {
                this.addon = addon;
                map = new Dictionary<string, bundleObject>();
                mod.Resources.ForEach(r => map[r.id] = new bundleObject(addon, r.resource));
            }

            public UnityEngine.Object this[string index] => map[index].LoadObject();

            public bool Contains(string index)
            {
                return map.ContainsKey(index);
            }
        }

        /// <summary>
        /// Get a Resources with the ResourcesMod id;
        /// </summary>
        /// <param name="modId"></param>
        /// <returns></returns>
        public Resources GetResources(string modId)
        {
            if (ResourcesMap.ContainsKey(modId))
            {
                return ResourcesMap[modId];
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
            return ResourcesMap.Values.FirstOrDefault(r => r.Contains(resourceId))?[resourceId];
        }

        #region Connector

        public IEnumerator GetAssets(Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
        {
            if (!loaded && !loading)
            {
                loading = true;

                while (!fileDownloadedAndInited)
                    yield return null;

                yield return AddonImporter.Import(AddonCreatorInfo.path, this);

                AddonImporter.Load(this, () =>
                {
                    ComputeMods();

                    loaded = true;
                    loading = false;

                    onSuccess.Invoke(modAssets);

                    PlayAPI.OnAddonAdded(this);
                }, (s) => { Debug.LogWarning("Failed to GetAssets on Addon : " + s); loaded = true; loading = false; onError.Invoke(WebRequestError.FailedToAnalyze); });
            }
            else
            {
                while (loading)
                    yield return null;

                onSuccess.Invoke(modAssets);
            }

            yield break;
        }

        public IEnumerator GetComponents(Action<List<AssetComponentInformation>> onSuccess, Action<WebRequestError> onError)
        {
            if (!loaded && !loading)
            {
                loading = true;

                while (!fileDownloadedAndInited)
                    yield return null;

                yield return AddonImporter.Import(AddonCreatorInfo.path, this);

                AddonImporter.Load(this, () =>
                {
                    ComputeMods();

                    loaded = true;
                    loading = false;

                    onSuccess.Invoke(compAssets);
                    PlayAPI.OnAddonAdded(this);
                }, (s) => { loaded = true; loading = false; onError.Invoke(WebRequestError.FailedToAnalyze); });
            }
            else
            {
                while (loading)
                    yield return null;

                onSuccess.Invoke(compAssets);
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
                        foreach (KeyValuePair<string, AssetBundle> kbundle in loadedBundles)
                        {
                            AssetBundle bundle = kbundle.Value;
                            if (bundle.Contains(assetMod.bundle.assetName))
                            {
                                UnityEngine.Object obj = bundle.LoadAsset(assetMod.bundle.assetName);
                                if (obj is GameObject g)
                                {
                                    var asset = GameObject.Instantiate(g, parent);
                                    twinAsset = AbstractAsset.CreateOn<TwinAsset>(asset, parent, id, assetMod.bundle.assetName);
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
            if (!loaded && !loading)
            {
                loading = true;

                if (!fileDownloadedAndInited)
                    yield return null;

                yield return AddonImporter.Import(AddonCreatorInfo.path, this);

                AddonImporter.Load(this, () =>
                {
                    ComputeMods();

                    loaded = true;
                    loading = false;

                    onSuccess.Invoke(modProducts);

                    PlayAPI.OnAddonAdded(this);
                }, (s) => { Debug.LogWarning("Failed to GetProducts on Addon : " + s); loaded = true; loading = false; onError.Invoke(WebRequestError.FailedToAnalyze); });
            }
            else
            {
                while (loading)
                    yield return null;

                onSuccess.Invoke(modProducts);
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
                        foreach (KeyValuePair<string, AssetBundle> kbundle in loadedBundles)
                        {
                            AssetBundle bundle = kbundle.Value;


                            if (bundle.Contains(assetMod.bundle.assetName))
                            {
                                UnityEngine.Object obj = bundle.LoadAsset(assetMod.bundle.assetName);
                                if (obj is GameObject g)
                                {
                                    var go = (GameObject)UnityEngine.Object.Instantiate(g, parent);
                                    GenericProduct product = AbstractAsset.CreateOn<GenericProduct>(go, parent, id, information.name);

                                    product.Connector = this;
                                    product.productInformation = information;

                                    IEnumerable<Transform> childTransforms = go.GetComponentsInChildren<Transform>().Where(t => t != go.transform);

                                    foreach (Transform child in childTransforms)
                                    {
                                        var part = GenericPart.CreateOn<GenericPart>(child.gameObject, child.transform.parent, id);
                                        part.Product = product;

                                        part.SetOriginPropertiesToCurrentState();

                                        part.SetCurrentStateWithoutDelete();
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
                                }
                            }
                        }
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

        #endregion

        #endregion

        public void Unload()
        {
            if (loaded && !Unloaded)
            {
                loadedBundles.Values.ToList().ForEach(b => b.Unload(true));
                Unloaded = true;

                // Free all dll dependencies loaded
                foreach(var pDll in dllDependencies)
                {
                    try
                    {
                        bool res = NativeMethods.FreeLibrary(pDll.Item1);
                        Debug.Log("Lib unloaded : " + pDll.Item2 + " ? " + res);
                    } catch
                    {
                        Console.LogError("Impossible unload dll.", LOG_SEVERITY.Medium);
                    }
                }

                //
                try
                {
                    AddonImporter.Clear(this);
                }
                catch (Exception e)
                {
                    Debug.Log("Impossible to clear addon files " + e);
                }
            }
        }

        public override JSONObject CurrentState => (fileDownloadedAndInited) ? base.CurrentState : new JSONObject();

        public override JSONObject GetDiffSave()
        {
            if (fileDownloadedAndInited)
                return base.GetDiffSave();
            else
                return null;
        }

        public bool IsComponentFromAddon(AbstractComponent component)
        {
            return modComponents.Find(mod => mod.modId == component.GetType().ToString()) != null;
        }
    }
}