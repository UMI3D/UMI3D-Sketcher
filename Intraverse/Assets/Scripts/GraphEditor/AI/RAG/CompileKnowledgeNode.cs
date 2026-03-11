using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Intraverse.GraphEditor.AI.RAG
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("AI/RAG/Compile Knowledge")]
    [NodeDocumentation("Retrieves and compiles all knowledge pieces from a knowledge base.")]
    public class CompileKnowledgeNode : AbstractNodeController
    {
        private GraphAnchor triggerInAnchor;
        private GraphAnchor kbInAnchor;

        private GraphAnchor triggerOutAnchor;
        private GraphAnchor knowledgeOutAnchor;

        private CancellationTokenSource cts;

        public CompileKnowledgeNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor(string.Empty)
                    .OnTrigger(OnTrigger)
                    .Build(out this.triggerInAnchor),
                CreateValueInAnchor("Knowledge Base", typeof(IKnowledgeBase))
                    .Tooltip("Knowledge Base to compile the knowledge from.")
                    .ValueInteractable()
                    .Build(out this.kbInAnchor),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor(string.Empty)
                .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Knowledge", typeof(string))
                    .Tooltip("All compiled knowledge from the KB")
                    .Build(out this.knowledgeOutAnchor)
            };
        }

        private async void OnTrigger(GraphAnchor anchor, object newValue)
        {
            IKnowledgeBase kb = this.kbInAnchor.TryConvertValue<IKnowledgeBase>();

            StringBuilder stringBuilder = new();

            try
            {
                if (kb != null)
                {
                    this.cts ??= new CancellationTokenSource();
                    IReadOnlyList<IKnowledgePiece> allKnowledge = await kb.GetAllKnowledge(this.cts.Token);

                    foreach (IKnowledgePiece k in allKnowledge)
                    {
                        stringBuilder.AppendLine(k.Text + "\n");
                    }
                }

                this.knowledgeOutAnchor.Value = stringBuilder.ToString();
                this.knowledgeOutAnchor.TriggerObservers();
            }
            catch
            {
                // Ignore exceptions
                this.GraphController.Logger.LogError("[CompileKnowledgeNode] Error compiling knowledge from knowledge base.");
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