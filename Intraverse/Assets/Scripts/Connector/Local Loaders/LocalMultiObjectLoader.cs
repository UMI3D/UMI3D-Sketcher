using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using umi3d.edk;
using UnityEngine;

[Connector(true, true)]
public class LocalMultiObjectLoader : AbstractConnector, IPlmConnector, ILocalLoader
{
    public LocalMultiObjectLoader(string connectorId, string connectorVersion, IConnectorCreationInfo info) : base(connectorId, connectorVersion, info)
    {
    }

    public override string GetName()
    {
        return connectorId;
    }
    public override List<AbstractSubscription> subscriptions { get; set; }


    public bool CanLoadExtension(string extension)
    {
        return (extension == ".multiobj" || extension == ".multigltf");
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
        DigitalTwinMaker.Console.Log("Can't load Multi Objects as TwinAsset for now, generating it as Product.", LOG_SEVERITY.Comment);

        yield return LoadProduct(parent, new ProductInformation(information.connector, information.file, information.name, information.id), onAssetLoaded, onLoadFailed, id);
    }

    public IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1)
    {
        if (LocalLibrary.Instance.resources.TryGetValue(information.file, out ResourceInformation info))
        {
            string root = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath);
            string jsonContent = System.IO.File.ReadAllText(
                root + "\\" + info.formatPaths.Values.GetEnumerator().Current, System.Text.Encoding.UTF7);
            var json = new JSONObject(jsonContent);

            JSONObject objects = json.GetField("objects");
            var partMap = new Dictionary<string, Transform>();

            GenericProduct product = AbstractAsset.Create<GenericProduct>(parent, id, info.name, true);
            product.Connector = this;
            product.productInformation = information;

            partMap.Add("null", product.transform);

            string informationFile = info.formatPaths.Values.GetEnumerator().Current;

            foreach (JSONObject obj in objects.list)
            {
                string iid = obj.GetField("name").str;

                string path;
                if (obj.HasField("path"))
                {
                    path = informationFile.Replace(System.IO.Path.GetFileName(informationFile), obj.GetField("path").str);
                }
                else
                    path = informationFile.Replace(System.IO.Path.GetFileName(informationFile), obj.GetField("name").str + ".obj");

                path = path.Replace("\\", "/");
                string fullPath = System.IO.Path.GetFullPath(root + "\\" + path);

                var part = GenericPart.Create<GenericPart>(null, -1, iid, !File.Exists(fullPath), true, new Dictionary<string, string>() { { info.formatPaths.Values.GetEnumerator().Current, informationFile } });
                part.Product = product;

                part.SetCurrentStateWithoutDelete();

                partMap.Add(iid, part.transform);
            }

            Transaction transaction = TransactionHelper.Create(true);
            foreach (JSONObject obj in objects.list)
                transaction.AddIfNotNull(LoadPart(information, obj, partMap));
            TransactionHelper.Dispatch(transaction);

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

    /// <summary>
    /// Load a Part of a Product.
    /// </summary>
    /// <param name="information">The information of the product.</param>
    /// <param name="obj">The Json of the part to load.</param>
    /// <param name="partMap">The map of every product and part contained in the product, to set up the hierarchy.</param>
    private List<Operation> LoadPart(ProductInformation information, JSONObject obj, Dictionary<string, Transform> partMap)
    {
        GameObject go = partMap[obj.GetField("name").str].gameObject;
        GenericPart part = go.GetComponent<GenericPart>();

        JSONObject parent = obj.GetField("parent");
        if (parent == null || parent.str == null || parent.str.Length == 0)
        {
            partMap["null"].GetComponent<GenericProduct>().Add(part);
        }
        else
        {
            if (parent.str == "null")
            {
                partMap[parent.str].GetComponent<GenericProduct>().Add(part);
            }
            else
            {
                partMap[parent.str].GetComponent<GenericPart>().Add(part);
            }
        }

        var operations = new List<Operation>();

        JSONObject pos = obj.GetField("position");
        operations.Add(part.SetPosition(new Vector3(pos.list[0].f, pos.list[1].f, pos.list[2].f)));

        JSONObject rot = obj.GetField("rotation");
        operations.Add(part.SetRotation((new Quaternion(rot.list[1].f, rot.list[2].f, rot.list[3].f, rot.list[0].f)).eulerAngles));

        JSONObject scale = obj.GetField("scale");
        operations.Add(part.SetScale(new Vector3(scale.list[0].f, scale.list[1].f, scale.list[2].f)));

        part.SetOriginPropertiesToCurrentState();

        part.SetCurrentStateWithoutDelete();

        //var joverride = product.GetOccurenceMetaData(goccurence.Id, "override_material");
        //if (joverride == null)
        //    product.SetOccurenceMetaData(goccurence.Id, "override_material", new JSONObject(false));

        return operations;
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
