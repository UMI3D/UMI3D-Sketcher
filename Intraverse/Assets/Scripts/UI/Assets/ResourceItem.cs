using DigitalTwinMaker.Assets.Preview;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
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
            information = info;

            TryToSetIcon();
        }

        /// <summary>
        /// Used to add a new resource item
        /// </summary>
        /// <param name="resource"></param>
        public ResourceItem(ResourceInformation resource, bool canModify) : base(resource.name, resource.id, null, canModify)
        {
            information = resource;
            Init();
        }

        private void Init()
        {
            canModify = true;
            this.Type = AssetType.SimpleResourceFile;
            defaultIcon = (AssetExplorerResource.FindIcon("File"));

            TryToSetIcon();

            shouldBeSaved = true;
        }

        /// <summary>
        /// Tries to set an icon if the resource is an image.
        /// </summary>
        private void TryToSetIcon()
        {
            if (information == null)
                return;

            string appRoot = System.IO.Path.GetFullPath(UnityEngine.Application.dataPath + "/../");
            string resourcesDirRoot = inetum.unityUtils.Path.Combine(appRoot, TwinPlayer.resourcesPath);

            string filePath = "";
            if (information.formatPaths.ContainsKey("default"))
                filePath = information.formatPaths["default"];
            else
                filePath = information.formatPaths.First().Value;

            string fullPath = inetum.unityUtils.Path.Combine(resourcesDirRoot, filePath);

            PreviewGenerator.Instance.GeneratePreview(fullPath, (preview => SetIcon(preview)));
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            if (information != null)//information could happen when we load a save.
            {
                bool isLoadable = (information.type == ResourceInformation.RESOURCETYPE.TwinAsset) || (information.type == ResourceInformation.RESOURCETYPE.Product);
                (ThumbnailItemUI, InlineItemUI) = UIManager.Instance.assetsPanel.CreateResourceUIItem(this, isLoadable);
            }

            return (ThumbnailItemUI, InlineItemUI);
        }

        public ResourceInformation GetInformation()
        {
            return information;
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            SketchAPI.DeleteResource(information);
        }

        public override bool CanInitDelete()
        {
            return true;
        }

    }
}