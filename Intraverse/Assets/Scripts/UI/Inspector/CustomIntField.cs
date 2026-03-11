using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("Use InspectorIntegerField instead")]
    public class CustomIntField
    {
        private readonly TextField field;
        private int value = int.MaxValue;

        public delegate void OnValueChangedDelegate(int v, bool firstModification);
        public event OnValueChangedDelegate OnValueChanged;

        // Boolean to prevents events to be called when values are modifies by script and not by the UI.
        private bool isInputFocus = false;

        // Booleans to know that it is the first modification of an input.
        private bool isFirstModification = false;

        public CustomIntField(TextField inputField)
        {
            this.field = inputField ?? throw new System.ArgumentException("Input Field given to create a CustomIntField is null");

            this.field.RegisterCallback<FocusInEvent>(e => { this.isInputFocus = true; UIManager.Instance.AddVisualElementModified(this.field); this.isFirstModification = true; }); ;
            this.field.RegisterCallback<FocusOutEvent>(e => { this.isInputFocus = false; this.field.SetValueWithoutNotify((this.value != int.MaxValue) ? this.value.ToString() : "---"); UIManager.Instance.RemoveVisualElementModified(this.field); });
            this.field.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isInputFocus == false)
                    return;

                bool isValid = false;
                int res;
                (isValid, res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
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
        /// Displays the a value if all the values are similar, otherwise displays "---".
        /// </summary>
        /// <param name="values"></param>
        public void SetValue(List<int> values)
        {
            // Check if x values are similar
            bool areValuesEqual = true;
            int val = values[0];
            foreach (int vall in values)
            {
                if (val != vall)
                {
                    areValuesEqual = false;
                    break;
                }
            }

            if (areValuesEqual)
            {
                if (val != this.value)
                {
                    this.field.SetValueWithoutNotify(val.ToString());
                    this.value = val;
                }
            }
            else
            {
                this.field.SetValueWithoutNotify("---");
                this.value = int.MaxValue;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            this.field.AddToClassList("disabledForMultiSelection");

            this.field.isReadOnly = true;
        }
    }
}

