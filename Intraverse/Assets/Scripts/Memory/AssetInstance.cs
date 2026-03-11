using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker
{
    [Serializable]
    public class AssetInstance : JsonEntity
    {

        public int assetId = 0;
        public List<ComponentDescription> components = new List<ComponentDescription>();
        public List<DataSourceDescription> dataSourceList = new List<DataSourceDescription>();
        public AssetType assetType;
        public bool isAlwaysVisible = false;
        public string label;
        public string name;
        public bool isHidden = false;
        public bool immersiveOnly = false;
        public bool traversable = true;
        public bool partOfNavMesh = false;
        public bool blockingInteraction = true;

        public string connectorId;
        public AssetInformation assetInformation;
        public ProductInformation productInformation;

        public SerializableVector3 pos = new Vector3();
        public SerializableVector3 rot = new Vector3();
        public SerializableVector3 scale = new Vector3();

        public int parentAssetID = -1;
        public string parentAssetName = "";
        public List<AssetInstance> childrenAssets = new List<AssetInstance>();
        public List<AssetInstance> childrenParts = new List<AssetInstance>();


        public AssetInstance()
        { }

        public enum AssetType
        {
            PRODUCT,
            PART,
            ASSET,
            RESOURCE
        }

    }

}
