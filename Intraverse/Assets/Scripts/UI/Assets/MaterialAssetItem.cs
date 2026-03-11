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
        public MaterialAssetInformation ComponentInformation => information;

        private MaterialAssetInformation information;

        public MaterialAssetItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            information = new MaterialAssetInformation()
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
            information = info;
            Init();
        }

        private void Init()
        {

            this.Type = AssetType.Material;
            if (information != null)
                icon = (ComponentInspectorManager.Instance.FindComponentsUI(information.classInspectorFullName).componentIcon);
            defaultIcon = (ComponentInspectorManager.Instance.FindComponentsUI("DefaultMaterial").componentIcon);

            shouldBeSaved = true;
        }


        public void SetMaterial(string typeName)
        {
            information.id = typeName;
        }

        public virtual void SetInformation(MaterialAssetInformation information)
        {
            this.information = information;
        }

        public override (VisualElement, VisualElement) GetAssetExplorerUI()
        {
            (ThumbnailItemUI, InlineItemUI) = UIManager.Instance.assetsPanel.CreateComponentExplorerUIItem(this);
            return (ThumbnailItemUI, InlineItemUI);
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