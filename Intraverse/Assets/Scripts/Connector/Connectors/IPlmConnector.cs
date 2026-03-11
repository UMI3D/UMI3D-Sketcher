using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker.Connector
{
    [Serializable]
    public class ProductInformation : JsonEntity
    {
        [NonSerialized]
        public IConnector connector;
        public string file;
        public string name;
        public string id;
        public string pathInExplorer = "";
        [NonSerialized]
        public Texture2D icon;

        public ProductInformation()
        { }

        public ProductInformation(IConnector connector, string file, string name, string id)
        {
            this.connector = connector;
            this.file = file;
            this.name = name;
            this.id = id;
        }
    }

    [Serializable]
    public class DownloadableProductInformation : ProductInformation
    {

        public bool downloaded;

        public DownloadableProductInformation()
        {
        }

        public DownloadableProductInformation(IConnector connector, string file, string name, string id) : base(connector, file, name, id)
        {
        }
    }

    public interface IPlmConnector : IAssetConnector
    {
        IEnumerator GetProducts(Action<List<ProductInformation>> onSuccess, Action<WebRequestError> onError);

        IEnumerator LoadProduct(Transform parent, ProductInformation information, Action<GenericProduct> onProductLoaded, Action<GenericProduct> onLoadFailed, int id = -1);

        IEnumerator DownloadProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed);

        IEnumerator UpdateProduct(DownloadableProductInformation information, Action onProductDownloaded, Action onDownloadFailed);

        IEnumerator DeleteProduct(DownloadableProductInformation information, Action onProductDeleted, Action onDeletionFailed);
    }
}