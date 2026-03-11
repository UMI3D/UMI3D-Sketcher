using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node
{
    [NodeFilters(NodeFilters.CORE)]
    public abstract class AbstractLogicNode : AbstractNodeController
    {
        protected AbstractLogicNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = GetTooltip();
        }

        protected abstract string GetTooltip();

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
               CreateValueInAnchor("A", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .OnTrigger(SetInput)
                    .Build(),
                CreateValueInAnchor("B", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .OnTrigger(SetInput)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("A", typeof(bool))
                    .ValueDisplayed()
                    .DefaultValue(false)
                    .Build(),
            };

            this.Outputs[0].Value = Compute(GraphObjectConverter.TryConvert<bool>(this.Inputs[0].Value)
                , GraphObjectConverter.TryConvert<bool>(this.Inputs[1].Value));
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<bool>(value);

            this.Outputs[0].Value = Compute(GraphObjectConverter.TryConvert<bool>(this.Inputs[0].Value)
                , GraphObjectConverter.TryConvert<bool>(this.Inputs[1].Value));
        }

        protected abstract bool Compute(bool a, bool b);
    }
}