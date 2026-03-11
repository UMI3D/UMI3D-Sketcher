using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Transcript
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Transcription/Add Transcription Entry")]
    public class AddTranscriptionEntryNode : AbstractAgentNode
    {
        private GraphAnchor transcriptionAnchor, entryAnchor;

        public AddTranscriptionEntryNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Add a text entry to a transcription. A transcription can created via Create Transcription node";
            base.DefineNode();
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(AddEntry)
                    .Build(),
                CreateValueInAnchor("Transcription", typeof(Transcription))
                    .Build(out this.transcriptionAnchor),
                CreateValueInAnchor("Entry", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Text to add to the transcription")
                    .Build(out this.entryAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void AddEntry(GraphAnchor anchor, object _)
        {
            Transcription t = this.transcriptionAnchor.TryConvertValue<Transcription>();
            string entry = this.entryAnchor.TryConvertValue<string>();

            t?.AddEntry(entry);

            this.Outputs[0].TriggerObservers();
        }
    }
}