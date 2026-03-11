using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using umi3d.common;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentSpotLightInspector : AbstractModifierInspector
    {
        private CustomFloatField intensity;
        private CustomFloatField rangeField;
        private CustomFloatField spotAngleField;
        private CustomColorField colorField;
        private CustomDropdownMenu<ShadowType> shadowTypeField;

        public ComponentSpotLightInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            //Color parameter
            colorField = new CustomColorField(inspectorUi.Q<VisualElement>("colorInput"));

            colorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetColorRedSpotLightMessage { red = red };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            colorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetColorGreenSpotLightMessage { green = green };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            colorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetColorBlueSpotLightMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            colorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetColorSpotLightMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Intensity Parameter
            intensity = new CustomFloatField(inspectorUi.Q<TextField>("intensityInput"));
            intensity.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensitySpotLightMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Range parameter
            rangeField = new CustomFloatField(inspectorUi.Q<TextField>("rangeInput"));
            rangeField.OnValueChanged += (value, b) =>
            {
                var message = new SetRangeSpotLightMessage { range = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Range parameter
            spotAngleField = new CustomFloatField(inspectorUi.Q<TextField>("spotAngleInput"));
            spotAngleField.OnValueChanged += (value, b) =>
            {
                var message = new SetSpotAngleSpotLightMessage { spotAngle = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Shadow type
            shadowTypeField = new CustomDropdownMenu<ShadowType>("Shadow Type", inspectorUi.Q<VisualElement>("shadowType"));

            shadowTypeField.OnValueChanged += (type) =>
            {
                var message = new SetShadowTypeSpotLightMessage { shadowType = type };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };
        }

        public override void UpdateUI()
        {
            var intensityValues = new List<float>();
            var rangeValues = new List<float>();
            var spotAngles = new List<float>();
            var colors = new List<Gfi.Utils.Json.SerializableColor>();
            var shadowTypes = new List<ShadowType>();

            foreach (AbstractComponent component in Components)
            {
                var info = component.GetInformation() as InformationSpotLightMessage;
                intensityValues.Add(info.intensity);
                rangeValues.Add(info.range);
                colors.Add(info.color);
                shadowTypes.Add(info.shadowType);
                spotAngles.Add(info.spotAngle);
            }

            colorField.SetValue(colors);
            intensity.SetValue(intensityValues);
            rangeField.SetValue(rangeValues);
            shadowTypeField.SetValues(shadowTypes);
            spotAngleField.SetValue(spotAngles);
        }
    }
}