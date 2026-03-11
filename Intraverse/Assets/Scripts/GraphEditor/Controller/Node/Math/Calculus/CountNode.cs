using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Math/Calculus/Count")]
    public class CountNode : AbstractNodeController
    {
        public CountNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Increase counter by a defined step.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Add")
                    .OnTrigger(Add)
                    .Tooltip("Increment store value step")
                    .Build(),
               CreateTriggerInAnchor("Reset")
                    .OnTrigger(Reset)
                    .Tooltip("Reset value to 0")
                    .Build(),
                CreateValueInAnchor("Step", typeof(int))
                    .ValueInteractable()
                    .Tooltip("Value used to increment counter")
                    .DefaultValue(0)
                    .OnTrigger(SetStep)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("Total", typeof(int))
                    .ValueDisplayed()
                    .Tooltip("Current counter value")
                    .DefaultValue(0)
                    .Build(),
            };
        }

        private void Add(GraphAnchor anchor, object value) => this.Outputs[0].Value = GraphObjectConverter.TryConvert<int>(this.Outputs[0].Value)
                + GraphObjectConverter.TryConvert<int>(this.Inputs[2].Value);

        private void Reset(GraphAnchor anchor, object value) => this.Outputs[0].Value = 0;

        private void SetStep(GraphAnchor anchor, object value) => anchor.Value = GraphObjectConverter.TryConvert<int>(value);
    }
}