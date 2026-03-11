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
            var annotationsInfo = toolNode.GetInformation() as InformationAnnotationsTool;

            nameInput = new CustomTextField(inspectorUI.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (name, b) =>
            {
                if (annotationsInfo.name != name)
                {
                    annotationsInfo.name = name;
                }
            };

            iconInput = inspectorUI.Q<CustomAssetInput>();
            iconInput.SetUp("Icon", CheckIfIconAllowed);
            iconInput.OnValueChanged += resourceItem =>
            {
                if (resourceItem != null)
                    annotationsInfo.iconId = (resourceItem as ResourceItem).Id;
            };
        }

        protected override void SetInspector()
        {
            var info = toolNode.GetInformation() as InformationAnnotationsTool;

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
            return typeof(InformationAnnotationsTool);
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