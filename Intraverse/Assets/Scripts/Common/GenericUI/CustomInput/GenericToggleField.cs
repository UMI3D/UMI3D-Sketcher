#if UNITY_REFERENCES
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericToggleField : Toggle, IMultiValueField<bool>, ILabelElement
    {
        public bool Value => this.value;

        public bool IsValueDefined
        {
            get => !this.showMixedValue;
            set
            {
                this.showMixedValue = !value;
            }
        }

        public VisualElement LabelElement => this.labelElement;

        public string Label { get => this.label; set => this.label = value; }

        public GenericToggleField() : base()
        {
            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            this.Q<VisualElement>(className: BaseField<object>.inputUssClassName).AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);
            this.RegisterValueChangedCallback(e => e.StopPropagation());
        }

        public override void SetValueWithoutNotify(bool newValue)
        {
            this.IsValueDefined = true;
            base.SetValueWithoutNotify(newValue);
        }

        public void SetValueWithoutNotify(IEnumerable<bool> values)
        {
            if (values is null)
                throw new NullValuesException();

            int n = values.Count();

            bool first = values.FirstOrDefault();

            if (n == 1 || !values.Any(f => f != first))
            {
                SetValueWithoutNotify(first);
            }
            else
            {
                this.IsValueDefined = false;
            }
        }
    }
}
#endif