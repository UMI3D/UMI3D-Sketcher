using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    public class FolderItem : AssetsLibraryItem
    {

        public FolderItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            Init(AssetType.Folder);
        }
        /// <summary>
        /// To create a simple Folder
        /// </summary>
        public FolderItem(string name, bool canModify, AssetType type = AssetType.Folder) : base(name, canModify)
        {
            Init(type);
        }

        /// <summary>
        /// To create a folders from save loading
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public FolderItem(string name, string id, bool canModify, AssetType type = AssetType.Folder) : base(name, id, canModify)
        {
            Init(type);
        }

        /// <summary>
        /// Only used to create the root node.
        /// </summary>
        /// <param name="name"></param>
        public FolderItem(string name, VisualElement Foldout) : base(name, "-1", true)
        {
            this.Type = AssetType.Project;
            this.Foldout = Foldout;//AssetsPanel.instance.CreateAssetsLibraryItem(this, AssetExplorerResource.FindIcon("Project"));
            defaultIcon = (AssetExplorerResource.FindIcon("FolderExplorer"));
        }

        private void Init(AssetType assetType)
        {
            this.Type = assetType;

            string iconName = "";

            switch (assetType)
            {
                case AssetType.Libraries:
                case AssetType.Project:
                    iconName = "Project";
                    break;
                case AssetType.Folder:
                default:
                    iconName = "FolderExplorer";
                    break;
            }

            defaultIcon = (AssetExplorerResource.FindIcon(iconName));
            Foldout = AssetsPanel.Instance.CreateAssetsLibraryItem(this, GetIcon());
            Foldout.name = "AssetLibraryFolderItem-" + AssetName;
            shouldBeSaved = true;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (ThumbnailItemUI, InlineItemUI) = AssetsPanel.Instance.CreateClickableAssetExplorerUIItem(this, true);
            return (ThumbnailItemUI, InlineItemUI);
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            if (Id != "-1")
            {
                Delete(updateAssetExplorer);
            }
        }
        public override bool CanInitDelete()
        {
            if (Id != "-1" && canModify)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

