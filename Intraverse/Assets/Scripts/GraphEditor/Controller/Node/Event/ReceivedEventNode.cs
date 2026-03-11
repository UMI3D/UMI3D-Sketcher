using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Event
{
    [NodeLabel("Event/Received Event")]
    public class ReceivedEventNode : AbstractNodeController
    {
        #region Fields

        private EventModule.Common.IntraverseEvent CurrentEvent => GraphObjectConverter.TryConvert<EventModule.Common.IntraverseEvent>(this.Inputs[0].Value);

        #endregion

        #region Methods

        public ReceivedEventNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Node to listen to any of environment events. Only works when server runs.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Event", typeof(EventModule.Common.IntraverseEvent))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Event to listen to")
                    .OnTrigger(SetEvent)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Trigger when event listened is trigger")
                    .Build()
            };
        }

        private void SetEvent(GraphAnchor anchor, object value)
        {
            EventModule.Common.IntraverseEvent ev = GraphObjectConverter.TryConvert<EventModule.Common.IntraverseEvent>(value);

            if (ev is null)
            {
                if (this.CurrentEvent is not null)
                {
                    this.CurrentEvent.OnInvoke -= OnInvoke;
                }

                anchor.Value = null;
                return;
            }

            if (this.CurrentEvent is not null)
            {
                this.CurrentEvent.OnInvoke -= OnInvoke;
            }

            UpdateOutputs(ev.awaitedValues);

            ev.OnInvoke += OnInvoke;

            anchor.Value = ev;
        }

        public void OnInvoke(List<object> list)
        {
            if (this.GraphController.Context is null)
                return;

            int i = 1;

            if (list != null)
            {
                foreach (object item in list)
                {
                    if (i >= this.Outputs.Count)
                        return;
                    this.Outputs[i].Value = item;
                    i++;
                }
            }

            this.Outputs[0].TriggerObservers();
        }

        public void UpdateOutputs(List<(Type, string)> outputs)
        {
            var newOutputs = new List<GraphAnchor>()
            {
                this.Outputs[0]
            };

            int count = outputs?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                (Type type, string name) = outputs[i];

                if (this.Outputs.Count > i + 1)
                {
                    newOutputs.Add(this.Outputs[i + 1]);

                    this.Outputs[i + 1].Type = type.ToString();
                    this.Outputs[i + 1].Name = name;
                }
                else
                {
                    GraphAnchor newAnchor = CreateValueOutAnchor(name, type).DefaultValue(type.IsValueType ? Activator.CreateInstance(type) : null).Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newOutputs.Add(newAnchor);
                }
            }

            for (int i = count + 1; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.InternalOutputs = newOutputs;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        public override void OnDelete()
        {
            if (this.CurrentEvent is not null)
                this.CurrentEvent.OnInvoke -= OnInvoke;
        }

        #endregion
    }
}