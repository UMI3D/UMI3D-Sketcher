using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("Use InspectorToggleField instead")]
    public class CustomToggleField
    {
        private readonly Toggle toggle;
        private bool unknownStatus;
        private bool disabledForMultiSelection = false;

        public bool Value { get; private set; }

        public delegate void OnValueChangedDelegate(bool val);
        public event OnValueChangedDelegate OnValueChanged;

        public CustomToggleField(Toggle toggleField) : this(toggleField, toggleField.value)
        {

        }

        public CustomToggleField(Toggle toggleField, bool value)
        {
            toggle = toggleField;
            SetValue(value);
            toggle.RegisterValueChangedCallback(e =>
            {
                if (unknownStatus || e.newValue == Value)
                    return;

                OnValueChanged?.Invoke(e.newValue);

                SetValue(e.newValue);
            });
        }

        public void SetUnknownValue()
        {

            unknownStatus = true;

            Value = false;
            toggle.value = false;
            toggle.RemoveFromClassList("toggle-on");
            toggle.RemoveFromClassList("toggle-off");
            toggle.AddToClassList("toggle-unknown");

            unknownStatus = false;
        }

        public void SetValue(bool val)
        {
            Value = val;
            toggle.SetValueWithoutNotify(val);
            if (val)
            {
                toggle.AddToClassList("toggle-on");
                toggle.RemoveFromClassList("toggle-off");
                toggle.RemoveFromClassList("toggle-unknown");
            }
            else
            {
                toggle.RemoveFromClassList("toggle-on");
                toggle.AddToClassList("toggle-off");
                toggle.RemoveFromClassList("toggle-unknown");
            }
        }

        public void SetValue(List<bool> values)
        {
            bool tmp = values[0];
            if (values.Count == 1)
                SetValue(tmp);

            bool areValuesEqual = true;

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i] != tmp)
                {
                    SetUnknownValue();
                    areValuesEqual = false;
                    break;
                }
            }

            if (areValuesEqual)
                SetValue(tmp);
            else
                SetUnknownValue();
        }

        public void Hide()
        {
            if (toggle != null)
            {
                IStyle style = toggle.style;
                style.display = DisplayStyle.None;
            }
        }

        public void Show()
        {
            if (toggle != null)
            {
                IStyle style = toggle.style;
                style.display = DisplayStyle.Flex;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            if (!disabledForMultiSelection)
            {
                disabledForMultiSelection = true;

                toggle.AddToClassList("disabledForMultiSelection");

                toggle.pickingMode = PickingMode.Ignore;

                foreach (VisualElement v in toggle.Children())
                {
                    v.pickingMode = PickingMode.Ignore;
                }
            }
        }

        public void UnsetDisabledForMultiSelection()
        {
            if (disabledForMultiSelection)
            {
                disabledForMultiSelection = false;

                toggle.RemoveFromClassList("disabledForMultiSelection");

                toggle.pickingMode = PickingMode.Position;

                foreach (VisualElement v in toggle.Children())
                {
                    v.pickingMode = PickingMode.Position;
                }
            }
        }
    }
}

