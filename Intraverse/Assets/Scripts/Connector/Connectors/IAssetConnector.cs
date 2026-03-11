using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker.Connector
{
    [Serializable]
    public class AssetInformation : JsonEntity
    {
        [NonSerialized]
        public IConnector connector;
        public string file;
        public string name;
        public string id;
        public Texture2D icon;
        public string pathInExplorer = "";

        public AssetInformation()
        { }

        public AssetInformation(IConnector connector, string file, string name, string id)
        {
            this.connector = connector;
            this.file = file;
            this.name = name;
            this.id = id;
        }
    }

    [Serializable]
    public class ResourceAddonInformation : AssetInformation
    {
        public new string pathInExplorer = null;

        public ResourceAddonInformation()
        { }

        public ResourceAddonInformation(IConnector connector, string name, string id)
        {
            this.connector = connector;
            this.name = name;
            this.id = id;
        }
    }

    public interface IAssetConnector : IConnector
    {
        IEnumerator GetAssets(Action<List<AssetInformation>> onSuccess, Action<WebRequestError> onError);

        IEnumerator LoadAsset(Transform parent, AssetInformation information, Action<TwinAsset> onAssetLoaded, Action<TwinAsset> onLoadFailed, int id = -1);
    }
}