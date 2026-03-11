
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class ProductModelItem : AbstractAssetItem
    {
        protected ProductInformation productInformation;

        public ProductModelItem(ProductInformation info, bool canModify) : this(info, info.name, info.id, canModify)
        {
            this.defaultIcon = (AssetExplorerResource.FindIcon("3DModel"));
        }

        protected ProductModelItem(ProductInformation info, string name, string id, bool canModify) : base(name, id, null, canModify)
        {
            this.Type = AssetType.ProductModel;
            this.productInformation = info;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateProductModelExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public ProductInformation GetInformation()
        {
            return this.productInformation;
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
