using DigitalTwinMaker.Assets;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.UI;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// This class represents a custom VisualElement which can be used as an input to set 2D or 3D asset.
    /// </summary>
    [System.Obsolete("Use InspectorAssetField instead")]
    public class CustomAssetInput : VisualElement
    {
        // UxmlFactory and UxmlTraits allow UIBuilder to use CardElement as a building block
        public new class UxmlFactory : UxmlFactory<CustomAssetInput, UxmlTraits> { }
        public new class UxmlTraits : VisualElement.UxmlTraits { }

        private Label label;
        private Label assetInputPlaceHolder;
        private VisualElement assetInputPreview;
        private VisualElement assetInputPreviewContainer;
        private Label assetNameLabel;
        private Label customAssetInputError;
        private Button deleteBtn;

        public delegate void OnValueChangedDelegate(IDragForAssetInput val);
        public event OnValueChangedDelegate OnValueChanged;

        private IDragForAssetInput value;

        public IDragForAssetInput Value => value;

        private Predicate<IDragForAssetInput> checkIfAllowedPredicate;
        private bool usePlaceHolder = false;

        /// <summary>
        /// Inits the different fields of this custom element.
        /// 
        /// Precondition : the visual element <CustomAssetInput></CustomAssetInput> must contain certain tags and elements.
        /// </summary>
        /// <param name="label"></param>
        /// <param name="checkIfAllowedPredicate">Predicates which will be used to check if an <see cref="IDragForAssetInput"/> is valid for tis input</param>
        /// <param name="placeholder">If different from "", it will be displayed will <see cref="Value"/> is null</param>
        public void SetUp(string label, Predicate<IDragForAssetInput> checkIfAllowedPredicate, string placeholder = "")
        {
            this.label = this.Q<Label>("assetInputLabel");
            assetInputPreview = this.Q<VisualElement>("assetInputPreview");
            assetInputPreviewContainer = this.Q<VisualElement>("assetInputPreviewContainer");
            assetNameLabel = this.Q<Label>("assetNameLabel");
            customAssetInputError = this.Q<Label>("customAssetInputError");
            deleteBtn = this.Q<Button>("deleteBtn");
            assetInputPlaceHolder = this.Q<Label>("assetInputPlaceHolder");

            customAssetInputError.style.display = DisplayStyle.None;

            if (label == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name : assetInputLabel");
            if (assetInputPreview == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a VisualElement with the name : assetInputPreview");
            if (assetInputPreviewContainer == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a VisualElement with the name : assetInputPreviewContainer");
            if (assetNameLabel == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name : assetNameLabel");
            if (customAssetInputError == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name :  customAssetInputError");
            if (deleteBtn == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name :  deleteBtn");
            if (assetInputPlaceHolder == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name :  assetInputPlaceHolder");

            if (this.label != null)
                this.label.text = label;

            this.checkIfAllowedPredicate = checkIfAllowedPredicate;

            if (!string.IsNullOrEmpty(placeholder))
            {
                assetInputPlaceHolder.text = placeholder;
                usePlaceHolder = true;
            }
            else
            {
                assetInputPlaceHolder.style.display = DisplayStyle.None;
            }

            assetInputPreviewContainer.AddManipulator(new DropManipulator(DragType.DragAssetInput));

            DragAndDropRuntime.OnDragSuccessEvent += (VisualElement dropZone, object droppedObject, DragType type) =>
            {
                if (type != DragType.DragAssetInput)
                    return;

                if (dropZone != assetInputPreviewContainer)
                    return;

                var elementDropped = (IDragForAssetInput)droppedObject;
                if (elementDropped == null)
                    return;

                if (!checkIfAllowedPredicate(elementDropped))
                    return;

                SetValue(elementDropped);
            };

            deleteBtn.clickable.clicked += () => { SetNullValue(); };
        }

        /// <summary>
        /// Sets  <see cref="Value"/> without triggering OnValueChanged event.
        /// </summary>
        /// <param name="value"></param>
        public void SetValueWithoutNotify(IDragForAssetInput value)
        {
            if (this.value is AbstractAssetItem asset)
                asset.onIconChanged.RemoveListener(UpdateUI);
            if (value is AbstractAssetItem newAsset)
                newAsset.onIconChanged.AddListener(UpdateUI);


            if (value == null)
            {
                SetNullValue(false);
            }
            else if (checkIfAllowedPredicate(value))
            {
                this.value = value;
                UpdateUI();
            }
            else
                SketchAPI.Log("This file is not allowed for this input", LOG_SEVERITY.Medium);

            customAssetInputError.style.display = DisplayStyle.None;
        }

        /// <summary>
        /// Sets <see cref="Value"/>.
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(IDragForAssetInput value)
        {
            if (this.value != value)
            {
                OnValueChanged?.Invoke(value);
            }
            SetValueWithoutNotify(value);
        }

        private void SetNullValue(bool notify = true)
        {
            this.value = null;

            if (notify)
                OnValueChanged?.Invoke(value);

            assetNameLabel.text = string.Empty;
            assetInputPreview.style.backgroundImage = null;
            deleteBtn.style.display = DisplayStyle.None;
            if (usePlaceHolder)
                assetInputPlaceHolder.style.display = DisplayStyle.Flex;
        }

        /// <summary>
        /// Updates the UI when a value different from null is set.
        /// </summary>
        private void UpdateUI()
        {
            (string name, Texture2D preview) = value.GetDescription();
            assetNameLabel.text = name;
            assetInputPreview.style.backgroundImage = preview;
            deleteBtn.style.display = DisplayStyle.Flex;
            assetInputPlaceHolder.style.display = DisplayStyle.None;
        }

        /// <summary>
        /// Displays an error message for users.
        /// </summary>
        /// <param name="message"></param>
        public void DisplayErrorMessage(string message)
        {
            customAssetInputError.style.display = DisplayStyle.Flex;
            customAssetInputError.text = message;
        }

    }

    public interface IDragForAssetInput
    {
        (string name, Texture2D preview) GetDescription();
    }
}