namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/Nor")]
    public class NorNode : OrNode
    {
        public NorNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.Outputs[0].Name = "!(A || B)";
        }

        protected override bool Compute(bool a, bool b) => !base.Compute(a, b);
    }
}

