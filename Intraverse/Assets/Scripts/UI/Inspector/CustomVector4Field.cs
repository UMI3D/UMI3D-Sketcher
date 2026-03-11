using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    public class CustomVector4Field
    {
        private readonly VisualElement container;
        private readonly TextField xField;
        private readonly TextField yField;
        private readonly TextField zField;
        private readonly TextField wField;
        private readonly float modulo;
        private readonly bool isQuaternionRepresentation;
        private Vector4 dof = Vector4.one;
        private List<Vector4> lstLastValueSent = null;

        private float xValue;

        private readonly bool isUsedToSendRealtimeValues = true;

        private float yValue;
        private float zValue;
        private float wValue;

        public delegate void OnValueChangedDelegate(float v, bool firstModification);
        public delegate void OnFullValueChangedDelegate(Vector4 v);

        public event OnValueChangedDelegate OnXChanged;
        public event OnValueChangedDelegate OnYChanged;
        public event OnValueChangedDelegate OnZChanged;
        public event OnValueChangedDelegate OnWChanged;

        public event OnFullValueChangedDelegate OnValueChanged;

        // Booleans to prevents events to be called when values are modifies by script and not by the UI.
        private bool isXInputFocus = false;
        private bool isYInputFocus = false;
        private bool isZInputFocus = false;
        private bool isWInputFocus = false;

        // Booleans to know that it is the first modification of an input.
        private bool isXFirstModification = false;
        private bool isYFirstModification = false;
        private bool isZFirstModification = false;
        private bool isWFirstModification = false;
        private readonly float epsilon = 0.00001f;

        public CustomVector4Field(VisualElement container, TextField xField, TextField yField, TextField zField, TextField wField, float modulo = -1, bool isQuaternionRepresentation = false, bool isUsedToSendRealtimeValues = true)
        {
            this.container = container;
            this.xField = xField;
            this.yField = yField;
            this.zField = zField;
            this.wField = wField;
            this.modulo = modulo;
            this.isQuaternionRepresentation = isQuaternionRepresentation;
            this.isUsedToSendRealtimeValues = isUsedToSendRealtimeValues;

            RegisterEvents();
        }

        /// <summary>
        /// Use this constructeur if elt is an instance of customVector3Field.uxml
        /// </summary>
        /// <param name="elt"></param>
        public CustomVector4Field(string label, VisualElement elt, float modulo = -1, bool isQuaternionRepresentation = false, bool isUsedToSendRealtimeValues = true)
        {
            this.container = elt ?? throw new System.ArgumentException("Input Field given to create a CustomVector3Field is null");
            this.xField = elt.Q<TextField>("vector4InputX");
            this.yField = elt.Q<TextField>("vector4InputY");
            this.zField = elt.Q<TextField>("vector4InputZ");
            this.wField = elt.Q<TextField>("vector4InputW");
            Debug.Assert(this.xField != null);
            Debug.Assert(this.yField != null);
            Debug.Assert(this.zField != null);
            Debug.Assert(this.wField != null);
            this.modulo = -1;
            this.isQuaternionRepresentation = isQuaternionRepresentation;
            this.isUsedToSendRealtimeValues = isUsedToSendRealtimeValues;

            elt.Q<Label>("vector4InputLabel").text = label;

            RegisterEvents();
        }

        private float mod(float x, float m)
        {
            float r = x % m;
            return r < 0f ? r + m : r;
        }

        private void RegisterEvents()
        {
            Debug.Assert(this.xField != null && this.yField != null && this.zField != null && this.wField != null);

            this.OnXChanged += (x, b) => OnValueChanged?.Invoke(new Vector4(this.xValue, this.yValue, this.zValue, this.wValue));
            this.OnYChanged += (y, b) => OnValueChanged?.Invoke(new Vector4(this.xValue, this.yValue, this.zValue, this.wValue));
            this.OnZChanged += (z, b) => OnValueChanged?.Invoke(new Vector4(this.xValue, this.yValue, this.zValue, this.wValue));
            this.OnWChanged += (w, b) => OnValueChanged?.Invoke(new Vector4(this.xValue, this.yValue, this.zValue, this.wValue));

            this.xField.RegisterCallback<FocusInEvent>(e => { this.isXInputFocus = true; UIManager.Instance.AddVisualElementModified(this.xField); this.isXFirstModification = true; });
            this.xField.RegisterCallback<FocusOutEvent>(e => { this.isXInputFocus = false; if (this.isUsedToSendRealtimeValues) { SetValue(this.lstLastValueSent, true); } UIManager.Instance.RemoveVisualElementModified(this.xField); });
            this.xField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isXInputFocus == false || this.dof.x == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != this.xValue && (this.modulo == -1 || mod(res, this.modulo) != mod(this.xValue, this.modulo)))
                    {
                        this.xValue = res;
                        OnXChanged?.Invoke(res, this.isXFirstModification);
                        this.isXFirstModification = false;
                    }
                }
            });

            this.yField.RegisterCallback<FocusInEvent>(e => { this.isYInputFocus = true; UIManager.Instance.AddVisualElementModified(this.yField); this.isYFirstModification = true; }); ;
            this.yField.RegisterCallback<FocusOutEvent>(e => { this.isYInputFocus = false; if (this.isUsedToSendRealtimeValues) { SetValue(this.lstLastValueSent, true); } UIManager.Instance.RemoveVisualElementModified(this.yField); });
            this.yField.RegisterValueChangedCallback(e =>
            {
                ;
                if (e.newValue == "---" || this.isYInputFocus == false || this.dof.y == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != this.yValue && (this.modulo == -1 || mod(res, this.modulo) != mod(this.yValue, this.modulo)))
                    {
                        this.yValue = res;
                        OnYChanged?.Invoke(res, this.isYFirstModification);
                        this.isYFirstModification = false;
                    }
                }
            });

            this.zField.RegisterCallback<FocusInEvent>(e => { this.isZInputFocus = true; UIManager.Instance.AddVisualElementModified(this.zField); this.isZFirstModification = true; }); ;
            this.zField.RegisterCallback<FocusOutEvent>(e => { this.isZInputFocus = false; if (this.isUsedToSendRealtimeValues) { SetValue(this.lstLastValueSent, true); } UIManager.Instance.RemoveVisualElementModified(this.zField); });
            this.zField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isZInputFocus == false || this.dof.z == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != this.zValue && (this.modulo == -1 || mod(res, this.modulo) != mod(this.zValue, this.modulo)))
                    {
                        this.zValue = res;
                        OnZChanged?.Invoke(res, this.isZFirstModification);
                        this.isZFirstModification = false;
                    }
                }
            });

            this.wField.RegisterCallback<FocusInEvent>(e => { this.isWInputFocus = true; UIManager.Instance.AddVisualElementModified(this.wField); this.isWFirstModification = true; }); ;
            this.wField.RegisterCallback<FocusOutEvent>(e => { this.isWInputFocus = false; if (this.isUsedToSendRealtimeValues) { SetValue(this.lstLastValueSent, true); } UIManager.Instance.RemoveVisualElementModified(this.wField); });
            this.wField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isWInputFocus == false || this.dof.w == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != this.wValue && (this.modulo == -1 || mod(res, this.modulo) != mod(this.wValue, this.modulo)))
                    {
                        this.wValue = res;
                        OnWChanged?.Invoke(res, this.isWFirstModification);
                        this.isWFirstModification = false;
                    }
                }
            });
        }

        public void SetValue(List<Vector4> values, bool forceUpdate = false)
        {
            if (values.Count == 1)
            {
                if (forceUpdate || !this.isQuaternionRepresentation || Quaternion.Euler(this.xValue, this.yValue, this.zValue) != Quaternion.Euler(values[0].x, values[0].y, values[0].z))
                {
                    if (forceUpdate || (this.xValue != values[0].x && (this.modulo == -1 || mod(values[0].x, this.modulo) != mod(this.xValue, this.modulo))))
                    {
                        this.xField.SetValueWithoutNotify(values[0].x.ToString());
                        this.xValue = values[0].x;
                    }

                    if (forceUpdate || (this.yValue != values[0].y && (this.modulo == -1 || mod(values[0].y, this.modulo) != mod(this.yValue, this.modulo))))
                    {
                        this.yField.SetValueWithoutNotify(values[0].y.ToString());
                        this.yValue = values[0].y;
                    }

                    if (forceUpdate || (this.zValue != values[0].z && (this.modulo == -1 || mod(values[0].z, this.modulo) != mod(this.zValue, this.modulo))))
                    {
                        this.zField.SetValueWithoutNotify(values[0].z.ToString());
                        this.zValue = values[0].z;
                    }

                    if (forceUpdate || (this.wValue != values[0].w && (this.modulo == -1 || mod(values[0].w, this.modulo) != mod(this.wValue, this.modulo))))
                    {
                        this.wField.SetValueWithoutNotify(values[0].w.ToString());
                        this.wValue = values[0].w;
                    }
                }
            }
            else
            {
                DisplayValues(values, forceUpdate);
            }

            this.lstLastValueSent = values;
        }

        public void SetXValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (this.xValue != values[0] && (this.modulo == -1 || mod(values[0], this.modulo) != mod(this.xValue, this.modulo)))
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
                if (this.yValue != values[0] && (this.modulo == -1 || mod(values[0], this.modulo) != mod(this.yValue, this.modulo)))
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

        public void SetZValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (this.zValue != values[0] && (this.modulo == -1 || mod(values[0], this.modulo) != mod(this.zValue, this.modulo)))
                {
                    this.zField.SetValueWithoutNotify(values[0].ToString());
                    this.zValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, this.zField);
            }
        }

        public void SetWValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (this.wValue != values[0] && (this.modulo == -1 || mod(values[0], this.modulo) != mod(this.wValue, this.modulo)))
                {
                    this.wField.SetValueWithoutNotify(values[0].ToString());
                    this.wValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, this.wField);
            }
        }

        /// <summary>
        /// Diplay the value. If there are all similar, displays the average otherwise, displays ---.
        /// </summary>
        /// <param name="values"></param>
        private void DisplayValues(List<Vector4> values, bool forceUpdate = false)
        {
            if (values.Count == 0)
                return;

            // Check if x values are similar
            float temp = values[0].x;
            bool areXValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.x) > this.epsilon)
                {
                    areXValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areXValuesApproximativelyEqual)
            {
                if (forceUpdate || (this.xValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.xValue, this.modulo))))
                {
                    this.xField.SetValueWithoutNotify(temp.ToString());
                    this.xValue = temp;
                }
            }
            else
            {
                this.xField.SetValueWithoutNotify("---");
                this.xValue = Mathf.Infinity;
            }

            // Check if y values are similar
            temp = values[0].y;
            bool areYValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.y) > this.epsilon)
                {
                    areYValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areYValuesApproximativelyEqual)
            {
                if (forceUpdate || (this.yValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.yValue, this.modulo))))
                {
                    this.yField.SetValueWithoutNotify(temp.ToString());
                    this.yValue = temp;
                }
            }
            else
            {
                this.yField.SetValueWithoutNotify("---");
                this.yValue = Mathf.Infinity;
            }

            // Check if z values are similar
            temp = values[0].z;
            bool areZValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.z) > this.epsilon)
                {
                    areZValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areZValuesApproximativelyEqual)
            {
                if (forceUpdate || (this.zValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.zValue, this.modulo))))
                {
                    this.zField.SetValueWithoutNotify(temp.ToString());
                    this.zValue = temp;
                }
            }
            else
            {
                this.zField.SetValueWithoutNotify("---");
                this.zValue = Mathf.Infinity;
            }

            // Check if z values are similar
            temp = values[0].w;
            bool areWValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.w) > this.epsilon)
                {
                    areWValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areWValuesApproximativelyEqual)
            {
                if (forceUpdate || (this.wValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.wValue, this.modulo))))
                {
                    this.wField.SetValueWithoutNotify(temp.ToString());
                    this.wValue = temp;
                }
            }
            else
            {
                this.wField.SetValueWithoutNotify("---");
                this.wValue = Mathf.Infinity;
            }
        }

        private void DisplayValue(List<float> values, TextField field)
        {
            if (values.Count == 0)
                return;

            // Check if  values are similar
            float temp = values[0];
            bool areXValuesApproximativelyEqual = true;
            foreach (float val in values)
            {
                if (Mathf.Abs(temp - val) > 0.00001)
                {
                    areXValuesApproximativelyEqual = false;

                    break;
                }
            }

            if (areXValuesApproximativelyEqual)
            {
                if ((field == this.xField && this.xValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.xValue, this.modulo)))
                    || (field == this.yField && this.yValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.yValue, this.modulo)))
                    || (field == this.zField && this.zValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.zValue, this.modulo)))
                    || (field == this.wField && this.wValue != temp && (this.modulo == -1 || mod(temp, this.modulo) != mod(this.wValue, this.modulo))))
                {
                    field.SetValueWithoutNotify(temp.ToString());

                    if (field == this.xField)
                        this.xValue = temp;
                    else if (field == this.yField)
                        this.yValue = temp;
                    else if (field == this.zField)
                        this.zValue = temp;
                    else if (field == this.wField)
                        this.wValue = temp;
                }
            }
            else
            {
                field.SetValueWithoutNotify("---");

                if (field == this.xField)
                    this.xValue = Mathf.Infinity;
                else if (field == this.yField)
                    this.yValue = Mathf.Infinity;
                else if (field == this.zField)
                    this.zValue = Mathf.Infinity;
                else if (field == this.wField)
                    this.wValue = Mathf.Infinity;
            }
        }

        /// <summary>
        /// Sets the degrees of freedom of this input.
        /// </summary>
        /// <param name="dof">The vector (x,y,z) with 0 (not available) or 1 (available).</param>
        public void SetDOF(Vector4 dof)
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

            if (dof.z == 0)
            {
                this.zField.isReadOnly = true;
                this.zField.AddToClassList("inputReadOnly");
            }
            else
            {
                this.zField.isReadOnly = false;
                this.zField.RemoveFromClassList("inputReadOnly");
            }

            if (dof.w == 0)
            {
                this.wField.isReadOnly = true;
                this.wField.AddToClassList("inputReadOnly");
            }
            else
            {
                this.wField.isReadOnly = false;
                this.wField.RemoveFromClassList("inputReadOnly");
            }
        }

        public void Hide()
        {
            if (this.container != null)
            {
                IStyle style = this.container.style;
                style.display = DisplayStyle.None;
            }
        }

        public void Show()
        {
            if (this.container != null)
            {
                IStyle style = this.container.style;
                style.display = DisplayStyle.Flex;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            this.container.AddToClassList("disabledForMultiSelection");

            this.xField.isReadOnly = true;
            this.yField.isReadOnly = true;
            this.zField.isReadOnly = true;
            this.wField.isReadOnly = true;
        }
    }
}

