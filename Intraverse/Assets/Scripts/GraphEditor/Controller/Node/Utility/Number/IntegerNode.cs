using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.UtilityNumber
{
    [NodeLabel("Utility/Number/Integer")]
    public class IntegerNode : AbstractNodeController
    {
        public IntegerNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Create an integer";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("", typeof(int))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .DefaultValue(0)
                    .OnTrigger((a, v) =>
                    {
                        a.Value = v;
                        this.Outputs[0].Value = GraphObjectConverter.TryConvert<int>(v);
                    })
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Value", typeof(int))
                    .DefaultValue(0)
                    .Build()
            };
        }
    }
}