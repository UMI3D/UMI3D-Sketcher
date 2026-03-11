using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using System.Collections;
using UnityEngine;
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
                return type.CompareTo(obj);
            }
        }

        private void BindUI()
        {
            ContextualField = popUp.Q<VisualElement>("ContextualField");

            //Close Button
            Button closePopUp = popUp.Q<Button>("closeScriptableObjectEditor");
            closePopUp.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel Button
            Button cancelPopUp = popUp.Q<Button>("EditScriptableObjectCancel");
            cancelPopUp.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear Button
            Button clearPopUp = popUp.Q<Button>("EditScriptableObjectClear");
            clearPopUp.clickable.clicked += () =>
            {
                this.ClearPopUp();
            };

            // Add Button
            Button validatePopUp = popUp.Q<Button>("EditScriptableObjectValidate");
            validatePopUp.clickable.clicked += () =>
            {
                this.ValidatePopUp();
            };
        }

        public override void ValidatePopUp()
        {
            ScriptableObjectAsset.AbstractScriptableObjectMessage msg = currentScriptableObjectAssetInspector?.GetMessage();
            currentScriptableObjectAsset.ReceiveMessage(msg);
            if (ContextualField.childCount > 0)
                ContextualField.Clear();
            ClosePopUp();
        }

        private void ClearPopUp()
        {
            currentScriptableObjectAssetInspector?.Clear();
        }

        public override void ClosePopUp()
        {
            if (ContextualField.childCount > 0)
                ContextualField.Clear();
            base.ClosePopUp();
            canEditScriptableObject = true;
        }

        public override void OpenPopUp()
        {
            if (canEditScriptableObject)
            {
                base.OpenPopUp();
                canEditScriptableObject = false;
                if (ContextualField.childCount > 0)
                    ContextualField.Clear();
            }
        }

        public void SetPopUp(ScriptableObjectAssetInspector assetInspector, DigitalTwinMaker.ScriptableObjectAsset.ScriptableObjectAsset scriptableObjectAsset)
        {
            if (!canEditScriptableObject)
            {
                currentScriptableObjectAsset = scriptableObjectAsset;
                currentScriptableObjectAssetInspector = assetInspector;
                originalMessage = scriptableObjectAsset.GetMessage();

                VisualElement inspector = currentScriptableObjectAssetInspector.GetInspector();
                if (ContextualField.childCount > 0)
                    ContextualField.Clear();
                if (inspector != null)
                {
                    ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }
                currentScriptableObjectAssetInspector.SetInspector(originalMessage);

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

