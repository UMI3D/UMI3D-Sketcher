using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.ScriptableObjectAsset;
using DigitalTwinMaker.Connector;
using UnityEngine.UIElements;
using static PlayAPI;

namespace DigitalTwinMaker.Assets
{
    /// <summary>
    /// This class represents Component items for the AssetsPanel (UI).
    /// </summary>
    public class ScriptableObjectAssetItem : AbstractAssetItem
    {
        public ScriptableObjectAssetInformation ComponentInformation => information;

        private ScriptableObjectAssetInformation information;

        public ScriptableObjectAssetItem(string name, string id, bool canModify) : base(name, id, canModify)
        {
            information = new ScriptableObjectAssetInformation()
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
            information = info;
            Init();
        }

        private void Init()
        {
            this.Type = AssetType.ScriptableObject;

            if (information != null)
            {
                information.assetName = AssetName;
                icon = (ComponentInspectorManager.Instance.FindComponentsUI(information.classInspectorFullName).componentIcon);
            }
                
            defaultIcon = (ComponentInspectorManager.Instance.FindComponentsUI("DefaultScriptableObject").componentIcon);

            shouldBeSaved = true;
        }


        public void SetScriptableObject(string typeName)
        {
            information.id = typeName;
        }

        public virtual void SetInformation(ScriptableObjectAssetInformation information)
        {
            this.information = information;
        }

        public override void SetName(string name, bool checkIfAllowed = true)
        {
            base.SetName(name, checkIfAllowed);

            ScriptableObjectAsset.ScriptableObjectAsset scriptableObjectAsset = ScriptableObjectAssetManager.Instance.GetScriptableObjectAsset(information.id);
            switch (scriptableObjectAsset)
            {
                default:
                    break;
            }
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