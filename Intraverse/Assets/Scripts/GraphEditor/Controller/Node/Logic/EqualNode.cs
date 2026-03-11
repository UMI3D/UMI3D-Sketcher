using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/Equal"), NodeFilters(NodeFilters.CORE)]
    public class EqualNode : AbstractNodeController
    {
        public EqualNode(IGraphController controller) : base(controller)
        {
            Compute();
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = GetTooltip();
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("A", typeof(object)).OnTrigger(SetValue).Build(),
                CreateValueInAnchor("B", typeof(object)).OnTrigger(SetValue).Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor(GetOutputName(), typeof(bool)).ValueDisplayed().Build()
            };
        }

        protected virtual string GetTooltip() => "Check if two objects are equals or not";

        protected virtual string GetOutputName() => "A == B";

        private void SetValue(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            Compute();
        }

        private void Compute() => this.Outputs[0].Value = InternalCompute(this.Inputs[0].Value, this.Inputs[1].Value);

        protected virtual bool InternalCompute(object a, object b)
        {
            if (a is null && b is null)
                return true;
            else if ((a is null && b is not null) || (b is null && a is not null))
                return false;

            return a.Equals(b);
        }
    }
}

