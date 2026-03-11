using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using dtm.process.variable;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace dtm.process.view.nodes
{
    public class TimerNodeView : AbstractProcessNodeView
    {
        public override string selectionClassName { get; } = "node-selected-white";

        private CustomDropdownMenu<string> timerDropdown;
        private CustomDropdownMenu<TimerNodeMode> timerModeDropdown;


        public TimerNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            SetParametersFromInformation(information);
        }

        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is TimerNodeInformation timerNodeInformation)
            {
                UpdateChoice();
                if (string.IsNullOrEmpty(timerNodeInformation.timerId))
                    timerDropdown.SetNullValue();
                else
                    timerDropdown.SetValue(timerNodeInformation.timerId);

                timerModeDropdown.SetValue(timerNodeInformation.mode);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };
            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };



            timerDropdown = new CustomDropdownMenu<string>("", element.Q<VisualElement>("timer-dropdown"), true, UpdateChoice);
            timerDropdown.OnValueChanged += id =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetTimerNodeTimerMessage { timerId = id });
            };

            timerModeDropdown = new CustomDropdownMenu<TimerNodeMode>("", element.Q<VisualElement>("mode-dropdown"));
            timerModeDropdown.OnValueChanged += mode =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetTimerNodeModeMessage { mode = mode });
            };
        }

        private void UpdateChoice()
        {
            timerDropdown.ClearChoices(false);
            foreach ((ulong timerId, string timerName) in SketchAPI.GetAllProcessVariablesOfType(typeof(ProcessTimer)))
            {
                timerDropdown.AddChoice(timerName, timerId.ToString());
            }
        }

        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
        }
    }
}
