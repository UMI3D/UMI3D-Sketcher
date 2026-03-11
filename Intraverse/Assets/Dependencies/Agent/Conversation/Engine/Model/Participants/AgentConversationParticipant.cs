namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Represents a participant in a conversation who is a virtual human.
    /// </summary>
    public class AgentConversationParticipant : IConversationParticipant
    {
        /// <summary>
        /// Unique ID of the VirtualHuman.
        /// </summary>
        public string Id => Agent.Name;

        /// <summary>
        /// Gets the name of the virtual human.
        /// </summary>
        public string Name => Agent.Name;

        /// <summary>
        /// Gets a description of the virtual human's aspect.
        /// </summary>
        public string Description => "Assistant";

        /// <summary>
        /// Gets the virtual human associated with this participant.
        /// </summary>
        public IAgent Agent { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentConversationParticipant"/> class.
        /// </summary>
        /// <param name="agent">The virtual human to associate with this participant.</param>
        public AgentConversationParticipant(IAgent agent)
        {
            Agent = agent ?? throw new System.ArgumentNullException(nameof(agent));
        }
    }
}