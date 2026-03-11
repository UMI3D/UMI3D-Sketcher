using System;
using System.Linq;
using System.Text;

namespace com.inetum.agent.conversation
{
    public class ConversationTranscriptor : ITranscriptor
    {
        private readonly IConversation conversation;

        public ConversationTranscriptor(IConversation conversation)
        {
            this.conversation = conversation ?? throw new ArgumentNullException(nameof(conversation));
        }

        public bool IsTranscripting { get; private set; }

        public string Transcription => IsTranscripting ? conversation.MessageHistory.Aggregate(new StringBuilder(), (b, y) => b.AppendLine(y.Display())).ToString() : string.Empty;

        public void StartTranscription()
        {
            IsTranscripting = true;
        }

        public void StopTranscription()
        {
            IsTranscripting = false;
        }
    }
}