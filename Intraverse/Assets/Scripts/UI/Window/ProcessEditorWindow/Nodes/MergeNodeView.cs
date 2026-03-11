using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using dtm.process.view.manipulator;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class MergeNodeView : AbstractProcessNodeView
    {
        public override string selectionClassName { get; } = "node-selected-green";

        private VisualElement portInput;
        private Vector2 defaultInputPortPosition = new Vector2(-5, 12);
        private VisualElement portOutput;
        private Vector2 defaultOutputPortPosition = new Vector2(52, 12);
        private VisualElement mergeBck;

        public MergeNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (!(information is MergeNodeInformation))
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(MergeNode), information.GetType());
            }
            else
            {
                SetParametersFromInformation(information);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="notification"></param>
        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is MergeNodeInformation mergeNodeInformation)
            {
                if (mergeNodeInformation.isFlipped)
                    Flip();
                else
                    UnFlip();
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            portInput = element.Q<VisualElement>("port-input");
            inputPorts = new List<NodePortView> { new NodePortView(0, this, portInput, NodePortType.Input) };

            portOutput = element.Q<VisualElement>("port-output");
            outputPorts = new List<NodePortView> { new NodePortView(0, this, portOutput, NodePortType.Output) };

            mergeBck = element.Q<VisualElement>("merge-bck");

            element.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 2)
                    SketchAPI.SendMessageToProcessNode(this.graph.Id, this.Id, new FlipMergeNodeView());
            });

            element.AddManipulator(new DisplayShortcutProcessEditorHelperManipulator("Double left click : flip node"));
        }

        private void Flip()
        {
            portOutput.style.top = defaultInputPortPosition.y;
            portOutput.style.left = defaultInputPortPosition.x;

            portInput.style.top = defaultOutputPortPosition.y;
            portInput.style.left = defaultOutputPortPosition.x;

            mergeBck.transform.rotation = Quaternion.Euler(0, 180, 0);
            mergeBck.transform.position += 40 * Vector3.right;
        }

        private void UnFlip()
        {
            portInput.style.top = defaultInputPortPosition.y;
            portInput.style.left = defaultInputPortPosition.x;

            portOutput.style.top = defaultOutputPortPosition.y;
            portOutput.style.left = defaultOutputPortPosition.x;

            mergeBck.transform.rotation = Quaternion.identity;
            mergeBck.transform.position = Vector3.zero;
        }
    }
}