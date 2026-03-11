using System;
using System.Collections.Generic;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Interface representing the conversation service.
    /// </summary>
    public interface IConversationService
    {
        /// <summary>
        /// Gets the list of conversations.
        /// </summary>
        IReadOnlyList<IConversation> Conversations { get; }

        event Action<IConversation> ConversationCreated;

        event Action<IConversation> ConversationDeleted;

        /// <summary>
        /// Creates a new conversation.
        /// </summary>
        /// <param name="startDate">The start date of the conversation.</param>
        /// <returns>The created conversation.</returns>
        IConversation CreateConversation(DateTime startDate);

        /// <summary>
        /// Delete a conversation and removes it from the list.
        /// </summary>
        /// <param name="conversation">The conversation to delete.</param>
        void DeleteConversation(IConversation conversation);

        /// <summary>
        /// Gets a conversation by its start date.
        /// </summary>
        /// <param name="startDate">The start date of the conversation.</param>
        /// <returns>The conversation with the specified start date, or null if not found.</returns>
        IConversation GetConversationByStartDate(DateTime startDate);

        /// <summary>
        /// Gets conversations in which a participant is involved.
        /// </summary>
        /// <param name="participant">The participant to search for.</param>
        /// <returns>A collection of conversations that include the specified participant.</returns>
        IEnumerable<IConversation> GetConversationsByParticipant(IConversationParticipant participant);

        /// <summary>
        /// Gets conversations by a participant's name.
        /// </summary>
        /// <param name="participantName">The name of the participant to search for.</param>
        /// <returns>A collection of conversations that include a participant with the specified name.</returns>
        IEnumerable<IConversation> GetConversationsByParticipantName(string participantName);
    }
}