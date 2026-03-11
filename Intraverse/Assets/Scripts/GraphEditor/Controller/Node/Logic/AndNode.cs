namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/And")]
    public class AndNode : AbstractLogicNode
    {
        public AndNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.Outputs[0].Name = "A && B";
        }

        protected override bool Compute(bool a, bool b) => a && b;

        protected override string GetTooltip() => "Returns true if A and B are true, otherwise false";
    }
}
