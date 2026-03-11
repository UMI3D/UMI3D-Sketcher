using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("Use InspectorFloatField instead")]
    public class CustomFloatField
    {
        private readonly TextField field;
        private float value = Mathf.Infinity;

        public delegate void OnValueChangedDelegate(float v, bool firstModification);
        public event OnValueChangedDelegate OnValueChanged;

        public delegate void OnStatusChangedDelegate();
        public event OnStatusChangedDelegate OnFocusOut;

        // Boolean to prevents events to be called when values are modifies by script and not by the UI.
        private bool isInputFocus = false;

        // Booleans to know that it is the first modification of an input.
        private bool isFirstModification = false;

        public CustomFloatField(TextField inputField)
        {
            this.field = inputField ?? throw new System.ArgumentException("Input Field given to create a CustomFloatField is null");

            this.field.RegisterCallback<FocusInEvent>(e => { this.isInputFocus = true; UIManager.Instance.AddVisualElementModified(this.field); this.isFirstModification = true; }); ;
            this.field.RegisterCallback<FocusOutEvent>(e => { this.isInputFocus = false; this.field.SetValueWithoutNotify((this.value != Mathf.Infinity) ? this.value.ToString() : "---"); UIManager.Instance.RemoveVisualElementModified(this.field); OnFocusOut?.Invoke(); });
            this.field.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isInputFocus == false)
                    return;

                bool isValid = false;
                float res;
                (isValid, res) = InputValidator.ValidateFloat(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (this.value != res)
                    {
                        this.value = res;
                        OnValueChanged?.Invoke(this.value, this.isFirstModification);
                        this.isFirstModification = false;
                    }
                }
            });
        }

        /// <summary>
        /// Displays the a value if all the values are similar, otherwise displays "---". Does not trigger <see cref="OnValueChanged"/>.
        /// </summary>
        /// <param name="values"></param>
        public void SetValue(List<float> values)
        {
            if (values.Count == 0)
                return;

            // Check if values are similar
            float temp = values[0];
            bool areValuesApproximativelyEqual = true;
            foreach (float val in values)
            {
                if (Mathf.Abs(temp - val) > 0.00001)
                {
                    areValuesApproximativelyEqual = false;
                    break;
                }
            }

            if (areValuesApproximativelyEqual)
            {
                if (temp != this.value)
                {
                    this.field.SetValueWithoutNotify(temp.ToString());
                    this.value = temp;
                }
            }
            else
            {
                this.field.SetValueWithoutNotify("---");
                this.value = Mathf.Infinity;
            }
        }

        /// <summary>
        /// Sets field's value. Does not trigger <see cref="OnValueChanged"/>.
        /// </summary>
        /// <param name="v"></param>
        public void SetValue(float v)
        {
            this.field.SetValueWithoutNotify(v.ToString());
            this.value = v;
        }

        public float GetValue()
        {
            return this.value;
        }

        /// <summary>
        /// Makes the field not editable.
        /// </summary>
        public void SetDisabledForMultiSelection()
        {
            this.field.AddToClassList("disabledForMultiSelection");

            this.field.isReadOnly = true;
        }

        /// <summary>
        /// Makes the field editable.
        /// </summary>
        public void SetEnableForMultiSelection()
        {
            this.field.RemoveFromClassList("disabledForMultiSelection");

            this.field.isReadOnly = false;
        }

        /// <summary>
        /// Returns the <see cref="TextField"/> base for this custom input.
        /// </summary>
        /// <returns></returns>
        public TextField GetElement()
        {
            return this.field;
        }
    }
}

