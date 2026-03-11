using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.PopUp.ToolBoxesMaker;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ToolInspector
{
    public class GrabToolInspector : AbstractToolInspector
    {
        #region UI Fields

        private CustomTextField nameInput;
        private CustomAssetInput iconInput;
        private readonly CustomToggleField isEquippableInput;

        //CustomToggleField holdInput;
        private readonly CustomDropdownMenu<string> anchorDropdown;
        private readonly CustomVector3Field offsetPositionInput;
        private readonly CustomVector3Field offsetRotationInput;
        private readonly CustomVector3Field offsetScaleInput;
        private readonly CustomToggleField hasGhostInput;
        private readonly CustomColorField assetGhostColor;
        private readonly CustomDropdownMenu<string> realeaseModeDropdown;
        private readonly CustomDropdownMenu<string> constraintsReferentialDropdown;
        private readonly CustomAxis3Input allowedAxisInput;

        #endregion

        public GrabToolInspector(ToolHierarchyNode tool) : base(tool)
        {

        }

        protected override void BindUI()
        {
            var grabInfo = toolNode.GetInformation() as InformationGrabTool;

            nameInput = new CustomTextField(inspectorUI.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (name, b) =>
            {
                if (grabInfo.name != name)
                {
                    grabInfo.name = name;
                }
            };

            iconInput = inspectorUI.Q<CustomAssetInput>();
            iconInput.SetUp("Icon", CheckIfIconAllowed);
            iconInput.OnValueChanged += resourceItem =>
            {
                if (resourceItem != null)
                    grabInfo.iconId = (resourceItem as ResourceItem).Id;
            };

            /*
            Foldout equippableFoldout = inspectorUI.Q<Foldout>("equippableFoldout");
            Toggle equippableToggle = inspectorUI.Q<Toggle>("isEquippableInput");
            isEquippableInput = new CustomToggleField(equippableToggle);
            isEquippableInput.OnValueChanged += val =>
            {
                if (grabInfo.isEquippable != val)
                {
                    grabInfo.isEquippable = val;
                    inspectorUI.Q<Toggle>("holdInput").style.display = val ? DisplayStyle.None : DisplayStyle.Flex;
                    inspectorUI.Q<VisualElement>("anchorDropdown").style.display = val ? DisplayStyle.Flex : DisplayStyle.None;
                }
            };
            equippableToggle.style.display = DisplayStyle.None;
            equippableFoldout.AddToHeader(equippableToggle);

            holdInput = new CustomToggleField(inspectorUI.Q<Toggle>("holdInput"));
            holdInput.OnValueChanged += val =>
            {
                if (grabInfo.isHold != val)
                {
                    grabInfo.isHold = val;
                }
            };

            anchorDropdown = new CustomDropdownMenu<string>("Anchor", inspectorUI.Q<VisualElement>("anchorDropdown"));
            anchorDropdown.AddChoices("Head", "Torse", "Feet");
            anchorDropdown.OnValueChanged += choice =>
            {
                if (grabInfo.anchor != choice)
                {
                    grabInfo.anchor = choice;
                }
            };
            inspectorUI.Q<VisualElement>("anchorDropdown").style.display = DisplayStyle.None;

            Foldout offsetFoldout = inspectorUI.Q<Foldout>("offsetFoldout");
            offsetFoldout.style.display = DisplayStyle.None;
            offsetPositionInput = new CustomVector3Field("Position", inspectorUI.Q<VisualElement>("offsetPositionInput"), -1, false, false);
            offsetPositionInput.OnValueChanged += v =>
            {
                if (grabInfo.positionOffset != v)
                {
                    grabInfo.positionOffset = v;
                }
            };
            inspectorUI.Q<VisualElement>("offsetPositionInput").style.display = DisplayStyle.None;

            offsetRotationInput = new CustomVector3Field("Rotation", inspectorUI.Q<VisualElement>("offsetRotationInput"), -1, false, false);
            offsetRotationInput.OnValueChanged += v =>
            {
                if (grabInfo.rotationOffset != v)
                {
                    grabInfo.rotationOffset = v;
                }
            };
            inspectorUI.Q<VisualElement>("offsetRotationInput").style.display = DisplayStyle.None;

            offsetScaleInput = new CustomVector3Field("Scale", inspectorUI.Q<VisualElement>("offsetScaleInput"), -1, false, false);
            offsetScaleInput.OnValueChanged += v =>
            {
                if (grabInfo.scaleOffset != v)
                {
                    grabInfo.scaleOffset = v;
                }
            };
            inspectorUI.Q<VisualElement>("offsetScaleInput").style.display = DisplayStyle.None;

            Foldout ghostFoldout = inspectorUI.Q<Foldout>("ghostFoldout");
            ghostFoldout.style.display = DisplayStyle.None;
            Toggle hasGhostToggle = inspectorUI.Q<Toggle>("hasGhostInput");
            hasGhostInput = new CustomToggleField(hasGhostToggle);
            hasGhostInput.OnValueChanged += val =>
            {
                if (grabInfo.hasGhost != val)
                {
                    grabInfo.hasGhost = val;
                }
            };
            ghostFoldout.AddToHeader(hasGhostToggle);

            assetGhostColor = new CustomColorField(inspectorUI.Q<VisualElement>("assetGhostColor"));
            assetGhostColor.OnValueChanged += c => { if (grabInfo.ghostColor != c) { grabInfo.ghostColor = c; } };

            realeaseModeDropdown = new CustomDropdownMenu<string>("Release mode", inspectorUI.Q<VisualElement>("realeaseModeDropdown"), true);
            realeaseModeDropdown.AddChoices("Ghost place", "Gravity", "No Gravity");
            realeaseModeDropdown.OnValueChanged += (choice) => { if (grabInfo.releaseMode != choice) { grabInfo.releaseMode = choice; } };
            inspectorUI.Q<VisualElement>("realeaseModeDropdown").style.display = DisplayStyle.None;

            allowedAxisInput = inspectorUI.Q<CustomAxis3Input>();
            allowedAxisInput.SetUp("Allowed axis");
            allowedAxisInput.OnValueChanged += v =>
            {
                grabInfo.xConstraintAllowed = v.x == 1;
                grabInfo.yConstraintAllowed = v.y == 1;
                grabInfo.zConstraintAllowed = v.z == 1;
            };

            Foldout constraintsFoldout = inspectorUI.Q<Foldout>("constraintsFoldout");
            constraintsFoldout.style.display = DisplayStyle.None;
            constraintsReferentialDropdown = new CustomDropdownMenu<string>("Referential", inspectorUI.Q<VisualElement>("constraintsReferentialDropdown"), true);
            constraintsReferentialDropdown.AddChoices("Player", "Parent", "World", "Custom");
            constraintsReferentialDropdown.OnValueChanged += (choice) => { if (grabInfo.constraintReferential != choice) { grabInfo.constraintReferential = choice; } };
            inspectorUI.Q<VisualElement>("constraintsReferentialDropdown").style.display = DisplayStyle.None;
            */
        }

        protected override void SetInspector()
        {
            var info = toolNode.GetInformation() as InformationGrabTool;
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

            /*isEquippableInput.SetValue(info.isEquippable);
            anchorDropdown.SetValue(info.anchor);
            holdInput.SetValue(info.isHold);
            offsetPositionInput.SetValue(new List<Vector3> { info.positionOffset });
            offsetRotationInput.SetValue(new List<Vector3> { info.rotationOffset });
            offsetScaleInput.SetValue(new List<Vector3> { info.scaleOffset });
            hasGhostInput.SetValue(info.hasGhost);
            assetGhostColor.SetValue(info.ghostColor);
            realeaseModeDropdown.SetValue(info.releaseMode);
            allowedAxisInput.SetValue(new Vector3(info.xConstraintAllowed ? 1 : 0, info.yConstraintAllowed ? 1 : 0, info.zConstraintAllowed ? 1 : 0));
            constraintsReferentialDropdown.SetValue(info.constraintReferential);*/
        }

        public override Type GetEditionToolInformationType()
        {
            return typeof(InformationGrabTool);
        }

        private bool CheckIfIconAllowed(IDragForAssetInput item)
        {
            var resource = item as ResourceItem;

            if (resource == null)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();
            if (fileExtension.Last() == '/') fileExtension = fileExtension.Substring(0, fileExtension.Length - 1);
            string[] allowedExtensions = new string[] { "jpg", "png", "jpeg", "JPG", "PNG", "JPEG", };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension);
        }
    }
}