using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class InspectorVector3Field : AbstractInspectorField<Vector3>
    {
        #region UIBuilder

        public new class UxmlFactory : UxmlFactory<InspectorVector3Field, UxmlTraits> { }

        public static readonly string ussClassName = "inspector-vector-field";

        #endregion

        #region Fields

        public delegate void OnSingleValueChangedDelegate(float newValue, bool firstModification);

        public event OnSingleValueChangedDelegate OnValueXChanged, OnValueYChanged, OnValueZChanged;


        private Label labelElement;

        protected InspectorFloatField xField, yField, zField;

        #endregion

        #region Methods

        public InspectorVector3Field() : this(string.Empty)
        {

        }

        public InspectorVector3Field(string label) : base()
        {
            AddToClassList(ussClassName);
            labelElement = new Label { text = label };

            Add(labelElement);

            VisualElement container = new VisualElement();
            container.AddToClassList(ussValueContainerClassName);
            Add(container);

            xField = new InspectorFloatField("X");
            xField.OnValueChanged += (val, firstModif) => { SetValue(new Vector3(val, Value.y, Value.z)); OnValueXChanged?.Invoke(val, firstModif); };
            container.Add(xField);

            yField = new InspectorFloatField("Y");
            yField.OnValueChanged += (val, firstModif) => { SetValue(new Vector3(Value.x, val, Value.z)); OnValueYChanged?.Invoke(val, firstModif); };
            container.Add(yField);

            zField = new InspectorFloatField("Z");
            zField.OnValueChanged += (val, firstModif) => { SetValue(new Vector3(Value.x, Value.y, val)); OnValueZChanged?.Invoke(val, firstModif); };
            container.Add(zField);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            labelElement.text = label;
        }

        protected override void NotifyValueChanged(Vector3 newValue)
        {
        }

        protected override void NotifyValueUnkown()
        {
            xField.SetValueUnknown();
            yField.SetValueUnknown();
            zField.SetValueUnknown();
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValue(Vector3 value)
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
            if (zField.Value != value.z)
            {
                zField.SetValueWithoutNotify(value.z);
                OnValueZChanged?.Invoke(value.z, true);
            }

            return base.SetValue(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValueWithoutNotify(Vector3 value)
        {
            xField.SetValueWithoutNotify(value.x);
            yField.SetValueWithoutNotify(value.y);
            zField.SetValueWithoutNotify(value.z);

            return base.SetValueWithoutNotify(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public override bool SetValue(IEnumerable<Vector3> values)
        {
            return SetValueFromList(values, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public override bool SetValueWithoutNotify(IEnumerable<Vector3> values)
        {
            return SetValueFromList(values, false);
        }

        protected bool SetValueFromList(IEnumerable<Vector3> values, bool notify)
        {
            int count = values.Count();

            if (count == 0)
                return false;

            float[] xValues = new float[count];
            float[] yValues = new float[count];
            float[] zValues = new float[count];

            Vector3 tmp;

            for (int i = 0; i < count; i++)
            {
                tmp = values.ElementAt(i);
                xValues[i] = tmp.x;
                yValues[i] = tmp.y;
                zValues[i] = tmp.z;
            }

            (bool setX, bool setY, bool setZ) = (false, false, false);

            if (notify)
            {
                (setX, setY, setZ) = (SetXValue(xValues), SetYValue(yValues), SetZValue(zValues));
            } else
            {
                (setX, setY, setZ) = (SetXValueWithoutNotify(xValues), SetYValueWithoutNotify(yValues), SetZValueWithoutNotify(zValues));
            }

            return (setX || setY || setZ);
        }  

        public bool SetXValue(float x)
        {
            return xField.SetValue(x);
        }

        public bool SetXValueWithoutNotify(float x)
        {
            bool res = xField.SetValueWithoutNotify(x);
            SetValueWithoutNotify(new Vector3(x, Value.y, Value.z));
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
                SetValueWithoutNotify(new Vector3(xField.Value, Value.y, Value.z));

            return res;
        }

        public bool SetYValue(float y)
        {
            return yField.SetValue(y);
        }

        public bool SetYValueWithoutNotify(float y)
        {
            bool res = yField.SetValueWithoutNotify(y);
            SetValueWithoutNotify(new Vector3(Value.x, y, Value.z));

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
                SetValueWithoutNotify(new Vector3(Value.x, yField.Value, Value.z));
            return res;
        }

        public bool SetZValue(float z)
        {
            return zField.SetValue(z);
        }

        public bool SetZValueWithoutNotify(float z)
        {
            bool res = zField.SetValueWithoutNotify(z);
            SetValueWithoutNotify(new Vector3(Value.x, Value.y, z));
            return res;
        }
        public bool SetZValue(IEnumerable<float> zValues)
        {
            return zField.SetValue(zValues);
        }

        public bool SetZValueWithoutNotify(IEnumerable<float> zValues)
        {
            bool res = zField.SetValueWithoutNotify(zValues);
            if (res)
                SetValueWithoutNotify(new Vector3(Value.x, Value.y, zField.Value));

            return res;
        }

        #endregion
    }
}