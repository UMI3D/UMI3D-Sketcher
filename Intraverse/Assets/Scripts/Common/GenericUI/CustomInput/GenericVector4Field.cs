#if UNITY_REFERENCES
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericVector4Field : VisualElement, IMultiValueField<Vector4>, ILabelElement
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
                    this.AddToClassList(BaseField<Vector4>.noLabelVariantUssClassName);
                }
                else
                {
                    this.Insert(0, this.labelElement);
                    this.RemoveFromClassList(BaseField<Vector4>.noLabelVariantUssClassName);
                }
            }
        }

        public Vector4 Value
        {
            get => new(this.xField.Value, this.yField.Value, this.zField.Value, this.wField.Value);
        }

        public VisualElement LabelElement => this.labelElement;

        #endregion

        #region Fields

        public bool IsValueDefined => this.xField.IsValueDefined || this.yField.IsValueDefined || this.zField.IsValueDefined || this.wField.IsValueDefined;

        private Label labelElement;

        private VisualElement inputsContainer;

        private GenericFloatField xField, yField, zField, wField;

        #endregion

        #region Methods

        public GenericVector4Field() : base()
        {
            this.focusable = true;

            AddToClassList(InputFieldFactory.USS_CLASS_NAME);
            AddToClassList(BaseField<Vector2>.ussClassName);
            AddToClassList(BaseCompositeField<Vector4, FloatField, float>.ussClassName);
            AddToClassList(Vector2Field.ussClassName);

            this.labelElement = new();
            this.labelElement.AddToClassList(BaseField<Vector4>.labelUssClassName);
            this.labelElement.AddToClassList(Vector2Field.labelUssClassName);
            this.Label = string.Empty;
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);

            this.inputsContainer = new VisualElement();
            this.inputsContainer.AddToClassList(BaseField<Vector4>.inputUssClassName);
            this.inputsContainer.AddToClassList(BaseCompositeField<Vector4, FloatField, float>.inputUssClassName);
            this.inputsContainer.AddToClassList(Vector2Field.inputUssClassName);
            this.inputsContainer.AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);
            Add(this.inputsContainer);

            this.xField = new() { label = "X" };
            this.xField.AddToClassList(BaseCompositeField<Vector4, FloatField, float>.fieldUssClassName);
            this.inputsContainer.Add(this.xField);

            this.yField = new() { label = "Y" };
            this.yField.AddToClassList(BaseCompositeField<Vector4, FloatField, float>.fieldUssClassName);
            this.inputsContainer.Add(this.yField);

            this.zField = new() { label = "Z" };
            this.zField.AddToClassList(BaseCompositeField<Vector4, FloatField, float>.fieldUssClassName);
            this.inputsContainer.Add(this.zField);

            this.wField = new() { label = "W" };
            this.wField.AddToClassList(BaseCompositeField<Vector4, FloatField, float>.fieldUssClassName);
            this.inputsContainer.Add(this.wField);
        }

        public void SetValueWithoutNotify(Vector4 value)
        {
            this.xField.SetValueWithoutNotify(value.x);
            this.yField.SetValueWithoutNotify(value.y);
            this.zField.SetValueWithoutNotify(value.z);
            this.wField.SetValueWithoutNotify(value.w);
        }

        private List<float> xValues = new(), yValues = new(), zValues = new(), wValues = new();

        public void SetValueWithoutNotify(IEnumerable<Vector4> values)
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
                this.zValues.Clear();
                this.wValues.Clear();

                foreach (Vector4 vec in values)
                {
                    this.xValues.Add(vec.x);
                    this.yValues.Add(vec.y);
                    this.zValues.Add(vec.z);
                    this.wValues.Add(vec.w);
                }

                this.xField.SetValueWithoutNotify(this.xValues);
                this.yField.SetValueWithoutNotify(this.yValues);
                this.zField.SetValueWithoutNotify(this.zValues);
                this.wField.SetValueWithoutNotify(this.wValues);
            }
        }

        #endregion
    }
}
#endif