using Intraverse.GraphEditor.Common;
using System;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Trigger To Boolean")]
    [NodeFilters(NodeFilters.CORE)]
    public class TriggerToBoolean : AbstractNodeController
    {
        public TriggerToBoolean(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
            => this.Node.Tooltip = "Convert trigger to a boolean.\n When input is trigger, set output to true or false.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("Set True")
                    .Tooltip("Set output to true")
                    .OnTrigger(OnTrigger(true))
                    .Build(),
                CreateTriggerInAnchor("Set False")
                    .Tooltip("Set output to false")
                    .OnTrigger(OnTrigger(false))
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Result", typeof(bool))
                    .ValueDisplayed()
                    .Build()
            };
        }

        private Action<Common.Model.GraphAnchor, object> OnTrigger(bool value)
        {
            return (Common.Model.GraphAnchor _, object _) =>
            {
                this.Outputs[1].Value = value;
                this.Outputs[0].TriggerObservers();
            };
        }
    }
}