using com.inetum.agent.gpt;
using com.inetum.agent.utils.logging;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

// BASED ON https://crispycode.net/chat-with-your-documents-using-openai-embeddings-in-dotnet-c-sharp/

namespace com.inetum.agent.knowledge
{
    public class InMemoryKnowledgeBase : IInMemoryKnowledgeBase // was a scriptable object before
    {
        private readonly List<IKnowledgePiece> knowledgeList = new();

        private readonly ILLMEmbeddingService llmEmbeddingService;
        private readonly ILogger logger;

        public InMemoryKnowledgeBase(ILLMEmbeddingService llmEmbeddngService, ILogger logger)
        {
            this.llmEmbeddingService = llmEmbeddngService;
            this.logger = logger;
        }

        public Task ClearKnowledge(CancellationToken cancellationToken = default)
        {
            this.knowledgeList.Clear();
            return Task.CompletedTask;
        }

        public Task<int> Count(CancellationToken cancellationToken = default) => Task.FromResult(this.knowledgeList.Count);

        public static double Cosine(IEnumerable<double> values, IEnumerable<double> other) => RAGUtils.CosineSimilarityUnnormalized(values, other);

        /// <summary>
        /// Search an relevant text piece in the knowledge base.
        /// </summary>
        /// <param name="text">text to search from, used as input/</param>
        /// <param name="max">Max number of results to look for.</param>
        /// <param name="threshold"> Its a non-normalized cosine search.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<IReadOnlyList<VectorSearchResult>> Search(double[] vector, int max, double threshold = 0, CancellationToken cancellationToken = default)
        {
            if (vector == null || vector.Length == 0 || max == 0 || this.knowledgeList.Count == 0)
                return new VectorSearchResult[0];

            if (max < 0)
                throw new ArgumentOutOfRangeException(nameof(max));

            try
            {
                IEnumerable<VectorSearchResult> results_to_sort = this.knowledgeList.Select(l => new VectorSearchResult() { knowledge = l, proximity = Cosine(vector, l.EmbeddingVector) }).Where(l => l.proximity >= threshold);

                var results = results_to_sort.OrderByDescending(o => o.proximity).Take(max).ToList();
                return results.AsReadOnly();
            }
            catch (Exception e) when ((e is AggregateException && e.InnerException is HttpRequestException)
                                        || e is HttpRequestException) // can happen if embedding of input fails
            {
                // do nothing but log.
                this.logger.LogError($"[KnowledgeBase] Embedding failed. Cannot find relevant knowledge chunks. Cause:\n" + e.Message);
                return new VectorSearchResult[0];
            }
        }

        /// <summary>
        /// Search an relevant text piece in the knowledge base.
        /// </summary>
        /// <param name="text">text to search from, used as input/</param>
        /// <param name="max">Max number of results to look for.</param>
        /// <param name="threshold"> Its a non-normalized cosine search.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<IReadOnlyList<VectorSearchResult>> Search(string text, int max, double threshold = 0, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text) || max == 0 || this.knowledgeList.Count == 0)
                return new VectorSearchResult[0];

            if (max < 0)
                throw new ArgumentOutOfRangeException(nameof(max));

            double[] vector = await this.llmEmbeddingService.CreateVectorEmbedding(text, cancellationToken);

            return await Search(vector, max, threshold, cancellationToken);
        }

        public Task<IReadOnlyList<IKnowledgePiece>> GetAllKnowledge(CancellationToken cancellationToken = default)
        {
            if (this.knowledgeList != null)
            {
                IReadOnlyList<IKnowledgePiece> readOnlyList = this.knowledgeList.ToList().AsReadOnly();
                return Task.FromResult(readOnlyList);
            }
            else
            {
                IReadOnlyList<IKnowledgePiece> empty = null;
                return Task.FromResult(empty);
            }
        }

        public async Task AddKnowledge(IKnowledgePiece knowledge, bool computeVector = false, CancellationToken cancellationToken = default)
        {
            if (knowledge == null)
            {
                throw (new ArgumentNullException(nameof(knowledge)));
            }

            if (computeVector)
            {
                try
                {
                    double[] vector = await this.llmEmbeddingService.CreateVectorEmbedding(knowledge.Text, cancellationToken);
                    knowledge.EmbeddingVector = vector;
                    this.knowledgeList.Add(knowledge);
                }
                catch (Exception e) when ((e is AggregateException && e.InnerException is HttpRequestException)
                                            || e is HttpRequestException) // can happen if embedding of input fails
                {
                    this.logger.LogWarning("Creating embedding vector for a chunk has failed. Reason:\n" + e.Message);
                    // skip adding chunks if embedding request failed
                }
            }
            else
                this.knowledgeList.Add(knowledge);
        }

        public async Task AddKnowledge(IEnumerable<IKnowledgePiece> knowledge, bool computeVector = false, CancellationToken cancellationToken = default)
        {
            foreach (IKnowledgePiece k in knowledge)
                await AddKnowledge(k, computeVector, cancellationToken);
        }
    }
}