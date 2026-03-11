using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Dreamtime.Pose;
using Intraverse.Back;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using umi3d.edk;
using UnityEngine;

[Connector("Prefab Connector", true)]
public class PrefabConnector : AbstractConnector, IPlmConnector
{
    #region Fields

    public override List<AbstractSubscription> subscriptions { get; set; }

    #endregion

    public override string GetName()
    {
        return this.connectorId;
    }

    #region Methods

    public PrefabConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
        this.subscriptions = new List<AbstractSubscription>();
    }

    #region IAssetConnector 

    public IEnumerator GetAssets(Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError)
    {
        var list = new List<AssetInformation>();

        foreach (Type type in Assembly.GetAssembly(typeof(AbstractAssetPrefab)).GetTypes()
            .Where(myType => myType.IsClass && !myType.IsAbstract
                    && myType.IsSubclassOf(typeof(AbstractAssetPrefab))
                    && !myType.IsSubclassOf(typeof(AbstractHierarchicalAssetPrefab))
                    && !myType.IsSubclassOf(typeof(AbstractHiddenAssetPrefab))
                    && !myType.IsSubclassOf(typeof(AbstractHiddenHierarchicalAssetPrefab))
                    && myType != typeof(GenericAssetPrefab)
                    && myType != typeof(GenericHierarchicalAssetPrefab)))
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

            var product = new AssetInformation(this, type.ToString(), prefabName, this.connectorId + "§" + type.ToString())
            {
                pathInExplorer = path
            };

            list.Add(product);
        }

        list.AddRange(LoadStandardPoses());

        onSuccess.Invoke(list);

        yield return null;
    }

    private List<PoseAssetInformation> LoadStandardPoses()
    {
        List<PoseAssetInformation> list = new();
        string[] poses = Directory.GetFiles(PosePath).Where(f => System.IO.Path.GetExtension(f) == LocalPoseLoader.POSE_EXTENSION).ToArray();

        List<(string poseFilePath, string symmetricalPoseFilePath, bool? leftOriented)> poseCouplesPaths = new();
        foreach (string poseFile in poses)
        {
            string coupleName = poseFile.ToLower().Replace("right", "").Replace("left", "");
            string symmetricalPose = poses.Where(x => x != poseFile)
                                            .FirstOrDefault(x => x.ToLower().Replace("right", "").Replace("left", "") == coupleName);
            bool? isLeftOriented = symmetricalPose == null ? null : poseFile.ToLower().Contains("left");
            poseCouplesPaths.Add((poseFile, symmetricalPose, isLeftOriented));
        }

        LocalPoseLoader poseLoader = new();
        foreach ((string poseFilePath, string symmetricalPoseFilePath, bool? leftOriented) in poseCouplesPaths) // pose read from disk
        {
            string filePath = poseFilePath;

            if (!poseLoader.TryLoadPose(filePath, out PoseResource pose))
                continue;

            PoseAssetInformation poseAssetInfo = new()
            {
                connector = this,
                file = filePath,
                icon = AssetExplorerResource.FindIcon("Pose"),
                name = pose.name,
                pathInExplorer = "Poses",
                id = "Pose_" + pose.name,
                Id = "Pose_" + pose.name,
            };

            list.Add(poseAssetInfo);
            IntraversePoseRegister.Instance.RegisterPoseAsset(poseAssetInfo.name, pose, leftOriented);
        }

        return list;
    }

    private static string PosePath => inetum.unityUtils.systemIO.Path.Combine(TwinPlayer.Instance.AppRoot, TwinPlayer.stdAssetPath, TwinPlayer.stdPosePath);

    public IEnumerator LoadAsset(Transform parent, AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, int id = -1)
    {
        if (information is EditorAssetInformation)
        {
            onLoadFailed?.Invoke(null);
            yield break;
        }

        var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(information.file), parent);

        UMI3DModel node = go.GetComponent<UMI3DModel>();
        bool hasNode = node != null;
        bool isTraversable = false;
        bool isPartOfNavmesh = false;

        if (hasNode)
        {
            isTraversable = node.objectTraversable.GetValue();
            isPartOfNavmesh = node.objectPartOfNavmesh.GetValue();
        }

        TwinAsset asset = AbstractAsset.CreateOn<TwinAsset>(go, parent, id, information.name);

        if (hasNode)
        {
            asset.SetTraversable(isTraversable);
            asset.SetPartOfNavMesh(isPartOfNavmesh);
        }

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

        foreach (Type type in Assembly.GetAssembly(typeof(AbstractHierarchicalAssetPrefab)).GetTypes()
            .Where(myType => myType.IsClass && !myType.IsAbstract
                    && myType.IsSubclassOf(typeof(AbstractHierarchicalAssetPrefab))
                    && !myType.IsSubclassOf(typeof(AbstractHiddenHierarchicalAssetPrefab))
                    && myType != typeof(GenericAssetPrefab)
                    && myType != typeof(GenericHierarchicalAssetPrefab)))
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

            var product = new ProductInformation(this, type.ToString(), prefabName, this.connectorId + "§" + type.ToString())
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
            new(information.connector, information.file, information.name, information.id + "§Model_0")
        };

        onSuccess.Invoke(lst);

        yield return null;
    }

    public IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        var go = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(information.file), parent);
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

            product.GetDeleted();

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

    #endregion

    /// <summary>
    /// Coroutine for the GetAssets subscription.
    /// </summary>
    /// <param name="subscription">The subscription to the GetAssets function.</param>
    private IEnumerator SubGetAssets(AssetSubscription subscription)
    {
        float t = Time.time;
        while ((subscription != null) && this.subscriptions.Contains(subscription))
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
}

/// <summary>
/// Information that cannot be put in the 3D scene
/// </summary>
public class EditorAssetInformation : AssetInformation
{
    public EditorAssetInformation()
    {
    }

    public EditorAssetInformation(IConnector connector, string file, string name, string id) : base(connector, file, name, id)
    {
    }
}

public class PoseAssetInformation : EditorAssetInformation
{
    public PoseAssetInformation()
    {
    }

    public PoseAssetInformation(IConnector connector, string file, string name, string id) : base(connector, file, name, id)
    {
    }
}
