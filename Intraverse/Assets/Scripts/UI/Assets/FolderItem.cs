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
            this.defaultIcon = (AssetExplorerResource.FindIcon("FolderExplorer"));
        }

        private void Init(AssetType assetType)
        {
            this.Type = assetType;
            string iconName = assetType switch
            {
                AssetType.Libraries or AssetType.Project => "Project",
                _ => "FolderExplorer",
            };
            this.defaultIcon = (AssetExplorerResource.FindIcon(iconName));
            this.Foldout = AssetsPanel.Instance.CreateAssetsLibraryItem(this, GetIcon());
            this.Foldout.name = "AssetLibraryFolderItem-" + this.AssetName;
            this.shouldBeSaved = true;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = AssetsPanel.Instance.CreateClickableAssetExplorerUIItem(this, true);
            return (this.ThumbnailItemUI, this.InlineItemUI);
        }

        public override void InitDelete(bool updateAssetExplorer = true)
        {
            if (this.Id != "-1")
            {
                Delete(updateAssetExplorer);
            }
        }
        public override bool CanInitDelete()
        {
            if (this.Id != "-1" && this.canModify)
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

