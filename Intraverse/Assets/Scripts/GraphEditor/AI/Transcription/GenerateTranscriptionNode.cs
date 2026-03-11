using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Transcript
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Transcription/Generate Transcription")]
    public class GenerateTranscriptionNode : AbstractAgentNode
    {
        private GraphAnchor transcriptionAnchor, resultAnchor;

        public GenerateTranscriptionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Generate a text from a transcription. A transcription can created via Create Transcription node";
            base.DefineNode();
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Generate)
                    .Build(),
                CreateValueInAnchor("Transcription", typeof(Transcription))
                    .Build(out this.transcriptionAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Result", typeof(string))
                    .Tooltip("Transcription text")
                    .Build(out this.resultAnchor)
            };
        }

        private void Generate(GraphAnchor anchor, object _)
        {
            Transcription t = this.transcriptionAnchor.TryConvertValue<Transcription>();

            this.resultAnchor.Value = t?.GenerateEntry() ?? string.Empty;

            this.Outputs[0].TriggerObservers();
        }
    }
}