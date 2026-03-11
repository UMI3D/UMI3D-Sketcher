using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    [System.Obsolete("Use InspectorSliderField instead")]
    public class CustomSliderField
    {
        public float value;
        private readonly VisualElement root;
        private readonly Label label;
        private readonly Slider slider;
        private readonly TextField textField;

        public delegate void OnValueChangedDelegate(float value, bool firstModification);
        public event OnValueChangedDelegate OnValueChanged;

        // Booleans to know that it is the first modification of an input.
        private bool isFirstModification = false;

        public CustomSliderField(VisualElement elt)
        {
            this.root = elt;

            this.slider = elt.Q<Slider>("custom-slider-slider");
            this.label = elt.Q<Label>();
            this.textField = elt.Q<TextField>("custom-slider-textfield");

            //Sliders binding
            this.slider.RegisterCallback<MouseDownEvent>((e) => { this.isFirstModification = true; });
            this.slider.RegisterValueChangedCallback(e =>
            {
                if (this.value != e.newValue)
                {
                    this.textField.SetValueWithoutNotify((e.newValue).ToString());
                    this.value = e.newValue;
                    OnValueChanged?.Invoke(this.value, this.isFirstModification);
                    this.isFirstModification = false;
                }
            });

            //Text inputs
            this.textField.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.AddVisualElementModified(this.textField); this.isFirstModification = true; });
            this.textField.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.RemoveVisualElementModified(this.textField); });
            this.textField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;

                (bool valid, float res) = InputValidator.ValidateFloat(e.newValue);
                if (valid && res != this.value)
                {
                    this.slider.SetValueWithoutNotify(res);
                    this.value = res;
                    this.slider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                    OnValueChanged?.Invoke(this.value, this.isFirstModification);
                    this.isFirstModification = false;
                }
            });
        }

        public CustomSliderField(VisualElement elt, float min, float max) : this(elt)
        {
            this.slider.lowValue = min;
            this.slider.highValue = max;
        }

        public void SetLabel(string label)
        {
            this.label.text = label;
        }

        public void SetValue(List<float> values)
        {
            bool areValuesEqual = true;
            float tmp = values[0];

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i] != tmp)
                {
                    areValuesEqual = false;
                    break;
                }
            }

            if (!areValuesEqual)
            {
                this.value = -1;
                this.slider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                this.textField.SetValueWithoutNotify("---");
            }
            else
            {
                this.value = tmp;
                this.slider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                this.slider.SetValueWithoutNotify(tmp);
                this.textField.SetValueWithoutNotify(tmp.ToString());
            }
        }

        public void SetDisabledForMultiSelection()
        {
            this.root.AddToClassList("disabledForMultiSelection");

            this.textField.isReadOnly = true;

            this.slider.pickingMode = PickingMode.Ignore;
            this.slider.focusable = false;
            this.slider.Q<VisualElement>("unity-dragger-border").pickingMode = PickingMode.Ignore;
            this.slider.Q<VisualElement>("unity-dragger").pickingMode = PickingMode.Ignore;
            this.slider.Q<VisualElement>("unity-tracker").pickingMode = PickingMode.Ignore;
            this.slider.Q<VisualElement>("unity-dragger-border").focusable = false;
            this.slider.Q<VisualElement>("unity-dragger").focusable = false;
            this.slider.Q<VisualElement>("unity-tracker").focusable = false;
            foreach (VisualElement v in this.slider.Children())
            {
                v.pickingMode = PickingMode.Ignore;
                v.focusable = false;
            }
        }
    }
}