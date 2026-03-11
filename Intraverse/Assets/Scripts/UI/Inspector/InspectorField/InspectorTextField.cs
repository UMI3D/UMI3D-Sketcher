using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// Custom Intraverse <see cref="TextField"/>.
    /// </summary>
    public class InspectorTextField : AbstractInspectorField<string>
    {
        #region UI Builder

        public static readonly string ussClassName = "inspector-text-field";

        public new class UxmlFactory : UxmlFactory<InspectorTextField, UxmlTraits> { }

        public new class UxmlTraits : AbstractInspectorNumberField<string>.UxmlTraits
        {
            UxmlStringAttributeDescription valueStrAttr =
                new UxmlStringAttributeDescription { name = "value", defaultValue = "" };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorTextField;

                ate.SetValue(valueStrAttr.GetValueFromBag(bag, cc));
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// Base field.
        /// </summary>
        private TextField textField;

        #endregion

        #region Methods

        /// <summary>
        /// Default constructor.
        /// </summary>
        public InspectorTextField() : this(string.Empty)
        {

        }

        /// <summary>
        /// Constructor with label.
        /// </summary>
        /// <param name="label"></param>
        public InspectorTextField(string label) : base()
        {
            AddToClassList(ussClassName);

            textField = new TextField(label);

            textField.Q<VisualElement>("unity-text-input").AddToClassList(ussValueContainerClassName);
            textField.RegisterValueChangedCallback(ev =>
            {
                if (Application.isPlaying)
                    SetValue(ev.newValue);
            });

            Add(textField);

            Label = label;
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            textField.SetValueWithoutNotify(defaultUnknownValue);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(string newValue)
        {
            textField.SetValueWithoutNotify(newValue);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="active"></param>
        public override void SetActive(bool active)
        {
            base.SetActive(active);

            textField.isReadOnly = !active;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            textField.label = label;
        }

        #endregion

        #endregion
    }
}