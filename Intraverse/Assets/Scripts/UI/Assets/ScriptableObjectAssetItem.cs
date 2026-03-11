using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.ScriptableObjectAsset;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;
using static PlayAPI;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents Component items for the AssetsPanel (UI).
    /// </summary>
    public class ScriptableObjectAssetItem : AbstractAssetItem
    {
        public ScriptableObjectAssetInformation ComponentInformation => this.information;

        private ScriptableObjectAssetInformation information;

        public ScriptableObjectAssetItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            this.information = new ScriptableObjectAssetInformation()
            {
                id = id,
                label = name,
            };
            Init();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">The ID is the TypeName of the component</param>
        public ScriptableObjectAssetItem(ScriptableObjectAssetInformation info, bool canModify) : base(info.label, info.id, null, canModify)
        {
            this.information = info;
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.ScriptableObject;

            if (this.information != null)
            {
                this.information.assetName = this.AssetName;
                this.icon = (ComponentInspectorManager.Instance.FindComponentsUI(this.information.classInspectorFullName).componentIcon);
            }

            this.defaultIcon = (ComponentInspectorManager.Instance.FindComponentsUI("DefaultScriptableObject").componentIcon);

            this.shouldBeSaved = true;
        }

        public void SetScriptableObject(string typeName)
        {
            this.information.id = typeName;
        }

        public virtual void SetInformation(ScriptableObjectAssetInformation information)
        {
            this.information = information;
        }

        public override void SetName(string name, bool checkIfAllowed = true)
        {
            base.SetName(name, checkIfAllowed);

            ScriptableObjectAsset.ScriptableObjectAsset scriptableObjectAsset = ScriptableObjectAssetManager.Instance.GetScriptableObjectAsset(this.information.id);
            switch (scriptableObjectAsset)
            {
                default:
                    break;
            }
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