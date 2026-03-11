using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.knowledge
{
    public interface IKnowledgeBase
    {
        Task AddKnowledge(IKnowledgePiece knowledge, bool computeVector = false, CancellationToken cancellationToken = default);

        Task AddKnowledge(IEnumerable<IKnowledgePiece> knowledge, bool computeVector = false, CancellationToken cancellationToken = default);

        Task ClearKnowledge(CancellationToken cancellationToken = default);

        Task<int> Count(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<IKnowledgePiece>> GetAllKnowledge(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<VectorSearchResult>> Search(double[] vector, int max, double threshold = 0, CancellationToken cancellationToken = default);
    }
}