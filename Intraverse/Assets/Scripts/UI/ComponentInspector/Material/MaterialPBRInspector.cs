using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class MaterialPBRInspector : AbstractModifierInspector
    {
        private CustomPBRMaterialInput PBRMaterialInput;

        public MaterialPBRInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void UpdateUI()
        {
            var pbrs = new List<MaterialPBRMessage>();

            foreach (AbstractComponent component in this.Components)
            {
                if (component.GetInformation() is MaterialPBRMessage message)
                {
                    pbrs.Add(message);
                }
            }

            this.PBRMaterialInput.SetValue(pbrs);

        }

        public override void BindUI()
        {
            this.PBRMaterialInput = this.inspectorUi.Q<CustomPBRMaterialInput>();
            this.PBRMaterialInput.SetUp(this.label);

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };

            bindColor();
            bindTexture();
            bindSlider();
            bindVector();

        }

        private void bindVector()
        {

            this.PBRMaterialInput.Tilling.OnValueXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.global, type = VectorType.tilling, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.Tilling.OnValueYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.global, type = VectorType.tilling, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.Offset.OnValueXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.global, type = VectorType.offset, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.Offset.OnValueYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.global, type = VectorType.offset, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
        }

        private void bindSlider()
        {

            this.PBRMaterialInput.MetalicSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.metalic, v = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.SmoothnessSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.smoothness, v = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.NormalMapSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.normal, v = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
        }

        private void bindTexture()
        {
            this.PBRMaterialInput.MainTexture.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.main, iconId = (v as ResourceItem)?.Id ?? "" };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
            this.PBRMaterialInput.MainTexture.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.main, type = VectorType.tilling, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainTexture.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.main, type = VectorType.tilling, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainTexture.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.main, type = VectorType.offset, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainTexture.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.main, type = VectorType.offset, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.CubeMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.cube, iconId = (v as ResourceItem)?.Id ?? "" };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
            this.PBRMaterialInput.CubeMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.cube, type = VectorType.tilling, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.CubeMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.cube, type = VectorType.tilling, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.CubeMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.cube, type = VectorType.offset, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.CubeMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.cube, type = VectorType.offset, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.NormalMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.normal, iconId = (v as ResourceItem)?.Id ?? "" };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
            this.PBRMaterialInput.NormalMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.normal, type = VectorType.tilling, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.NormalMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.normal, type = VectorType.tilling, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.NormalMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.normal, type = VectorType.offset, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.NormalMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.normal, type = VectorType.offset, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.ChannelMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.channel, iconId = (v as ResourceItem)?.Id ?? "" };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
            this.PBRMaterialInput.ChannelMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.channel, type = VectorType.tilling, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.ChannelMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.channel, type = VectorType.tilling, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.ChannelMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.channel, type = VectorType.offset, x = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.ChannelMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.channel, type = VectorType.offset, y = v };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
        }

        private void bindColor()
        {
            this.PBRMaterialInput.MainColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.r, v = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.g, v = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.b, v = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainColorInput.OnAlphaChannelChanged += (alpha, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.a, v = alpha };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.MainColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetMainColorMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            this.PBRMaterialInput.EmissiveColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.r, v = red };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.g, v = green };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.b, v = blue };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnAlphaChannelChanged += (alpha, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.a, v = alpha };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetEmissiveColorMessage { color = newColor };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
        }
    }
}