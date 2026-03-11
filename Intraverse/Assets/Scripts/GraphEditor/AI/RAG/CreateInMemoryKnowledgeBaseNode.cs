using com.inetum.agent.gpt;
using com.inetum.agent.knowledge;
using com.inetum.agent.utils.logging;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.AI.RAG
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("AI/RAG/Create Local Knowledge Base")]
    [NodeDocumentation("Creates an in-memory knowledge base instance that can be used to store and retrieve knowledge pieces locally during runtime.")]
    public class CreateInMemoryKnowledgeBaseNode : AbstractNodeController
    {
        private GraphAnchor kbOutAnchor;

        private IInMemoryKnowledgeBase kb;

        public CreateInMemoryKnowledgeBaseNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            ILogger logger = this.ServiceProvider.GetService(typeof(ILogger)) as ILogger;
            ILLMEmbeddingService embeddingService = this.ServiceProvider.GetService(typeof(ILLMEmbeddingService)) as ILLMEmbeddingService;
            this.kb = new InMemoryKnowledgeBase(embeddingService, logger);

            this.InternalInputs = new List<GraphAnchor>()
            {
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                // Output anchor for the KnowledgeBase instance
                CreateValueOutAnchor("Knowledge Base", typeof(IInMemoryKnowledgeBase))
                    .DefaultValue(this.kb)
                    .Tooltip("KnowledgeBase instance")
                    .Build(out this.kbOutAnchor)
            };
        }
    }
}