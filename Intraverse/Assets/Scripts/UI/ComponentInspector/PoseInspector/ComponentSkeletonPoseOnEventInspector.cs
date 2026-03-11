using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime;
using Dreamtime.Pose;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Inspector for <see cref="ComponentSkeletonPoseOnEvent"/>.
    /// </summary>
    public class ComponentSkeletonPoseOnEventInspector : AbstractModifierInspector
    {
        private InspectorDropdownStringField eventStartNameDropdown;
        private InspectorDropdownStringField operationStartNameDropdown;

        private InspectorDropdownStringField eventEndNameDropdown;
        private InspectorDropdownStringField operationEndNameDropdown;

        private PoseSubcomponentInspector poseSubcomponentInspector;

        public ComponentSkeletonPoseOnEventInspector(string componentLabel, string type, List<AbstractComponent> components) : base(componentLabel, type, components)
        {
            this.poseSubcomponentInspector = new(this, "0");
        }

        public override void BindUI()
        {
            this.eventStartNameDropdown = this.inspectorUi.Q<InspectorDropdownStringField>("dd_event_start");
            this.eventStartNameDropdown.UseDefaultValue = true;
            this.eventStartNameDropdown.OnValueChanged += OnEventStartNameChanged;

            this.eventEndNameDropdown = this.inspectorUi.Q<InspectorDropdownStringField>("dd_event_end");
            this.eventEndNameDropdown.UseDefaultValue = true;
            this.eventEndNameDropdown.OnValueChanged += OnEventEndNameChanged;

            this.operationStartNameDropdown = this.inspectorUi.Q<InspectorDropdownStringField>("dd_operation_start");
            this.operationStartNameDropdown.UseDefaultValue = true;
            this.operationStartNameDropdown.OnValueChanged += OnOperationStartNameChanged;

            this.operationEndNameDropdown = this.inspectorUi.Q<InspectorDropdownStringField>("dd_operation_end");
            this.operationEndNameDropdown.UseDefaultValue = true;
            this.operationEndNameDropdown.OnValueChanged += OnOperationEndNameChanged;

            this.poseSubcomponentInspector.BindUI(this.inspectorUi.Q<VisualElement>("c_pose"));

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private void OnEventStartNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.EventStartMessage message = new() { eventId = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnEventEndNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.EventEndMessage message = new() { eventId = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnOperationStartNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.OperationStartMessage message = new() { operationId = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        private void OnOperationEndNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.OperationEndMessage message = new() { operationId = newValue };
            SketchAPI.SendMessageToComponents(message, this.Components, false);
        }

        public override void UpdateUI()
        {
            IEnumerable<ComponentSkeletonPoseOnEventMessage.InformationMessage> components = this.Components.Select(x => x.GetInformation() as ComponentSkeletonPoseOnEventMessage.InformationMessage);

            (string, string)[] events = SketchAPI.GetAllEvents().Select(e => (e.Item1.ToString(), e.Item2)).ToArray();
            this.eventStartNameDropdown.ClearOptions();
            this.eventStartNameDropdown.AddOptions(events);
            this.eventStartNameDropdown.SetValueWithoutNotify(components.Select(x => x.eventStartId));

            this.eventEndNameDropdown.ClearOptions();
            this.eventEndNameDropdown.AddOptions(events);
            this.eventEndNameDropdown.SetValueWithoutNotify(components.Select(x => x.eventEndId));

            (string, string)[] operations = SketchAPI.GetAllOperations().ToArray();
            this.operationStartNameDropdown.ClearOptions();
            this.operationStartNameDropdown.AddOptions(operations);
            this.operationStartNameDropdown.SetValueWithoutNotify(components.Select(x => x.operationStartId));

            this.operationEndNameDropdown.ClearOptions();
            this.operationEndNameDropdown.AddOptions(operations);
            this.operationEndNameDropdown.SetValueWithoutNotify(components.Select(x => x.operationEndId));

            this.poseSubcomponentInspector.UpdateUI(components, components.Select(x => x.pose));
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            this.poseSubcomponentInspector.Display(parent);
        }

        public override void Hide()
        {
            base.Hide();
            this.poseSubcomponentInspector.Hide();
        }
    }
}
