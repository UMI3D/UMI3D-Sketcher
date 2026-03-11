#if UNITY_REFERENCES
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericEnumField : EnumField, IMultiValueField<Enum>, ILabelElement
    {
        public Enum Value => this.value;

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

        public GenericEnumField() : base()
        {
            Init();
        }

        public GenericEnumField(Enum defaultValue) : base(defaultValue)
        {
            Init();
        }

        private void Init()
        {
            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            this.Q<VisualElement>(className: BaseField<object>.inputUssClassName).AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);
        }

        public override void SetValueWithoutNotify(Enum newValue)
        {
            this.IsValueDefined = true;
            base.SetValueWithoutNotify(newValue);
        }

        public void SetValueWithoutNotify(IEnumerable<Enum> values)
        {
            if (values is null)
                throw new NullValuesException();

            int n = values.Count();

            Enum first = values.FirstOrDefault();

            if (n == 1 || !values.Any(e => !e?.Equals(first) ?? (e == null && first == null)))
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