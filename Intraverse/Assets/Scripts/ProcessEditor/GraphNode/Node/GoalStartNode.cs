using dtm.graph;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Start")]
    public class GoalStartNode : AbstractProcessNode
    {
        /// <summary>
        /// Constructs a GoalStartNode.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        public GoalStartNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            canBeDeleted = false;
        }

        /// <summary>
        /// Constructs a GoalStartNode from an AbstractGraphNodeInformation.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public GoalStartNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            canBeDeleted = false;
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new ProcessNodeInformation();
            SetNodeInformation(information, false);
            return information;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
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
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort>();

            outputPorts = new List<NodePort> { new NodePort(this, NodePortType.Output, true) };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Goal start node]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            return null;
        }
    }
}

