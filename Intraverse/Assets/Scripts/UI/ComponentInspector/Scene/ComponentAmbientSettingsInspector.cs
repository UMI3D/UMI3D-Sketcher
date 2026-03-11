using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentAmbientSettingsInspector : AbstractModifierInspector
    {
        private InspectorDropdownObjectField ambientTypeField;
        private InspectorSliderField intensityInput;

        private InspectorColorField skyColorInput;
        private InspectorColorField horizonColorInput;
        private InspectorColorField groundColorInput;

        public ComponentAmbientSettingsInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            this.inspectorUi.Q<Foldout>().value = false;

            this.ambientTypeField = this.inspectorUi.Q<InspectorDropdownObjectField>("ambient-type-field");
            this.ambientTypeField.SetEnumType(typeof(umi3d.common.AmbientType));
            this.ambientTypeField.RemoveOption(umi3d.common.AmbientType.Flat);
            this.ambientTypeField.OnValueChanged += (val, b) =>
            {
                var message = new SetTypeAmbientSettingsMessage { ambientType = (umi3d.common.AmbientType)val };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Sky Color
            this.skyColorInput = this.inspectorUi.Q<InspectorColorField>("sky-color-field");
            this.skyColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetSkyColorRedAmbientSettingsMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.skyColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetSkyColorGreenAmbientSettingsMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.skyColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetSkyColorBlueAmbientSettingsMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.skyColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetSkyColorAmbientSettingsMessage { skyColor = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Horizon Color
            this.horizonColorInput = this.inspectorUi.Q<InspectorColorField>("horizon-color-field");
            this.horizonColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetHorizonColorRedAmbientSettingsMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.horizonColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetHorizonColorGreenAmbientSettingsMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.horizonColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetHorizonColorBlueAmbientSettingsMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.horizonColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetHorizonColorAmbientSettingsMessage { horizonColor = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Ground Color
            this.groundColorInput = this.inspectorUi.Q<InspectorColorField>("ground-color-field");
            this.groundColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetGroundColorRedAmbientSettingsMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.groundColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetGroundColorGreenAmbientSettingsMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.groundColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetGroundColorBlueAmbientSettingsMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.groundColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetGroundColorAmbientSettingsMessage { groundColor = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Intensity
            this.intensityInput = this.inspectorUi.Q<InspectorSliderField>("intensity-field");
            this.intensityInput.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensityAmbientSettingsMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Delete Component
            /*inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };*/
        }

        public override void UpdateUI()
        {
            var skyColorInputValues = new List<Color>();
            var horizonColorInputValues = new List<Color>();
            var groundColorInputValues = new List<Color>();
            var intensityInputValues = new List<float>();
            var ambientModeValues = new List<object>();

            foreach (AbstractComponent component in this.Components)
            {
                InformationAmbientSettingsMessage message = component.GetInformation() as InformationAmbientSettingsMessage;
                skyColorInputValues.Add(message.skyColor);
                horizonColorInputValues.Add(message.horizonColor);
                groundColorInputValues.Add(message.groundColor);
                intensityInputValues.Add(message.intensity);
                ambientModeValues.Add(message.ambientType);
            }

            this.skyColorInput.SetValueWithoutNotify(skyColorInputValues);
            this.horizonColorInput.SetValueWithoutNotify(horizonColorInputValues);
            this.groundColorInput.SetValueWithoutNotify(groundColorInputValues);
            this.intensityInput.SetValueWithoutNotify(intensityInputValues);
            this.ambientTypeField.SetValueWithoutNotify(ambientModeValues);

            if ((umi3d.common.AmbientType)this.ambientTypeField.Value == umi3d.common.AmbientType.Gradient)
            {
                this.skyColorInput.Display();
                this.groundColorInput.Display();
                this.horizonColorInput.Display();
                this.intensityInput.Hide();
            }
            else
            {
                this.skyColorInput.Hide();
                this.groundColorInput.Hide();
                this.horizonColorInput.Hide();
                this.intensityInput.Display();
            }
        }
    }
}