
namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/Xor")]
    public class XorNode : AbstractLogicNode
    {
        public XorNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.Outputs[0].Name = "A ^ B";
        }

        protected override bool Compute(bool a, bool b) => (a && !b) || (!a && b);

        protected override string GetTooltip() => "Returns true if A or B are true but not at the same time, otherwise false";
    }
}