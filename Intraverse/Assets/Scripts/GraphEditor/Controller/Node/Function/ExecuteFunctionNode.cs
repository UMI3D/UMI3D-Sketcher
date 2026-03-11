using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.Function
{
    [NodeLabel("Function/Execute Function")]
    [NodeFilters(NodeFilters.CORE)]
    public class ExecuteFunctionNode : AbstractExecuteFunctionNode
    {
        public ExecuteFunctionNode(IGraphController controller) : base(controller)
        {
        }
    }
}