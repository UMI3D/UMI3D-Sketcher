using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents Product (Plt) items for the AssetsPanel (UI).
    /// </summary>
    public class ProductItem : AbstractAssetItem
    {
        protected ProductInformation information;

        /// <summary>
        /// Used when a new ProductItem is added
        /// </summary>
        /// <param name="connector"></param>
        public ProductItem(ProductInformation info, bool canModify) : base(info.name, info.id, canModify)
        {
            this.information = info;

            Init();
        }

        /// <summary>
        /// Used when a product is added from save loading
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public ProductItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.Product;
            this.defaultIcon = AssetExplorerResource.FindIcon(this.AssetName) ?? AssetExplorerResource.FindIcon("3DModel");
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateProductExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public ProductInformation GetInformation()
        {
            return this.information;
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            return;
        }

        public override bool CanInitDelete()
        {
            return false;
        }
    }
}

