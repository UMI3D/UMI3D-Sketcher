using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using dtm.process.variable;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace dtm.process.view.nodes
{
    public class ConditionNodeView : AbstractProcessNodeView
    {
        public override string selectionClassName { get; } = "node-selected-blue";

        private CustomDropdownMenu<string> variableDropdown;
        private CustomFloatField firstValueField;
        private CustomFloatField secondValueField;
        private MathComparatorField firstComparatorField;
        private MathComparatorField secondComparatorField;

        public ConditionNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            SetParametersFromInformation(information);
        }

        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is ConditionNodeInformation conditionNodeInformation)
            {
                firstValueField.SetValue(new List<float> { conditionNodeInformation.firstValueToCompareTo });
                secondValueField.SetValue(new List<float> { conditionNodeInformation.secondValueToCompareTo });

                firstComparatorField.SetValueWithoutNotify(conditionNodeInformation.firstComparator);
                if (firstComparatorField.Value == IOTTestComparator.None)
                    firstValueField.GetElement().Hide();
                else
                    firstValueField.GetElement().Display();

                secondComparatorField.SetValueWithoutNotify(conditionNodeInformation.secondComparator);
                if (secondComparatorField.Value == IOTTestComparator.None)
                    secondValueField.GetElement().Hide();
                else
                    secondValueField.GetElement().Display();

                UpdateChoice();
                if (string.IsNullOrEmpty(conditionNodeInformation.variableId))
                    variableDropdown.SetNullValue();
                else
                    variableDropdown.SetValue(conditionNodeInformation.variableId);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView> {
                 new NodePortView(0, this, element.Q<VisualElement>("port-output-then"), NodePortType.Output),
                 new NodePortView(0, this, element.Q<VisualElement>("port-output-else"), NodePortType.Output),
            };

            firstValueField = new CustomFloatField(element.Q<TextField>("first-value-field"));
            firstValueField.OnValueChanged += (v, b) =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetConditionNodeFirstValueToCompareToMessage { v = v });
            };
            secondValueField = new CustomFloatField(element.Q<TextField>("second-value-field"));
            secondValueField.OnValueChanged += (v, b) =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetConditionNodeSecondValueToCompareToMessage { v = v });
            };

            firstComparatorField = new MathComparatorField(element.Q<VisualElement>("first-comparator-field"));
            firstComparatorField.OnValueChanged += (c) =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetConditionNodeFirstComparatorMessage { comparator = c });
            };

            secondComparatorField = new MathComparatorField(element.Q<VisualElement>("second-comparator-field"));
            secondComparatorField.OnValueChanged += (c) =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetConditionNodeSecondComparatorMessage { comparator = c });
            };

            variableDropdown = new CustomDropdownMenu<string>("", element.Q<VisualElement>("variable-dropdown"), true, UpdateChoice);
            variableDropdown.OnValueChanged += v =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetConditionNodeVariable { variableId = v });
            };
        }

        private void UpdateChoice()
        {
            variableDropdown.ClearChoices(false);
            foreach ((ulong variableId, string varName) in SketchAPI.GetAllProcessVariablesOfType(typeof(ProcessFloatVariable)))
            {
                variableDropdown.AddChoice(varName, variableId.ToString());
            }
        }

        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
        }
    }
}
