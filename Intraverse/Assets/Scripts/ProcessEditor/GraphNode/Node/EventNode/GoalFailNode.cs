using dtm.graph;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Goal Fail")]
    public class GoalFailNode : SendEventNode
    {
        public GoalFailNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {

        }

        public GoalFailNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void CreateEvent()
        {
            AssociatedEvent = (graph as GoalGraphModel).GoalFailEvent;
            Debug.Assert(AssociatedEvent != null);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="info"></param>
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
        /// <param name="userId"></param>
        public override void Execute(ulong userId)
        {
            Debug.Log("<color=red>[GOAL " + (graph as GoalGraphModel).Name + "] Process fail.</color>");
            base.Execute(userId);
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
            return "[Goal fail node | goal : " + EventName + "]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new GoalFailNode(this.graph as GoalGraphModel, this.position, false);
            clone.SetParametersFromInformation(GetInformation());

            return clone;
        }
    }
}
