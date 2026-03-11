using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Transcript
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Transcription/Reset Transcription")]
    public class ResetTranscriptionNode : AbstractAgentNode
    {
        private GraphAnchor transcriptionAnchor;

        public ResetTranscriptionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Reset a transcription. A transcription can created via Create Transcription node";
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
                    .Build()
            };
        }

        private void Generate(GraphAnchor anchor, object _)
        {
            Transcription t = this.transcriptionAnchor.TryConvertValue<Transcription>();

            t?.Reset();

            this.Outputs[0].TriggerObservers();
        }
    }
}