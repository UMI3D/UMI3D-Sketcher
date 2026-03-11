using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker.Assets
{
    // used for default pose detection
    public class AssetPoseItem : AssetItem
    {
        public AssetPoseItem(AssetInformation info, bool canModify) : base(info, canModify)
        {
            this.Type = AssetType.Pose;
        }

        public AssetPoseItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            this.Type = AssetType.Pose;
        }
    }
}
