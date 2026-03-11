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
            var dimensionsInfo = this.toolNode.GetInformation() as InformationDimensionsTool;

            this.nameInput = new CustomTextField(this.inspectorUI.Q<TextField>("nameInput"));
            this.nameInput.OnValueChanged += (name, b) =>
            {
                if (dimensionsInfo.name != name)
                {
                    dimensionsInfo.name = name;
                }
            };

            this.iconInput = this.inspectorUI.Q<CustomAssetInput>();
            this.iconInput.SetUp("Icon", CheckIfIconAllowed);
            this.iconInput.OnValueChanged += resourceItem =>
            {
                if (resourceItem != null)
                    dimensionsInfo.iconId = (resourceItem as ResourceItem).Id;
            };

            this.unitDropdown = new CustomDropdownMenu<MeasureUnit>("Unit", this.inspectorUI.Q<VisualElement>("unitDropdown"));
            this.unitDropdown.SetValue(dimensionsInfo.unit);
            this.unitDropdown.OnValueChanged += (unit) =>
            {
                dimensionsInfo.unit = unit;
            };

            this.frameOfReferenceInput = this.inspectorUI.Q<VisualElement>("frameOfReference").Q<CustomAssetInput>();
            this.frameOfReferenceInput.SetUp("Frame of reference", CheckIfFrameIsAllowed, "Add reference from scene hierarchy");
            this.frameOfReferenceInput.SetValueWithoutNotify(UIManager.Instance.inspectorPanel.FindPanel(dimensionsInfo.frameOfReferenceId));
            this.frameOfReferenceInput.OnValueChanged += (v) =>
            {
                if (v is not AssetGraphPanel panel)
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
            if (asset is not AssetGraphPanel)
            {
                this.frameOfReferenceInput.DisplayErrorMessage("You can only drag an asset from the scene");
                return false;
            }
            else
            {
                return true;
            }
        }

        protected override void SetInspector()
        {
            if (this.toolNode.GetInformation() is not InformationDimensionsTool info)
            {
                Debug.LogError("This tool " + this.toolNode.GetName() + " can not use this inspector : " + GetType());
                return;
            }

            this.nameInput.SetValue(info.name);

            if (!string.IsNullOrEmpty(info.iconId))
            {

            }

            if (AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
            {
                if (asset is ResourceItem item)
                    if (item.Id == info.iconId)
                        return true;
                    else
                        return false;
                else
                    return false;
            }) is ResourceItem icon)
            {
                this.iconInput.SetValueWithoutNotify(icon);
            }
            else if (!string.IsNullOrEmpty(info.iconId))
            {
                this.iconInput.DisplayErrorMessage("Impossible to find " + info.iconId);
            }
        }

        public override Type GetEditionToolInformationType()
        {
            return typeof(InformationDimensionsTool);
        }

        private bool CheckIfIconAllowed(IDragForAssetInput item)
        {
            if (item is not ResourceItem resource)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension[..^1];
            string[] allowedExtensions = new string[] { "jpg", "png", "jpeg", "JPG", "PNG", "JPEG" };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension);
        }
    }
}