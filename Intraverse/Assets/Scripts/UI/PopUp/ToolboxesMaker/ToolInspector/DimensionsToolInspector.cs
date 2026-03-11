using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.PopUp.ToolBoxesMaker;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ToolInspector
{
    public class DimensionsToolInspector : AbstractToolInspector
    {
        #region UI Fields

        private CustomTextField nameInput;
        private CustomAssetInput iconInput;
        private CustomDropdownMenu<MeasureUnit> unitDropdown;
        private CustomAssetInput frameOfReferenceInput;

        #endregion

        public DimensionsToolInspector(ToolHierarchyNode tool) : base(tool)
        {

        }

        protected override void BindUI()
        {
            var dimensionsInfo = toolNode.GetInformation() as InformationDimensionsTool;

            nameInput = new CustomTextField(inspectorUI.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (name, b) =>
            {
                if (dimensionsInfo.name != name)
                {
                    dimensionsInfo.name = name;
                }
            };

            iconInput = inspectorUI.Q<CustomAssetInput>();
            iconInput.SetUp("Icon", CheckIfIconAllowed);
            iconInput.OnValueChanged += resourceItem =>
            {
                if (resourceItem != null)
                    dimensionsInfo.iconId = (resourceItem as ResourceItem).Id;
            };

            unitDropdown = new CustomDropdownMenu<MeasureUnit>("Unit", inspectorUI.Q<VisualElement>("unitDropdown"));
            unitDropdown.SetValue(dimensionsInfo.unit);
            unitDropdown.OnValueChanged += (unit) =>
            {
                dimensionsInfo.unit = unit;
            };

            frameOfReferenceInput = inspectorUI.Q<VisualElement>("frameOfReference").Q<CustomAssetInput>();
            frameOfReferenceInput.SetUp("Frame of reference", CheckIfFrameIsAllowed, "Add reference from scene hierarchy");
            frameOfReferenceInput.SetValueWithoutNotify(UIManager.Instance.inspectorPanel.FindPanel(dimensionsInfo.frameOfReferenceId));
            frameOfReferenceInput.OnValueChanged += (v) =>
            {
                var panel = v as AssetGraphPanel;

                if (panel == null)
                {
                    dimensionsInfo.frameOfReferenceId = -1;
                    dimensionsInfo.frameOfReferenceProductId = -1;
                    dimensionsInfo.partName = string.Empty;
                }
                else if (panel.type == GraphPanelType.Part)
                {
                    dimensionsInfo.frameOfReferenceId = -1;
                    dimensionsInfo.frameOfReferenceProductId = (panel.GetData() as GenericPart).Product.id;
                    dimensionsInfo.partName = panel.GetName();
                }
                else
                {
                    dimensionsInfo.frameOfReferenceId = panel.Id;
                    dimensionsInfo.frameOfReferenceProductId = -1;
                    dimensionsInfo.partName = string.Empty;
                }
            };
        }

        /// <summary>
        /// Check if a referential frame is allowed.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        private bool CheckIfFrameIsAllowed(IDragForAssetInput asset)
        {
            var panel = asset as AssetGraphPanel;

            if (panel == null)
            {
                frameOfReferenceInput.DisplayErrorMessage("You can only drag an asset from the scene");
                return false;
            }
            else
            {
                return true;
            }
        }

        protected override void SetInspector()
        {
            var info = toolNode.GetInformation() as InformationDimensionsTool;

            if (info == null)
            {
                Debug.LogError("This tool " + toolNode.GetName() + " can not use this inspector : " + GetType());
                return;
            }

            nameInput.SetValue(info.name);

            if (!string.IsNullOrEmpty(info.iconId))
            {

            }
            var icon = AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
            {
                if (asset is ResourceItem item)
                    if (item.Id == info.iconId)
                        return true;
                    else
                        return false;
                else
                    return false;
            }) as ResourceItem;
            if (icon != null)
            {
                iconInput.SetValueWithoutNotify(icon);
            }
            else if (!string.IsNullOrEmpty(info.iconId))
            {
                iconInput.DisplayErrorMessage("Impossible to find " + info.iconId);
            }
        }

        public override Type GetEditionToolInformationType()
        {
            return typeof(InformationDimensionsTool);
        }

        private bool CheckIfIconAllowed(IDragForAssetInput item)
        {
            var resource = item as ResourceItem;

            if (resource == null)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension.Substring(0, fileExtension.Length - 1);
            string[] allowedExtensions = new string[] { "jpg", "png", "jpeg", "JPG", "PNG", "JPEG" };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension);
        }
    }
}