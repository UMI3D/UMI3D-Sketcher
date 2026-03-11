using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Connector(true, true)]
public class LocalObjLoader : AbstractConnector, IPlmConnector, ILocalLoader
{
    public LocalObjLoader(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
    }

    public override string GetName()
    {
        return connectorId;
    }

    public override List<AbstractSubscription> subscriptions { get; set; }

    public override void OnSubscription(AbstractSubscription subscription)
    {

    }

    public override void OnUnsubscription(AbstractSubscription subscription)
    {

    }


    public bool CanLoadExtension(string extension)
    {
        return (extension == ".obj");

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
        if (LocalLibrary.Instance.resources.TryGetValue(information.file, out ResourceInformation info))
        {
            GenericProduct product = AbstractAsset.Create<GenericProduct>(parent, id, info.name, false, true, info.formatPaths);
            product.Connector = this;
            product.productInformation = information;

            PlayAPI.OnProductFullyLoaded(product);

            onProductLoaded?.Invoke(product);
        }
        else
        {
            DigitalTwinMaker.Console.Log($"Couldn't find file {information.file} in the local library.", LOG_SEVERITY.Medium, true);

            onLoadFailed?.Invoke(null);
        }

        yield return null;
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
