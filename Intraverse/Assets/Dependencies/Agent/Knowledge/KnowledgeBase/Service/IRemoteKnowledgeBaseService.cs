using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.knowledge
{
    public interface IRemoteKnowledgeBaseService
    {
        Task<IKnowledgeBase> CreateKnowledgeBase(string kbId, int? vectorSize, CancellationToken cancellationToken = default);

        Task<IKnowledgeBase> GetKnowledgeBase(string kbId, CancellationToken cancellationToken = default);

        Task AddKnowledge(string kbId, IKnowledgePiece knowledge, bool computeVector = false, CancellationToken cancellationToken = default);

        Task AddKnowledge(string kbId, IEnumerable<IKnowledgePiece> knowledge, bool computeVector = false, CancellationToken cancellationToken = default);

        Task ClearKnowledge(string kbId, CancellationToken cancellationToken = default);

        Task<int> Count(string kbId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<IKnowledgePiece>> GetAllKnowledge(string kbId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<VectorSearchResult>> Search(string kbId, double[] vector, int max, double threshold = 0, CancellationToken cancellationToken = default);
    }
}