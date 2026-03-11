using dtm.graph;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Fail Received")]
    public class FailReceivedNode : EventReceivedNode
    {
        public FailReceivedNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
        }

        public FailReceivedNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Fail received node | goal : " + EventName + "]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new FailReceivedNode(this.graph as GoalGraphModel, this.position, false)
            {
                AssociatedEvent = AssociatedEvent
            };

            return clone;
        }
    }
}
