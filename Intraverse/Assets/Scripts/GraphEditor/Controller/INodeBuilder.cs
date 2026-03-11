using Intraverse.GraphEditor.Controller.Interface;

namespace Intraverse.GraphEditor.Controller
{
    public interface INodeBuilder
    {
        INodeController InstantiateNode(System.Type type, IGraphController controller);
    }
}

