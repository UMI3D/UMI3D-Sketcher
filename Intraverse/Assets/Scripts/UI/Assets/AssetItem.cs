using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;

using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents TwinAsset items for the AssetsPanel (UI).
    /// </summary>
    /// 
    public class AssetItem : AbstractAssetItem
    {
        private AssetInformation information;

        public AssetItem(AssetInformation info, bool canModify) : base(info.name, info.id, info.icon, canModify)
        {
            this.information = info;

            Init();
        }

        public AssetItem(string name, string id, bool canModify) : base(name, id, null, canModify)
        {
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.TwinAsset;
            this.defaultIcon = AssetExplorerResource.FindIcon(this.AssetName) ?? AssetExplorerResource.FindIcon("3DModel");
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateTwinAssetExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public AssetInformation GetInformation()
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