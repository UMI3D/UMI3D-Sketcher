using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Event
{
    [NodeLabel("Event/Create Event")]
    public class CreateEventNode : AbstractNodeController
    {
        private EventModule.Common.IntraverseEvent ev = null;

        public CreateEventNode(GraphController controller) : base(controller)
        {
            if (this.GraphController.Context is null && Application.isPlaying) // Don't create an event when this node is instantiated on an object.
            {
                this.ev = EventModule.Common.IntraverseEvent.GetOrCreate(GraphObjectConverter.TryConvert<string>(this.Inputs[0].Value));
                this.Node.Data = GraphObjectSerializer.TrySerialize(this.ev.Id);
            }

            this.Outputs[0].Value = this.ev;
        }

        public override void SetData(string data)
        {
            ulong id = GraphObjectSerializer.TryDeserialize<ulong>(typeof(ulong), data);

            if (this.GraphController.Context is null)
            {
                if (id != 0 && id != this.ev.Id)
                {
                    this.ev.Dispose();
                    this.ev = EventModule.Common.IntraverseEvent.GetOrCreate(GraphObjectConverter.TryConvert<string>(this.Inputs[0].Value), id);
                    this.Node.Data = GraphObjectSerializer.TrySerialize(this.ev.Id);
                }
            }
            else
            {
                this.ev = EventModule.Common.IntraverseEvent.GetOrCreate(GraphObjectConverter.TryConvert<string>(this.Inputs[0].Value), id);
            }

            this.Outputs[0].Value = this.ev;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Create a event from a name. Use Send Event Node to trigger it.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Name", typeof(string))
                    .Tooltip("Event name")
                    .DefaultValue("Custom Event")
                    .ValueInteractable()
                    .OnTrigger(SetEvent)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Event", typeof(EventModule.Common.IntraverseEvent))
                    .Tooltip("Event created")
                    .Build(),
            };
        }

        private void SetEvent(GraphAnchor anchor, object value)
        {
            string newName = GraphObjectConverter.TryConvert<string>(value);

            anchor.Value = newName;
            this.ev.Name = newName;
        }

        public override void OnDelete()
        {
            if (this.GraphController.Context is null)
                this.ev.Dispose();
        }
    }
}

