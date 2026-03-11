using DigitalTwinMaker.Connector;
using UnityEngine;

namespace Dreamtime.Modding.Import
{
    public class ModAsset : AssetInformation
    {
        public Mod info;

        public ModAsset() : base()
        {
        }

        public ModAsset(Mod info) : base()
        {
            this.info = info;

            if (info is GenericAssetMod genericAssetMod)
                this.pathInExplorer = genericAssetMod.assetPath;
        }

        public ModAsset(IConnector connector, Mod info, Texture2D icon) : base(connector, null, info.modName, info.modId)
        {
            this.info = info;
            this.icon = icon;

            if (info is GenericAssetMod genericAssetMod)
                this.pathInExplorer = genericAssetMod.assetPath;
        }
    }

    public class ComponentModAsset : AssetComponentInformation
    {
        public AssetComponentMod info;

        public ComponentModAsset(AssetComponentMod info) : base()
        {
            this.info = info;
        }

        public ComponentModAsset(IAssetComponentConnector connector, AssetComponentMod info) : base(connector, info.componentMemory as AbstractComponentMessage, info.configuredComponent, info.assetLabel, info.modId)
        {
            this.info = info;
        }

        public ComponentModAsset()
        {
        }
    }
}