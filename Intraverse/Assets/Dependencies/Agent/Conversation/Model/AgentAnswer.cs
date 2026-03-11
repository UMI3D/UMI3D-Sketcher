using System.Collections.Generic;
using System.Linq;

namespace com.inetum.agent.conversation
{
    public class AgentAnswer
    {
        public GeneratedAgentAnswer GeneratedAnswer { get; }

        public List<IConversationFile> AttachedFiles { get; }

        public IConversationParticipant RecipientParticipant { get; }

        public List<GeneratedAgentSentence> Sentences => this.GeneratedAnswer.sentences;

        public AgentAnswer(GeneratedAgentAnswer answer, IConversationParticipant participant, IEnumerable<IConversationFile> attachedFiles = null)
        {
            this.GeneratedAnswer = answer ?? throw new System.ArgumentNullException(nameof(answer));
            this.RecipientParticipant = participant ?? throw new System.ArgumentNullException(nameof(participant));
            this.AttachedFiles = attachedFiles?.ToList() ?? new();
        }
    }
}