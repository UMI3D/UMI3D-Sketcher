using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.PopUp.ToolBoxesMaker;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ToolInspector
{
    public class AnnotationsToolInspector : AbstractToolInspector
    {
        #region UI Fields

        private CustomTextField nameInput;
        private CustomAssetInput iconInput;

        #endregion

        public AnnotationsToolInspector(ToolHierarchyNode tool) : base(tool)
        {

        }

        protected override void BindUI()
        {
            var annotationsInfo = this.toolNode.GetInformation() as InformationAnnotationsTool;

            this.nameInput = new CustomTextField(this.inspectorUI.Q<TextField>("nameInput"));
            this.nameInput.OnValueChanged += (name, b) =>
            {
                if (annotationsInfo.name != name)
                {
                    annotationsInfo.name = name;
                }
            };

            this.iconInput = this.inspectorUI.Q<CustomAssetInput>();
            this.iconInput.SetUp("Icon", CheckIfIconAllowed);
            this.iconInput.OnValueChanged += resourceItem =>
            {
                if (resourceItem != null)
                    annotationsInfo.iconId = (resourceItem as ResourceItem).Id;
            };
        }

        protected override void SetInspector()
        {
            if (this.toolNode.GetInformation() is not InformationAnnotationsTool info)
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
            return typeof(InformationAnnotationsTool);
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