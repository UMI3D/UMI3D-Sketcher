using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Switch")]
    [NodeFilters(NodeFilters.CORE)]
    public class SwitchNode : AbstractNodeController
    {
        PinLinker linker;

        public SwitchNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Pass value to output only when switch input is true.";

        protected override void DefineInputsAndOutputs()
        {
            this.linker = new(this, 1, 0);

            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Switch", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Value", typeof(object))
                    .ValueInteractable()
                    .OnTrigger(SetValue)
                    .CanLink(this.linker.CanLink)
                    .OnLinkDeleted(this.linker.OnLinkDeleted)
                    .OnLinkCreate(this.linker.OnLinkCreated)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("", typeof(object))
                    .ValueDisplayed()
                    .CanLink(this.linker.CanLink)
                    .OnLinkDeleted(this.linker.OnLinkDeleted)
                    .OnLinkCreate(this.linker.OnLinkCreated)
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            bool val = GraphObjectConverter.TryConvert<bool>(value);

            anchor.Value = val;

            if (val && this.Outputs[0].Value != this.Inputs[1].Value)
            {
                this.Outputs[0].Value = this.Inputs[1].Value;
            }
        }

        private void SetValue(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            if (GraphObjectConverter.TryConvert<bool>(this.Inputs[0].Value))
            {
                this.Outputs[0].Value = anchor.Value;
            }
        }
    }
}