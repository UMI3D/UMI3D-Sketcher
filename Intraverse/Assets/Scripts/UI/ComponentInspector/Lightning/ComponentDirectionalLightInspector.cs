using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using umi3d.common;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentDirectionalLightInspector : AbstractModifierInspector
    {
        private InspectorFloatField intensity;
        private InspectorFloatField bounceIntensity;
        private InspectorColorField colorField;
        private InspectorDropdownObjectField shadowTypeField;

        public ComponentDirectionalLightInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Color parameter
            colorField =inspectorUi.Q<InspectorColorField>("color-input");

            colorField.OnRedChannelChanged += (newColor, b) =>
            {
                var message = new SetColorRedDirectionalLightMessage { red = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            colorField.OnGreenChannelChanged += (newColor, b) =>
            {
                var message = new SetColorGreenDirectionalLightMessage { green = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            colorField.OnBlueChannelChanged += (newColor, b) =>
            {
                var message = new SetColorBlueDirectionalLightMessage { blue = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            colorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetColorDirectionalLightMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Intensity Parameter
            intensity = inspectorUi.Q<InspectorFloatField>("intensity-input");
            intensity.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensityDirectionalLightMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Bounce intensity parameter
            bounceIntensity = inspectorUi.Q<InspectorFloatField>("bounce-intensity-input");
            bounceIntensity.OnValueChanged += (value, b) =>
            {
                var message = new SetBounceIntensityDirectionalLightMessage { bounceIntensity = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Shadow type
            shadowTypeField = inspectorUi.Q<InspectorDropdownObjectField>("shadow-type");
            shadowTypeField.SetEnumType(typeof(ShadowType));
            shadowTypeField.OnValueChanged += (type, addUndo) =>
            {
                var message = new SetShadowTypeDirectionalLightMessage { shadowType = (ShadowType) type };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

        }

        public override void UpdateUI()
        {
            var intensityValues = new List<float>();
            var bounceIntensityValues = new List<float>();
            var colors = new List<Color>();
            var shadowTypes = new List<object>();

            foreach (AbstractComponent component in Components)
            {
                var info = component.GetInformation() as InformationDirectionalLightMessage;
                intensityValues.Add(info.intensity);
                bounceIntensityValues.Add(info.bounceIntensity);
                colors.Add(info.color);
                shadowTypes.Add(info.shadowType);
            }

            colorField.SetValue(colors);
            intensity.SetValue(intensityValues);
            bounceIntensity.SetValue(bounceIntensityValues);
            shadowTypeField.SetValue(shadowTypes);
        }
    }
}