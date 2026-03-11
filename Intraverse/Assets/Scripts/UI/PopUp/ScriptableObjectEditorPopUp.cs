using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using System.Collections;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class ScriptableObjectEditorPopUp : AbstractPopUp
    {
        private VisualElement ContextualField;
        private ScriptableObjectAssetInspector currentScriptableObjectAssetInspector;
        private DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAsset currentScriptableObjectAsset;
        private ScriptableObjectAsset.AbstractScriptableObjectMessage originalMessage;
        public bool canEditScriptableObject = true;

        public ScriptableObjectEditorPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private class ConnectorCreator : System.IComparable
        {
            public string type;
            public Connector.ConnectorCreateFieldInspector connectorCreate;

            public ConnectorCreator(string type, ConnectorCreateFieldInspector connectorCreate)
            {
                this.type = type;
                this.connectorCreate = connectorCreate;
            }

            public int CompareTo(object obj)
            {
                return this.type.CompareTo(obj);
            }
        }

        private void BindUI()
        {
            this.ContextualField = this.popUp.Q<VisualElement>("ContextualField");

            //Close Button
            Button closePopUp = this.popUp.Q<Button>("closeScriptableObjectEditor");
            closePopUp.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel Button
            Button cancelPopUp = this.popUp.Q<Button>("EditScriptableObjectCancel");
            cancelPopUp.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear Button
            Button clearPopUp = this.popUp.Q<Button>("EditScriptableObjectClear");
            clearPopUp.clickable.clicked += () =>
            {
                ClearPopUp();
            };

            // Add Button
            Button validatePopUp = this.popUp.Q<Button>("EditScriptableObjectValidate");
            validatePopUp.clickable.clicked += () =>
            {
                ValidatePopUp();
            };
        }

        public override void ValidatePopUp()
        {
            ScriptableObjectAsset.AbstractScriptableObjectMessage msg = this.currentScriptableObjectAssetInspector?.GetMessage();
            this.currentScriptableObjectAsset.ReceiveMessage(msg);
            if (this.ContextualField.childCount > 0)
                this.ContextualField.Clear();
            ClosePopUp();
        }

        private void ClearPopUp()
        {
            this.currentScriptableObjectAssetInspector?.Clear();
        }

        public override void ClosePopUp()
        {
            if (this.ContextualField.childCount > 0)
                this.ContextualField.Clear();
            base.ClosePopUp();
            this.canEditScriptableObject = true;
        }

        public override void OpenPopUp()
        {
            if (this.canEditScriptableObject)
            {
                base.OpenPopUp();
                this.canEditScriptableObject = false;
                if (this.ContextualField.childCount > 0)
                    this.ContextualField.Clear();
            }
        }

        public void SetPopUp(ScriptableObjectAssetInspector assetInspector, DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAsset scriptableObjectAsset)
        {
            if (!this.canEditScriptableObject)
            {
                this.currentScriptableObjectAsset = scriptableObjectAsset;
                this.currentScriptableObjectAssetInspector = assetInspector;
                this.originalMessage = scriptableObjectAsset.GetMessage();

                VisualElement inspector = this.currentScriptableObjectAssetInspector.GetInspector();
                if (this.ContextualField.childCount > 0)
                    this.ContextualField.Clear();
                if (inspector != null)
                {
                    this.ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }

                this.currentScriptableObjectAssetInspector.SetInspector(this.originalMessage);

                UIManager.StartCoroutine(CenterPopUpNextFrame());
            }
        }

        private IEnumerator CenterPopUpNextFrame()
        {
            yield return 0;
            CenterPopUp();
        }
    }
}

