using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker.Assets
{
    public class ResourcePoseItem : ResourceItem
    {
        public ResourceInformation resourceInformation;

        public ResourcePoseItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            OverrideType();
        }

        public ResourcePoseItem(ResourceInformation info, bool canModify) : base(info, canModify)
        {
            resourceInformation = info;
            OverrideType();
        }

        private void OverrideType()
        {
            this.Type = AssetType.Pose;
            defaultIcon = (AssetExplorerResource.FindIcon("Pose"));
        }
    }
}