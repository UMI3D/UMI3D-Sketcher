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
            this.colorField = this.inspectorUi.Q<InspectorColorField>("color-input");

            this.colorField.OnRedChannelChanged += (newColor, b) =>
            {
                var message = new SetColorRedDirectionalLightMessage { red = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnGreenChannelChanged += (newColor, b) =>
            {
                var message = new SetColorGreenDirectionalLightMessage { green = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnBlueChannelChanged += (newColor, b) =>
            {
                var message = new SetColorBlueDirectionalLightMessage { blue = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetColorDirectionalLightMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Intensity Parameter
            this.intensity = this.inspectorUi.Q<InspectorFloatField>("intensity-input");
            this.intensity.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensityDirectionalLightMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Bounce intensity parameter
            this.bounceIntensity = this.inspectorUi.Q<InspectorFloatField>("bounce-intensity-input");
            this.bounceIntensity.OnValueChanged += (value, b) =>
            {
                var message = new SetBounceIntensityDirectionalLightMessage { bounceIntensity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Shadow type
            this.shadowTypeField = this.inspectorUi.Q<InspectorDropdownObjectField>("shadow-type");
            this.shadowTypeField.SetEnumType(typeof(ShadowType));
            this.shadowTypeField.OnValueChanged += (type, addUndo) =>
            {
                var message = new SetShadowTypeDirectionalLightMessage { shadowType = (ShadowType)type };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

        }

        public override void UpdateUI()
        {
            var intensityValues = new List<float>();
            var bounceIntensityValues = new List<float>();
            var colors = new List<Color>();
            var shadowTypes = new List<object>();

            foreach (AbstractComponent component in this.Components)
            {
                var info = component.GetInformation() as InformationDirectionalLightMessage;
                intensityValues.Add(info.intensity);
                bounceIntensityValues.Add(info.bounceIntensity);
                colors.Add(info.color);
                shadowTypes.Add(info.shadowType);
            }

            this.colorField.SetValue(colors);
            this.intensity.SetValue(intensityValues);
            this.bounceIntensity.SetValue(bounceIntensityValues);
            this.shadowTypeField.SetValue(shadowTypes);
        }
    }
}