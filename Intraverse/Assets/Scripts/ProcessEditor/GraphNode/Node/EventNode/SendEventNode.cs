using dtm.graph;
using dtm.process.manager;

using System.Collections.Generic;

using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Send Event")]
    public class SendEventNode : AbstractEventNode, IExecutableNode
    {
        public SendEventNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            CreateEvent();
        }

        public SendEventNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
        }

        /// <summary>
        /// Initializes <see cref="AssociatedEvent"/>.
        /// </summary>
        protected virtual void CreateEvent()
        {
            AssociatedEvent = ProcessEventManager.CreateNewEvent(string.Empty);
        }

        /// <summary>
        /// Initializes <see cref="AssociatedEvent"/> from save.
        /// </summary>
        protected virtual void CreateEventFromSave(EventNodeInformation info)
        {
            AssociatedEvent = ProcessEventManager.CreateNewEvent(System.Convert.ToUInt64(info.eventId), info.eventName, false);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is EventNodeInformation eventNodeInformation)
            {
                if (AssociatedEvent == null)
                    CreateEventFromSave(eventNodeInformation);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(EventNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public virtual void Execute(ulong userId)
        {
            if (AssociatedEvent != null)
            {
                GoalSimulator.LogProcessEvent((graph as GoalGraphModel), AssociatedEvent.Name, AssociatedEvent.Id.ToString(), this, (graph as GoalGraphModel).Progress, userId);
                AssociatedEvent?.RaiseEvent(userId, (this is GoalSuccessNode || this is GoalFailNode));
                StartAnimation();
            }
            else
            {
                Debug.LogError("Event not found : " + EventId);
            }
        }

        /// <summary>
        /// Asks the view to start sending animation.
        /// </summary>
        private void StartAnimation()
        {
            PlayAPI.onNotifyProcessNodeView.Invoke(graph.Id, Id, new StartAnimationProcessNodeNotification());
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            AssociatedEvent.Delete();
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
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetEventNameNodeMessage setEventNameMessage:
                    if (EventName != setEventNameMessage.eventName)
                    {
                        string oldName = AssociatedEvent.Name;
                        AssociatedEvent.Name = setEventNameMessage.eventName;
                        PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Send event node | goal : " + EventName + "]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new SendEventNode(this.graph as GoalGraphModel, this.position, false);
            clone.SetParametersFromInformation(GetInformation());

            return clone;
        }
    }

    public class SetEventNameNodeMessage : ProcessNodeMessage
    {
        public string eventName = string.Empty;
    }
}
