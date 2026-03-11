using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using UnityEngine;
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

            skyboxTypeInput = this.inspectorUi.Q<InspectorDropdownObjectField>("skybox-type-input");
            skyboxTypeInput.SetEnumType(typeof(SkyboxType));
            skyboxTypeInput.OnValueChanged += (type, addUndo) =>
            {
                SetTypeComponentSkyboxSettingsMessage message = new SetTypeComponentSkyboxSettingsMessage { skyboxType = (SkyboxType) type};
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            skyboxInput = this.inspectorUi.Q<InspectorAssetField>("skybox-input");
            skyboxInput.checkIfAllowedPredicate = CheckSkyboxFile;
            skyboxInput.OnValueChanged += (resource, addUndo) =>
            {
                SetResourceComponentSkyboxSettingsMessage message = new SetResourceComponentSkyboxSettingsMessage { mapResourceId = (resource as ResourceItem) != null ? (resource as ResourceItem).Id : string.Empty };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            rotationInput = inspectorUi.Q<InspectorSliderField>("rotation-field");
            rotationInput.OnValueChanged += (vol, addUndo) =>
            {
                SetRotationComponentSkyboxSettingsMessage message = new SetRotationComponentSkyboxSettingsMessage { rotation = vol };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };
        }

        /// <summary>
        /// Checks if skybox texture file is allowed.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private bool CheckSkyboxFile(IDragForAssetInput item)
        {
            var resource = item as ResourceItem;

            if (resource == null)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension.Substring(0, fileExtension.Length - 1);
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
            var info = Components[0].GetInformation() as InformationComponentSkyboxSettings;

            skyboxTypeInput.SetValue(info.skyboxType);
            rotationInput.SetValue(info.rotation);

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

            skyboxInput.SetValueWithoutNotify(imageResource);

            if(info.skyboxType == SkyboxType.Equirectangular)
            {
                rotationInput.Display();
            } else
            {
                rotationInput.Hide();
            }
        }
    }
}