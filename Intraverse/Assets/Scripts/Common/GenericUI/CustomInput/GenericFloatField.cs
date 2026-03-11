#if UNITY_REFERENCES
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericFloatField : FloatField, IMultiValueField<float>, ILabelElement
    {
        public bool IsValueDefined { get; private set; } = true;

        public float Value => this.IsValueDefined ? this.value : IMultiValueField<float>.UNKNOWN_VALUE_NUMBER_FIELD;

        public VisualElement LabelElement => this.labelElement;

        public string Label { get => this.label; set => this.label = value; }

        private TextElement valueText;

        public GenericFloatField() : base()
        {
            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            this.Q<VisualElement>(className: BaseField<object>.inputUssClassName).AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);
            this.valueText = this.Q<TextElement>();
        }

        public override void SetValueWithoutNotify(float newValue)
        {
            this.valueText.text = newValue.ToString();

            base.SetValueWithoutNotify(newValue);

            this.IsValueDefined = true;
        }

        public void SetValueWithoutNotify(IEnumerable<float> values)
        {
            if (values is null)
                throw new NullValuesException();

            int n = values.Count();

            float first = values.FirstOrDefault();

            if (n == 1 || !values.Any(f => Mathf.Abs(f - first) > 0.001f))
            {
                SetValueWithoutNotify(first);
            }
            else
            {
                this.valueText.text = IMultiValueField<float>.UNKNOWN_VALUE_LABEL;

                this.IsValueDefined = false;
            }
        }
    }
}
#endif