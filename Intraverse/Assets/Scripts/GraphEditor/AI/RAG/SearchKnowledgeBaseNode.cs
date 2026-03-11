using com.inetum.agent.gpt;
using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.AI.RAG
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("AI/RAG/Search Knowledge Base")]
    [NodeDocumentation("Searches a knowledge base for pieces of knowledge similar to the provided text input using vector embeddings.")]
    public class SearchKnowledgeBaseNode : AbstractNodeController
    {
        private GraphAnchor kbInAnchor, searchedInAnchor, maxResultsInAnchor, thresholdInAnchor, shouldWaitInAnchor;

        private GraphAnchor onSearchStartedOutAnchor, onSearchFinishedOutAnchor, resultsOutAnchor;
        private ILLMEmbeddingService embeddingService;

        private CancellationTokenSource cts;

        public SearchKnowledgeBaseNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Knowledge Base", typeof(IKnowledgeBase))
                    .ValueInteractable()
                    .Tooltip("Searched Knowledge Base")
                    .DefaultValue(string.Empty)
                    .Build(out this.kbInAnchor),
                CreateValueInAnchor("Search text", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Text searched for similarity comparison")
                    .DefaultValue(string.Empty)
                    .Build(out this.searchedInAnchor),
                CreateValueInAnchor("Max results", typeof(int))
                    .ValueInteractable()
                    .DefaultValue(1)
                    .Tooltip("Maximum number of results")
                    .Build(out this.maxResultsInAnchor),
                CreateValueInAnchor("Threshold", typeof(float))
                    .Tooltip("Similarity threshold [0;1].")
                    .DefaultValue(0.75)
                    .ValueInteractable()
                    .Build(out this.thresholdInAnchor),
                CreateValueInAnchor("Force Wait", typeof(bool))
                    .Tooltip("If true, this node will block the execution while waiting for an answer. \nDon't activate this option if not required.")
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.shouldWaitInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.onSearchStartedOutAnchor),
                CreateTriggerOutAnchor("On Found Results")
                    .Build(out this.onSearchFinishedOutAnchor),
                CreateValueOutAnchor("Results", typeof(IEnumerable<string>))
                    .Tooltip("Knowledge results as a list of strings.")
                    .Build(out this.resultsOutAnchor)
            };
        }

        private void OnTrigger(GraphAnchor anchor, object _)
        {
            bool shouldWait = this.shouldWaitInAnchor.TryConvertValue<bool>();
            if (shouldWait)
            {
                Search().Wait();
            }
            else
            {
                _ = Search();
            }
        }

        private async Task Search()
        {
            IKnowledgeBase kb = this.kbInAnchor.TryConvertValue<IKnowledgeBase>();
            string searchedText = this.searchedInAnchor.TryConvertValue<string>();
            int maxResults = this.maxResultsInAnchor.TryConvertValue<int>();
            float threshold = this.thresholdInAnchor.TryConvertValue<float>();

            this.embeddingService ??= this.ServiceProvider.GetService(typeof(ILLMEmbeddingService)) as ILLMEmbeddingService;

            this.onSearchStartedOutAnchor.TriggerObservers();

            try
            {
                this.cts ??= new CancellationTokenSource();
                double[] embeddedText = await this.embeddingService.CreateVectorEmbedding(searchedText, this.cts.Token);

                IReadOnlyList<VectorSearchResult> results = await kb.Search(embeddedText, maxResults, threshold, this.cts.Token);

                this.resultsOutAnchor.Value = results.Select(x => x.knowledge.Text).ToList();
            }
            catch (Exception e)
            {
                this.GraphController.Logger.LogError($"[SearchKnowledgeBaseNode] Error searching knowledge base: {e.Message}");
                this.resultsOutAnchor.Value = Enumerable.Empty<string>();
            }
            finally
            {
                this.onSearchFinishedOutAnchor.TriggerObservers();
                this.cts?.Dispose();
                this.cts = null;
            }
        }

        public override void OnDelete()
        {
            this.cts?.Cancel();
            this.cts?.Dispose();
        }
    }
}