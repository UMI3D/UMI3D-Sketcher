using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("Use InspectorVector2 instead")]
    public class CustomVector2Field
    {
        private readonly VisualElement root;

        private readonly TextField xField;
        private readonly TextField yField;

        private readonly Label xUnitLabel;
        private readonly Label yUnitLabel;

        private float xValue = Mathf.Infinity;
        private float yValue = Mathf.Infinity;

        public delegate void OnValueChangedDelegate(float value, bool firstModification);
        public event OnValueChangedDelegate OnXChanged;
        public event OnValueChangedDelegate OnYChanged;

        // Booleans to prevents events to be called when values are modifies by script and not by the UI.
        private bool isXInputFocus = false;
        private bool isYInputFocus = false;

        // Booleans to know that it is the first modification of an input.
        private bool isXFirstModification = false;
        private bool isYFirstModification = false;

        public CustomVector2Field(string label, VisualElement elt)
        {
            Debug.Assert(elt != null);
            this.root = elt;

            this.xField = elt.Q<TextField>("customVector2FieldX");
            this.yField = elt.Q<TextField>("customVector2FieldY");

            elt.Q<Label>("customVector2FieldLabel").text = label;

            this.xUnitLabel = elt.Q<Label>("customVector2XUnit");
            this.xUnitLabel.text = string.Empty;
            this.yUnitLabel = elt.Q<Label>("customVector2YUnit");
            this.yUnitLabel.text = string.Empty;

            RegisterEvents();
        }

        public CustomVector2Field(string label, VisualElement elt, string xLabel, string yLabel, string xUnitLabel = "", string yUnitLabel = "") : this(label, elt)
        {
            this.xField.label = xLabel;
            this.yField.label = yLabel;
            this.xUnitLabel.text = xUnitLabel;
            this.yUnitLabel.text = yUnitLabel;
        }

        private void RegisterEvents()
        {
            Debug.Assert(this.xField != null && this.yField != null);

            this.xField.RegisterCallback<FocusInEvent>(e => { this.isXInputFocus = true; UIManager.Instance.AddVisualElementModified(this.xField); this.isXFirstModification = true; });
            this.xField.RegisterCallback<FocusOutEvent>(e => { this.isXInputFocus = false; this.xField.SetValueWithoutNotify((this.xValue != Mathf.Infinity) ? this.xValue.ToString() : "---"); UIManager.Instance.RemoveVisualElementModified(this.xField); });
            this.xField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isXInputFocus == false || this.dof.x == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != this.xValue)
                    {
                        this.xValue = res;
                        OnXChanged?.Invoke(res, this.isXFirstModification);
                        this.isXFirstModification = false;
                    }
                }
            });

            this.yField.RegisterCallback<FocusInEvent>(e => { this.isYInputFocus = true; UIManager.Instance.AddVisualElementModified(this.yField); this.isYFirstModification = true; }); ;
            this.yField.RegisterCallback<FocusOutEvent>(e => { this.isYInputFocus = false; this.yField.SetValueWithoutNotify((this.yValue != Mathf.Infinity) ? this.yValue.ToString() : "---"); UIManager.Instance.RemoveVisualElementModified(this.yField); });
            this.yField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isYInputFocus == false || this.dof.y == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != this.yValue)
                    {
                        this.yValue = res;
                        OnYChanged?.Invoke(res, this.isYFirstModification);
                        this.isYFirstModification = false;
                    }
                }
            });
        }

        public void SetValue(List<Vector2> values)
        {
            if (values.Count == 1)
            {
                if (this.xValue != values[0].x || this.yValue != values[0].y)
                {
                    this.xField.SetValueWithoutNotify(values[0].x.ToString());
                    this.xValue = values[0].x;
                    this.yField.SetValueWithoutNotify(values[0].y.ToString());
                    this.yValue = values[0].y;
                }
            }
            else
            {
                DisplayValues(values);
            }
        }

        public void SetXValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (this.xValue != values[0])
                {
                    this.xField.SetValueWithoutNotify(values[0].ToString());
                    this.xValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, this.xField);
            }
        }

        public void SetYValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (this.yValue != values[0])
                {
                    this.yField.SetValueWithoutNotify(values[0].ToString());
                    this.yValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, this.yField);
            }
        }

        /// <summary>
        /// Diplay the value. If there are all equal, displays this value, displays ---.
        /// </summary>
        /// <param name="values"></param>
        private void DisplayValues(List<Vector2> values)
        {
            // Check if x values are similar
            bool areXValuesEqual = true;
            float valX = values[0].x;
            foreach (Vector2 val in values)
            {
                if (valX != val.x)
                {
                    areXValuesEqual = false;
                    break;
                }
            }

            if (areXValuesEqual)
            {
                if (this.xValue != valX)
                {
                    this.xField.SetValueWithoutNotify(valX.ToString());
                    this.xValue = valX;
                }
            }
            else
            {
                this.xField.SetValueWithoutNotify("---");
                this.xValue = Mathf.Infinity;
            }

            // Check if y values are similar
            bool areYValuesEqual = true;
            float valY = values[0].y;
            foreach (Vector2 val in values)
            {
                if (valY != val.y)
                {
                    areYValuesEqual = false;
                    break;
                }
            }

            if (areYValuesEqual)
            {
                if (this.yValue != valY)
                {
                    this.yField.SetValueWithoutNotify(valY.ToString());
                    this.yValue = valY;
                }
            }
            else
            {
                this.yField.SetValueWithoutNotify("---");
                this.yValue = Mathf.Infinity;
            }
        }

        private void DisplayValue(List<float> values, TextField field)
        {
            // Check if values are equal
            bool areValuesEqual = true;
            float val = values[0];

            foreach (float v in values)
            {
                if (v != val)
                {
                    areValuesEqual = false;
                    break;
                }
            }

            if (areValuesEqual)
            {
                if ((field == this.xField && this.xValue != val) || (field == this.yField && this.yValue != val))
                {
                    field.SetValueWithoutNotify(val.ToString());
                    if (field == this.xField)
                        this.xValue = val;
                    else if (field == this.yField)
                        this.yValue = val;
                }
            }
            else
            {
                field.SetValueWithoutNotify("---");
                if (field == this.xField)
                    this.xValue = Mathf.Infinity;
                else if (field == this.yField)
                    this.yValue = Mathf.Infinity;
            }
        }

        private Vector2 dof;
        /// <summary>
        /// Sets the degrees of freedom of this input.
        /// </summary>
        /// <param name="dof">The vector (x,y) with 0 (not available) or 1 (available).</param>
        public void SetDOF(Vector2 dof)
        {
            this.dof = dof;
            if (dof.x == 0)
            {
                this.xField.isReadOnly = true;
                this.xField.AddToClassList("inputReadOnly");
            }
            else
            {
                this.xField.isReadOnly = false;
                this.xField.RemoveFromClassList("inputReadOnly");
            }

            if (dof.y == 0)
            {
                this.yField.isReadOnly = true;
                this.yField.AddToClassList("inputReadOnly");
            }
            else
            {
                this.yField.isReadOnly = false;
                this.yField.RemoveFromClassList("inputReadOnly");
            }
        }

        public void SetDisabledForMultiSelection()
        {
            this.root.AddToClassList("disabledForMultiSelection");

            this.xField.isReadOnly = true;
            this.yField.isReadOnly = true;
        }
    }
}
