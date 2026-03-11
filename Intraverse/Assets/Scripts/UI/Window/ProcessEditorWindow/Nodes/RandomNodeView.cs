using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections.Generic;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class RandomNodeView : AbstractProcessNodeView
    {
        public override string selectionClassName { get; } = "node-selected-green-random";

        public RandomNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (!(information is RandomNodeInformation operationInformation))
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(RandomNode), information.GetType());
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
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };
        }
    }
}