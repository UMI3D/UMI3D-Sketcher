using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using dtm.process.variable;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class ScoreNodeView : AbstractProcessNodeView
    {
        public override string selectionClassName { get; } = "node-selected-purple";

        /// <summary>
        /// Does <see cref="scoreImpact"/> decrease, increase or set the score ?
        /// </summary>
        private ScoreNodeMode mode = ScoreNodeMode.Add;

        /// <summary>
        /// Impact on score, will be an increase or decrease according to <see cref="isScorePositive"/>.
        /// </summary>
        private float scoreImpact = 0;

        /// <summary>
        /// Id to associated <see cref="ProcessScore"/>.
        /// </summary>
        private ulong scoreId = 0;
        private CustomDropdownMenu<ulong> scoreDropdown;
        private Label signLabel;
        private CustomFloatField scoreField;

        public ScoreNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is ScoreNodeInformation)
            {
                SetParametersFromInformation(information);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(ScoreNode), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is ScoreNodeInformation scoreNodeInformation)
            {
                this.mode = scoreNodeInformation.mode;
                switch (mode)
                {
                    case ScoreNodeMode.Add:
                        signLabel.text = "+";
                        break;
                    case ScoreNodeMode.Soustract:
                        signLabel.text = "-";
                        break;
                    case ScoreNodeMode.Set:
                        signLabel.text = "=";
                        break;
                    default:
                        break;
                }

                this.scoreImpact = scoreNodeInformation.scoreImpact;
                scoreField.SetValue(this.scoreImpact);

                this.scoreId = System.Convert.ToUInt64(scoreNodeInformation.scoreId);
                UpdateDropdownChoices();
                if (scoreId == 0)
                    scoreDropdown.SetNullValue();
                else
                    scoreDropdown.SetValue(scoreId);

            }
        }

        private void UpdateDropdownChoices()
        {
            scoreDropdown.ClearChoices(false);
            foreach ((ulong scoreId, string scoreName) in SketchAPI.GetAllProcessVariablesOfType(typeof(ProcessScore)))
            {
                scoreDropdown.AddChoice(scoreName, scoreId);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };

            VisualElement signContainer = element.Q<VisualElement>("score-sign");
            signLabel = signContainer.Q<Label>();

            signContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1)
                {
                    if (signLabel.text == "+")
                    {
                        SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetScoreNodeModeMessage { mode = ScoreNodeMode.Soustract });
                    }
                    else if (signLabel.text == "-")
                    {
                        SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetScoreNodeModeMessage { mode = ScoreNodeMode.Set });
                    }
                    else
                    {
                        SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetScoreNodeModeMessage { mode = ScoreNodeMode.Add });
                    }
                }
                e.StopPropagation();
            });

            scoreField = new CustomFloatField(element.Q<TextField>("scoreField"));
            Debug.Assert(scoreField != null);
            scoreField.OnValueChanged += (val, addUndo) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetScoreImpactMessage { scoreImpact = val });

            scoreDropdown = new CustomDropdownMenu<ulong>("", element.Q<VisualElement>("score-dropdown"), true, UpdateDropdownChoices);
            scoreDropdown.OnValueChanged += id =>
            {
                if (scoreId != id)
                    SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetScoreMessage { scoreId = id });
            };
        }

        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
        }
    }
}
