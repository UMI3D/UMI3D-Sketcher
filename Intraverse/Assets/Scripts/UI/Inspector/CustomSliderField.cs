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
            root = elt;

            slider = elt.Q<Slider>("custom-slider-slider");
            label = elt.Q<Label>();
            textField = elt.Q<TextField>("custom-slider-textfield");

            //Sliders binding
            slider.RegisterCallback<MouseDownEvent>((e) => { isFirstModification = true; });
            slider.RegisterValueChangedCallback(e =>
            {
                if (value != e.newValue)
                {
                    textField.SetValueWithoutNotify((e.newValue).ToString());
                    value = e.newValue;
                    OnValueChanged?.Invoke(value, isFirstModification);
                    isFirstModification = false;
                }
            });


            //Text inputs
            textField.RegisterCallback<FocusInEvent>(e => { UIManager.Instance.inputBeingModified.Add(textField); isFirstModification = true; });
            textField.RegisterCallback<FocusOutEvent>(e => { UIManager.Instance.inputBeingModified.Remove(textField); });
            textField.RegisterValueChangedCallback(e =>
            {
                if (e.newValue == "---")
                    return;

                (bool valid, float res) = InputValidator.ValidateFloat(e.newValue);
                if (valid && res != value)
                {
                    slider.SetValueWithoutNotify(res);
                    value = res;
                    slider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                    OnValueChanged?.Invoke(value, isFirstModification);
                    isFirstModification = false;
                }
            });
        }

        public CustomSliderField(VisualElement elt, float min, float max) : this(elt)
        {
            slider.lowValue = min;
            slider.highValue = max;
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
                value = -1;
                slider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.None;
                textField.SetValueWithoutNotify("---");
            }
            else
            {
                value = tmp;
                slider.Q<VisualElement>("unity-dragger").style.display = DisplayStyle.Flex;
                slider.SetValueWithoutNotify(tmp);
                textField.SetValueWithoutNotify(tmp.ToString());
            }
        }

        public void SetDisabledForMultiSelection()
        {
            root.AddToClassList("disabledForMultiSelection");

            textField.isReadOnly = true;

            slider.pickingMode = PickingMode.Ignore;
            slider.focusable = false;
            slider.Q<VisualElement>("unity-dragger-border").pickingMode = PickingMode.Ignore;
            slider.Q<VisualElement>("unity-dragger").pickingMode = PickingMode.Ignore;
            slider.Q<VisualElement>("unity-tracker").pickingMode = PickingMode.Ignore;
            slider.Q<VisualElement>("unity-dragger-border").focusable = false;
            slider.Q<VisualElement>("unity-dragger").focusable = false;
            slider.Q<VisualElement>("unity-tracker").focusable = false;
            foreach (VisualElement v in slider.Children())
            {
                v.pickingMode = PickingMode.Ignore;
                v.focusable = false;
            }
        }
    }
}