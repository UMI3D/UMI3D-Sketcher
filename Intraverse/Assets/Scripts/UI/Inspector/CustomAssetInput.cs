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

        public IDragForAssetInput Value => this.value;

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
            this.assetInputPreview = this.Q<VisualElement>("assetInputPreview");
            this.assetInputPreviewContainer = this.Q<VisualElement>("assetInputPreviewContainer");
            this.assetNameLabel = this.Q<Label>("assetNameLabel");
            this.customAssetInputError = this.Q<Label>("customAssetInputError");
            this.deleteBtn = this.Q<Button>("deleteBtn");
            this.assetInputPlaceHolder = this.Q<Label>("assetInputPlaceHolder");

            this.customAssetInputError.style.display = DisplayStyle.None;

            if (label == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name : assetInputLabel");
            if (this.assetInputPreview == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a VisualElement with the name : assetInputPreview");
            if (this.assetInputPreviewContainer == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a VisualElement with the name : assetInputPreviewContainer");
            if (this.assetNameLabel == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name : assetNameLabel");
            if (this.customAssetInputError == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name :  customAssetInputError");
            if (this.deleteBtn == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name :  deleteBtn");
            if (this.assetInputPlaceHolder == null)
                throw new VisualElementWithNoRequiredTag("This VisualElement must contains a Label with the name :  assetInputPlaceHolder");

            if (this.label != null)
                this.label.text = label;

            this.checkIfAllowedPredicate = checkIfAllowedPredicate;

            if (!string.IsNullOrEmpty(placeholder))
            {
                this.assetInputPlaceHolder.text = placeholder;
                this.usePlaceHolder = true;
            }
            else
            {
                this.assetInputPlaceHolder.style.display = DisplayStyle.None;
            }

            this.assetInputPreviewContainer.AddManipulator(new DropManipulator(DragType.DragAssetInput));

            DragAndDropRuntime.OnDragSuccessEvent += (VisualElement dropZone, object droppedObject, DragType type) =>
            {
                if (type != DragType.DragAssetInput)
                    return;

                if (dropZone != this.assetInputPreviewContainer)
                    return;

                var elementDropped = (IDragForAssetInput)droppedObject;
                if (elementDropped == null)
                    return;

                if (!checkIfAllowedPredicate(elementDropped))
                    return;

                SetValue(elementDropped);
            };

            this.deleteBtn.clickable.clicked += () => { SetNullValue(); };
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
            else if (this.checkIfAllowedPredicate(value))
            {
                this.value = value;
                UpdateUI();
            }
            else
                SketchAPI.Log("This file is not allowed for this input", LOG_SEVERITY.Medium);

            this.customAssetInputError.style.display = DisplayStyle.None;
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
                OnValueChanged?.Invoke(this.value);

            this.assetNameLabel.text = string.Empty;
            this.assetInputPreview.style.backgroundImage = null;
            this.deleteBtn.style.display = DisplayStyle.None;
            if (this.usePlaceHolder)
                this.assetInputPlaceHolder.style.display = DisplayStyle.Flex;
        }

        /// <summary>
        /// Updates the UI when a value different from null is set.
        /// </summary>
        private void UpdateUI()
        {
            (string name, Texture2D preview) = this.value.GetDescription();
            this.assetNameLabel.text = name;
            this.assetInputPreview.style.backgroundImage = preview;
            this.deleteBtn.style.display = DisplayStyle.Flex;
            this.assetInputPlaceHolder.style.display = DisplayStyle.None;
        }

        /// <summary>
        /// Displays an error message for users.
        /// </summary>
        /// <param name="message"></param>
        public void DisplayErrorMessage(string message)
        {
            this.customAssetInputError.style.display = DisplayStyle.Flex;
            this.customAssetInputError.text = message;
        }
    }

    public interface IDragForAssetInput
    {
        (string name, Texture2D preview) GetDescription();
    }
}