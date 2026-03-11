namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Defines the interface for a participant in a conversation.
    /// </summary>
    public interface IConversationParticipant : INameable
    {
        /// <summary>
        /// Unique identifier of the paricipant.
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Gets a description of the conversation participants.
        /// </summary>
        string Description { get; }
    }
}