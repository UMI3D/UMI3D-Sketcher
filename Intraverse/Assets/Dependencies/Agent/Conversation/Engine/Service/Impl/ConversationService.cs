using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Class representing a service to manage conversations.
    /// </summary>
    [Singleton]
    public class ConversationService : IConversationService
    {
        private readonly List<IConversation> conversations = new();
        public IReadOnlyList<IConversation> Conversations => conversations;

        public event System.Action<IConversation> ConversationCreated;

        public event System.Action<IConversation> ConversationDeleted;

        /// <summary>
        /// Creates a new conversation and adds it to the list.
        /// </summary>
        /// <param name="startDate">The start date of the conversation.</param>
        /// <returns>The created conversation.</returns>
        public IConversation CreateConversation(DateTime startDate)
        {
            Conversation conversation = new(startDate);
            conversations.Add(conversation);
            ConversationCreated?.Invoke(conversation);
            return conversation;
        }

        /// <summary>
        /// Delete a conversation and removes it from the list.
        /// </summary>
        /// <param name="conversation">The conversation to delete.</param>
        public void DeleteConversation(IConversation conversation)
        {
            if (!conversations.Contains(conversation ?? throw new ArgumentNullException(nameof(conversation)))) return;

            conversation.ClearHistory();
            conversations.Remove(conversation);
            ConversationDeleted?.Invoke(conversation);
        }

        /// <summary>
        /// Gets a conversation by its start date.
        /// </summary>
        /// <param name="startDate">The start date of the conversation.</param>
        /// <returns>The conversation with the specified start date, or null if not found.</returns>
        public IConversation GetConversationByStartDate(DateTime startDate)
        {
            return conversations.FirstOrDefault(c => c.StartDate == startDate);
        }

        /// <summary>
        /// Prints the details of a conversation.
        /// </summary>
        /// <param name="conversation">The conversation to print.</param>
        /// <returns>A string representation of the conversation.</returns>
        public static string PrintConversation(IConversation conversation)
        {
            if (conversation == null) throw new System.ArgumentNullException(nameof(conversation));

            StringBuilder strBuilder = new();
            foreach (var conversationEvent in conversation.History)
            {
                strBuilder.AppendLine(conversationEvent.Display());
            }
            return strBuilder.ToString();
        }

        public static string BuildTranscription(IConversation conversation)
        {
            if (conversation == null) throw new System.ArgumentNullException(nameof(conversation));

            var history = conversation.MessageHistory;

            StringBuilder strBuilder = new();
            foreach (var conversationEvent in history)
            {
                strBuilder.AppendLine(conversationEvent.Display());
            }
            return strBuilder.ToString();
        }

        /// <summary>
        /// Gets conversations in which a participant is.
        /// </summary>
        /// <param name="participant">The participant to search for.</param>
        /// <returns>A collection of conversations that include the specified participant.</returns>
        public IEnumerable<IConversation> GetConversationsByParticipant(IConversationParticipant participant)
        {
            return conversations.Where(conv => conv.Participants.Contains(participant));
        }

        /// <summary>
        /// Gets conversations by a participant's name.
        /// </summary>
        /// <param name="participantName">The name of the participant to search for.</param>
        /// <returns>A collection of conversations that include a participant with the specified name.</returns>
        public IEnumerable<IConversation> GetConversationsByParticipantName(string participantName)
        {
            return conversations.Where(conv => conv.Participants.FirstOrDefault(x => x.Name == participantName) != default);
        }
    }
}