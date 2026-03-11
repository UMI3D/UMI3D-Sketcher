namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/Nand")]
    public class NandNode : AndNode
    {
        public NandNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.Outputs[0].Name = "!(A && B)";
        }

        protected override bool Compute(bool a, bool b) => !base.Compute(a, b);
    }
}
