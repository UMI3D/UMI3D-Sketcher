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
            this.toggle = toggleField;
            SetValue(value);
            this.toggle.RegisterValueChangedCallback(e =>
            {
                if (this.unknownStatus || e.newValue == this.Value)
                    return;

                OnValueChanged?.Invoke(e.newValue);

                SetValue(e.newValue);
            });
        }

        public void SetUnknownValue()
        {

            this.unknownStatus = true;

            this.Value = false;
            this.toggle.value = false;
            this.toggle.RemoveFromClassList("toggle-on");
            this.toggle.RemoveFromClassList("toggle-off");
            this.toggle.AddToClassList("toggle-unknown");

            this.unknownStatus = false;
        }

        public void SetValue(bool val)
        {
            this.Value = val;
            this.toggle.SetValueWithoutNotify(val);
            if (val)
            {
                this.toggle.AddToClassList("toggle-on");
                this.toggle.RemoveFromClassList("toggle-off");
                this.toggle.RemoveFromClassList("toggle-unknown");
            }
            else
            {
                this.toggle.RemoveFromClassList("toggle-on");
                this.toggle.AddToClassList("toggle-off");
                this.toggle.RemoveFromClassList("toggle-unknown");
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
            if (this.toggle != null)
            {
                IStyle style = this.toggle.style;
                style.display = DisplayStyle.None;
            }
        }

        public void Show()
        {
            if (this.toggle != null)
            {
                IStyle style = this.toggle.style;
                style.display = DisplayStyle.Flex;
            }
        }

        public void SetDisabledForMultiSelection()
        {
            if (!this.disabledForMultiSelection)
            {
                this.disabledForMultiSelection = true;

                this.toggle.AddToClassList("disabledForMultiSelection");

                this.toggle.pickingMode = PickingMode.Ignore;

                foreach (VisualElement v in this.toggle.Children())
                {
                    v.pickingMode = PickingMode.Ignore;
                }
            }
        }

        public void UnsetDisabledForMultiSelection()
        {
            if (this.disabledForMultiSelection)
            {
                this.disabledForMultiSelection = false;

                this.toggle.RemoveFromClassList("disabledForMultiSelection");

                this.toggle.pickingMode = PickingMode.Position;

                foreach (VisualElement v in this.toggle.Children())
                {
                    v.pickingMode = PickingMode.Position;
                }
            }
        }
    }
}

