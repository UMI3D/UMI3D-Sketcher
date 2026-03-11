using DigitalTwinMaker.Assets;
using DigitalTwinMaker.MaterialAsset;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// This class represents a custom VisualElement which can be used as an input to set 2D or 3D asset.
    /// </summary>
    public class CustomPBRMaterialInput : VisualElement
    {
        // UxmlFactory and UxmlTraits allow UIBuilder to use CardElement as a building block
        public new class UxmlFactory : UxmlFactory<CustomPBRMaterialInput, UxmlTraits> { }
        public new class UxmlTraits : VisualElement.UxmlTraits { }

        public InspectorColorField MainColorInput;
        public InspectorColorField EmissiveColorInput;
        public CustomTextureInput MainTexture;
        public CustomTextureInput CubeMap;
        public CustomTextureInput NormalMap;
        public CustomTextureInput ChannelMap;
        public InspectorSliderField MetalicSlider;
        public InspectorSliderField SmoothnessSlider;
        public InspectorSliderField NormalMapSlider;

        public InspectorVector2Field Tilling;
        public InspectorVector2Field Offset;

        public void SetUp(string label)
        {
            //inspectorUi.Q<VisualElement>("materialIcon")
            //    .style.backgroundImage = new StyleBackground(ComponentInspectorManager.Instance.FindComponentsUI(type).componentIcon);
            this.Q<Label>("materialName").text = label;

            BindColor();
            BindTexture();
            BindSlider();
            BindVector();

            HideUnusedFeatures();
        }

        /// <summary>
        /// Modify this method if you wish to use the features
        /// </summary>
        private void HideUnusedFeatures()
        {
            this.MainTexture.style.display = DisplayStyle.None;
            this.CubeMap.style.display = DisplayStyle.None;
            this.NormalMap.style.display = DisplayStyle.None;
            this.ChannelMap.style.display = DisplayStyle.None;
            this.MetalicSlider.style.display = DisplayStyle.None;
            this.SmoothnessSlider.style.display = DisplayStyle.None;
            this.NormalMapSlider.style.display = DisplayStyle.None;
            this.Tilling.style.display = DisplayStyle.None;
            this.Offset.style.display = DisplayStyle.None;
            this.Q<VisualElement>("materialIcon").style.display = DisplayStyle.None;
        }

        private void BindVector()
        {
            this.Tilling = this.Q<InspectorVector2Field>("mainTilling");

            this.Offset = this.Q<InspectorVector2Field>("mainOffset");
        }

        private void BindSlider()
        {
            this.MetalicSlider = this.Q<InspectorSliderField>("metallicSlider"); //,0,1

            this.SmoothnessSlider = this.Q<InspectorSliderField>("smoothnessSlider"); //,0,1

            this.NormalMapSlider = this.Q<InspectorSliderField>("normalMapSlider"); //,0,1
        }

        private void BindTexture()
        {
            this.MainTexture = this.Q<VisualElement>("mainTextureInput").Q<CustomTextureInput>();
            this.MainTexture.SetUp("Main Texture", CheckIfFrameIsAllowed, "Texture");

            this.CubeMap = this.Q<VisualElement>("cubeMapInput").Q<CustomTextureInput>();
            this.CubeMap.SetUp("Cube Map", CheckIfFrameIsAllowed, "Texture");

            this.NormalMap = this.Q<VisualElement>("normalMapInput").Q<CustomTextureInput>();
            this.NormalMap.SetUp("Normal Map", CheckIfFrameIsAllowed, "Texture");

            this.ChannelMap = this.Q<VisualElement>("channelMapInput").Q<CustomTextureInput>();
            this.ChannelMap.SetUp("Channel Map", CheckIfFrameIsAllowed, "Texture");
        }

        private void BindColor()
        {
            this.MainColorInput = this.Q<InspectorColorField>("mainColorInput");

            this.EmissiveColorInput = this.Q<InspectorColorField>("emissiveColorInput");
        }

        /// <summary>
        /// Check if a referential frame is allowed.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        private bool CheckIfFrameIsAllowed(IDragForAssetInput asset)
        {
            if (asset is not ResourceItem resource)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension[..^1];
            string[] allowedExtensions = new string[] { "jpg", "jpeg", "png" };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension.ToLower());
        }

        /// <summary>
        /// Sets <see cref="Value"/>.
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(List<MaterialPBRMessage> materials)
        {
            var mainId = new List<ResourceItem>();
            var cubeId = new List<ResourceItem>();
            var normalId = new List<ResourceItem>();
            var channelId = new List<ResourceItem>();
            var metalic = new List<float>();
            var normal = new List<float>();
            var smoothness = new List<float>();
            var mainTilling = new List<Vector2>();
            var cubeTilling = new List<Vector2>();
            var normalTilling = new List<Vector2>();
            var channelTilling = new List<Vector2>();
            var globalTilling = new List<Vector2>();
            var mainOffset = new List<Vector2>();
            var cubeOffset = new List<Vector2>();
            var normalOffset = new List<Vector2>();
            var channelOffset = new List<Vector2>();
            var globalOffset = new List<Vector2>();
            var mainColor = new List<Color>();
            var emissiveColor = new List<Color>();

            foreach (MaterialPBRMessage message in materials)
            {

                mainId.Add(FindResource(message.mainId));
                cubeId.Add(FindResource(message.cubeId));
                normalId.Add(FindResource(message.normalId));
                channelId.Add(FindResource(message.channelId));

                metalic.Add(message.metalic);
                normal.Add(message.normal);
                smoothness.Add(message.smoothness);

                mainTilling.Add(message.mainTilling);
                cubeTilling.Add(message.cubeTilling);
                normalTilling.Add(message.normalTilling);
                channelTilling.Add(message.channelTilling);
                globalTilling.Add(message.globalTilling);

                mainOffset.Add(message.mainOffset);
                cubeOffset.Add(message.cubeOffset);
                normalOffset.Add(message.normalOffset);
                channelOffset.Add(message.channelOffset);
                globalOffset.Add(message.globalOffset);

                mainColor.Add(message.mainColor);
                emissiveColor.Add(message.emissiveColor);
            }

            this.MainTexture.SetValueWithoutNotify(mainId.FirstOrDefault());
            this.CubeMap.SetValueWithoutNotify(cubeId.FirstOrDefault());
            this.NormalMap.SetValueWithoutNotify(normalId.FirstOrDefault());
            this.ChannelMap.SetValueWithoutNotify(channelId.FirstOrDefault());

            this.MetalicSlider.SetValue(metalic);
            this.NormalMapSlider.SetValue(normal);
            this.SmoothnessSlider.SetValue(smoothness);

            this.MainTexture.Tilling.SetValue(mainTilling);
            this.MainTexture.Offset.SetValue(mainOffset);
            this.CubeMap.Tilling.SetValue(cubeTilling);
            this.CubeMap.Offset.SetValue(cubeOffset);
            this.NormalMap.Tilling.SetValue(normalTilling);
            this.NormalMap.Offset.SetValue(normalOffset);
            this.ChannelMap.Tilling.SetValue(channelTilling);
            this.ChannelMap.Offset.SetValue(channelOffset);

            this.Tilling.SetValue(globalTilling);
            this.Offset.SetValue(globalOffset);

            this.MainColorInput.SetValue(mainColor);
            this.EmissiveColorInput.SetValue(emissiveColor);
        }

        private ResourceItem FindResource(string id)
        {
            return AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
            {
                if (asset is ResourceItem item)
                    if (item.Id == id)
                        return true;
                    else
                        return false;
                else
                    return false;
            }) as ResourceItem;
        }
    }
}
