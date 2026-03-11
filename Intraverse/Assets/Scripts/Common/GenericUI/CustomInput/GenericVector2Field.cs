#if UNITY_REFERENCES
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericVector2Field : VisualElement, IMultiValueField<Vector2>, ILabelElement
    {
        #region Attribute

        private string label;

        public string Label
        {
            get => this.label;
            set
            {
                this.label = value;
                this.labelElement.text = value;

                if (string.IsNullOrWhiteSpace(value))
                {
                    this.labelElement.RemoveFromHierarchy();
                    this.AddToClassList(BaseField<Vector2>.noLabelVariantUssClassName);
                }
                else
                {
                    this.Insert(0, this.labelElement);
                    this.RemoveFromClassList(BaseField<Vector2>.noLabelVariantUssClassName);
                }
            }
        }

        public Vector2 Value
        {
            get => new(this.xField.Value, this.yField.Value);
        }

        #endregion

        #region Fields

        public VisualElement LabelElement => this.labelElement;

        public bool IsValueDefined => this.xField.IsValueDefined || this.yField.IsValueDefined;

        private Label labelElement;

        private VisualElement inputsContainer;

        private GenericFloatField xField, yField;

        #endregion

        #region Methods

        public GenericVector2Field() : base()
        {
            this.focusable = true;

            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            AddToClassList(BaseField<Vector2>.ussClassName);
            AddToClassList(BaseCompositeField<Vector2, FloatField, float>.ussClassName);
            AddToClassList(Vector2Field.ussClassName);

            this.labelElement = new();
            this.labelElement.AddToClassList(BaseField<Vector2>.labelUssClassName);
            this.labelElement.AddToClassList(Vector2Field.labelUssClassName);
            this.Label = string.Empty;
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);

            this.inputsContainer = new VisualElement();
            this.inputsContainer.AddToClassList(BaseField<Vector2>.inputUssClassName);
            this.inputsContainer.AddToClassList(BaseCompositeField<Vector2, FloatField, float>.inputUssClassName);
            this.inputsContainer.AddToClassList(Vector2Field.inputUssClassName);
            this.inputsContainer.AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            Add(this.inputsContainer);

            this.xField = new() { label = "X" };
            this.xField.AddToClassList(BaseCompositeField<Vector2, FloatField, float>.fieldUssClassName);
            this.inputsContainer.Add(this.xField);

            this.yField = new() { label = "Y" };
            this.yField.AddToClassList(BaseCompositeField<Vector2, FloatField, float>.fieldUssClassName);
            this.inputsContainer.Add(this.yField);
        }

        public void SetValueWithoutNotify(Vector2 value)
        {
            this.xField.SetValueWithoutNotify(value.x);
            this.yField.SetValueWithoutNotify(value.y);
        }

        private List<float> xValues = new(), yValues = new();

        public void SetValueWithoutNotify(IEnumerable<Vector2> values)
        {
            if (values is null)
                throw new NullValuesException();

            int n = values.Count();

            if (n == 1)
                SetValueWithoutNotify(values.First());
            else
            {
                this.xValues.Clear();
                this.yValues.Clear();

                foreach (Vector2 vec in values)
                {
                    this.xValues.Add(vec.x);
                    this.yValues.Add(vec.y);
                }

                this.xField.SetValueWithoutNotify(this.xValues);
                this.yField.SetValueWithoutNotify(this.yValues);
            }
        }

        #endregion
    }
}
#endif