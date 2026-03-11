namespace com.inetum.agent.conversation
{
    public interface ITranscriptorFactory
    {
        ITranscriptor CreateTranscriptor(IConversation conversation);

        ITranscriptor CreateTranscriptor(IAgent virtualHuman);
    }

    [Singleton]
    public class TranscriptorFactory : ITranscriptorFactory
    {
        public ITranscriptor CreateTranscriptor(IAgent virtualHuman)
        {
            return new Transcriptor(virtualHuman);
        }

        public ITranscriptor CreateTranscriptor(IConversation conversation)
        {
            return new ConversationTranscriptor(conversation);
        }
    }
}