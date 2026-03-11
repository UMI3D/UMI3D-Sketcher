using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeLabel("Utility/String/String")]
    [NodeFilters(NodeFilters.CORE)]
    public class StringNode : AbstractNodeController
    {
        public StringNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.stringColor;
            this.Node.Tooltip = "Create a string";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Value", typeof(string))
                    .ValueInteractable()
                    .OnTrigger((anchor, value) =>
                    {
                        anchor.Value = value;
                        this.Outputs[0].Value = value?.ToString() ?? string.Empty;
                    })
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("String", typeof(string))
                    .Build()
            };
        }
    }
}
