using DigitalTwinMaker.Assets;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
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

            EnableToggle = subComponentContainer.Q<InspectorToggleField>("t_enabled");
            EnableToggle.OnValueChanged += OnEnableModeChanged;

            ParametersContainer = subComponentContainer.Q<VisualElement>("c_mode_parameters");
            Assert.IsNotNull(ParametersContainer);
        }

        #region OnValueChanged

        public void OnEnableModeChanged(bool newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.SetEnableModeMessage message = new() { ID = ID, Enable = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        #endregion OnValueChanged

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> components, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            base.UpdateUI(components, subcomponents);

            var poseComponents = components.Cast<ComponentSkeletonPoseOnInteractionMessage.InformationMessage>();
            var poseModeSubcomponents = subcomponents.Cast<ComponentSkeletonPoseOnInteractionMessage.PoseModeSubcomponentMessage.InformationPoseModeSubcomponentMessage>();


            EnableToggle.SetValueWithoutNotify(poseModeSubcomponents.Select(m => m.Enable));

            if (poseModeSubcomponents.Any(x => !x.Enable))
                ParametersContainer?.Hide();
            else
                ParametersContainer?.Display();

            // symmetry
            if (poseComponents.Any(x => !x.IsSymmetryHandled))
                SymmetryContainer?.Hide();
            else
                SymmetryContainer?.Display();
        }
    }
}