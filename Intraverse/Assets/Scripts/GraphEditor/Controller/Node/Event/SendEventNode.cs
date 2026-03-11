using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Event
{
    [NodeLabel("Event/Send Event")]
    [NodeFilters(NodeFilters.CORE)]
    public class SendEventNode : AbstractNodeController
    {
        #region Fields

        private IntraverseEvent CurrentEvent => GraphObjectConverter.TryConvert<IntraverseEvent>(this.Inputs[1].Value);

        private readonly IInternalEventController eventController;

        #endregion

        #region Methods

        public SendEventNode(IGraphController controller) : base(controller)
        {
            this.eventController = this.ServiceProvider.GetService(typeof(IInternalEventController)) as IInternalEventController;
            this.eventController.OnEventUpdated += EventModuleController_OnEventUpdated;
        }

        private void EventModuleController_OnEventUpdated(EventModule.Common.IntraverseEvent obj)
        {
            if (obj != null && obj == this.CurrentEvent)
            {
                UpdateInputs(obj.awaitedValues);
            }
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "A node to send any event. Only events created by users can be raised.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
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
#if UNITY_REFERENCES
                    .Filter(Intraverse.Common.GenericUIElement.InputFieldFactory.ONLY_MODIFIABLE_EVENT)
#endif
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
            if (this.GraphController.Context is null)
                return;

            this.CurrentEvent?.Send(GetParameters());
            this.Outputs[0].TriggerObservers();
        }

        private void SetEvent(GraphAnchor anchor, object value)
        {
            IntraverseEvent ev = GraphObjectConverter.TryConvert<EventModule.Common.IntraverseEvent>(value);
            anchor.Value = ev;

            UpdateInputs(this.CurrentEvent?.awaitedValues ?? new());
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

                    this.Inputs[i + 2].Type = type.AssemblyQualifiedName;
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
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Inputs[i].Id != 0)
                    this.GraphController.Unregister(this.Inputs[i].Id);
            }

            this.InternalInputs = newInputs;

            NotifyViewSetEntity(this.Node);
        }

        public override void OnDelete()
        {
            base.OnDelete();
            this.eventController.OnEventUpdated -= EventModuleController_OnEventUpdated;
        }

        #endregion
    }
}