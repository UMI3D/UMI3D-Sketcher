using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;
using static PlayAPI;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents Component items for the AssetsPanel (UI).
    /// </summary>
    public class MaterialAssetItem : AbstractAssetItem
    {
        public MaterialAssetInformation ComponentInformation => this.information;

        private MaterialAssetInformation information;

        public MaterialAssetItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            this.information = new MaterialAssetInformation()
            {
                id = id,
                label = name
            };
            Init();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">The ID is the TypeName of the component</param>
        public MaterialAssetItem(MaterialAssetInformation info, bool canModify) : base(info.label, info.id, null, canModify)
        {
            this.information = info;
            Init();
        }

        private void Init()
        {

            this.Type = AssetType.Material;
            if (this.information != null)
                this.icon = (ComponentInspectorManager.Instance.FindComponentsUI(this.information.classInspectorFullName).componentIcon);
            this.defaultIcon = (ComponentInspectorManager.Instance.FindComponentsUI("DefaultMaterial").componentIcon);

            this.shouldBeSaved = true;
        }

        public void SetMaterial(string typeName)
        {
            this.information.id = typeName;
        }

        public virtual void SetInformation(MaterialAssetInformation information)
        {
            this.information = information;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (this.ThumbnailItemUI, this.InlineItemUI) = UIManager.Instance.assetsPanel.CreateComponentExplorerUIItem(this);
            return (this.ThumbnailItemUI, this.InlineItemUI);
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