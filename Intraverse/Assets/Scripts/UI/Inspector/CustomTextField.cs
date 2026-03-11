using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("Use InspectorTextField instead")]
    public class CustomTextField
    {
        private readonly TextField field;
        private string value;

        public string Value => this.value;

        public delegate void OnValueChangedDelegate(string str, bool firstModification);
        public event OnValueChangedDelegate OnValueChanged;

        // Boolean to prevents events to be called when values are modifies by script and not by the UI.
        private bool isInputFocus = false;

        // Booleans to know that it is the first modification of an input.
        private bool isFirstModification = false;

        public CustomTextField(TextField inputField)
        {
            this.field = inputField ?? throw new System.ArgumentException("Input Field given to create a CustomFloatField is null");

            this.field.RegisterCallback<FocusInEvent>(e => { this.isInputFocus = true; UIManager.Instance.AddVisualElementModified(this.field); this.isFirstModification = true; });
            this.field.RegisterCallback<FocusOutEvent>(e => { this.isInputFocus = false; UIManager.Instance.RemoveVisualElementModified(this.field); });
            this.field.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || this.isInputFocus == false)
                    return;

                if (e.newValue != this.value)
                {
                    this.value = e.newValue;
                    OnValueChanged?.Invoke(this.value, this.isFirstModification);
                    this.isFirstModification = false;
                }
            });
        }

        /// <summary>
        /// Displays the a value if all the values are similar, otherwise displays "---".
        /// </summary>
        /// <param name="values"></param>
        public void SetValue(List<string> values)
        {
            if (values.Count <= 0)
            {
                throw new System.ArgumentException("CUstomTextField Error : values must contain at least one element");
            }

            bool areValuesEqual = true;
            string str = values[0];

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i] != str)
                {
                    areValuesEqual = false;
                    break;
                }
            }

            if (areValuesEqual)
            {
                this.field.SetValueWithoutNotify(str);
                this.value = str;
            }
            else
            {
                this.field.SetValueWithoutNotify("---");
                this.value = string.Empty;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            this.field.AddToClassList("disabledForMultiSelection");

            this.field.isReadOnly = true;
        }

        public void SetValue(string v)
        {
            this.field.SetValueWithoutNotify(v);
            this.value = v;
        }
    }
}