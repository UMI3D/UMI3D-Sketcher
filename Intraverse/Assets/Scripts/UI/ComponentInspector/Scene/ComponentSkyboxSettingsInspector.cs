using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentSkyboxSettingsInspector : AbstractModifierInspector
    {
        InspectorDropdownObjectField skyboxTypeInput;
        InspectorAssetField skyboxInput;
        InspectorSliderField rotationInput;

        public ComponentSkyboxSettingsInspector(string componentLabel, string type, List<AbstractComponent> components) : base(componentLabel, type, components)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        public override void BindUI()
        {
            this.inspectorUi.Q<Foldout>().value = false;

            this.skyboxTypeInput = this.inspectorUi.Q<InspectorDropdownObjectField>("skybox-type-input");
            this.skyboxTypeInput.SetEnumType(typeof(SkyboxType));
            this.skyboxTypeInput.OnValueChanged += (type, addUndo) =>
            {
                SetTypeComponentSkyboxSettingsMessage message = new() { skyboxType = (SkyboxType)type };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

            this.skyboxInput = this.inspectorUi.Q<InspectorAssetField>("skybox-input");
            this.skyboxInput.checkIfAllowedPredicate = CheckSkyboxFile;
            this.skyboxInput.OnValueChanged += (resource, addUndo) =>
            {
                SetResourceComponentSkyboxSettingsMessage message = new() { mapResourceId = (resource as ResourceItem) != null ? (resource as ResourceItem).Id : string.Empty };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

            this.rotationInput = this.inspectorUi.Q<InspectorSliderField>("rotation-field");
            this.rotationInput.OnValueChanged += (vol, addUndo) =>
            {
                SetRotationComponentSkyboxSettingsMessage message = new() { rotation = vol };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };
        }

        /// <summary>
        /// Checks if skybox texture file is allowed.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private bool CheckSkyboxFile(IDragForAssetInput item)
        {
            if (item is not ResourceItem resource)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension[..^1];
            string[] allowedExtensions = new string[] { "jpg", "png" };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension.ToLower());
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UpdateUI()
        {
            var info = this.Components[0].GetInformation() as InformationComponentSkyboxSettings;

            this.skyboxTypeInput.SetValue(info.skyboxType);
            this.rotationInput.SetValue(info.rotation);

            ResourceItem imageResource = AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
            {
                if (asset is ResourceItem item)
                    if (item.Id == info.mapResourceId)
                        return true;
                    else
                        return false;
                else
                    return false;
            }) as ResourceItem;

            this.skyboxInput.SetValueWithoutNotify(imageResource);

            if (info.skyboxType == SkyboxType.Equirectangular)
            {
                this.rotationInput.Display();
            }
            else
            {
                this.rotationInput.Hide();
            }
        }
    }
}