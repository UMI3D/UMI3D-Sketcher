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
        public AssetComponentInformation ComponentInformation => information;

        private readonly AssetComponentInformation information;

        public ComponentItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            information = new AssetComponentInformation(name, id);
            Init();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">The ID is the TypeName of the component</param>
        public ComponentItem(AssetComponentInformation info, bool canModify) : base(info.name, info.id, null, canModify)
        {
            information = info;
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.Component;
            if (information != null)
                icon = (ComponentInspectorManager.Instance.FindComponentsUI(information.baseId).componentIcon);
            defaultIcon = (ComponentInspectorManager.Instance.FindComponentsUI("DefaultComponent").componentIcon);

            shouldBeSaved = true;
        }


        public void SetComponent(string typeName)
        {
            information.baseId = typeName;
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