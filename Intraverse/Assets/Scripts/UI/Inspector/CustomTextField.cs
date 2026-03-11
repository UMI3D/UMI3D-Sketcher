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

        public string Value => value;

        public delegate void OnValueChangedDelegate(string str, bool firstModification);
        public event OnValueChangedDelegate OnValueChanged;

        // Boolean to prevents events to be called when values are modifies by script and not by the UI.
        private bool isInputFocus = false;

        // Booleans to know that it is the first modification of an input.
        private bool isFirstModification = false;

        public CustomTextField(TextField inputField)
        {
            if (inputField == null)
                throw new System.ArgumentException("Input Field given to create a CustomFloatField is null");

            field = inputField;

            field.RegisterCallback<FocusInEvent>(e => { isInputFocus = true; UIManager.Instance.inputBeingModified.Add(field); isFirstModification = true; });
            field.RegisterCallback<FocusOutEvent>(e => { isInputFocus = false; UIManager.Instance.inputBeingModified.Remove(field); });
            field.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isInputFocus == false)
                    return;

                if (e.newValue != value)
                {
                    value = e.newValue;
                    OnValueChanged?.Invoke(value, isFirstModification);
                    isFirstModification = false;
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
                field.SetValueWithoutNotify(str);
                value = str;
            }
            else
            {
                field.SetValueWithoutNotify("---");
                value = string.Empty;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            field.AddToClassList("disabledForMultiSelection");

            field.isReadOnly = true;
        }

        public void SetValue(string v)
        {
            field.SetValueWithoutNotify(v);
            value = v;
        }
    }
}