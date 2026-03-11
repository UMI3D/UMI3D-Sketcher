using dtm.graph;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Goal Success")]
    public class GoalSuccessNode : SendEventNode
    {
        public GoalSuccessNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {

        }

        public GoalSuccessNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void CreateEvent()
        {
            AssociatedEvent = (graph as GoalGraphModel).GoalSuccessEvent;
            Debug.Assert(AssociatedEvent != null);
        }

        protected override void CreateEventFromSave(EventNodeInformation info)
        {
            CreateEvent();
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
        public override void Execute(ulong userId)
        {
            base.Execute(userId);
            Debug.Log("<color=green>[SUCCESS] Goal : " + (graph as GoalGraphModel).Name + "</color>");
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort>();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Goal success node | goal : " + EventName + "]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new GoalSuccessNode(this.graph as GoalGraphModel, this.position, false);
            clone.SetParametersFromInformation(GetInformation());

            return clone;
        }
    }

}
