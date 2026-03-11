using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace dtm.process.view.nodes
{
    public class EventReceivedNodeView : AbstractEventNodeView
    {

        protected CustomDropdownMenu<ulong> dropdownEvent;

        private Coroutine animationCoroutine;

        public override string selectionClassName { get; } = "node-selected-emeraude";

        /// <summary>
        /// Returns true if if the event is waiting for a next node to be triggered.
        /// </summary>
        public bool IsWaiting { get; private set; }

        public EventReceivedNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            UpdateEventNameDropdown();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView>();

            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };

            dropdownEvent = new CustomDropdownMenu<ulong>("", element.Q<VisualElement>("event-received-input"), true, UpdateDropdownChoices);
            dropdownEvent.OnValueChanged += (e =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetEventNode { eventId = e });
            });

        }

        protected virtual void UpdateDropdownChoices()
        {
            dropdownEvent.ClearChoices(false);

            dropdownEvent.AddChoice("---", 0);

            foreach ((ulong eventId, string eventName) in SketchAPI.GetAllEvents().OrderBy(t => t.Item2))
            {
                dropdownEvent.AddChoice(eventName, eventId);
            }
        }

        public void UpdateEventNameDropdown()
        {
            UpdateDropdownChoices();

            if (eventId == 0)
                dropdownEvent.SetNullValue();
            else
            {
                dropdownEvent.SetNullValue();
                dropdownEvent.SetValue(eventId);
            }
        }

        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);
            UpdateEventNameDropdown();
        }

        #region Animation

        private ValueAnimation<float> anim;

        public void StartWaitingAnimation()
        {
            if (animationCoroutine == null)
            {
                animationCoroutine = ProcessEditorWindow.Instance.StartCoroutine(WaitingAnimation());
            }
            IsWaiting = true;
        }

        public void StopWaitingAnimation()
        {
            if (animationCoroutine != null)
            {
                ProcessEditorWindow.Instance.StopCoroutine(animationCoroutine);
                animationCoroutine = null;

                try
                {
                    if (anim.isRunning) anim?.Stop();
                }
                catch
                {
                    //Trigger an exception if the animation was recycled
                }
                nodeSubContainer.transform.scale = Vector3.one;
            }
            IsWaiting = false;
        }

        private IEnumerator WaitingAnimation()
        {
            var wait = new WaitForSeconds(1.2f);
            while (true)
            {
                anim = nodeSubContainer.experimental.animation.Start(1f, .5f, 1200, (target, value) =>
                {
                    nodeSubContainer.transform.scale = Vector3.one * value;
                });
                yield return wait;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            base.Clear();
            StopWaitingAnimation();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="notification"></param>
        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
            if (notification is StopAnimationProcessNodeNotification)
            {
                StopWaitingAnimation();
            }
            else if (notification is StartAnimationProcessNodeNotification)
            {
                StartWaitingAnimation();
            }
        }

        #endregion
    }
}
