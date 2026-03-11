using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Utility/String/Concatenate")]
    public class ConcatenateNode : AbstractNodeController
    {
        private GraphAnchor strAInAnchor, strBInAnchor;

        public ConcatenateNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.stringColor;
            this.Node.Tooltip = "Concatenate two strings.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("A", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .OnTrigger(SetText)
                    .Build(out this.strAInAnchor),
                CreateValueInAnchor("B", typeof(string))
                    .ValueInteractable()
                    .OnTrigger(SetText)
                    .DefaultValue(string.Empty)
                    .Build(out this.strBInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("A + B", typeof(string))
                    .Build()
            };
        }

        private void SetText(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value = this.strAInAnchor.TryConvertValue<string>() + this.strBInAnchor.TryConvertValue<string>();
        }
    }
}

