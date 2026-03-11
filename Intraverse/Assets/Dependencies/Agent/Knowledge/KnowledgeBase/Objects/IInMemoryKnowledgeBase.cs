using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.knowledge
{
    public interface IInMemoryKnowledgeBase : IKnowledgeBase
    {
        Task<IReadOnlyList<VectorSearchResult>> Search(string text, int max, double threshold = 0, CancellationToken cancellationToken = default);
    }
}