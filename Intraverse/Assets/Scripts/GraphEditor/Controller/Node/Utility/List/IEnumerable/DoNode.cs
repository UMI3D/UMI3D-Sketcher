namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/Do")]
    public class DoNode : IEnumerableNode
    {
        public DoNode(IGraphController controller) : base(controller)
        { }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Loop through a list of element and wait for the step input to be triggered to end each step";
        }
    }
}