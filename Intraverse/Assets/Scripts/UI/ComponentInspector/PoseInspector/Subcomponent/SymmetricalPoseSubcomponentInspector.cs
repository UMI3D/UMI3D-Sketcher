using DigitalTwinMaker.Assets;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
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

            this.SymmetryContainer = subComponentContainer.Q<VisualElement>("c_symmetry");
            Assert.IsNotNull(this.SymmetryContainer);

            this.UseSymmetricalPoseToggle = subComponentContainer.Q<InspectorToggleField>("t_use_symmetrical_pose");
            this.UseSymmetricalPoseToggle.OnValueChanged += OnUseSymmetricalPoseChanged;

            this.SymmetryParametersContainer = subComponentContainer.Q<VisualElement>("c_symmetry_parameters");

            this.CreateSymmetricalPoseAutomaticallyToggle = subComponentContainer.Q<InspectorToggleField>("t_create_symmetrical_pose_auto");
            this.CreateSymmetricalPoseAutomaticallyToggle.OnValueChanged += OnCreateSymmetricalPoseAutomaticallyChanged;

            this.SymmetricalPoseContainer = subComponentContainer.Q<VisualElement>("symmetrical_pose_container");
            this.SymmetricalPoseAssetField = subComponentContainer.Q<InspectorAssetField>("symmetrical_pose_asset_field");
            this.SymmetricalPoseAssetField.checkIfAllowedPredicate = IsItemAPose;
            this.SymmetricalPoseAssetField.OnValueChanged += OnSymmetricalPoseAssetChanged;
        }

        public void OnUseSymmetricalPoseChanged(bool newValue, bool firstModification)
        {
            SymmetricalPoseSubcomponentMessage.SetUseSymmetricalPoseMessage message = new() { ID = this.ID, UseSymmetricalPose = newValue };
            SketchAPI.SendMessageToComponents(message, this.parentInspector.Components, false);
        }

        public void OnCreateSymmetricalPoseAutomaticallyChanged(bool newValue, bool firstModification)
        {
            SymmetricalPoseSubcomponentMessage.SetCreateSymmetricalPoseAutomaticallyMessage message = new() { ID = this.ID, CreateSymmetricalPoseAutomatically = newValue };
            SketchAPI.SendMessageToComponents(message, this.parentInspector.Components, false);
        }

        public void OnSymmetricalPoseAssetChanged(IDragForAssetInput assetInput, bool firstModification)
        {
            if (assetInput is not (ResourcePoseItem or AssetPoseItem))
                return;

            string assetName = ((AbstractAssetItem)assetInput).AssetName;

            SymmetricalPoseSubcomponentMessage.SetSymmetricalPoseAssetMessage message = new() { ID = this.ID, SymmetricalPoseAssetName = assetName };
            SketchAPI.SendMessageToComponents(message, this.parentInspector.Components, false);
        }

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> _, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            base.UpdateUI(_, subcomponents);

            IEnumerable<SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage> poseModeSubcomponents = subcomponents.Cast<SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage>();

            this.UseSymmetricalPoseToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.UseSymmetricalPose));

            this.CreateSymmetricalPoseAutomaticallyToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.CreateSymmetricalPoseAutomatically));

            if (poseModeSubcomponents.Any(x => !x.UseSymmetricalPose))
                this.SymmetricalPoseContainer?.Hide();
            else
                this.SymmetricalPoseContainer?.Display();

            this.SymmetricalPoseAssetField.SetValueWithoutNotify(poseModeSubcomponents.Select(m => AssetsPanel.Instance.FindAssetItemByName(m.SymmetricalPoseAssetName)));
        }
    }
}
