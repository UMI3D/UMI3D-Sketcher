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
            this.TriggerDurationField = subComponentContainer.Q<InspectorFloatField>("ff_trigger_duration");
            this.TriggerDurationField.OnValueChanged += OnTriggerDurationChanged;
        }

        public void OnTriggerDurationChanged(float newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnInteractionMessage.ManipulationPoseModeMessage.SetTriggerDurationMessage message = new() { ID = this.ID, TriggerDuration = newValue };
            SketchAPI.SendMessageToComponents(message, this.parentInspector.Components, false);
        }

        public override void UpdateUI(IEnumerable<AbstractComponentMessage> components, IEnumerable<AbstractSubcomponentMessage> subcomponents)
        {
            IEnumerable<ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage> manipulationSubcomponents = subcomponents.Cast<ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage>();

            base.UpdateUI(components, manipulationSubcomponents);

            this.TriggerDurationField.SetValueWithoutNotify(manipulationSubcomponents.Select(m => m.TriggerDuration));
        }
    }
}