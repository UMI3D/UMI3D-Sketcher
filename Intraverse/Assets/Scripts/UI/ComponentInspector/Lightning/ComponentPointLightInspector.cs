using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using umi3d.common;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentPointLightInspector : AbstractModifierInspector
    {
        private CustomFloatField intensity;
        private CustomFloatField rangeField;
        private CustomColorField colorField;
        private CustomDropdownMenu<ShadowType> shadowTypeField;

        public ComponentPointLightInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            //Color parameter
            this.colorField = new CustomColorField(this.inspectorUi.Q<VisualElement>("colorInput"));

            this.colorField.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetColorRedPointLightMessage { red = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetColorGreenPointLightMessage { green = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetColorBluePointLightMessage { blue = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.colorField.OnValueChanged += (newColor, b) =>
            {
                var message = new SetColorPointLightMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Intensity Parameter
            this.intensity = new CustomFloatField(this.inspectorUi.Q<TextField>("intensityInput"));
            this.intensity.OnValueChanged += (value, b) =>
            {
                var message = new SetIntensityPointLightMessage { intensity = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Range parameter
            this.rangeField = new CustomFloatField(this.inspectorUi.Q<TextField>("rangeInput"));
            this.rangeField.OnValueChanged += (value, b) =>
            {
                var message = new SetRangePointLightMessage { range = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Shadow type
            this.shadowTypeField = new CustomDropdownMenu<ShadowType>("Shadow Type", this.inspectorUi.Q<VisualElement>("shadowType"));

            this.shadowTypeField.OnValueChanged += (type) =>
            {
                var message = new SetShadowTypePointLightMessage { shadowType = type };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
        }

        public override void UpdateUI()
        {
            var intensityValues = new List<float>();
            var rangeValues = new List<float>();
            var colors = new List<Gfi.Utils.Json.SerializableColor>();
            var shadowTypes = new List<ShadowType>();

            foreach (AbstractComponent component in this.Components)
            {
                var info = component.GetInformation() as InformationPointLightMessage;
                intensityValues.Add(info.intensity);
                rangeValues.Add(info.range);
                colors.Add(info.color);
                shadowTypes.Add(info.shadowType);
            }

            this.colorField.SetValue(colors);
            this.intensity.SetValue(intensityValues);
            this.rangeField.SetValue(rangeValues);
            this.shadowTypeField.SetValues(shadowTypes);
        }
    }
}