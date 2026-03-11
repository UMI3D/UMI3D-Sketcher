using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.process.view.nodes
{
    public class SendEventNodeView : AbstractEventNodeView
    {
        private TextField eventNameField;

        public override string selectionClassName { get; } = "node-selected-emeraude";

        public SendEventNodeView(GoalGraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            Init();
        }

        private void Init()
        {
            if (eventNameField != null) //can be null for some subclasses
                eventNameField.value = eventName;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView>();

            eventNameField = element.Q<TextField>("eventNameField");

            if (eventNameField != null) //can be null for some subclasses
            {

                eventNameField.RegisterCallback<FocusOutEvent>(e =>
                {
                    if (eventName != eventNameField.value)
                        SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetEventNameNodeMessage { eventName = eventNameField.value });
                });
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);
            eventNameField?.SetValueWithoutNotify(eventName);
        }

        #region Animation


        private IEnumerator StartAnimation()
        {
            var wait = new WaitForSeconds(0.7f);
            for (int i = 0; i < 3; i++)
            {
                nodeSubContainer.experimental.animation.Start(0.5f, 1, 700, (target, value) =>
                {
                    nodeSubContainer.transform.scale = Vector3.one * value;
                });
                yield return wait;
            }
        }

        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
            if (notification is StartAnimationProcessNodeNotification)
                ProcessEditorWindow.Instance.StartCoroutine(StartAnimation());
        }


        #endregion
    }
}
