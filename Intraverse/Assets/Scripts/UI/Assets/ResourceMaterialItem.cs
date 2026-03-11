using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker.Assets
{
    public class ResourceMaterialItem : ResourceItem
    {
        public ResourceInformation resourceInformation;

        public ResourceMaterialItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            OverrideType();
        }

        public ResourceMaterialItem(ResourceInformation info, bool canModify) : base(info, canModify)
        {
            this.resourceInformation = info;
            OverrideType();
        }

        private void OverrideType()
        {
            this.Type = AssetType.ResourceMaterial;
            this.defaultIcon = (AssetExplorerResource.FindIcon("Material"));
        }
    }
}