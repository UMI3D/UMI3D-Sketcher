using Intraverse.GraphEditor.Common.Interface;

namespace Intraverse.GraphEditor.Common.Model
{
    public class GraphVariable : GraphNamedEntity
    {
        public GraphVariableType GraphVariableType { get; set; }

        public GraphVariable() { }

        public GraphVariable(GraphVariable copy) : base(copy)
        {
            this.GraphVariableType = copy.GraphVariableType;
        }
    }
}

