using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents Component items for the AssetsPanel (UI).
    /// </summary>
    public class ComponentItem : AbstractAssetItem
    {
        public AssetComponentInformation ComponentInformation => this.information;

        private readonly AssetComponentInformation information;

        public ComponentItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            this.information = new AssetComponentInformation(name, id);
            Init();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">The ID is the TypeName of the component</param>
        public ComponentItem(AssetComponentInformation info, bool canModify) : base(info.name, info.id, null, canModify)
        {
            this.information = info;
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.Component;
            if (this.information != null)
                this.icon = (ComponentInspectorManager.Instance.FindComponentsUI(this.information.baseId).componentIcon);
            this.defaultIcon = (ComponentInspectorManager.Instance.FindComponentsUI("DefaultComponent").componentIcon);

            this.shouldBeSaved = true;
        }

        public void SetComponent(string typeName)
        {
            this.information.baseId = typeName;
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