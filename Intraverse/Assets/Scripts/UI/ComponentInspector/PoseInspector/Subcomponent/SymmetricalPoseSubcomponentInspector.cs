using DigitalTwinMaker.Assets;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using inetum.unityUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.pose;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace Dreamtime.Pose
{
    public class SymmetricalPoseSubcomponentInspector : PoseSubcomponentInspector
    {
        public VisualElement SymmetryContainer;
        public InspectorToggleField UseSymmetricalPoseToggle;

        public VisualElement SymmetryParametersContainer;
        public InspectorToggleField CreateSymmetricalPoseAutomaticallyToggle;

        public VisualElement SymmetricalPoseContainer;
        public InspectorAssetField SymmetricalPoseAssetField;

        public SymmetricalPoseSubcomponentInspector(AbstractModifierInspector parentInspector, string iD) : base(parentInspector, iD)
        {
        }

        public override void BindUI(VisualElement subComponentContainer)
        {
            base.BindUI(subComponentContainer);

            SymmetryContainer = subComponentContainer.Q<VisualElement>("c_symmetry");
            Assert.IsNotNull(SymmetryContainer);

            UseSymmetricalPoseToggle = subComponentContainer.Q<InspectorToggleField>("t_use_symmetrical_pose");
            UseSymmetricalPoseToggle.OnValueChanged += OnUseSymmetricalPoseChanged;

            SymmetryParametersContainer = subComponentContainer.Q<VisualElement>("c_symmetry_parameters");

            CreateSymmetricalPoseAutomaticallyToggle = subComponentContainer.Q<InspectorToggleField>("t_create_symmetrical_pose_auto");
            CreateSymmetricalPoseAutomaticallyToggle.OnValueChanged += OnCreateSymmetricalPoseAutomaticallyChanged;

            SymmetricalPoseContainer = subComponentContainer.Q<VisualElement>("symmetrical_pose_container");
            SymmetricalPoseAssetField = subComponentContainer.Q<InspectorAssetField>("symmetrical_pose_asset_field");
            SymmetricalPoseAssetField.checkIfAllowedPredicate = IsItemAPose;
            SymmetricalPoseAssetField.OnValueChanged += OnSymmetricalPoseAssetChanged;
        }

        public void OnUseSymmetricalPoseChanged(bool newValue, bool firstModification)
        {
            SymmetricalPoseSubcomponentMessage.SetUseSymmetricalPoseMessage message = new() { ID = ID, UseSymmetricalPose = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        public void OnCreateSymmetricalPoseAutomaticallyChanged(bool newValue, bool firstModification)
        {
            SymmetricalPoseSubcomponentMessage.SetCreateSymmetricalPoseAutomaticallyMessage message = new() { ID = ID, CreateSymmetricalPoseAutomatically = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        public void OnSymmetricalPoseAssetChanged(IDragForAssetInput assetInput, bool firstModification)
        {
            if (assetInput is not (ResourcePoseItem or AssetPoseItem))
                return;

            string assetName = ((AbstractAssetItem)assetInput).AssetName;

            SymmetricalPoseSubcomponentMessage.SetSymmetricalPoseAssetMessage message = new() { ID = ID, SymmetricalPoseAssetName = assetName };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> _, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            base.UpdateUI(_, subcomponents);

            var poseModeSubcomponents = subcomponents.Cast<SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage>();

            UseSymmetricalPoseToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.UseSymmetricalPose));

            CreateSymmetricalPoseAutomaticallyToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.CreateSymmetricalPoseAutomatically));

            if (poseModeSubcomponents.Any(x => !x.UseSymmetricalPose))
                SymmetricalPoseContainer?.Hide();
            else
                SymmetricalPoseContainer?.Display();

            SymmetricalPoseAssetField.SetValueWithoutNotify(poseModeSubcomponents.Select(m => AssetsPanel.Instance.FindAssetItemByName(m.SymmetricalPoseAssetName)));
        }
    }
}
