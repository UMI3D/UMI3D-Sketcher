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
                new UxmlStringAttributeDescription { name = "placeholder", defaultValue = "Drag and drop asset" };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorAssetField;
    
                ate.PlaceHolder = placeHolderStrAttr.GetValueFromBag(bag, cc);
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
            get => placeHolder;
            set
            {
                placeHolder = value;
                placeHolderLabel.text = value;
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

            VisualElement baseContainer = new VisualElement();
            baseContainer.AddToClassList(ussFirstContainerClassName);
            Add(baseContainer);

            labelElement = new Label(label);
            baseContainer.Add(labelElement);

            VisualElement container = new VisualElement();
            container.AddToClassList(ussValueContainerClassName);
            container.AddToClassList(ussContainerClassName);
            baseContainer.Add(container);

            VisualElement valuePreviewContainer = new VisualElement();
            valuePreviewContainer.AddToClassList(ussValuePreviewContainerClassName);
            valuePreviewContainer.AddManipulator(new DropManipulator(DragType.DragAssetInput));
            container.Add(valuePreviewContainer);

            valuePreview = new VisualElement();
            valuePreview.AddToClassList(ussValuePreviewClassName);
            valuePreview.style.flexGrow = 1;
            valuePreviewContainer.Add(valuePreview);

            placeHolderLabel = new Label("Drag and drop asset");
            placeHolderLabel.AddToClassList(ussValueLabelPreviewClassName);
            valuePreview.Add(placeHolderLabel);

            deleteAsset = new Button { text = "✕" };
            deleteAsset.clickable.clicked += () => SetValue(null as IDragForAssetInput);
            deleteAsset.Hide();
            deleteAsset.AddToClassList(ussDeleteValuePreviewClassName);
            valuePreviewContainer.Add(deleteAsset);

            assetLabel = new Label();
            assetLabel.AddToClassList(ussValueLabelClassName);
            container.Add(assetLabel);

            VisualElement secondContainer = new VisualElement();
            secondContainer.AddToClassList(ussSecondContainerClassName);
            Add(secondContainer);

            errorLabel = new Label();
            errorLabel.AddToClassList(ussErrorLabelClassName);
            secondContainer.Add(errorLabel);

            Label = label;

            DragAndDropRuntime.OnDragSuccessEvent += (VisualElement dropZone, object droppedObject, DragType type) =>
            {
                if (type != DragType.DragAssetInput)
                    return;

                if (dropZone != valuePreviewContainer)
                    return;

                var elementDropped = (IDragForAssetInput)droppedObject;
                if (elementDropped == null)
                    return;

                if (checkIfAllowedPredicate != null && !checkIfAllowedPredicate(elementDropped))
                    return;

                SetValue(elementDropped);
            };
        }

        public void DisplayErrorMessage(string message)
        {
            errorLabel.text = message;
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            labelElement.text = label;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(IDragForAssetInput newValue)
        {
            if (newValue == null)
            {
                placeHolderLabel.Display();
                PlaceHolder = placeHolder;
                assetLabel.text = string.Empty;
                valuePreview.style.backgroundImage = null;
                deleteAsset.Hide();
            } else
            {
                (string name, Texture2D preview) = newValue.GetDescription();
                assetLabel.text = name;
                valuePreview.style.backgroundImage = preview;
                deleteAsset.Display();
                placeHolderLabel.Hide();
            }
            errorLabel.text = string.Empty;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            placeHolderLabel.Display();
            placeHolderLabel.text = defaultUnknownValue;
            assetLabel.text = string.Empty;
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
