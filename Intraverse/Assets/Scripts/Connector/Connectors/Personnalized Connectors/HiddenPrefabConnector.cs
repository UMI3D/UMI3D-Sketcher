using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Connector;
using System;
using System.Linq;
using System.Reflection;
using inetum.unityUtils;

[Connector("Hidden Prefab Connector", true)]
public class HiddenPrefabConnector : AbstractConnector, IPlmConnector
{
    #region Fields

    public override List<AbstractSubscription> subscriptions { get; set; }

    #endregion

    public override string GetName()
    {
        return connectorId;
    }
    #region Constructor
    public HiddenPrefabConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        subscriptions = new List<AbstractSubscription>();
    }
    #endregion
    #region Methods
    #region IAssetConnector 
    public IEnumerator GetAssets(Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
    {
        var list = new List<AssetInformation>();

        foreach (Type type in Assembly.GetAssembly(typeof(AbstractAssetPrefab)).GetTypes()
            .Where(myType => myType.IsClass && !myType.IsAbstract 
                    && myType.IsSubclassOf(typeof(AbstractHiddenAssetPrefab))
                    && !myType.IsSubclassOf(typeof(AbstractHiddenHierarchicalAssetPrefab))))
        {
            string prefabName = type.ToString();
            string path = string.Empty;

            foreach (object attribute in type.GetCustomAttributes(false))
            {
                if (attribute is PrefabLabel)
                    prefabName = ((PrefabLabel)attribute).Label;
                if (attribute is AssetPathAttribute pathAttribute)
                    path = pathAttribute.Path;
            }
            var product = new AssetInformation(this, type.ToString(), prefabName, connectorId + "§" + type.ToString())
            {
                pathInExplorer = path
            };

            list.Add(product);
        }

        onSuccess.Invoke(list);

        yield return null;
    }
    public IEnumerator LoadAsset(Transform parent, AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, int id)
    {
        var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(information.file), parent);

        TwinAsset asset = AbstractAsset.CreateOn<TwinAsset>(go, parent, id, information.name);
        asset.Connector = this;
        asset.assetInformation = information;

        AbstractAssetPrefab assetPrefab = asset.GetComponent<AbstractAssetPrefab>();
        if (assetPrefab != null)
        {
            assetPrefab.GenerateComponents(asset);

            onAssetLoaded?.Invoke(asset);
        }
        else
        {
            DigitalTwinMaker.Console.Log("The developer forgot to add the MonoBehaviour <b>" + information.file + "</b> to the prefab of the same name.", LOG_SEVERITY.High);

            asset.FailedToLoad = true;

            onLoadFailed?.Invoke(asset);
        }

        yield return null;
    }
    #endregion
    #region IProductConnector
    public IEnumerator GetProducts(Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError)
    {
        var list = new List<ProductInformation>();

        foreach (Type type in Assembly.GetAssembly(typeof(AbstractHiddenHierarchicalAssetPrefab)).GetTypes()
            .Where(myType => myType.IsClass && !myType.IsAbstract 
                    && myType.IsSubclassOf(typeof(AbstractHiddenHierarchicalAssetPrefab))))
        {
            string prefabName = type.ToString();
            string path = string.Empty;

            foreach (object attribute in type.GetCustomAttributes(false))
            {
                if (attribute is PrefabLabel)
                    prefabName = ((PrefabLabel)attribute).Label;
                if (attribute is AssetPathAttribute pathAttribute)
                    path = pathAttribute.Path;
            }
            var product = new ProductInformation(this, type.ToString(), prefabName, connectorId + "§" + type.ToString())
            {
                pathInExplorer = path
            };

            list.Add(product);
        }

        onSuccess.Invoke(list);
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
    public IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        try
        {
            var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(information.file), parent);
            GenericProduct product = AbstractAsset.CreateOn<GenericProduct>(go, parent, id, information.name, true);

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

            AbstractHiddenHierarchicalAssetPrefab hierarchicalPrefab = go.GetComponent<AbstractHiddenHierarchicalAssetPrefab>();
            if (hierarchicalPrefab != null)
            {
                hierarchicalPrefab.GenerateComponents(product);

                PlayAPI.OnProductFullyLoaded(product);

                onProductLoaded?.Invoke(product);
                product.GetChildsRecursive().ForEach(c => c.GetComponent<GenericPart>().SetClickabilityWhenHidden(false));
            }
            else
            {
                DigitalTwinMaker.Console.Log("The developer forgot to add the MonoBehaviour <b>" + information.file + "</b> to the prefab of the same name.", LOG_SEVERITY.High);

                product.GetDeleted();

                onLoadFailed?.Invoke(null);
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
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
    private IEnumerator SubGetAssets(AssetSubscription subscription)
    {
        float t = Time.time;
        while ((subscription != null) && (subscriptions.Contains(subscription)))
        {
            yield return GetAssets(subscription.GetAssetsCallback(), subscription.GetAssetsErrorCallback());

            t = Time.time - t;

            yield return new WaitForSeconds(Mathf.Max(0f, subscription.GetIntervalBetweenGetAssets() - t));

            t = Time.time;
        }
    }


    public override void OnSubscription(AbstractSubscription subscription)
    {
        var sub = (AssetSubscription)subscription;

        if ((sub != null) && sub.GetSubscribedToGetAssets())
        {
            ConnectorManager.StartCoroutine(SubGetAssets(sub));
        }
    }


    public override void OnUnsubscription(AbstractSubscription subscription)
    {

    }

    #endregion
    #endregion
}
