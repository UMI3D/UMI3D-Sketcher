// Copyright (c) 2011 rubicon IT GmbH
using DigitalTwinMaker.ScriptableObjectAsset;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalTwinMaker.Connector
{

    [Serializable]
    public class AssetScriptableObjectAssetInformation : JsonEntity
    {
        public IScriptableObjectAssetConnector connector;
        public string scriptableObjectType;
        public AbstractScriptableObjectMessage memory;
        public string pathInExplorer;
        public string name;
        public string id;
        public string baseId;

        public AssetScriptableObjectAssetInformation()
        { }

        public AssetScriptableObjectAssetInformation(string name, string id)
        {
            this.connector = null;
            this.memory = null;
            this.name = name;
            this.id = id;
            this.baseId = id;
        }

        public AssetScriptableObjectAssetInformation(IScriptableObjectAssetConnector connector, AbstractScriptableObjectMessage memory, string baseId, string name, string id)
        {
            this.connector = connector;
            this.memory = memory;
            this.name = name;
            this.id = id;
            this.baseId = baseId;
        }

        public AssetScriptableObjectAssetInformation(AssetScriptableObjectAssetInformation baseInformation)
        {
            this.connector = baseInformation.connector;
            this.memory = baseInformation.memory;
            this.name = baseInformation.name;
            this.id = baseInformation.id;
            this.baseId = baseInformation.baseId;
        }

    }

    public interface IScriptableObjectAssetConnector : IConnector
    {
        IEnumerator GetScriptableObjectAssets(Action<List<AssetScriptableObjectAssetInformation>> onSuccess, Action<WebRequestError> onError);
    }
}