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
        return connectorId;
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
            new ProductInformation(information.connector, information.file, information.name, information.id + "§Model_0")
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

            model.objectHasCollider.SetValue(true);
            model.objectColliderType.SetValue(ColliderType.Mesh);

            resources.variants = variants;
            model.objectModel.SetValue(resources);

            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(model.objectModel.GetValue().variants.Select(
                v =>
                {
                    FileDto dto = v.ToDto();
                    if (v.isLocalFile)
                        dto.url = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);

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
                    var o = await UMI3DResourcesManager.LoadFile(0, fileToLoad, loader);
                    var _go = o as GameObject;

                    Scene scene = default;

                    Debug.LogWarning("QUICK FIX while path in bundle isn't well handled (o should always be a gameobject.)");
                    if (_go == null && o is AssetBundle)
                    {
                        bool assetFound = false;

                        foreach (string assetName in ((AssetBundle)o).GetAllAssetNames())
                        {
                            object asst = null;
                            if (assetName != null && (asst = ((AssetBundle)o).LoadAsset(assetName)) != null/* && asst is GameObject*/)
                            {
                                _go = asst as GameObject;
                                UMI3DResource _resources = model.objectModel.GetValue();
                                foreach (UMI3DResourceFile variant in _resources.variants)
                                {
                                    variant.isInBundle = true;
                                    variant.pathIfInBundle = assetName;

                                    LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                                }
                                assetFound = true;
                                break;
                            }
                        }

                        if (!assetFound)
                        {
                            (_go, scene) = await LoadSceneBundle(o, model.objectModel.GetValue());
                        }
                    }
                    if (_go == null) return;

                    GameObject g = null;

                    if(scene != default)
                    {
                        g = _go;
                        g.transform.SetParent(go.transform);
                    } else
                    {
                        g = GameObject.Instantiate<GameObject>(_go, go.transform);
                    }

                    model.areSubobjectsTracked = false;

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
                        dto.url = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);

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
                    var o = await UMI3DResourcesManager.LoadFile(
                        0,
                        fileToLoad,
                        loader
                        );
                    var _go = o as GameObject;
                    Scene scene = default;

                    Debug.LogWarning("QUICK FIX while path in bundle isn't well handled (o should always be a gameobject.)");

                    if (_go == null && o is AssetBundle)
                    {
                        bool assetFound = false;

                        foreach (string assetName in ((AssetBundle)o).GetAllAssetNames())
                        {
                            object asset = null;
                            if (assetName != null && (asset = ((AssetBundle)o).LoadAsset(assetName)) != null/* && asset is GameObject*/)
                            {
                                _go = asset as GameObject;
                                UMI3DResource res = resources;
                                foreach (UMI3DResourceFile variant in res.variants)
                                {
                                    variant.isInBundle = true;
                                    variant.pathIfInBundle = assetName;

                                    LocalLibrary.Instance.TryAddLibraryToVariant(variant);
                                }
                                assetFound = true;
                                break;
                            }
                        }
                        
                        if (!assetFound)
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
                    } else
                    {
                        g = GameObject.Instantiate<GameObject>(_go, go.transform);
                    }

                    UMI3DModel model = g.AddComponent<UMI3DModel>();
                    model.areSubobjectsTracked = true;
                    model.objectHasCollider.SetValue(true);
                    model.objectColliderType.SetValue(ColliderType.Mesh);
                    model.objectModel.SetValue(resources);

                    GenericProduct product = AbstractAsset.CreateOn<GenericProduct>(go, parent, id);
                    product.Connector = this;
                    product.productInformation = information;

                    model.SetSubHierarchy();
#if UNITY_EDITOR
                    Debug.Log("<color=orange>Temporary fix for bundle loading : to improve !</color>");
#endif
                    foreach (var subModel in model.GetComponentsInChildren<UMI3DSubModel>(true))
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

                        var part = GenericPart.CreateOn<GenericPart>(t.gameObject, t.parent, id);
                        part.Product = product;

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
        GameObject go = null;
        Scene scene = default;

        foreach (string assetName in ((AssetBundle)bundle).GetAllScenePaths())
        {
            if (!string.IsNullOrEmpty(assetName))
            {
                go = new GameObject(assetName);

                foreach (UMI3DResourceFile variant in resources.variants)
                {
                    variant.isInBundle = true;
                    variant.pathIfInBundle = assetName;
                }

                var op = SceneManager.LoadSceneAsync(assetName, LoadSceneMode.Additive);

                while (!op.isDone)
                {
                    await UMI3DAsyncManager.Yield();
                }

                scene = SceneManager.GetSceneByPath(assetName);

                foreach (var obj in scene.GetRootGameObjects())
                {
                    foreach (var cam in obj.GetComponentsInChildren<Camera>())
                    {
                        cam.gameObject.SetActive(false);
                        DigitalTwinMaker.Console.Log(cam.gameObject.name + " has a camera, so it's disabled", LOG_SEVERITY.Medium);
                    }

                    obj.transform.SetParent(go.transform);
                }

                await UMI3DAsyncManager.Yield();

                LightProbes.TetrahedralizeAsync();

                break;
            }
        }

        return (go, scene);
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
