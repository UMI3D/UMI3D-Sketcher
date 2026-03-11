using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.Controller;

using System.Text;

namespace Intraverse.GraphEditor.AI.Transcript
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Transcription/Create Transcription")]
    public class CreateTranscriptionNode : AbstractAgentNode
    {
        public CreateTranscriptionNode(IGraphController controller) : base(controller)
        {
            this.Outputs[0].Value = new Transcription();
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Create a transcription. Can be used with Add Transcription Entry, Generate Transcription and Reset Transcription nodes.";
            base.DefineNode();
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new();

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Transcription", typeof(Transcription))
                    .Build()
            };
        }
    }

    public class Transcription
    {
        private StringBuilder transcription;

        public Transcription() => this.transcription = new();

        public void Reset() => this.transcription.Clear();

        public void AddEntry(string entry) => this.transcription.AppendLine(entry);

        public string GenerateEntry() => this.transcription.ToString();
    }
}