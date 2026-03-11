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
            poseSubcomponentInspector = new(this, "0");
        }

        public override void BindUI()
        {
            eventStartNameDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_event_start");
            eventStartNameDropdown.UseDefaultValue = true;
            eventStartNameDropdown.OnValueChanged += OnEventStartNameChanged;

            eventEndNameDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_event_end");
            eventEndNameDropdown.UseDefaultValue = true;
            eventEndNameDropdown.OnValueChanged += OnEventEndNameChanged;

            operationStartNameDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_operation_start");
            operationStartNameDropdown.UseDefaultValue = true;
            operationStartNameDropdown.OnValueChanged += OnOperationStartNameChanged;

            operationEndNameDropdown = inspectorUi.Q<InspectorDropdownStringField>("dd_operation_end");
            operationEndNameDropdown.UseDefaultValue = true;
            operationEndNameDropdown.OnValueChanged += OnOperationEndNameChanged;

            poseSubcomponentInspector.BindUI(inspectorUi.Q<VisualElement>("c_pose"));

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private void OnEventStartNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.EventStartMessage message = new() { eventId = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnEventEndNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.EventEndMessage message = new() { eventId = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnOperationStartNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.OperationStartMessage message = new() { operationId = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        private void OnOperationEndNameChanged(string newValue, bool firstModification)
        {
            ComponentSkeletonPoseOnEventMessage.OperationEndMessage message = new() { operationId = newValue };
            SketchAPI.SendMessageToComponents(message, Components, false);
        }

        public override void UpdateUI()
        {
            var components = Components.Select(x => x.GetInformation() as ComponentSkeletonPoseOnEventMessage.InformationMessage);

            (string, string)[] events = SketchAPI.GetAllEvents().Select(e=>(e.Item1.ToString(), e.Item2)).ToArray();
            eventStartNameDropdown.ClearOptions();
            eventStartNameDropdown.AddOptions(events);
            eventStartNameDropdown.SetValueWithoutNotify(components.Select(x => x.eventStartId));

            eventEndNameDropdown.ClearOptions();
            eventEndNameDropdown.AddOptions(events);
            eventEndNameDropdown.SetValueWithoutNotify(components.Select(x => x.eventEndId));

            (string, string)[] operations = SketchAPI.GetAllOperations().ToArray();
            operationStartNameDropdown.ClearOptions();
            operationStartNameDropdown.AddOptions(operations);
            operationStartNameDropdown.SetValueWithoutNotify(components.Select(x => x.operationStartId));

            operationEndNameDropdown.ClearOptions();
            operationEndNameDropdown.AddOptions(operations);
            operationEndNameDropdown.SetValueWithoutNotify(components.Select(x => x.operationEndId));

            poseSubcomponentInspector.UpdateUI(components, components.Select(x => x.pose));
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
