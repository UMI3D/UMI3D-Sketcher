using DigitalTwinMaker.Assets.Preview;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using inetum.unityUtils.systemIO;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class ResourceItem : AbstractAssetItem
    {
        private ResourceInformation information;

        /// <summary>
        /// Used to create an empty Resource Item (from a save loading);
        /// </summary>
        /// <param name="resource"></param>
        public ResourceItem(string name, string id, bool canModify) : base(name, id, null, canModify)
        {
            Init();
        }

        public void SetInformation(ResourceInformation info)
        {
            this.information = info;

            TryToSetIcon();
        }

        /// <summary>
        /// Used to add a new resource item
        /// </summary>
        /// <param name="resource"></param>
        public ResourceItem(ResourceInformation resource, bool canModify) : base(resource.name, resource.id, null, canModify)
        {
            this.information = resource;
            Init();
        }

        private void Init()
        {
            this.canModify = true;
            this.Type = AssetType.SimpleResourceFile;
            this.defaultIcon = (AssetExplorerResource.FindIcon("File"));

            TryToSetIcon();

            this.shouldBeSaved = true;
        }

        /// <summary>
        /// Tries to set an icon if the resource is an image.
        /// </summary>
        private void TryToSetIcon()
        {
            if (this.information == null)
                return;

            string appRoot = System.IO.Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string resourcesDirRoot = Path.Combine(appRoot, TwinPlayer.resourcesPath);

            string filePath = "";
            if (this.information.formatPaths.ContainsKey("default"))
                filePath = this.information.formatPaths["default"];
            else
                filePath = this.information.formatPaths.First().Value;

            string fullPath = Path.Combine(resourcesDirRoot, filePath);

            PreviewGenerator.Instance.GeneratePreview(fullPath, (preview => SetIcon(preview)));
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            if (this.information != null)//information could happen when we load a save.
            {
                bool isLoadable = (this.information.type == ResourceInformation.RESOURCETYPE.TwinAsset) || (this.information.type == ResourceInformation.RESOURCETYPE.Product);
                (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateResourceUIItem(this, isLoadable);
            }

            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public ResourceInformation GetInformation()
        {
            return this.information;
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            SketchAPI.DeleteResource(this.information);
        }

        public override bool CanInitDelete()
        {
            return true;
        }
    }
}