using com.inetum.agent.knowledge;
using Intraverse.Common.Services;
using Intraverse.Common.Services.Metadata;

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.AI.RAG
{
    public class RemoteKnowledgeBaseService : IRemoteKnowledgeBaseService
    {
        private readonly IMetaDataService metadataService;

        public RemoteKnowledgeBaseService(IMetaDataService metadataManager)
        {
            this.metadataService = metadataManager;
        }

        public async Task AddKnowledge(string kbId, IKnowledgePiece knowledge, bool computeVector = false, CancellationToken cancellationToken = default)
        {
            var knowledgeMetadata = new Metadata()
            {
                Data = knowledge.Text,
                Vector = knowledge.EmbeddingVector?.Select(x => (float)x).ToArray()
            };

            await this.metadataService.InsertAddonData(kbId, knowledgeMetadata);
        }

        public async Task AddKnowledge(string kbId, IEnumerable<IKnowledgePiece> knowledge, bool computeVector = false, CancellationToken cancellationToken = default)
        {
            var knowledgeMetadatas = knowledge.Select(knowledge =>
                new Metadata()
                {
                    Data = knowledge.Text,
                    Vector = knowledge.EmbeddingVector?.Select(x => (float)x).ToArray()
                }).ToList();

            foreach (Metadata km in knowledgeMetadatas)
            {
                await this.metadataService.InsertAddonData(kbId, km);
            }
        }

        public async Task ClearKnowledge(string kbId, CancellationToken cancellationToken = default)
        {
            await this.metadataService.DeleteAllAddonData(kbId);
        }

        public async Task<int> Count(string kbId, CancellationToken cancellationToken = default)
        {
            return (await this.metadataService.GetAllAddonData(kbId))?.Count() ?? 0;
        }

        public async Task<IKnowledgeBase> CreateKnowledgeBase(string kbId, int? vectorSize, CancellationToken cancellationToken = default)
        {
            var defaultMetadataForCreation = new Metadata()
            {
                Data = "Init text."
            };

            if (vectorSize.HasValue)
            {
                defaultMetadataForCreation.Vector = new float[vectorSize.Value];
            }

            MetadataInsertResult createdMetadata = await this.metadataService.InsertAddonData(kbId, defaultMetadataForCreation);

            if (vectorSize.HasValue)
            {
                await this.metadataService.InitializeSemanticSearch(kbId, vectorSize.Value);
            }

            await this.metadataService.DeleteAddonData(kbId, createdMetadata.Id);

            return new RemoteKnowledgeBase(kbId, this);
        }

        public async Task<IReadOnlyList<IKnowledgePiece>> GetAllKnowledge(string kbId, CancellationToken cancellationToken = default)
        {
            List<Metadata> metadatas = await this.metadataService.GetAllAddonData(kbId);
            return metadatas.Select(x => new KnowledgePiece() { Text = x.Data, EmbeddingVector = x.Vector?.Select(x => (double)x).ToArray() }).ToList().AsReadOnly();
        }

        public Task<IKnowledgeBase> GetKnowledgeBase(string kbId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IKnowledgeBase>(new RemoteKnowledgeBase(kbId, this));
        }

        public async Task<IReadOnlyList<VectorSearchResult>> Search(string kbId, double[] vector, int max, double threshold = 0, CancellationToken cancellationToken = default)
        {
            MetadataAddonRequestBySimilaritySettings settings = new()
            {
                threshold = (float)threshold,
                resultNumber = max
            };

            List<MetadataSearchResult> results = await this.metadataService.GetAddonDataBySimilarity(kbId, vector, settings);

            return results.Select(x => new VectorSearchResult()
            {
                knowledge = new KnowledgePiece() { Text = x.Document.Data, EmbeddingVector = x.Document.Vector?.Select(x => (double)x).ToArray() },
                proximity = x.SimilarityScore
            }).ToList().AsReadOnly();
        }

        private class KnowledgePiece : IKnowledgePiece
        {
            public string Text { get; set; }
            public double[] EmbeddingVector { get; set; }

            public override string ToString() => this.Text;
        }
    }
}