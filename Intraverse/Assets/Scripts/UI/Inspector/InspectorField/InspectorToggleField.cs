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
                new UxmlBoolAttributeDescription { name = "value", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorToggleField;

                ate.SetValue(valueBoolAttr.GetValueFromBag(bag, cc));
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

            toggle = new Toggle(label);
            checkMark = toggle.Q<VisualElement>("unity-checkmark");
            Add(toggle);

            toggle[0].AddToClassList(ussValueContainerClassName);

            toggle.RegisterValueChangedCallback(ev =>
            {
                if (Application.isPlaying)
                    SetValue(ev.newValue);
            });

            Label = label;
        }

        #region AbstractInspectorField

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void NotifyValueUnkown()
        {
            if (!checkMark.ClassListContains(ussToggleUnknownClassName))
                checkMark.AddToClassList(ussToggleUnknownClassName);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="newValue"></param>
        protected override void NotifyValueChanged(bool newValue)
        {
            checkMark.RemoveFromClassList(ussToggleUnknownClassName);
            toggle.SetValueWithoutNotify(newValue);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            toggle.label = label;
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
