using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents Product a item, imported locally for the AssetsPanel (UI).
    /// </summary>
    public class ResourceProductItem : ResourceItem
    {
        /// <summary>
        /// Used to create an empty ResourceProductItem (from a save loading)
        /// </summary>
        /// <param name="info"></param>
        public ResourceProductItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            Init();
        }

        /// <summary>
        /// Used to create a new ResourceItem
        /// </summary>
        /// <param name="info"></param>
        public ResourceProductItem(ResourceInformation info, bool canModify) : base(info, canModify)
        {
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.Product;
            this.defaultIcon = (AssetExplorerResource.FindIcon("3DModel"));
        }
    }
}