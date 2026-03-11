using dtm.graph;
using dtm.process.manager;
using UnityEngine;

namespace dtm.process.nodes
{
    /// <summary>
    /// If it is a <see cref="SendEventNode"/>, stores the event that this node can trigger.
    /// If it is an <see cref="EventReceivedNode"/> stores the event that this node is waiting for.
    /// </summary>
    public abstract class AbstractEventNode : AbstractProcessNode
    {
        /// <summary>
        /// Associated <see cref="ProcessEvent"/>.
        /// </summary>
        public ProcessEvent AssociatedEvent { get; protected set; }

        /// <summary>
        /// Name of the associated event.
        /// </summary>
        public string EventName => AssociatedEvent?.Name;

        /// <summary>
        /// Id of the event.
        /// </summary>
        public ulong EventId => AssociatedEvent == null ? 0 : AssociatedEvent.Id;

        /// <summary>
        /// Constructs a new AbstractEventNode.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public AbstractEventNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
        }

        /// <summary>
        /// Constructs a new AbstractEventNode from a <see cref="EventNodeInformation"/>.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public AbstractEventNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
        }

        /// <summary>
        /// <inheritdoc/>.
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new EventNodeInformation
            {
                eventId = EventId.ToString(),
                eventName = EventName,
            };

            SetNodeInformation(information, false);

            return information;
        }

        /// <summary>
        /// <inheritdoc/>.
        /// </summary>
        protected override void Clear()
        {
        }
    }

    #region Messages

    public class EventNodeInformation : ProcessNodeInformation
    {
        public string eventName = string.Empty;

        public string eventId = string.Empty;
    }

    public class SetEventNode : ProcessNodeMessage
    {
        public ulong eventId;
    }

    public class StartAnimationProcessNodeNotification : ProcessNodeNotification
    {

    }
    public class StopAnimationProcessNodeNotification : ProcessNodeNotification
    {

    }

    #endregion
}