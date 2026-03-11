using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.UtilityLogic
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Utility/Logic/Boolean")]
    public class BooleanNode : AbstractNodeController
    {
        public BooleanNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = "Create a boolean";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("", typeof(bool))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .DefaultValue(false)
                    .OnTrigger((a, v) =>
                    {
                        a.Value = v;
                        this.Outputs[0].Value = GraphObjectConverter.TryConvert<bool>(v);
                    })
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Value", typeof(bool))
                    .DefaultValue(false)
                    .Build()
            };
        }
    }
}