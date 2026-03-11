using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker.Assets
{
    public class ResourceScriptableObjectItem : ResourceItem
    {
        public ResourceInformation resourceInformation;

        public ResourceScriptableObjectItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            OverrideType();
        }

        public ResourceScriptableObjectItem(ResourceInformation info, bool canModify) : base(info, canModify)
        {
            this.resourceInformation = info;
            OverrideType();
        }

        private void OverrideType()
        {
            this.Type = AssetType.ScriptableObject;
        }
    }
}