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
            this.colorField = new CustomColorField(this.inspectorUi.Q<VisualElement>("colorInput"));

            this.colorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetColorRedSpotLightMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetColorGreenSpotLightMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetColorBlueSpotLightMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetColorSpotLightMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Intensity Parameter
            this.intensity = new CustomFloatField(this.inspectorUi.Q<TextField>("intensityInput"));
            this.intensity.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensitySpotLightMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Range parameter
            this.rangeField = new CustomFloatField(this.inspectorUi.Q<TextField>("rangeInput"));
            this.rangeField.OnValueChanged += (value, b) =>
            {
                var message = new SetRangeSpotLightMessage { range = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Range parameter
            this.spotAngleField = new CustomFloatField(this.inspectorUi.Q<TextField>("spotAngleInput"));
            this.spotAngleField.OnValueChanged += (value, b) =>
            {
                var message = new SetSpotAngleSpotLightMessage { spotAngle = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Shadow type
            this.shadowTypeField = new CustomDropdownMenu<ShadowType>("Shadow Type", this.inspectorUi.Q<VisualElement>("shadowType"));

            this.shadowTypeField.OnValueChanged += (type) =>
            {
                var message = new SetShadowTypeSpotLightMessage { shadowType = type };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
        }

        public override void UpdateUI()
        {
            var intensityValues = new List<float>();
            var rangeValues = new List<float>();
            var spotAngles = new List<float>();
            var colors = new List<Gfi.Utils.Json.SerializableColor>();
            var shadowTypes = new List<ShadowType>();

            foreach (AbstractComponent component in this.Components)
            {
                var info = component.GetInformation() as InformationSpotLightMessage;
                intensityValues.Add(info.intensity);
                rangeValues.Add(info.range);
                colors.Add(info.color);
                shadowTypes.Add(info.shadowType);
                spotAngles.Add(info.spotAngle);
            }

            this.colorField.SetValue(colors);
            this.intensity.SetValue(intensityValues);
            this.rangeField.SetValue(rangeValues);
            this.shadowTypeField.SetValues(shadowTypes);
            this.spotAngleField.SetValue(spotAngles);
        }
    }
}