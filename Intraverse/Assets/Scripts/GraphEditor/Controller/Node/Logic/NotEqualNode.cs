namespace Intraverse.GraphEditor.Controller.Node.Logic
{
    [NodeLabel("Logic/Not Equal")]
    public class NotEqualNode : EqualNode
    {
        public NotEqualNode(IGraphController controller) : base(controller)
        {
        }

        protected override string GetOutputName() => "A != B";

        protected override string GetTooltip() => "Check if two objects are different";

        protected override bool InternalCompute(object a, object b) => !base.InternalCompute(a, b);
    }
}