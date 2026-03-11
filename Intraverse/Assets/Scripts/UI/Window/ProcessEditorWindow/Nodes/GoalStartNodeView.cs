using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace dtm.process.view.nodes
{
    public class GoalStartNodeView : AbstractProcessNodeView
    {
        public override string selectionClassName { get; } = "node-selected-white";

        public GoalStartNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            SetParametersFromInformation(information);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView>();

            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void ReceiveNotification(ProcessNodeNotification notification)
        {

        }
    }
}
