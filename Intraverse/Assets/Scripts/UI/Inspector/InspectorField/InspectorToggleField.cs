using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorToggleField : AbstractInspectorField<bool>
    {
        #region UI Builder

        public static readonly string ussClassName = "inspector-toggle-field";
        public static readonly string ussToggleUnknownClassName = "toggle--unkwown";

        public new class UxmlFactory : UxmlFactory<InspectorToggleField, UxmlTraits> { }

        public new class UxmlTraits : AbstractInspectorNumberField<bool>.UxmlTraits
        {
            UxmlBoolAttributeDescription valueBoolAttr =
                new()
                { name = "value", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorToggleField;

                ate.SetValue(this.valueBoolAttr.GetValueFromBag(bag, cc));
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// Base field.
        /// </summary>
        private Toggle toggle;

        private VisualElement checkMark;

        #endregion

        #region Methods

        /// <summary>
        /// Default constructor.
        /// </summary>
        public InspectorToggleField() : this(string.Empty)
        {

        }

        /// <summary>
        /// Constructor with label.
        /// </summary>
        /// <param name="label"></param>
        public InspectorToggleField(string label) : base()
        {
            AddToClassList(ussClassName);

            this.toggle = new Toggle(label);
            this.checkMark = this.toggle.Q<VisualElement>("unity-checkmark");
            Add(this.toggle);

            this.toggle[0].AddToClassList(ussValueContainerClassName);

            this.toggle.RegisterValueChangedCallback(ev =>
            {
                if (Application.isPlaying)
                    SetValue(ev.newValue);
            });

            this.Label = label;
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            if (!this.checkMark.ClassListContains(ussToggleUnknownClassName))
                this.checkMark.AddToClassList(ussToggleUnknownClassName);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(bool newValue)
        {
            this.checkMark.RemoveFromClassList(ussToggleUnknownClassName);
            this.toggle.SetValueWithoutNotify(newValue);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            this.toggle.label = label;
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
