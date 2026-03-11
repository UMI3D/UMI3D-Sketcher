using System;
using System.Collections.Generic;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Interface representing a conversation with participants, actions, and events.
    /// </summary>
    public interface IConversation
    {
        /// <summary>
        /// Gets the history of events that have occurred in the conversation.
        /// </summary>
        IReadOnlyList<AbstractConversationEvent> History { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the conversation is editable.
        /// </summary>
        bool IsEditable { get; set; }

        /// <summary>
        /// Gets the history of message events in the conversation.
        /// </summary>
        IReadOnlyList<MessageConversationEvent> MessageHistory { get; }

        /// <summary>
        /// Gets the list of participants in the conversation.
        /// </summary>
        IReadOnlyList<IConversationParticipant> Participants { get; }

        /// <summary>
        /// Gets the collection of participants currently speaking in the conversation.
        /// </summary>
        IReadOnlyCollection<IConversationParticipant> SpeakingParticipants { get; }

        /// <summary>
        /// Gets the start date of the conversation.
        /// </summary>
        DateTime StartDate { get; }

        /// <summary>
        /// Event triggered when a new event is added to the conversation.
        /// </summary>
        event Action<AbstractConversationEvent> OnEventAdded;

        /// <summary>
        /// Event triggered when the conversation history is cleared.
        /// </summary>
        event Action OnHistoryCleared;

        /// <summary>
        /// Event triggered when a message is forthcoming in the conversation.
        /// </summary>
        event Action<MessageConversationEvent> OnMessageForthcoming;

        /// <summary>
        /// Event triggered when a forthcoming message is cancelled.
        /// </summary>
        event Action<MessageConversationEvent> OnMessageForthcomingCancelled;

        /// <summary>
        /// Event triggered when a participant joins the conversation.
        /// </summary>
        event Action<IConversationParticipant> OnParticipantJoined;

        /// <summary>
        /// Event triggered when a participant leaves the conversation.
        /// </summary>
        event Action<IConversationParticipant> OnParticipantLeft;

        /// <summary>
        /// Adds an event to the conversation.
        /// </summary>
        /// <param name="conversationEvent">The event to add.</param>
        void AddEvent(AbstractConversationEvent conversationEvent);

        /// <summary>
        /// Adds a participant to the conversation.
        /// </summary>
        /// <param name="participant">The participant to add.</param>
        void AddParticipant(IConversationParticipant participant);

        /// <summary>
        /// Clears the history of the conversation.
        /// </summary>
        void ClearHistory();

        /// <summary>
        /// Removes an event from the conversation.
        /// </summary>
        /// <param name="conversationEvent">The event to remove.</param>
        void RemoveEvent(AbstractConversationEvent conversationEvent);

        /// <summary>
        /// Removes a participant from the conversation.
        /// </summary>
        /// <param name="participant">The participant to remove.</param>
        void RemoveParticipant(IConversationParticipant participant);

        /// <summary>
        /// Warns about a forthcoming message in the conversation.
        /// </summary>
        /// <param name="messageConversationEvent">The forthcoming message event.</param>
        void WarnAboutForthcomingMessage(MessageConversationEvent messageConversationEvent);

        /// <summary>
        /// Cancels a forthcoming message in the conversation.
        /// </summary>
        /// <param name="messageConversationEvent">The message event to cancel.</param>
        void CancelForthcomingMessage(MessageConversationEvent messageConversationEvent);

        /// <summary>
        /// Cancels a forthcoming message from a specific participant in the conversation.
        /// </summary>
        /// <param name="participant">The participant whose message is to be cancelled.</param>
        void CancelForthcomingMessage(IConversationParticipant participant);
    }
}