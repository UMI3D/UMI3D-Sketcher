using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class DownloadableProductItem : ProductItem
    {
        public enum DownloadableState { NotDownloaded, Downloading, Downloaded };

        public DownloadableState state { get; protected set; }
        protected DownloadableProductInformation downloadableProductInformation => this.information as DownloadableProductInformation;

        public DownloadableProductItem(DownloadableProductInformation info, bool canModify) : base(info, canModify)
        {
            this.state = info.downloaded ? DownloadableState.Downloaded : DownloadableState.NotDownloaded;

            SetIcon();
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateProductExplorerUIItem(this, this.state == DownloadableState.Downloaded);

            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public override void Select(bool refreshUI = false)
        {
            if (this.state == DownloadableState.NotDownloaded)
            {
                this.state = DownloadableState.Downloading;

                SetIcon();

                PlayAPI.DownloadProduct(this.downloadableProductInformation,
                    () => { this.state = DownloadableState.Downloaded; SetIcon(); },
                    () => { this.state = DownloadableState.NotDownloaded; SetIcon(); });

                base.Select(true);
            }
            else
                base.Select(refreshUI);
        }

        private void SetIcon()
        {
            switch (this.state)
            {
                case DownloadableState.NotDownloaded:
                    this.defaultIcon = AssetExplorerResource.FindIcon("3DModelToDownload");
                    break;
                case DownloadableState.Downloading:
                    this.defaultIcon = AssetExplorerResource.FindIcon("3DModelDownloading");
                    break;
                case DownloadableState.Downloaded:
                    this.defaultIcon = AssetExplorerResource.FindIcon("3DModel");
                    break;
                default:
                    this.defaultIcon = AssetExplorerResource.FindIcon("3DModel");
                    Debug.LogWarning("Forgot to set an icon for new downloadedProductItem state " + this.state.ToString());
                    break;
            }

            if (this.parent is AssetsLibraryItem assetLib)
                AssetsPanel.Instance.OnUpdateAssetExplorer(assetLib);
        }

        public override Texture2D GetIcon()
        {
            return this.state == DownloadableState.Downloaded ? base.GetIcon() : this.defaultIcon;
        }

        public void Update()
        {
            if (this.state == DownloadableState.Downloaded)
            {
                this.state = DownloadableState.Downloading;

                SetIcon();

                PlayAPI.UpdateProduct(this.downloadableProductInformation,
                       () => { this.state = DownloadableState.Downloaded; SetIcon(); },
                       () => { this.state = DownloadableState.NotDownloaded; SetIcon(); });
            }
        }

        public void Delete()
        {
            if (this.state == DownloadableState.Downloaded)
            {
                this.state = DownloadableState.Downloading;

                SetIcon();

                PlayAPI.DeleteProduct(this.downloadableProductInformation,
                       () => { this.state = DownloadableState.NotDownloaded; SetIcon(); },
                       () => { this.state = DownloadableState.Downloaded; SetIcon(); });
            }
        }
    }
}
