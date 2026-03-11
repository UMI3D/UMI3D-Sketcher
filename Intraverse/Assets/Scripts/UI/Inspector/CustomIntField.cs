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
            if (inputField == null)
                throw new System.ArgumentException("Input Field given to create a CustomIntField is null");

            field = inputField;

            field.RegisterCallback<FocusInEvent>(e => { isInputFocus = true; UIManager.Instance.inputBeingModified.Add(field); isFirstModification = true; }); ;
            field.RegisterCallback<FocusOutEvent>(e => { isInputFocus = false; field.SetValueWithoutNotify((value != int.MaxValue) ? value.ToString() : "---"); UIManager.Instance.inputBeingModified.Remove(field); });
            field.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---" || isInputFocus == false)
                    return;

                bool isValid = false;
                int res;
                (isValid, res) = InputValidator.ValidateInt(e.newValue == "" ? "0" : e.newValue);
                if (isValid)
                {
                    if (value != res)
                    {
                        value = res;
                        OnValueChanged?.Invoke(value, isFirstModification);
                        isFirstModification = false;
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
                if (val != value)
                {
                    field.SetValueWithoutNotify(val.ToString());
                    value = val;
                }
            }
            else
            {
                field.SetValueWithoutNotify("---");
                value = int.MaxValue;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            field.AddToClassList("disabledForMultiSelection");

            field.isReadOnly = true;
        }

    }
}

