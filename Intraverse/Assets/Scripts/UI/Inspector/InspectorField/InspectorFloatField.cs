using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorFloatField : AbstractInspectorNumberField<float>
    {
        #region UI Builder

        public new class UxmlFactory : UxmlFactory<InspectorFloatField, UxmlTraits> { }
        public new class UxmlTraits : AbstractInspectorNumberField<float>.UxmlTraits
        {
            UxmlFloatAttributeDescription valueFloatAttr =
                new()
                { name = "value", defaultValue = 0 };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorFloatField;

                ate.SetValue(this.valueFloatAttr.GetValueFromBag(bag, cc));
            }
        }

        #endregion

        #region Methods

        public InspectorFloatField() : this(string.Empty)
        {

        }

        public InspectorFloatField(string label) : base(label)
        {

        }

        protected override void OnTextFieldValueChanged(ChangeEvent<string> ev)
        {
            (bool isValid, float res) = InputValidator.ValidateFloat(ev.newValue == "" ? "0" : ev.newValue);
            if (isValid)
                SetValue(res);
        }

        #endregion
    }
}