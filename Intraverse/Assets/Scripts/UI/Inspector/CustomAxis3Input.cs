using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class CustomAxis3Input : VisualElement
    {

        // UxmlFactory and UxmlTraits allow UIBuilder to use CardElement as a building block
        public new class UxmlFactory : UxmlFactory<CustomAxis3Input, UxmlTraits> { }
        public new class UxmlTraits : VisualElement.UxmlTraits { }

        private Label axis3InputLabel;
        private CustomToggleField axis3InputX;
        private CustomToggleField axis3InputY;
        private CustomToggleField axis3InputZ;

        public delegate void OnValueChangedDelegate(Vector3 val);
        public event OnValueChangedDelegate OnValueChanged;

        // value (1, 0, 0) means that the x axis is enabled and y and z axis are disabled
        private Vector3 _value = Vector3.zero;

        public Vector3 Value
        {
            get => _value;
            private set
            {
                if (_value != value)
                    OnValueChanged?.Invoke(value);

                _value = value;
            }
        }

        /// <summary>
        /// Inits the custom input element.
        /// 
        /// Precondition : the VisualElement used contains the required UXML tags with the required names.
        /// </summary>
        /// <param name="label"></param>
        public void SetUp(string label)
        {
            axis3InputLabel = this.Q<Label>("axis3InputLabel");

            axis3InputX = new CustomToggleField(this.Q<Toggle>("axis3InputX"));
            axis3InputY = new CustomToggleField(this.Q<Toggle>("axis3InputY"));
            axis3InputZ = new CustomToggleField(this.Q<Toggle>("axis3InputZ"));

            Debug.Assert(axis3InputZ != null);

            if (axis3InputX == null || axis3InputY == null || axis3InputZ == null || axis3InputLabel == null)
                throw new VisualElementWithNoRequiredTag("Certains tags with specific names are required to set up the custom the elements : xis3InputLabel(Label), axis3InputX(Toggle), axis3InputY(Toggle), axis3InputZ(Toggle)");

            axis3InputLabel.text = label;
            axis3InputX.OnValueChanged += x => Value = new Vector3(x ? 1 : 0, Value.y, Value.z);
            axis3InputY.OnValueChanged += y => Value = new Vector3(Value.x, y ? 1 : 0, Value.z);
            axis3InputZ.OnValueChanged += z => Value = new Vector3(Value.x, Value.y, z ? 1 : 0);
        }

        /// <summary>
        /// Sets the value from a single value.
        /// 
        /// Precondition this.SetUp() has been called before.
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(Vector3 value)
        {
            _value = value;

            axis3InputX.SetValue(value.x == 1);
            axis3InputY.SetValue(value.y == 1);
            axis3InputZ.SetValue(value.z == 1);
        }

        /// <summary>
        /// Sets the value from a list of values.
        /// 
        /// Precondition this.SetUp() has been called before.
        /// </summary>
        /// <param name="values"></param>
        public void SetValue(List<Vector3> values)
        {
            var xValues = new List<bool>();
            var yValues = new List<bool>();
            var zValues = new List<bool>();
            foreach (Vector3 v in values)
            {
                xValues.Add(v.x == 1);
                yValues.Add(v.y == 1);
                zValues.Add(v.x == 1);
            }
            axis3InputX.SetValue(xValues);
            axis3InputY.SetValue(yValues);
            axis3InputZ.SetValue(zValues);
        }
    }
}