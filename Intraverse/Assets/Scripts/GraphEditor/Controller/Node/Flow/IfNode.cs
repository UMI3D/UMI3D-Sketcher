using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/If")]
    [NodeFilters(NodeFilters.CORE)]
    public class IfNode : AbstractNodeController
    {
        public IfNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "If condition is true, execute True output, otherwise execute False output.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(Trigger)
                    .Tooltip("Check condition and trigger True or False output according to the result.")
                    .Build(),
                CreateValueInAnchor("Condition", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("Condition to check.")
                    .DefaultValue(false)
                    .OnTrigger(SetEvaluation)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("True").Build(),
                CreateTriggerOutAnchor("False").Build()
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            bool val = GraphObjectConverter.TryConvert<bool>(this.Inputs[1].Value);

            if (val)
                this.Outputs[0].TriggerObservers();
            else
                this.Outputs[1].TriggerObservers();
        }

        private void SetEvaluation(GraphAnchor anchor, object value) => anchor.Value = GraphObjectConverter.TryConvert<bool>(value);
    }
}