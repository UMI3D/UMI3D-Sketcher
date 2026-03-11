using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.UtilityNumber
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Utility/Number/Float")]
    public class FloatNode : AbstractNodeController
    {
        public FloatNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Create a float";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("", typeof(float))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .DefaultValue(0f)
                    .OnTrigger((a, v) =>
                    {
                        a.Value = v;
                        this.Outputs[0].Value = GraphObjectConverter.TryConvert<float>(v);
                    })
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Value", typeof(float))
                    .DefaultValue(0f)
                    .Build()
            };
        }
    }
}
