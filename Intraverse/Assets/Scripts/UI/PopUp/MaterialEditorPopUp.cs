using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using System;
using System.Collections;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class MaterialEditorPopUp : AbstractPopUp
    {
        public static event Action ClosePopUpClicked;
        public static event Action ValidatePopUpClicked;

        private VisualElement ContextualField;
        private MaterialAssetInspector currentMaterialAssetInspector;
        private DigitalTwinMaker.MaterialAsset.MaterialAsset currentMaterialAsset;
        private MaterialAsset.AbstractMaterialMessage originalMessage;
        public bool canEditMaterial = true;

        public MaterialEditorPopUp(VisualElement popUp) : base(popUp)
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
            Button closePopUp = this.popUp.Q<Button>("closeMaterialEditor");
            closePopUp.clickable.clicked += () =>
            {
                ClosePopUp();
                ClosePopUpClicked?.Invoke();
            };

            //Cancel Button
            Button cancelPopUp = this.popUp.Q<Button>("EditMaterialCancel");
            cancelPopUp.clickable.clicked += () =>
            {
                ClosePopUp();
                ClosePopUpClicked?.Invoke();
            };

            //Clear Button
            Button clearPopUp = this.popUp.Q<Button>("EditMaterialClear");
            clearPopUp.clickable.clicked += () =>
            {
                ClearPopUp();
            };

            // Add Button
            Button validatePopUp = this.popUp.Q<Button>("EditMaterialValidate");
            validatePopUp.clickable.clicked += () =>
            {
                ValidatePopUp();
                ValidatePopUpClicked.Invoke();
            };
        }

        public override void ValidatePopUp()
        {
            MaterialAsset.AbstractMaterialMessage msg = this.currentMaterialAssetInspector?.GetMessage();
            this.currentMaterialAsset.ReceiveMessage(msg);
            if (this.ContextualField.childCount > 0)
                this.ContextualField.Clear();
            ClosePopUp();
        }

        private void ClearPopUp()
        {
            this.currentMaterialAssetInspector?.Clear();
        }

        public override void ClosePopUp()
        {
            if (this.ContextualField.childCount > 0)
                this.ContextualField.Clear();
            base.ClosePopUp();
            this.canEditMaterial = true;
        }

        public override void OpenPopUp()
        {
            if (this.canEditMaterial)
            {
                base.OpenPopUp();
                this.canEditMaterial = false;
                if (this.ContextualField.childCount > 0)
                    this.ContextualField.Clear();
            }
        }

        public void SetPopUp(MaterialAssetInspector assetInspector, DigitalTwinMaker.MaterialAsset.MaterialAsset materialAsset)
        {
            if (!this.canEditMaterial)
            {
                this.currentMaterialAsset = materialAsset;
                this.currentMaterialAssetInspector = assetInspector;
                this.originalMessage = materialAsset.GetMessage();

                VisualElement inspector = this.currentMaterialAssetInspector.GetInspector();
                if (this.ContextualField.childCount > 0)
                    this.ContextualField.Clear();
                if (inspector != null)
                {
                    this.ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }

                this.currentMaterialAssetInspector.SetInspector(this.originalMessage);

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

