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
    [NodeLabel("AI/RAG/Add Knowledge")]
    [NodeDocumentation("Adds knowledge pieces to the specified knowledge base, with an option to vectorize the knowledge.")]
    public class AddKnowledgeNode : AbstractNodeController
    {
        private GraphAnchor knowledgeListIn;
        private GraphAnchor knowledgeIn;
        private GraphAnchor kbIn;
        private GraphAnchor vectorizeIn;
        private GraphAnchor triggerOutAnchor;

        private CancellationTokenSource cts;

        public AddKnowledgeNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor(string.Empty)
                    .OnTrigger(OnTrigger).Build(),
                CreateValueInAnchor("Knowledge Base", typeof(IKnowledgeBase))
                    .Tooltip("Knowledge base to ass knowledge to")
                    .ValueInteractable()
                    .Build(out this.kbIn),
                CreateValueInAnchor("Knowledge", typeof(IEnumerable<IKnowledgePiece>))
                    .Tooltip("Knowledge elements (list of chunks)")
                    .ValueInteractable()
                    .Build(out this.knowledgeListIn),
                CreateValueInAnchor("Vectorize Knowledge", typeof(bool))
                    .Tooltip("Check it if your knowledge needs to be vectorized.")
                    .ValueInteractable()
                    .Build(out this.vectorizeIn)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor(string.Empty)
                .Build(out this.triggerOutAnchor)
            };
        }

        private async void OnTrigger(GraphAnchor anchor, object newValue)
        {
            IKnowledgeBase kb = this.kbIn.TryConvertValue<IKnowledgeBase>();
            IEnumerable<IKnowledgePiece> knowledgeList = this.knowledgeListIn.TryConvertValue<IEnumerable<IKnowledgePiece>>();
            bool vectorize = this.vectorizeIn.TryConvertValue<bool>();

            //UnityEngine.Debug.Log(kb == null ? "kb is null" : "kb isn't null");
            //UnityEngine.Debug.Log(knowledge == null ? "knowledge is null" : "knowledge isn't null");
            //UnityEngine.Debug.Log(knowledgeList == null ? "knowledgeList is null" : "knowledgeList Count =" + knowledgeList.Count());
            //UnityEngine.Debug.Log("vectorize = " + vectorize);

            try
            {
                if (kb != null && knowledgeList != null)
                {
                    this.cts ??= new CancellationTokenSource();
                    await kb.AddKnowledge(knowledgeList, vectorize, this.cts.Token);
                }
            }
            catch
            {
                this.GraphController.Logger.LogError("[AddKnowledgeNode] Error adding knowledge to the knowledge base.");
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