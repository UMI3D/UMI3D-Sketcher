// Copyright (c) 2011 rubicon IT GmbH
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;

namespace DigitalTwinMaker.Connector
{

    [Serializable]
    public class AssetComponentInformation : JsonEntity
    {
        [Newtonsoft.Json.JsonIgnore]
        public IAssetComponentConnector connector;
        public AbstractComponentMessage memory;
        public string name;
        public string id;
        public string baseId;

        public AssetComponentInformation()
        { }

        public AssetComponentInformation(string name, string id)
        {
            this.connector = null;
            this.memory = null;
            this.name = name;
            this.id = id;
            this.baseId = id;
        }

        public AssetComponentInformation(IAssetComponentConnector connector, AbstractComponentMessage memory, string baseId, string name, string id)
        {
            this.connector = connector;
            this.memory = memory;
            this.name = name;
            this.id = id;
            this.baseId = baseId;
        }
    }

    public interface IAssetComponentConnector : IConnector
    {
        IEnumerator GetComponents(Action<List<AssetComponentInformation>> onSuccess, Action<WebRequestError> onError);
    }
}