
using DigitalTwinMaker.Scene;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class DataSourceItem : AbstractAssetItem
    {
        private readonly DataSource dataSource;

        public DataSourceItem(DataSource source, bool canModify) : base(source.name, canModify)
        {
            this.Type = AssetType.DataSource;
            this.dataSource = source;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = AssetsPanel.Instance.CreateDataSourceExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public DataSource GetDataSource()
        {
            return this.dataSource;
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