using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;


namespace DigitalTwinMaker.Inspector
{
    public class InspectorVector2Field : AbstractInspectorField<Vector2>
    {
        #region UIBuilder

        public new class UxmlFactory : UxmlFactory<InspectorVector2Field, UxmlTraits> { }

        public static readonly string ussClassName = "inspector-vector-field";

        #endregion

        #region Fields

        public delegate void OnSingleValueChangedDelegate(float newValue, bool firstModification);

        public event OnSingleValueChangedDelegate OnValueXChanged, OnValueYChanged;


        private Label labelElement;

        protected InspectorFloatField xField, yField;

        #endregion

        #region Methods

        public InspectorVector2Field() : this(string.Empty)
        {

        }

        public InspectorVector2Field(string label) : base()
        {
            AddToClassList(ussClassName);
            labelElement = new Label { text = label };
            Add(labelElement);

            VisualElement container = new VisualElement();
            container.AddToClassList(ussValueContainerClassName);
            Add(container);

            xField = new InspectorFloatField("X");
            xField.OnValueChanged += (val, firstModif) => { SetValue(new Vector2(val, Value.y)); OnValueXChanged?.Invoke(val, firstModif); };
            container.Add(xField);

            yField = new InspectorFloatField("Y");
            yField.OnValueChanged += (val, firstModif) => { SetValue(new Vector2(Value.x, val)); OnValueYChanged?.Invoke(val, firstModif); };
            container.Add(yField);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            labelElement.text = label;
        }

        protected override void NotifyValueChanged(Vector2 newValue)
        {
        }

        protected override void NotifyValueUnkown()
        {
            xField.SetValueUnknown();
            yField.SetValueUnknown();
        }

        protected override bool IsFirstModification()
        {
            return true;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValue(Vector2 value)
        {
            if (xField.Value != value.x)
            {
                xField.SetValueWithoutNotify(value.x);
                OnValueXChanged?.Invoke(value.x, true);
            }
            if (yField.Value != value.y)
            {
                yField.SetValueWithoutNotify(value.y);
                OnValueYChanged?.Invoke(value.y, true);
            }

            return base.SetValue(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValueWithoutNotify(Vector2 value)
        {
            xField.SetValueWithoutNotify(value.x);
            yField.SetValueWithoutNotify(value.y);

            return base.SetValueWithoutNotify(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public override bool SetValue(IEnumerable<Vector2> values)
        {
            return SetValueFromList(values, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public override bool SetValueWithoutNotify(IEnumerable<Vector2> values)
        {
            return SetValueFromList(values, false);
        }

        protected bool SetValueFromList(IEnumerable<Vector2> values, bool notify)
        {
            int count = values.Count();

            if (count == 0)
                return false;

            float[] xValues = new float[count];
            float[] yValues = new float[count];
            Vector2 tmp;

            for (int i = 0; i < count; i++)
            {
                tmp = values.ElementAt(i);
                xValues[i] = tmp.x;
                yValues[i] = tmp.y;
            }

            (bool setX, bool setY) = (false, false);

            if (notify)
            {
                (setX, setY) = (SetXValue(xValues), SetYValue(yValues));
            } else
            {
                (setX, setY) = (SetXValueWithoutNotify(xValues), SetYValueWithoutNotify(yValues));
            }

            return (setX || setY);
        }  

        public bool SetXValue(float x)
        {
            return xField.SetValue(x);
        }

        public bool SetXValueWithoutNotify(float x)
        {
            bool res = xField.SetValueWithoutNotify(x);
            SetValueWithoutNotify(new Vector2(x, Value.y));
            return res;
        }
        public bool SetXValue(IEnumerable<float> xValues)
        {
            return xField.SetValue(xValues);
        }

        public bool SetXValueWithoutNotify(IEnumerable<float> xValues)
        {
            bool res = xField.SetValueWithoutNotify(xValues);
            if (res) 
                SetValueWithoutNotify(new Vector2(xField.Value, Value.y));

            return res;
        }

        public bool SetYValue(float y)
        {
            return yField.SetValue(y);
        }

        public bool SetYValueWithoutNotify(float y)
        {
            bool res = yField.SetValueWithoutNotify(y);
            SetValueWithoutNotify(new Vector2(Value.x, y));

            return res;
        }

        public bool SetYValue(IEnumerable<float> yValues)
        {
            return yField.SetValue(yValues);
        }

        public bool SetYValueWithoutNotify(IEnumerable<float> yValues)
        {
            bool res = yField.SetValueWithoutNotify(yValues);
            if (res)
                SetValueWithoutNotify(new Vector2(Value.x, yField.Value));
            return res;
        }
    
        #endregion
    }
}