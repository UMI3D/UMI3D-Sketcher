using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using System.Threading;

namespace Intraverse.GraphEditor.AI.RAG
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("AI/RAG/Clear Knowledge Base")]
    [NodeDocumentation("Clears all knowledge pieces from the specified knowledge base.")]
    public class ClearKnowledgeBaseNode : AbstractNodeController
    {
        private GraphAnchor kbInAnchor;
        private GraphAnchor triggerOutAnchor;

        private CancellationTokenSource cts;

        public ClearKnowledgeBaseNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(ClearKb)
                    .Build(),
                CreateValueInAnchor("Knowledge Base", typeof(IKnowledgeBase))
                    .Tooltip("Knowledge Base instance")
                    .Build(out this.kbInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor)
            };
        }

        private async void ClearKb(GraphAnchor anchor, object _)
        {
            IKnowledgeBase kb = this.kbInAnchor.TryConvertValue<IKnowledgeBase>();

            try
            {
                if (kb is not null)
                {
                    this.cts ??= new CancellationTokenSource();
                    await kb.ClearKnowledge(this.cts.Token);
                }
            }
            catch
            {
                // Handle exceptions if necessary
                this.GraphController.Logger.LogError("[ClearKnowledgeBaseNode] Error clearing knowledge base.");
            }
            finally
            {
                this.cts?.Dispose();
                this.cts = null;
                this.triggerOutAnchor.TriggerObservers();
            }
        }

        public override void OnDelete()
        {
            this.cts?.Cancel();
            this.cts?.Dispose();
        }
    }
}