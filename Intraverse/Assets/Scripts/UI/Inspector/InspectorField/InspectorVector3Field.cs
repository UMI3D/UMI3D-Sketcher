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
            this.labelElement = new Label { text = label };

            Add(this.labelElement);

            VisualElement container = new();
            container.AddToClassList(ussValueContainerClassName);
            Add(container);

            this.xField = new InspectorFloatField("X");
            this.xField.OnValueChanged += (val, firstModif) => { SetValue(new Vector3(val, this.Value.y, this.Value.z)); OnValueXChanged?.Invoke(val, firstModif); };
            container.Add(this.xField);

            this.yField = new InspectorFloatField("Y");
            this.yField.OnValueChanged += (val, firstModif) => { SetValue(new Vector3(this.Value.x, val, this.Value.z)); OnValueYChanged?.Invoke(val, firstModif); };
            container.Add(this.yField);

            this.zField = new InspectorFloatField("Z");
            this.zField.OnValueChanged += (val, firstModif) => { SetValue(new Vector3(this.Value.x, this.Value.y, val)); OnValueZChanged?.Invoke(val, firstModif); };
            container.Add(this.zField);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="label"></param>
        protected override void NotifyLabelChanged(string label)
        {
            this.labelElement.text = label;
        }

        protected override void NotifyValueChanged(Vector3 newValue)
        {
        }

        protected override void NotifyValueUnkown()
        {
            this.xField.SetValueUnknown();
            this.yField.SetValueUnknown();
            this.zField.SetValueUnknown();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool SetValue(Vector3 value)
        {
            if (this.xField.Value != value.x)
            {
                this.xField.SetValueWithoutNotify(value.x);
                OnValueXChanged?.Invoke(value.x, true);
            }

            if (this.yField.Value != value.y)
            {
                this.yField.SetValueWithoutNotify(value.y);
                OnValueYChanged?.Invoke(value.y, true);
            }

            if (this.zField.Value != value.z)
            {
                this.zField.SetValueWithoutNotify(value.z);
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
            this.xField.SetValueWithoutNotify(value.x);
            this.yField.SetValueWithoutNotify(value.y);
            this.zField.SetValueWithoutNotify(value.z);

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

            (_, _, _) = (false, false, false);
            bool setX;
            bool setY;
            bool setZ;
            if (notify)
            {
                (setX, setY, setZ) = (SetXValue(xValues), SetYValue(yValues), SetZValue(zValues));
            }
            else
            {
                (setX, setY, setZ) = (SetXValueWithoutNotify(xValues), SetYValueWithoutNotify(yValues), SetZValueWithoutNotify(zValues));
            }

            return (setX || setY || setZ);
        }

        public bool SetXValue(float x)
        {
            return this.xField.SetValue(x);
        }

        public bool SetXValueWithoutNotify(float x)
        {
            bool res = this.xField.SetValueWithoutNotify(x);
            SetValueWithoutNotify(new Vector3(x, this.Value.y, this.Value.z));
            return res;
        }
        public bool SetXValue(IEnumerable<float> xValues)
        {
            return this.xField.SetValue(xValues);
        }

        public bool SetXValueWithoutNotify(IEnumerable<float> xValues)
        {
            bool res = this.xField.SetValueWithoutNotify(xValues);
            if (res)
                SetValueWithoutNotify(new Vector3(this.xField.Value, this.Value.y, this.Value.z));

            return res;
        }

        public bool SetYValue(float y)
        {
            return this.yField.SetValue(y);
        }

        public bool SetYValueWithoutNotify(float y)
        {
            bool res = this.yField.SetValueWithoutNotify(y);
            SetValueWithoutNotify(new Vector3(this.Value.x, y, this.Value.z));

            return res;
        }

        public bool SetYValue(IEnumerable<float> yValues)
        {
            return this.yField.SetValue(yValues);
        }

        public bool SetYValueWithoutNotify(IEnumerable<float> yValues)
        {
            bool res = this.yField.SetValueWithoutNotify(yValues);
            if (res)
                SetValueWithoutNotify(new Vector3(this.Value.x, this.yField.Value, this.Value.z));
            return res;
        }

        public bool SetZValue(float z)
        {
            return this.zField.SetValue(z);
        }

        public bool SetZValueWithoutNotify(float z)
        {
            bool res = this.zField.SetValueWithoutNotify(z);
            SetValueWithoutNotify(new Vector3(this.Value.x, this.Value.y, z));
            return res;
        }
        public bool SetZValue(IEnumerable<float> zValues)
        {
            return this.zField.SetValue(zValues);
        }

        public bool SetZValueWithoutNotify(IEnumerable<float> zValues)
        {
            bool res = this.zField.SetValueWithoutNotify(zValues);
            if (res)
                SetValueWithoutNotify(new Vector3(this.Value.x, this.Value.y, this.zField.Value));

            return res;
        }

        #endregion
    }
}