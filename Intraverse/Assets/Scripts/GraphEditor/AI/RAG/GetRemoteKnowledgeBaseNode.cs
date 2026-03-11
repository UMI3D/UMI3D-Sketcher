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
    [NodeLabel("AI/RAG/Get Remote Knowledge Base")]
    [NodeDocumentation("Get a remote knowledge base instance that can be used to store and retrieve knowledge pieces using a knowledge base.\n" +
                       "For now this node will only work when deployed to the portal or for a graph in a deployed Intraverse World.")]
    public class GetRemoteKnowledgeBaseNode : AbstractNodeController
    {
        private GraphAnchor triggerInAnchor;
        private GraphAnchor idInAnchor;
        private GraphAnchor kbOutAnchor;
        private GraphAnchor triggerOutAnchor;

        private CancellationTokenSource cts;

        private IRemoteKnowledgeBaseService remoteKnowledgeBaseService;

        public GetRemoteKnowledgeBaseNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.remoteKnowledgeBaseService = this.ServiceProvider.GetService(typeof(IRemoteKnowledgeBaseService)) as IRemoteKnowledgeBaseService;

            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(out this.triggerInAnchor),
                CreateValueInAnchor("Id", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Knowledge Base Id (see in workspace management)")
                    .Build(out this.idInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Knowledge Base", typeof(IKnowledgeBase))
                    .Tooltip("Knowledge Base instance")
                    .Build(out this.kbOutAnchor)
            };
        }

        protected async void OnTrigger(GraphAnchor anchor, object newValue)
        {
            string id = this.idInAnchor.TryConvertValue<string>();

            try
            {
                this.cts ??= new CancellationTokenSource();
                IKnowledgeBase remoteKb = await this.remoteKnowledgeBaseService.GetKnowledgeBase(id, this.cts.Token);
                this.kbOutAnchor.Value = remoteKb;
                this.cts = null;
            }
            catch
            {
                this.GraphController.Logger.LogError($"[GetRemoteKnowledgeBase] Error retrieving remote knowledge base with id '{id}'");
                this.kbOutAnchor.Value = null;
            }
            finally
            {
                this.cts?.Dispose();
                this.cts = null;
                this.kbOutAnchor.TriggerObservers();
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