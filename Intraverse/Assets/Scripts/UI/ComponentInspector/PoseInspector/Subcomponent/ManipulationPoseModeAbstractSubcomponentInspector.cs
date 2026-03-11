using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Dreamtime.Pose
{
    public class ManipulationPoseModeAbstractSubcomponentInspector : PoseModeAbstractSubcomponentInspector
    {
        public InspectorFloatField TriggerDurationField;

        public ManipulationPoseModeAbstractSubcomponentInspector(AbstractModifierInspector parentInspector, string iD) : base(parentInspector, iD)
        {
        }

        public override void BindUI(VisualElement subComponentContainer)
        {
            base.BindUI(subComponentContainer);
            TriggerDurationField = subComponentContainer.Q<InspectorFloatField>("ff_trigger_duration");
            TriggerDurationField.OnValueChanged += OnTriggerDurationChanged;
        }

        public void OnTriggerDurationChanged(float newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.ManipulationPoseModeMessage.SetTriggerDurationMessage message = new() { ID = ID, TriggerDuration = newValue };
            SketchAPI.SendMessageToComponents(message, parentInspector.Components, false);
        }

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> components, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            var manipulationSubcomponents = subcomponents.Cast<ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage>();

            base.UpdateUI(components, manipulationSubcomponents);

            TriggerDurationField.SetValueWithoutNotify(manipulationSubcomponents.Select(m => m.TriggerDuration));
        }
    }
}