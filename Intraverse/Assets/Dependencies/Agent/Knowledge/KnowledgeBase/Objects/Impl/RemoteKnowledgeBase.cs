using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.knowledge
{
    /// <summary>
    /// Wrapper around a remote knowledge base service to access a knowledge base stored remotely.
    /// </summary>
    public class RemoteKnowledgeBase : IKnowledgeBase
    {
        public string Id { get; private set; }

        private readonly IRemoteKnowledgeBaseService remoteKnowledgeBaseService;

        public RemoteKnowledgeBase(string kbId, IRemoteKnowledgeBaseService remoteKnowledgeBaseService)
        {
            this.Id = kbId;
            this.remoteKnowledgeBaseService = remoteKnowledgeBaseService;
        }

        public Task AddKnowledge(IKnowledgePiece knowledge, bool computeVector = false, CancellationToken cancellationToken = default)
            => this.remoteKnowledgeBaseService.AddKnowledge(this.Id, new[] { knowledge }, computeVector, cancellationToken);

        public Task AddKnowledge(IEnumerable<IKnowledgePiece> knowledge, bool computeVector = false, CancellationToken cancellationToken = default)
            => this.remoteKnowledgeBaseService.AddKnowledge(this.Id, knowledge, computeVector, cancellationToken);

        public Task ClearKnowledge(CancellationToken cancellationToken = default)
            => this.remoteKnowledgeBaseService.ClearKnowledge(this.Id, cancellationToken);

        public Task<int> Count(CancellationToken cancellationToken = default)
            => this.remoteKnowledgeBaseService.Count(this.Id, cancellationToken);

        public Task<IReadOnlyList<IKnowledgePiece>> GetAllKnowledge(CancellationToken cancellationToken = default)
            => this.remoteKnowledgeBaseService.GetAllKnowledge(this.Id, cancellationToken);

        public Task<IReadOnlyList<VectorSearchResult>> Search(double[] vector, int max, double threshold = 0, CancellationToken cancellationToken = default)
            => this.remoteKnowledgeBaseService.Search(this.Id, vector, max, threshold, cancellationToken);
    }
}