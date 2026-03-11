using com.inetum.agent.knowledge;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

using System.Collections.Generic;

namespace Intraverse.GraphEditor.AI.RAG
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("AI/RAG/Convert Text to Knowledge")]
    [NodeDocumentation("Splits a given string into smaller chunks of knowledge pieces for further processing.")]
    public class ConvertTextToKnowledgeNode : AbstractNodeController
    {
        private GraphAnchor stringInAnchor;
        private GraphAnchor chunksOutAnchor;

        public ConvertTextToKnowledgeNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Text", typeof(string))
                    .Tooltip("Text to be transformed in pieces of knowledge (chunks).")
                    .OnTrigger(OnTrigger)
                    .ValueInteractable()
                    .Build(out this.stringInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("Knowledge", typeof(IEnumerable<IKnowledgePiece>))
                    .Tooltip("List of knowledge pieces (chunks).")
                    .Build(out this.chunksOutAnchor)
            };
        }

        private void OnTrigger(GraphAnchor anchor, object newValue)
        {
            string text = newValue?.ToString();

            try
            {
                List<IKnowledgePiece> result = !string.IsNullOrEmpty(text) ? new(TextChunkingUtils.ToTextChunks(text)) : new();
                this.chunksOutAnchor.Value = result;
            }
            catch
            {
                this.GraphController.Logger.LogError($"[StringToChunks] Error while chunking string.");
                this.chunksOutAnchor.Value = new IKnowledgePiece[0];
            }
            finally
            {
                this.chunksOutAnchor.TriggerObservers();
            }
        }
    }
}