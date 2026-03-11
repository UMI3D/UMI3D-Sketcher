using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.UtilityNumber
{
    [NodeFilters(NodeFilters.CORE)]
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
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Utility/Number/String To Integer")]
    public class StringToIntegerNode : AbstractNodeController
    {
        public StringToIntegerNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Convert a string to an integer. Result is set to 0 when the Value is not convertible to an int";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Value", typeof(string))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .DefaultValue(0)
                    .OnTrigger((a, v) =>
                    {
                        a.Value = v;
                        if(int.TryParse(a.TryConvertValue<string>(), out int result))
                            this.Outputs[0].Value = result;
                        else
                            this.Outputs[0].Value = 0; // Default value if parsing fails
                        
                    })
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Result", typeof(int))
                    .DefaultValue(0)
                    .Build()
            };
        }
    }
}