using DigitalTwinMaker.Connector;
using UnityEngine;

namespace Dreamtime.Modding.Import
{
    public class ModProduct : ProductInformation
    {
        public Mod info;

        public ModProduct() : base()
        {
        }

        public ModProduct(Mod info) : base()
        {
            this.info = info;
            if (info is GenericAssetMod genericAssetMod)
                this.pathInExplorer = genericAssetMod.assetPath;
        }

        public ModProduct(IConnector connector, Mod info, Texture2D icon) : base(connector, null, info.modName, info.modId)
        {
            this.info = info;
            this.icon = icon;

            if (info is GenericAssetMod genericAssetMod)
                this.pathInExplorer = genericAssetMod.assetPath;
        }
    }
}