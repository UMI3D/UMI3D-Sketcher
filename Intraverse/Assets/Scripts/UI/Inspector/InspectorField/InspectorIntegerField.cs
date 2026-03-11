using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorIntegerField : AbstractInspectorNumberField<int>
    {
        #region UI Builder

        public new class UxmlFactory : UxmlFactory<InspectorIntegerField, UxmlTraits> { }
        public new class UxmlTraits : AbstractInspectorNumberField<int>.UxmlTraits
        {
            UxmlIntAttributeDescription valueIntAttr =
                new()
                { name = "value", defaultValue = 0 };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorIntegerField;

                ate.SetValue(this.valueIntAttr.GetValueFromBag(bag, cc));
            }
        }

        #endregion

        #region Methods

        protected override void OnTextFieldValueChanged(ChangeEvent<string> ev)
        {
            (bool isValid, int res) = InputValidator.ValidateInt(ev.newValue == "" ? "0" : ev.newValue);
            if (isValid)
                SetValue(res);
        }

        #endregion
    }
}