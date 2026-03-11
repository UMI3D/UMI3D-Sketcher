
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
            dataSource = source;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (ThumbnailItemUI, InlineItemUI) = AssetsPanel.Instance.CreateDataSourceExplorerUIItem(this);
            return (ThumbnailItemUI, InlineItemUI);
        }

        public DataSource GetDataSource()
        {
            return dataSource;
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