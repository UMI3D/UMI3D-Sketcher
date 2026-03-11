using dtm.process.nodes;
using System.Collections.Generic;

namespace dtm.process
{
    /// <summary>
    /// Defines a <see cref="AbstractProcessNode"/> which choose a certain node or nodes among the normal <see cref="AbstractProcessNode.GetNextNodes()"/>.
    /// </summary>
    public interface ISwitchNode
    {
        abstract List<AbstractProcessNode> GetNextNodes();
    }
}