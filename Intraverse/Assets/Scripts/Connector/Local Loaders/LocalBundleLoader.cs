using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.cdk;
using umi3d.common;
using umi3d.edk;
using UnityEngine;
using UnityEngine.SceneManagement;

[Connector(true, true)]
public class LocalBundleLoader : AbstractConnector, IPlmConnector, ILocalLoader
{
    public LocalBundleLoader(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
    }

    public override string GetName()
    {
        return this.connectorId;
    }
    public override List<AbstractSubscription> subscriptions { get; set; }

    public bool CanLoadExtension(string extension)
    {
        return (extension == ".bundle");
    }

    public IEnumerator GetAssets(Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
    {
        yield return null;
    }

    public IEnumerator GetProducts(Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
    {
        yield return null;
    }

    public IEnumerator GetModels(ProductInformation information, Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
    {
        var lst = new List<ProductInformation>
        {
            new(information.connector, information.file, information.name, information.id + "§Model_0")
        };

        onSuccess.Invoke(lst);

        yield return null;
    }

    public IEnumerator LoadAsset(Transform parent, AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, int id = -1)
    {
        _LoadAsset(parent, information, onAssetLoaded, onLoadFailed, id);
        yield return null;
    }

    public async void _LoadAsset(Transform parent, AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, int id = -1)
    {
        if (LocalLibrary.Instance.resources.TryGetValue(information.file, out ResourceInformation info))
        {
            var go = new GameObject(info.name);
            go.transform.SetParent(parent);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            UMI3DModel model = go.AddComponent<UMI3DModel>();

            var resources = new UMI3DResource();

            var variants = new List<UMI3DResourceFile>();

            foreach (KeyValuePair<string, string> pair in info.formatPaths)
            {
                var variant = new UMI3DResourceFile
                {
                    format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value)),
                    isLocalFile = true,

                    path = pair.Value,

                    extension = System.IO.Path.GetExtension(pair.Value),

                    metrics = new AssetMetric() { resolution = 100 }
                };
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                variants.Add(variant);
            }

            resources.variants = variants;
            model.objectModel.SetValue(resources);

            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(model.objectModel.GetValue().variants.Select(
                v =>
                {
                    FileDto dto = v.ToDto();
                    if (v.isLocalFile)
                        dto.url = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);

                    return dto;
                }
            ).ToList());

            string url = fileToLoad.url;
            string ext = fileToLoad.extension;
            string authorization = fileToLoad.authorization;
            try
            {
                IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(ext);
                if (loader != null)
                {
                    object o = await UMI3DResourcesManager.LoadFile(0, fileToLoad, loader);
                    var _go = o as GameObject;

                    Scene scene = default;

                    Debug.LogWarning("QUICK FIX while path in bundle isn't well handled (o should always be a gameobject.)");
                    if (_go == null && o is BundleDtoLoader.BundleCacheData cache)
                    {
                        bool assetFound = false;

                        if (cache.assets.Count > 0)
                        {
                            (string loadedObjectName, object obj) = cache.assets.First();

                            if (obj is GameObject loadedObject)
                            {
                                _go = loadedObject;
                                UMI3DResource res = resources;
                                foreach (UMI3DResourceFile variant in res.variants)
                                {
                                    variant.isInBundle = true;
                                    variant.pathIfInBundle = loadedObjectName;

                                    LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                                }

                                assetFound = true;
                            }
                        }

                        if (cache.scenes.Count > 0 && !assetFound)
                        {
                            (_go, scene) = await LoadSceneBundle(o, resources);
                        }
                    }

                    if (_go == null) return;

                    GameObject g = null;

                    if (scene != default)
                    {
                        g = _go;
                        g.transform.SetParent(go.transform);
                    }
                    else
                    {
                        g = GameObject.Instantiate<GameObject>(_go, go.transform);
                    }

                    model.areSubobjectsTracked = false;

                    Collider collider = g.GetComponent<Collider>();
                    bool addCollider = collider == null || !collider.enabled;
                    model.objectHasCollider.SetValue(addCollider);
                    model.objectColliderType.SetValue(ColliderType.Mesh);

                    TwinAsset asset = AbstractAsset.CreateOn<TwinAsset>(go, parent, id, info.name);
                    asset.Connector = this;
                    asset.assetInformation = information;

                    if (scene != default)
                    {
                        asset.scene = scene;
                    }

                    onAssetLoaded?.Invoke(asset);
                }
                else
                {
                    DigitalTwinMaker.Console.Log($"Couldn't find any loader to load this extension ({ext}).", LOG_SEVERITY.Medium, true);

                    UnityEngine.Object.Destroy(go);

                    onLoadFailed?.Invoke(null);
                }
            }
            catch (Exception e)
            {
                DigitalTwinMaker.Console.Log($"The bundle loader encountered a problem while loading your bundle <b>{info.name}</b>.\nThis could be because the bundle was built for android or another unity version.\n\n<i>{e.Message}\n{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                UnityEngine.Object.Destroy(go);

                onLoadFailed?.Invoke(null);
            }
        }
        else
        {
            DigitalTwinMaker.Console.Log($"Couldn't find file {information.file} in the local library.", LOG_SEVERITY.Medium, true);

            onLoadFailed?.Invoke(null);
        }
    }

    public IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        _LoadProduct(parent, information, onProductLoaded, onLoadFailed, id);
        yield return null;
    }

    public async void _LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        if (LocalLibrary.Instance.resources.TryGetValue(information.file, out ResourceInformation info))
        {
            var go = new GameObject(info.name);
            go.transform.SetParent(parent);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            go.AddComponent<UMI3DNode>();

            var resources = new UMI3DResource();

            var variants = new List<UMI3DResourceFile>();

            foreach (KeyValuePair<string, string> pair in info.formatPaths)
            {
                var variant = new UMI3DResourceFile
                {
                    format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value)),
                    isLocalFile = true,

                    path = pair.Value,

                    extension = System.IO.Path.GetExtension(pair.Value),

                    metrics = new AssetMetric() { resolution = 100 }
                };
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                variants.Add(variant);
            }

            resources.variants = variants;

            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(resources.variants.Select(
                v =>
                {
                    FileDto dto = v.ToDto();
                    if (v.isLocalFile)
                        dto.url = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);

                    return dto;
                }
            ).ToList());

            string url = fileToLoad.url;
            string ext = fileToLoad.extension;
            string authorization = fileToLoad.authorization;
            try
            {
                IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(ext);
                if (loader != null)
                {
                    object o = await UMI3DResourcesManager.LoadFile(
                        0,
                        fileToLoad,
                        loader
                        );
                    var _go = o as GameObject;
                    Scene scene = default;

                    Debug.LogWarning("QUICK FIX while path in bundle isn't well handled (o should always be a gameobject.)");

                    if (_go == null && o is BundleDtoLoader.BundleCacheData cache)
                    {
                        bool assetFound = false;

                        if (cache.assets.Count > 0)
                        {
                            (string loadedObjectName, object obj) = cache.assets.First();

                            if (obj is GameObject loadedObject)
                            {
                                _go = loadedObject;
                                UMI3DResource res = resources;
                                foreach (UMI3DResourceFile variant in res.variants)
                                {
                                    variant.isInBundle = true;
                                    variant.pathIfInBundle = loadedObjectName;

                                    LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                                }

                                assetFound = true;
                            }
                        }

                        if (cache.scenes.Count > 0 && !assetFound)
                        {
                            (_go, scene) = await LoadSceneBundle(o, resources);
                        }
                    }

                    if (_go == null || CheckForDuplicate(_go))
                    {
                        UnityEngine.Object.Destroy(go);
                        onLoadFailed?.Invoke(null);

                        return;
                    }

                    GameObject g = null;

                    if (scene != default)
                    {
                        g = _go;
                        g.transform.SetParent(go.transform);
                    }
                    else
                    {
                        g = GameObject.Instantiate<GameObject>(_go, go.transform);
                    }

                    UMI3DModel model = g.AddComponent<UMI3DModel>();
                    model.areSubobjectsTracked = true;

                    Collider collider = g.GetComponent<Collider>();
                    bool addCollider = collider == null || !collider.enabled;
                    model.objectHasCollider.SetValue(addCollider);
                    model.objectColliderType.SetValue(ColliderType.Mesh);
                    model.objectModel.SetValue(resources);

                    GenericProduct product = AbstractAsset.CreateOn<GenericProduct>(go, parent, id);
                    product.Connector = this;
                    product.productInformation = information;

                    model.SetSubHierarchy();
#if UNITY_EDITOR
                    Debug.Log("<color=orange>Temporary fix for bundle loading : to improve !</color>");
#endif
                    foreach (UMI3DSubModel subModel in model.GetComponentsInChildren<UMI3DSubModel>(true))
                    {
                        if (!subModel.gameObject.activeInHierarchy)
                            GameObject.Destroy(subModel);
                    }

                    Light light = null;

                    foreach (Transform t in g.GetComponentsInChildren<Transform>())
                    {
                        light = t.GetComponent<Light>();

                        if (light != null)
                        {
                            light.shadows = LightShadows.Hard;
                            light.shadowStrength = 1;
                            light.shadowBias = 0.05f;
                            light.shadowNormalBias = 0.4f;
                            light.shadowNearPlane = 0.2f;
                        }

                        collider = t.GetComponent<Collider>();
                        addCollider = collider == null || !collider.enabled;
                        var part = GenericPart.CreateOn<GenericPart>(t.gameObject, t.parent, id);
                        part.Product = product;
                        part.subModel?.objectHasCollider.SetValue(true);
                        part.subModel?.objectColliderType.SetValue(ColliderType.Mesh);

                        part.SetOriginPropertiesToCurrentState();

                        part.SetCurrentStateWithoutDelete();
                    }

                    if (scene != default)
                    {
                        product.scene = scene;
                    }

                    PlayAPI.OnProductFullyLoaded(product);

                    onProductLoaded?.Invoke(product);
                }
                else
                {
                    DigitalTwinMaker.Console.Log($"Couldn't find any loader to load this extension ({ext}).", LOG_SEVERITY.Medium, true);

                    UnityEngine.Object.Destroy(go);

                    onLoadFailed?.Invoke(null);
                }
            }
            catch (Exception e)
            {
                DigitalTwinMaker.Console.Log($"The bundle loader encountered a problem while loading your bundle <b>{info.name}</b>.\nThis could be because the bundle was built for android or another unity version.\n\n<i>{e.Message}\n{e.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                UnityEngine.Object.Destroy(go);

                onLoadFailed?.Invoke(null);
            }
        }
        else
        {
            DigitalTwinMaker.Console.Log($"Couldn't find file {information.file} in the local library.", LOG_SEVERITY.Medium, true);

            onLoadFailed?.Invoke(null);
        }
    }

    /// <summary>
    /// Load a scene from an AssetBundle.
    /// </summary>
    /// <param name="bundle"></param>
    /// <param name="resources"></param>
    /// <returns>(An empty gameobject containing all objects from the scene; the scene)</returns>
    private async Task<(GameObject, Scene)> LoadSceneBundle(object bundle, UMI3DResource resources)
    {
        if (bundle is not BundleDtoLoader.BundleCacheData bundleCacheData)
            return (null, default);

        if (bundleCacheData.scenes.Count == 0)
            return (null, default);

        (string sceneName, (GameObject root, Scene s)) = bundleCacheData.scenes.First();

        GameObject go = UnityEngine.Object.Instantiate(root);
        FixLightmaps(root, go);

        foreach (UMI3DResourceFile variant in resources.variants)
        {
            variant.isInBundle = true;
            variant.pathIfInBundle = sceneName;
        }

        foreach (Camera cam in go.GetComponentsInChildren<Camera>())
        {
            cam.gameObject.SetActive(false);
            DigitalTwinMaker.Console.Log(cam.gameObject.name + " has a camera, so it's disabled", LOG_SEVERITY.Medium);
        }

        await UMI3DAsyncManager.Yield();

        LightProbes.TetrahedralizeAsync();

        return (go, s);
    }

    /// <summary>
    /// Fix objects copied from a scene without lightmaps. 
    /// A bug was submitted to Unity : it's an expected behavior as this isn’t really a use-case lightmaps
    /// support out of the box. It does work in Player but not in Editor due to Player build serialization
    /// being slightly different.
    /// However we apply the workaround for both Player and Editor just in case (performance impact seems slight).
    /// </summary>
    /// <param name="baseObjectRoot"></param>
    /// <param name="instanceRoot"></param>
    private void FixLightmaps(GameObject baseObjectRoot, GameObject instanceRoot)
    {
        Renderer[] baseRenderers = baseObjectRoot.GetComponentsInChildren<Renderer>();
        Renderer[] newRenderers = instanceRoot.GetComponentsInChildren<Renderer>();

        Debug.Assert(baseRenderers.Length == newRenderers.Length);

        for (int i = 0; i < baseRenderers.Length; i++)
        {
            if (i >= newRenderers.Length)
                break;

            newRenderers[i].lightmapIndex = baseRenderers[i].lightmapIndex;
            newRenderers[i].lightmapScaleOffset = baseRenderers[i].lightmapScaleOffset;
        }
    }

    public override void OnSubscription(AbstractSubscription subscription)
    {

    }

    public override void OnUnsubscription(AbstractSubscription subscription)
    {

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
}
