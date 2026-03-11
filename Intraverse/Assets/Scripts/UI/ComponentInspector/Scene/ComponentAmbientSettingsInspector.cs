using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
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

            ambientTypeField = this.inspectorUi.Q<InspectorDropdownObjectField>("ambient-type-field");
            ambientTypeField.SetEnumType(typeof(umi3d.common.AmbientType));
            ambientTypeField.RemoveOption(umi3d.common.AmbientType.Flat);
            ambientTypeField.OnValueChanged += (val, b) =>
            {
                var message = new SetTypeAmbientSettingsMessage { ambientType = (umi3d.common.AmbientType) val };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Sky Color
            skyColorInput = inspectorUi.Q<InspectorColorField>("sky-color-field");
            skyColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetSkyColorRedAmbientSettingsMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            skyColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetSkyColorGreenAmbientSettingsMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            skyColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetSkyColorBlueAmbientSettingsMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            skyColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetSkyColorAmbientSettingsMessage { skyColor = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Horizon Color
            horizonColorInput = inspectorUi.Q<InspectorColorField>("horizon-color-field");
            horizonColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetHorizonColorRedAmbientSettingsMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            horizonColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetHorizonColorGreenAmbientSettingsMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            horizonColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetHorizonColorBlueAmbientSettingsMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            horizonColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetHorizonColorAmbientSettingsMessage { horizonColor = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Ground Color
            groundColorInput = inspectorUi.Q<InspectorColorField>("ground-color-field");
            groundColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetGroundColorRedAmbientSettingsMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            groundColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetGroundColorGreenAmbientSettingsMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            groundColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetGroundColorBlueAmbientSettingsMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            groundColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetGroundColorAmbientSettingsMessage { groundColor = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Intensity
            intensityInput = inspectorUi.Q<InspectorSliderField>("intensity-field");
            intensityInput.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensityAmbientSettingsMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Delete Component
            /*inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };*/
        }

        public override void UpdateUI()
        {
            InformationAmbientSettingsMessage message = null;

            var skyColorInputValues = new List<Color>();
            var horizonColorInputValues = new List<Color>();
            var groundColorInputValues = new List<Color>();
            var intensityInputValues = new List<float>();
            var ambientModeValues = new List<object>();

            foreach (AbstractComponent component in Components)
            {
                message = component.GetInformation() as InformationAmbientSettingsMessage;

                skyColorInputValues.Add(message.skyColor);
                horizonColorInputValues.Add(message.horizonColor);
                groundColorInputValues.Add(message.groundColor);
                intensityInputValues.Add(message.intensity);
                ambientModeValues.Add(message.ambientType);
            }

            skyColorInput.SetValueWithoutNotify(skyColorInputValues);
            horizonColorInput.SetValueWithoutNotify(horizonColorInputValues);
            groundColorInput.SetValueWithoutNotify(groundColorInputValues);
            intensityInput.SetValueWithoutNotify(intensityInputValues);
            ambientTypeField.SetValueWithoutNotify(ambientModeValues);

            if ((umi3d.common.AmbientType)ambientTypeField.Value == umi3d.common.AmbientType.Gradient)
            {
                skyColorInput.Display();
                groundColorInput.Display();
                horizonColorInput.Display();
                intensityInput.Hide();
            }
            else
            {
                skyColorInput.Hide();
                groundColorInput.Hide();
                horizonColorInput.Hide();
                intensityInput.Display();
            }
        }
    }
}