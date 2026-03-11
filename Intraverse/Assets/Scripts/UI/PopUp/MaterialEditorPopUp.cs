using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.UI;
using System;
using System.Collections;
using UnityEngine;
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
                return type.CompareTo(obj);
            }
        }

        private void BindUI()
        {
            ContextualField = popUp.Q<VisualElement>("ContextualField");

            //Close Button
            Button closePopUp = popUp.Q<Button>("closeMaterialEditor");
            closePopUp.clickable.clicked += () =>
            {
                ClosePopUp();
                ClosePopUpClicked?.Invoke();
            };

            //Cancel Button
            Button cancelPopUp = popUp.Q<Button>("EditMaterialCancel");
            cancelPopUp.clickable.clicked += () =>
            {
                ClosePopUp();
                ClosePopUpClicked?.Invoke();
            };

            //Clear Button
            Button clearPopUp = popUp.Q<Button>("EditMaterialClear");
            clearPopUp.clickable.clicked += () =>
            {
                this.ClearPopUp();
            };

            // Add Button
            Button validatePopUp = popUp.Q<Button>("EditMaterialValidate");
            validatePopUp.clickable.clicked += () =>
            {
                this.ValidatePopUp();
                ValidatePopUpClicked.Invoke();
            };
        }

        public override void ValidatePopUp()
        {
            MaterialAsset.AbstractMaterialMessage msg = currentMaterialAssetInspector?.GetMessage();
            currentMaterialAsset.ReceiveMessage(msg);
            if (ContextualField.childCount > 0)
                ContextualField.Clear();
            ClosePopUp();
        }

        private void ClearPopUp()
        {
            currentMaterialAssetInspector?.Clear();
        }

        public override void ClosePopUp()
        {
            if (ContextualField.childCount > 0)
                ContextualField.Clear();
            base.ClosePopUp();
            canEditMaterial = true;
        }

        public override void OpenPopUp()
        {
            if (canEditMaterial)
            {
                base.OpenPopUp();
                canEditMaterial = false;
                if (ContextualField.childCount > 0)
                    ContextualField.Clear();
            }
        }

        public void SetPopUp(MaterialAssetInspector assetInspector, DigitalTwinMaker.MaterialAsset.MaterialAsset materialAsset)
        {
            if (!canEditMaterial)
            {
                currentMaterialAsset = materialAsset;
                currentMaterialAssetInspector = assetInspector;
                originalMessage = materialAsset.GetMessage();


                VisualElement inspector = currentMaterialAssetInspector.GetInspector();
                if (ContextualField.childCount > 0)
                    ContextualField.Clear();
                if (inspector != null)
                {
                    ContextualField.Add(inspector);
                    inspector.StretchToParentWidth_Working();
                }
                currentMaterialAssetInspector.SetInspector(originalMessage);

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

