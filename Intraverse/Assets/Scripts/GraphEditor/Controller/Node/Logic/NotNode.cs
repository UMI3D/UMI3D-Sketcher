using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node
{
    [NodeLabel("Logic/Not"), NodeFilters(NodeFilters.CORE)]
    public class NotNode : AbstractNodeController
    {
        public NotNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = "Convert A to its opposite : if A is true output is false, if A is false, output is true";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("A", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .OnTrigger(SetA)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("!A", typeof(bool))
                    .ValueDisplayed()
                    .DefaultValue(false)
                    .Build()

            };
        }

        private void SetA(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<bool>(value);

            this.Outputs[0].Value = Compute();
        }

        protected bool Compute() => !GraphObjectConverter.TryConvert<bool>(this.Inputs[0].Value);
    }
}