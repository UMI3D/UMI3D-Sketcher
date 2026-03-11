using System.Text;

namespace com.inetum.agent.conversation
{
    public class Transcriptor : ITranscriptor
    {
        private readonly IAgent attachedAgent;

        private readonly StringBuilder transcriptionBuilder = new();

        private bool isTranscripting;

        public Transcriptor(IAgent attachedVirtualHuman)
        {
            this.attachedAgent = attachedVirtualHuman;
        }

        public bool IsTranscripting => isTranscripting;

        public void StartTranscription()
        {
            if (isTranscripting) return;

            attachedAgent.OnConversationReset += ResetTranscription;
            attachedAgent.OnStartSentence += AddTranscriptionEntry;
            attachedAgent.OnDiscussWith += AddTranscriptionEntry;

            isTranscripting = true;
        }

        public void StopTranscription()
        {
            if (!isTranscripting) return;

            attachedAgent.OnConversationReset -= ResetTranscription;
            attachedAgent.OnStartSentence -= AddTranscriptionEntry;
            attachedAgent.OnDiscussWith -= AddTranscriptionEntry;

            isTranscripting = false;
        }

        private void ResetTranscription()
        {
            transcriptionBuilder.Clear();
        }

        private void AddTranscriptionEntry(GeneratedAgentSentence newEntry)
        {
            string newLine = "Virtual Human : " + newEntry?.text ?? string.Empty;
            transcriptionBuilder.AppendLine(newLine);
        }

        private void AddTranscriptionEntry(ParticipantDiscussEventsArgs args)
        {
            if (args == null)
                throw new System.ArgumentNullException("args");

            string newLine = $"{args.participant?.Name ?? "Unknown user"} : {args.sentence}";
            transcriptionBuilder.AppendLine(newLine);
        }

        public string Transcription => transcriptionBuilder.ToString();
    }
}