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
            if (elt == null)
                throw new System.ArgumentException("Input Field given to create a CustomVector3Field is null");

            this.container = elt;
            this.xField = elt.Q<TextField>("vector4InputX");
            this.yField = elt.Q<TextField>("vector4InputY");
            this.zField = elt.Q<TextField>("vector4InputZ");
            this.wField = elt.Q<TextField>("vector4InputW");
            Debug.Assert(xField != null);
            Debug.Assert(yField != null);
            Debug.Assert(zField != null);
            Debug.Assert(wField != null);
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
            Debug.Assert(xField != null && yField != null && zField != null && wField != null);

            this.OnXChanged += (x, b) => OnValueChanged?.Invoke(new Vector4(xValue, yValue, zValue, wValue));
            this.OnYChanged += (y, b) => OnValueChanged?.Invoke(new Vector4(xValue, yValue, zValue, wValue));
            this.OnZChanged += (z, b) => OnValueChanged?.Invoke(new Vector4(xValue, yValue, zValue, wValue));
            this.OnWChanged += (w, b) => OnValueChanged?.Invoke(new Vector4(xValue, yValue, zValue, wValue));

            xField.RegisterCallback<FocusInEvent>(e => { isXInputFocus = true; UIManager.Instance.inputBeingModified.Add(xField); isXFirstModification = true; });
            xField.RegisterCallback<FocusOutEvent>(e => { isXInputFocus = false; if (isUsedToSendRealtimeValues) { SetValue(lstLastValueSent, true); } UIManager.Instance.inputBeingModified.Remove(xField); });
            xField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isXInputFocus == false || dof.x == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != xValue && (modulo == -1 || mod(res, modulo) != mod(xValue, modulo)))
                    {
                        xValue = res;
                        OnXChanged?.Invoke(res, isXFirstModification);
                        isXFirstModification = false;
                    }
                }

            });

            yField.RegisterCallback<FocusInEvent>(e => { isYInputFocus = true; UIManager.Instance.inputBeingModified.Add(yField); isYFirstModification = true; }); ;
            yField.RegisterCallback<FocusOutEvent>(e => { isYInputFocus = false; if (isUsedToSendRealtimeValues) { SetValue(lstLastValueSent, true); } UIManager.Instance.inputBeingModified.Remove(yField); });
            yField.RegisterValueChangedCallback(e =>
            {
                ;
                if (e.newValue == "---" || isYInputFocus == false || dof.y == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != yValue && (modulo == -1 || mod(res, modulo) != mod(yValue, modulo)))
                    {
                        yValue = res;
                        OnYChanged?.Invoke(res, isYFirstModification);
                        isYFirstModification = false;
                    }
                }
            });


            zField.RegisterCallback<FocusInEvent>(e => { isZInputFocus = true; UIManager.Instance.inputBeingModified.Add(zField); isZFirstModification = true; }); ;
            zField.RegisterCallback<FocusOutEvent>(e => { isZInputFocus = false; if (isUsedToSendRealtimeValues) { SetValue(lstLastValueSent, true); } UIManager.Instance.inputBeingModified.Remove(zField); });
            zField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isZInputFocus == false || dof.z == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != zValue && (modulo == -1 || mod(res, modulo) != mod(zValue, modulo)))
                    {
                        zValue = res;
                        OnZChanged?.Invoke(res, isZFirstModification);
                        isZFirstModification = false;
                    }
                }
            });

            wField.RegisterCallback<FocusInEvent>(e => { isWInputFocus = true; UIManager.Instance.inputBeingModified.Add(wField); isWFirstModification = true; }); ;
            wField.RegisterCallback<FocusOutEvent>(e => { isWInputFocus = false; if (isUsedToSendRealtimeValues) { SetValue(lstLastValueSent, true); } UIManager.Instance.inputBeingModified.Remove(wField); });
            wField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isWInputFocus == false || dof.w == 0)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (res != wValue && (modulo == -1 || mod(res, modulo) != mod(wValue, modulo)))
                    {
                        wValue = res;
                        OnWChanged?.Invoke(res, isWFirstModification);
                        isWFirstModification = false;
                    }
                }
            });
        }

        public void SetValue(List<Vector4> values, bool forceUpdate = false)
        {
            if (values.Count == 1)
            {
                if (forceUpdate || !isQuaternionRepresentation || Quaternion.Euler(xValue, yValue, zValue) != Quaternion.Euler(values[0].x, values[0].y, values[0].z))
                {
                    if (forceUpdate || (xValue != values[0].x && (modulo == -1 || mod(values[0].x, modulo) != mod(xValue, modulo))))
                    {
                        xField.SetValueWithoutNotify(values[0].x.ToString());
                        xValue = values[0].x;
                    }
                    if (forceUpdate || (yValue != values[0].y && (modulo == -1 || mod(values[0].y, modulo) != mod(yValue, modulo))))
                    {
                        yField.SetValueWithoutNotify(values[0].y.ToString());
                        yValue = values[0].y;
                    }
                    if (forceUpdate || (zValue != values[0].z && (modulo == -1 || mod(values[0].z, modulo) != mod(zValue, modulo))))
                    {
                        zField.SetValueWithoutNotify(values[0].z.ToString());
                        zValue = values[0].z;
                    }
                    if (forceUpdate || (wValue != values[0].w && (modulo == -1 || mod(values[0].w, modulo) != mod(wValue, modulo))))
                    {
                        wField.SetValueWithoutNotify(values[0].w.ToString());
                        wValue = values[0].w;
                    }
                }
            }
            else
            {
                DisplayValues(values, forceUpdate);
            }

            lstLastValueSent = values;
        }

        public void SetXValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (xValue != values[0] && (modulo == -1 || mod(values[0], modulo) != mod(xValue, modulo)))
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
                if (yValue != values[0] && (modulo == -1 || mod(values[0], modulo) != mod(yValue, modulo)))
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

        public void SetZValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (zValue != values[0] && (modulo == -1 || mod(values[0], modulo) != mod(zValue, modulo)))
                {
                    zField.SetValueWithoutNotify(values[0].ToString());
                    zValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, zField);
            }
        }

        public void SetWValue(List<float> values)
        {
            if (values.Count == 1)
            {
                if (wValue != values[0] && (modulo == -1 || mod(values[0], modulo) != mod(wValue, modulo)))
                {
                    wField.SetValueWithoutNotify(values[0].ToString());
                    wValue = values[0];
                }
            }
            else
            {
                DisplayValue(values, wField);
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
                if (Mathf.Abs(temp - val.x) > epsilon)
                {
                    areXValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areXValuesApproximativelyEqual)
            {
                if (forceUpdate || (xValue != temp && (modulo == -1 || mod(temp, modulo) != mod(xValue, modulo))))
                {
                    xField.SetValueWithoutNotify(temp.ToString());
                    xValue = temp;
                }
            }
            else
            {
                xField.SetValueWithoutNotify("---");
                xValue = Mathf.Infinity;
            }



            // Check if y values are similar
            temp = values[0].y;
            bool areYValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.y) > epsilon)
                {
                    areYValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areYValuesApproximativelyEqual)
            {
                if (forceUpdate || (yValue != temp && (modulo == -1 || mod(temp, modulo) != mod(yValue, modulo))))
                {
                    yField.SetValueWithoutNotify(temp.ToString());
                    yValue = temp;
                }
            }
            else
            {
                yField.SetValueWithoutNotify("---");
                yValue = Mathf.Infinity;
            }


            // Check if z values are similar
            temp = values[0].z;
            bool areZValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.z) > epsilon)
                {
                    areZValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areZValuesApproximativelyEqual)
            {
                if (forceUpdate || (zValue != temp && (modulo == -1 || mod(temp, modulo) != mod(zValue, modulo))))
                {
                    zField.SetValueWithoutNotify(temp.ToString());
                    zValue = temp;
                }
            }
            else
            {
                zField.SetValueWithoutNotify("---");
                zValue = Mathf.Infinity;
            }

            // Check if z values are similar
            temp = values[0].w;
            bool areWValuesApproximativelyEqual = true;
            foreach (Vector4 val in values)
            {
                if (Mathf.Abs(temp - val.w) > epsilon)
                {
                    areWValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areWValuesApproximativelyEqual)
            {
                if (forceUpdate || (wValue != temp && (modulo == -1 || mod(temp, modulo) != mod(wValue, modulo))))
                {
                    wField.SetValueWithoutNotify(temp.ToString());
                    wValue = temp;
                }
            }
            else
            {
                wField.SetValueWithoutNotify("---");
                wValue = Mathf.Infinity;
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
                if ((field == xField && xValue != temp && (modulo == -1 || mod(temp, modulo) != mod(xValue, modulo)))
                    || (field == yField && yValue != temp && (modulo == -1 || mod(temp, modulo) != mod(yValue, modulo)))
                    || (field == zField && zValue != temp && (modulo == -1 || mod(temp, modulo) != mod(zValue, modulo)))
                    || (field == wField && wValue != temp && (modulo == -1 || mod(temp, modulo) != mod(wValue, modulo))))
                {
                    field.SetValueWithoutNotify(temp.ToString());

                    if (field == xField)
                        xValue = temp;
                    else if (field == yField)
                        yValue = temp;
                    else if (field == zField)
                        zValue = temp;
                    else if (field == wField)
                        wValue = temp;
                }
            }
            else
            {
                field.SetValueWithoutNotify("---");

                if (field == xField)
                    xValue = Mathf.Infinity;
                else if (field == yField)
                    yValue = Mathf.Infinity;
                else if (field == zField)
                    zValue = Mathf.Infinity;
                else if (field == wField)
                    wValue = Mathf.Infinity;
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

            if (dof.z == 0)
            {
                zField.isReadOnly = true;
                zField.AddToClassList("inputReadOnly");
            }
            else
            {
                zField.isReadOnly = false;
                zField.RemoveFromClassList("inputReadOnly");
            }

            if (dof.w == 0)
            {
                wField.isReadOnly = true;
                wField.AddToClassList("inputReadOnly");
            }
            else
            {
                wField.isReadOnly = false;
                wField.RemoveFromClassList("inputReadOnly");
            }

        }

        public void Hide()
        {
            if (container != null)
            {
                IStyle style = container.style;
                style.display = DisplayStyle.None;
            }
        }

        public void Show()
        {
            if (container != null)
            {
                IStyle style = container.style;
                style.display = DisplayStyle.Flex;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            container.AddToClassList("disabledForMultiSelection");

            xField.isReadOnly = true;
            yField.isReadOnly = true;
            zField.isReadOnly = true;
            wField.isReadOnly = true;
        }
    }
}


