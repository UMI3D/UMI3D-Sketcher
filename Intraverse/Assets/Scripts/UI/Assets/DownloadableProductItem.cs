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
        protected DownloadableProductInformation downloadableProductInformation => information as DownloadableProductInformation;

        public DownloadableProductItem(DownloadableProductInformation info, bool canModify) : base(info, canModify)
        {
            state = info.downloaded ? DownloadableState.Downloaded : DownloadableState.NotDownloaded;

            SetIcon();
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (ThumbnailItemUI, InlineItemUI) = UIManager.Instance.assetsPanel.CreateProductExplorerUIItem(this, state == DownloadableState.Downloaded);

            return (ThumbnailItemUI, InlineItemUI);
        }

        public override void Select(bool refreshUI = false)
        {
            if (state == DownloadableState.NotDownloaded)
            {
                state = DownloadableState.Downloading;

                SetIcon();

                PlayAPI.DownloadProduct(downloadableProductInformation,
                    () => { state = DownloadableState.Downloaded; SetIcon(); },
                    () => { state = DownloadableState.NotDownloaded; SetIcon(); });

                base.Select(true);
            }
            else
                base.Select(refreshUI);
        }

        private void SetIcon()
        {
            switch (state)
            {
                case DownloadableState.NotDownloaded:
                    defaultIcon = AssetExplorerResource.FindIcon("3DModelToDownload");
                    break;
                case DownloadableState.Downloading:
                    defaultIcon = AssetExplorerResource.FindIcon("3DModelDownloading");
                    break;
                case DownloadableState.Downloaded:
                    defaultIcon = AssetExplorerResource.FindIcon("3DModel");
                    break;
                default:
                    defaultIcon = AssetExplorerResource.FindIcon("3DModel");
                    Debug.LogWarning("Forgot to set an icon for new downloadedProductItem state " + state.ToString());
                    break;
            }

            var assetLib = parent as AssetsLibraryItem;

            if (assetLib != null)
                AssetsPanel.Instance.OnUpdateAssetExplorer(assetLib);
        }

        public override Texture2D GetIcon()
        {
            return state == DownloadableState.Downloaded ? base.GetIcon() : defaultIcon;
        }

        public void Update()
        {
            if (state == DownloadableState.Downloaded)
            {
                state = DownloadableState.Downloading;

                SetIcon();

                PlayAPI.UpdateProduct(downloadableProductInformation,
                       () => { state = DownloadableState.Downloaded; SetIcon(); },
                       () => { state = DownloadableState.NotDownloaded; SetIcon(); });
            }
        }

        public void Delete()
        {
            if (state == DownloadableState.Downloaded)
            {
                state = DownloadableState.Downloading;

                SetIcon();

                PlayAPI.DeleteProduct(downloadableProductInformation,
                       () => { state = DownloadableState.NotDownloaded; SetIcon(); },
                       () => { state = DownloadableState.Downloaded; SetIcon(); });
            }
        }
    }
}
