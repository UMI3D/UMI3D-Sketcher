using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker.Assets
{
    public class ResourceTwinAssetItem : ResourceItem
    {
        public ResourceTwinAssetItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            OverrideType();
        }

        public ResourceTwinAssetItem(ResourceInformation info, bool canModify) : base(info, canModify)
        {
            OverrideType();
        }

        private void OverrideType()
        {
            this.Type = AssetType.TwinAsset;
            this.defaultIcon = (AssetExplorerResource.FindIcon("3DModel"));
        }
    }
}