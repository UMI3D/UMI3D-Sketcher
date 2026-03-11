namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Default implementation of a user participant in a conversation.
    /// </summary>
    public class UserConversationParticipant : IUserConversationParticipant
    {
        public virtual string Id { get; private set; }

        public virtual string Name { get; private set; }

        public virtual string Description { get; private set; }
    }
}