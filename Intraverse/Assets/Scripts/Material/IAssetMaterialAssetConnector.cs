// Copyright (c) 2011 rubicon IT GmbH
using DigitalTwinMaker.MaterialAsset;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalTwinMaker.Connector
{

    [Serializable]
    public class AssetMaterialAssetInformation : JsonEntity
    {
        public IAssetMaterialAssetConnector connector;
        public string materialType;
        public AbstractMaterialMessage memory;
        public string pathInExplorer;
        public string name;
        public string id;
        public string baseId;

        public AssetMaterialAssetInformation()
        { }

        public AssetMaterialAssetInformation(string name, string id)
        {
            this.connector = null;
            this.memory = null;
            this.name = name;
            this.id = id;
            this.baseId = id;
        }

        public AssetMaterialAssetInformation(IAssetMaterialAssetConnector connector, AbstractMaterialMessage memory, string baseId, string name, string id)
        {
            this.connector = connector;
            this.memory = memory;
            this.name = name;
            this.id = id;
            this.baseId = baseId;
        }

        public AssetMaterialAssetInformation(AssetMaterialAssetInformation baseInformation)
        {
            this.connector = baseInformation.connector;
            this.memory = baseInformation.memory;
            this.name = baseInformation.name;
            this.id = baseInformation.id;
            this.baseId = baseInformation.baseId;
        }

    }

    public interface IAssetMaterialAssetConnector : IConnector
    {
        IEnumerator GetMaterialAssets(Action<List<AssetMaterialAssetInformation>> onSuccess, Action<WebRequestError> onError);
    }
}