namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/Or")]
    public class OrNode : AbstractLogicNode
    {
        public OrNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.Outputs[0].Name = "A || B";
        }

        protected override bool Compute(bool a, bool b) => a || b;

        protected override string GetTooltip() => "Returns true if A or B are true, otherwise false";
    }
}

