using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace Dreamtime.Pose
{
    public class PoseModeAbstractSubcomponentInspector : SymmetricalPoseSubcomponentInspector
    {
        public InspectorToggleField EnableToggle;

        public VisualElement ParametersContainer;

        public PoseModeAbstractSubcomponentInspector(AbstractModifierInspector parentInspector, string iD) : base(parentInspector, iD)
        {
        }

        public override void BindUI(VisualElement subComponentContainer)
        {
            base.BindUI(subComponentContainer);

            this.EnableToggle = subComponentContainer.Q<InspectorToggleField>("t_enabled");
            this.EnableToggle.OnValueChanged += OnEnableModeChanged;

            this.ParametersContainer = subComponentContainer.Q<VisualElement>("c_mode_parameters");
            Assert.IsNotNull(this.ParametersContainer);
        }

        #region OnValueChanged

        public void OnEnableModeChanged(bool newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.SetEnableModeMessage message = new() { ID = this.ID, Enable = newValue };
            SketchAPI.SendMessageToComponents(message, this.parentInspector.Components, false);
        }

        #endregion OnValueChanged

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> components, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            base.UpdateUI(components, subcomponents);

            IEnumerable<ComponentSkeletonPoseOnInteractionMessage.InformationMessage> poseComponents = components.Cast<ComponentSkeletonPoseOnInteractionMessage.InformationMessage>();
            IEnumerable<ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage> poseModeSubcomponents = subcomponents.Cast<ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage>();

            this.EnableToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.Enable));

            if (poseModeSubcomponents.Any(x => !x.Enable))
                this.ParametersContainer?.Hide();
            else
                this.ParametersContainer?.Display();

            // symmetry
            if (poseComponents.Any(x => !x.IsSymmetryHandled))
                this.SymmetryContainer?.Hide();
            else
                this.SymmetryContainer?.Display();
        }
    }
}