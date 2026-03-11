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
            root = elt;

            this.xField = elt.Q<TextField>("customVector2FieldX");
            this.yField = elt.Q<TextField>("customVector2FieldY");

            elt.Q<Label>("customVector2FieldLabel").text = label;

            this.xUnitLabel = elt.Q<Label>("customVector2XUnit");
            xUnitLabel.text = string.Empty;
            this.yUnitLabel = elt.Q<Label>("customVector2YUnit");
            yUnitLabel.text = string.Empty;

            RegisterEvents();
        }

        public CustomVector2Field(string label, VisualElement elt, string xLabel, string yLabel, string xUnitLabel = "", string yUnitLabel = "") : this(label, elt)
        {
            xField.label = xLabel;
            yField.label = yLabel;
            this.xUnitLabel.text = xUnitLabel;
            this.yUnitLabel.text = yUnitLabel;
        }

        private void RegisterEvents()
        {
            Debug.Assert(xField != null && yField != null);


            xField.RegisterCallback<FocusInEvent>(e => { isXInputFocus = true; UIManager.Instance.inputBeingModified.Add(xField); isXFirstModification = true; });
            xField.RegisterCallback<FocusOutEvent>(e => { isXInputFocus = false; xField.SetValueWithoutNotify((xValue != Mathf.Infinity) ? xValue.ToString() : "---"); UIManager.Instance.inputBeingModified.Remove(xField); });
            xField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isXInputFocus == false || dof.x == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != xValue)
                    {
                        xValue = res;
                        OnXChanged?.Invoke(res, isXFirstModification);
                        isXFirstModification = false;
                    }
                }

            });


            yField.RegisterCallback<FocusInEvent>(e => { isYInputFocus = true; UIManager.Instance.inputBeingModified.Add(yField); isYFirstModification = true; }); ;
            yField.RegisterCallback<FocusOutEvent>(e => { isYInputFocus = false; yField.SetValueWithoutNotify((yValue != Mathf.Infinity) ? yValue.ToString() : "---"); UIManager.Instance.inputBeingModified.Remove(yField); });
            yField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isYInputFocus == false || dof.y == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != yValue)
                    {
                        yValue = res;
                        OnYChanged?.Invoke(res, isYFirstModification);
                        isYFirstModification = false;
                    }
                }
            });
        }

        public void SetValue(List<Vector2> values)
        {
            if (values.Count == 1)
            {
                if (xValue != values[0].x || yValue != values[0].y)
                {
                    xField.SetValueWithoutNotify(values[0].x.ToString());
                    xValue = values[0].x;
                    yField.SetValueWithoutNotify(values[0].y.ToString());
                    yValue = values[0].y;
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
                if (xValue != values[0])
                {
                    xField.SetValueWithoutNotify(values[0].ToString());
                    xValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, xField);
            }
        }

        public void SetYValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (yValue != values[0])
                {
                    yField.SetValueWithoutNotify(values[0].ToString());
                    yValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, yField);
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
                if (xValue != valX)
                {
                    xField.SetValueWithoutNotify(valX.ToString());
                    xValue = valX;
                }
            }
            else
            {
                xField.SetValueWithoutNotify("---");
                xValue = Mathf.Infinity;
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
                if (yValue != valY)
                {
                    yField.SetValueWithoutNotify(valY.ToString());
                    yValue = valY;
                }
            }
            else
            {
                yField.SetValueWithoutNotify("---");
                yValue = Mathf.Infinity;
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
                if ((field == xField && xValue != val) || (field == yField && yValue != val))
                {
                    field.SetValueWithoutNotify(val.ToString());
                    if (field == xField)
                        xValue = val;
                    else if (field == yField)
                        yValue = val;
                }
            }
            else
            {
                field.SetValueWithoutNotify("---");
                if (field == xField)
                    xValue = Mathf.Infinity;
                else if (field == yField)
                    yValue = Mathf.Infinity;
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
                xField.isReadOnly = true;
                xField.AddToClassList("inputReadOnly");
            }
            else
            {
                xField.isReadOnly = false;
                xField.RemoveFromClassList("inputReadOnly");
            }

            if (dof.y == 0)
            {
                yField.isReadOnly = true;
                yField.AddToClassList("inputReadOnly");
            }
            else
            {
                yField.isReadOnly = false;
                yField.RemoveFromClassList("inputReadOnly");
            }

        }

        public void SetDisabledForMultiSelection()
        {
            root.AddToClassList("disabledForMultiSelection");

            xField.isReadOnly = true;
            yField.isReadOnly = true;
        }
    }
}
