using dtm.graph;
using dtm.process.manager;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Event Received")]
    public class EventReceivedNode : AbstractEventNode
    {
        /// <summary>
        /// Returns true if if the event is waiting for a next node to be triggered.
        /// </summary>
        public bool IsWaiting { get; private set; }

        public EventReceivedNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            ProcessEventManager.OnEventDeleted += OnEventDeleted;
            ProcessEventManager.OnBindableEventNameModified += OnEventNameModified;
        }

        public EventReceivedNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            ProcessEventManager.OnEventDeleted += OnEventDeleted;
            ProcessEventManager.OnBindableEventNameModified += OnEventNameModified;
        }

        private void OnEventDeleted(ulong id)
        {
            if (id == AssociatedEvent?.Id)
            {
                if (AssociatedEvent.isBindable)
                {
                    AssociatedEvent = ProcessEventManager.ProcessEvents.Find(ev => ev.isBindable && ev.Name == AssociatedEvent.Name);
                }
                else
                {
                    AssociatedEvent = null;
                }

                PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        private void OnEventNameModified(ProcessEvent ev)
        {
            if (AssociatedEvent == null || !AssociatedEvent.isBindable)
                return;

            if (AssociatedEvent.Name == ev.Name)
            {
                var old = AssociatedEvent.Id;
                AssociatedEvent = ProcessEventManager.GetEventByName(AssociatedEvent.Name);
                Debug.Assert(AssociatedEvent != null, "[EventReceivedNode.OnEventNameModified] event should not be null : " + ev.Name);

                if (old != AssociatedEvent?.Id)
                {
                    PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is EventNodeInformation eventNodeInformation)
            {
                ulong id = System.Convert.ToUInt64(eventNodeInformation.eventId);

                if (id != 0)
                {
                    AssociatedEvent = ProcessEventManager.GetEvent(id);
                    if (AssociatedEvent == null)
                        DigitalTwinMaker.TwinPlayer.StartCoroutine(SetAssociatedEvent(System.Convert.ToUInt64(eventNodeInformation.eventId)));
                    else
                        CheckAssociateEvent(); // Not required, a security + can fix old save

                }
            }
        }

        private IEnumerator SetAssociatedEvent(ulong eventId)
        {
            while (DigitalTwinMaker.TwinPlayer.Instance.IsSceneLoading() || DigitalTwinMaker.TwinPlayer.Instance.IsSceneDiffLoading())
            {
                yield return null;
            }

            yield return null;

            AssociatedEvent = ProcessEventManager.GetEvent(eventId);
            CheckAssociateEvent(); // Not required, a security + can fix old save

            if (AssociatedEvent == null)
            {
                //Debug.LogError("Impossible to initializes the associated event with id  : " + eventId + " in graph " + (graph as GoalGraphModel)?.Name);
            }
            else
                PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
        }

        /// <summary>
        /// Make sure <see cref="CheckAssociateEvent"/> is set with the lowest id if it's bindable.
        /// </summary>
        private void CheckAssociateEvent()
        {
            if (AssociatedEvent != null && AssociatedEvent.isBindable)
            {
                AssociatedEvent = ProcessEventManager.GetEventByName(AssociatedEvent.Name);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            PlayAPI.onNotifyProcessNodeView.Invoke(graph.Id, Id, new StopAnimationProcessNodeNotification());
            ProcessEventManager.OnEventDeleted -= OnEventDeleted;
            ProcessEventManager.OnBindableEventNameModified -= OnEventNameModified;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort>();

            outputPorts = new List<NodePort> { new NodePort(this, NodePortType.Output, false) };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            if (message is SetEventNode eventMessage)
            {
                AssociatedEvent = ProcessEventManager.GetEvent(eventMessage.eventId);

                PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        public override AbstractGraphNode Clone()
        {
            var clone = new EventReceivedNode(this.graph as GoalGraphModel, this.position, false)
            {
                AssociatedEvent = AssociatedEvent
            };

            return clone;
        }

        /// <summary>
        /// If a Sketcher UI is used, tells it to display a animation.
        /// </summary>
        public void StartWaitingAnimation()
        {
            PlayAPI.onNotifyProcessNodeView.Invoke(graph.Id, Id, new StartAnimationProcessNodeNotification());
        }

        /// <summary>
        /// If a Sketcher UI is used, tells it to stop an anamation previous started.
        /// </summary>
        public void StopWaitingAnimation()
        {
            PlayAPI.onNotifyProcessNodeView.Invoke(graph.Id, Id, new StopAnimationProcessNodeNotification());
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Event received node | event name : " + EventName + "; event id : " + EventId + "]";
        }
    }
}
