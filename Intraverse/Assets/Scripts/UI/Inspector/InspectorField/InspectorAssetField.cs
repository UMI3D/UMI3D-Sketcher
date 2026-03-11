using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorAssetField : AbstractInspectorField<IDragForAssetInput>
    {
        #region UI Builder

        public static readonly string ussClassName = "inspector-asset-field";
        public static readonly string ussFirstContainerClassName = "inspector-asset-field__first-container";
        public static readonly string ussContainerClassName = "inspector-asset-field__container";
        public static readonly string ussValuePreviewContainerClassName = "inspector-asset-field__container__value-preview-container";
        public static readonly string ussValuePreviewClassName = "inspector-asset-field__container__value-preview-container__preview";
        public static readonly string ussValueLabelPreviewClassName = "inspector-asset-field__container__value_preview__label";
        public static readonly string ussDeleteValuePreviewClassName = "inspector-asset-field__container__value_preview__delete";
        public static readonly string ussValueLabelClassName = "inspector-asset-field__container__value-label";
        public static readonly string ussSecondContainerClassName = "inspector-asset-field__second-container";
        public static readonly string ussErrorLabelClassName = "inspector-asset-field__error-label";

        public new class UxmlFactory : UxmlFactory<InspectorAssetField, UxmlTraits> { }

        public new class UxmlTraits : AbstractInspectorField<IDragForAssetInput>.UxmlTraits
        {
            protected UxmlStringAttributeDescription placeHolderStrAttr =
                new()
                { name = "placeholder", defaultValue = "Drag and drop asset" };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorAssetField;

                ate.PlaceHolder = this.placeHolderStrAttr.GetValueFromBag(bag, cc);
            }
        }

        #endregion

        #region Fields

        private Label labelElement, errorLabel, assetLabel, placeHolderLabel;

        private VisualElement valuePreview;

        private Button deleteAsset;

        private string placeHolder = string.Empty;

        /// <summary>
        /// Placeholder for asset
        /// </summary>
        public string PlaceHolder
        {
            get => this.placeHolder;
            set
            {
                this.placeHolder = value;
                this.placeHolderLabel.text = value;
            }
        }

        public Predicate<IDragForAssetInput> checkIfAllowedPredicate = null;

        #endregion

        #region Methods

        /// <summary>
        /// Default constructor.
        /// </summary>
        public InspectorAssetField() : this(string.Empty)
        {

        }

        /// <summary>
        /// Constructor with label.
        /// </summary>
        /// <param name="label"></param>
        public InspectorAssetField(string label) : base()
        {
            AddToClassList(ussClassName);

            VisualElement baseContainer = new();
            baseContainer.AddToClassList(ussFirstContainerClassName);
            Add(baseContainer);

            this.labelElement = new Label(label);
            baseContainer.Add(this.labelElement);

            VisualElement container = new();
            container.AddToClassList(ussValueContainerClassName);
            container.AddToClassList(ussContainerClassName);
            baseContainer.Add(container);

            VisualElement valuePreviewContainer = new();
            valuePreviewContainer.AddToClassList(ussValuePreviewContainerClassName);
            valuePreviewContainer.AddManipulator(new DropManipulator(DragType.DragAssetInput));
            container.Add(valuePreviewContainer);

            this.valuePreview = new VisualElement();
            this.valuePreview.AddToClassList(ussValuePreviewClassName);
            this.valuePreview.style.flexGrow = 1;
            valuePreviewContainer.Add(this.valuePreview);

            this.placeHolderLabel = new Label("Drag and drop asset");
            this.placeHolderLabel.AddToClassList(ussValueLabelPreviewClassName);
            this.valuePreview.Add(this.placeHolderLabel);

            this.deleteAsset = new Button { text = "✕" };
            this.deleteAsset.clickable.clicked += () => SetValue(null as IDragForAssetInput);
            this.deleteAsset.Hide();
            this.deleteAsset.AddToClassList(ussDeleteValuePreviewClassName);
            valuePreviewContainer.Add(this.deleteAsset);

            this.assetLabel = new Label();
            this.assetLabel.AddToClassList(ussValueLabelClassName);
            container.Add(this.assetLabel);

            VisualElement secondContainer = new();
            secondContainer.AddToClassList(ussSecondContainerClassName);
            Add(secondContainer);

            this.errorLabel = new Label();
            this.errorLabel.AddToClassList(ussErrorLabelClassName);
            secondContainer.Add(this.errorLabel);

            this.Label = label;

            DragAndDropRuntime.OnDragSuccessEvent += (VisualElement dropZone, object droppedObject, DragType type) =>
            {
                if (type != DragType.DragAssetInput)
                    return;

                if (dropZone != valuePreviewContainer)
                    return;

                var elementDropped = (IDragForAssetInput)droppedObject;
                if (elementDropped == null)
                    return;

                if (this.checkIfAllowedPredicate != null && !this.checkIfAllowedPredicate(elementDropped))
                    return;

                SetValue(elementDropped);
            };
        }

        public void DisplayErrorMessage(string message)
        {
            this.errorLabel.text = message;
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            this.labelElement.text = label;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(IDragForAssetInput newValue)
        {
            if (newValue == null)
            {
                this.placeHolderLabel.Display();
                this.PlaceHolder = this.placeHolder;
                this.assetLabel.text = string.Empty;
                this.valuePreview.style.backgroundImage = null;
                this.deleteAsset.Hide();
            }
            else
            {
                (string name, Texture2D preview) = newValue.GetDescription();
                this.assetLabel.text = name;
                this.valuePreview.style.backgroundImage = preview;
                this.deleteAsset.Display();
                this.placeHolderLabel.Hide();
            }

            this.errorLabel.text = string.Empty;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            this.placeHolderLabel.Display();
            this.placeHolderLabel.text = defaultUnknownValue;
            this.assetLabel.text = string.Empty;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        protected override bool IsFirstModification()
        {
            return true;
        }

        #endregion

        #endregion
    }
}
