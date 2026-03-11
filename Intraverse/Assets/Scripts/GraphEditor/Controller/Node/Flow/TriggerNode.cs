using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Trigger")]
    [NodeFilters(NodeFilters.CORE)]
    public class TriggerNode : AbstractNodeController
    {
        public TriggerNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
            => this.Node.Tooltip = "Convert a boolean input to a trigger.\n When input changes to true, triggers output.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("When is set to true, triggers output")
                    .DefaultValue(false)
                    .OnTrigger((anchor, value) =>
                    {
                        bool val = GraphObjectConverter.TryConvert<bool>(value);
                        anchor.Value = val;

                        if (val)
                            this.Outputs[0].TriggerObservers();
                    })
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Triggered when input is set to true")
                    .Build()
            };
        }
    }
}