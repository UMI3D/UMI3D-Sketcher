using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using inetum.unityUtils.systemIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.cdk;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

[Connector(true, true)]
public class LocalGltfLoader : AbstractConnector, IPlmConnector, ILocalLoader
{
    public LocalGltfLoader(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        this.subscriptions = new List<AbstractSubscription>();
    }

    public override string GetName()
    {
        return this.connectorId;
    }

    public override List<AbstractSubscription> subscriptions { get; set; }

    public bool CanLoadExtension(string extension)
    {
        return (extension == ".gltf" || extension == ".glb");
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
        if (LocalLibrary.Instance.resources.TryGetValue(information.file, out ResourceInformation info))
        {
            TwinAsset asset = AbstractAsset.Create<TwinAsset>(parent, id, info.name, false, true, info.formatPaths);
            asset.Connector = this;
            asset.assetInformation = information;

            onAssetLoaded?.Invoke(asset);
        }
        else
        {
            DigitalTwinMaker.Console.Log($"Couldn't find file {information.file} in the local library.", LOG_SEVERITY.Medium, true);

            onLoadFailed?.Invoke(null);
        }

        yield return null;
    }

    public IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        _LoadProduct(parent, information, onProductLoaded, onLoadFailed, id);
        yield return null;
    }

    public async void _LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        GenericProduct product = null;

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

                variants.Add(variant);
                LocalLibrary.Instance.TryAddLibraryToVariant(variant);
            }

            resources.variants = variants;

            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(resources.variants.Select(
                v =>
                {
                    FileDto dto = v.ToDto();
                    if (v.isLocalFile)
                        dto.url = Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);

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

                    if (_go == null || CheckForDuplicate(_go))
                    {
                        onLoadFailed?.Invoke(null);

                        return;
                    }

                    var g = GameObject.Instantiate<GameObject>(_go, go.transform);

                    UMI3DModel model = g.AddComponent<UMI3DModel>();
                    model.areSubobjectsTracked = true;
                    model.isRightHanded = true;
                    model.objectHasCollider.SetValue(true);
                    model.objectColliderType.SetValue(ColliderType.Mesh);
                    model.objectModel.SetValue(resources);

                    product = AbstractAsset.CreateOn<GenericProduct>(go, parent, id);
                    product.Connector = this;
                    product.productInformation = information;

                    model.SetSubHierarchy();

                    foreach (Transform t in g.GetComponentsInChildren<Transform>())
                    {
                        var part = GenericPart.CreateOn<GenericPart>(t.gameObject, t.parent, id);
                        part.Product = product;
                        part.subModel?.objectHasCollider.SetValue(true);
                        part.subModel?.objectColliderType.SetValue(ColliderType.Mesh);

                        part.SetOriginPropertiesToCurrentState();

                        part.SetCurrentStateWithoutDelete();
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
                DigitalTwinMaker.Console.Log($"The GLTF loader encountered a problem while loading your gltf file.\n\n<i>{e.Message} : {e.StackTrace}</i>", LOG_SEVERITY.Medium, true);

                UnityEngine.Object.Destroy(go);

                onLoadFailed?.Invoke(product);
            }
        }
        else
        {
            DigitalTwinMaker.Console.Log("Couldn't find the file inside the library.", LOG_SEVERITY.Medium, true);

            onLoadFailed?.Invoke(product);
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
