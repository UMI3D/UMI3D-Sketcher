using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Event
{
    [NodeLabel("Event/Send Event")]
    public class SendEventNode : AbstractNodeController
    {
        #region Fields

        private EventModule.Common.IntraverseEvent CurrentNode => GraphObjectConverter.TryConvert<EventModule.Common.IntraverseEvent>(this.Inputs[1].Value);

        #endregion

        #region Methods

        public SendEventNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "A node to send any of environment event.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(Trigger)
                    .Tooltip("Trigger Event")
                    .Build(),
                CreateValueInAnchor("Event", typeof(EventModule.Common.IntraverseEvent))
                    .ValueInteractable()
                    .Tooltip("Event to trigger")
                    .ValueDisplayed()
                    .OnTrigger(SetEvent)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            this.CurrentNode?.Send(GetParameters());
            this.Outputs[0].TriggerObservers();
        }

        private void SetEvent(GraphAnchor anchor, object value)
        {
            EventModule.Common.IntraverseEvent ev = GraphObjectConverter.TryConvert<EventModule.Common.IntraverseEvent>(value);
            anchor.Value = ev;

            UpdateInputs(this.CurrentNode?.awaitedValues ?? new());
        }

        private List<object> GetParameters() => this.Inputs.Skip(2).Select(i => i.Value).ToList();

        public void UpdateInputs(List<(Type, string)> inputs)
        {
            var newInputs = new List<GraphAnchor>()
            {
                this.Inputs[0],
                this.Inputs[1]
            };

            int count = inputs?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                (Type type, string name) = inputs[i];

                if (this.Inputs.Count > i + 2)
                {
                    newInputs.Add(this.Inputs[i + 2]);

                    this.Inputs[i + 2].Type = type.ToString();
                    this.Inputs[i + 2].Name = name;
                }
                else
                {
                    GraphAnchor newAnchor = CreateValueInAnchor(name, type)
                        .ValueInteractable()
                        .Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newInputs.Add(newAnchor);
                }
            }

            for (int i = count + 2; i < this.Inputs.Count; i++)
            {
                foreach (GraphLink link in this.Inputs[i].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Inputs[i].Id != 0)
                    this.GraphController.Unregister(this.Inputs[i].Id);
            }

            this.InternalInputs = newInputs;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        #endregion
    }
}