using System;
using System.Collections.Generic;
using System.Linq;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Class representing a conversation.
    /// </summary>
    public class Conversation : IConversation
    {
        private readonly List<IConversationParticipant> participants = new();
        private readonly List<AbstractConversationEvent> history = new();

        /// <summary>
        /// Gets the list of participants in the conversation.
        /// </summary>
        public IReadOnlyList<IConversationParticipant> Participants => participants;

        /// <summary>
        /// Gets the history of conversation events.
        /// </summary>
        public IReadOnlyList<AbstractConversationEvent> History => history;

        /// <summary>
        /// Gets the history of conversation messages.
        /// </summary>
        public IReadOnlyList<MessageConversationEvent> MessageHistory => history.Where(x => x is MessageConversationEvent).Cast<MessageConversationEvent>().ToList();

        /// <summary>
        /// Gets the start date of the conversation.
        /// </summary>
        public DateTime StartDate { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the conversation is editable, i.e. if events could be removed.
        /// </summary>
        public bool IsEditable { get; set; } = false;

        /// <summary>
        /// Event triggered when a message is forthcoming.
        /// </summary>
        public event Action<MessageConversationEvent> OnMessageForthcoming;

        /// <summary>
        /// Event triggered when a forthcoming message is not forthcoming anymore and wont be added.
        /// </summary>
        public event Action<MessageConversationEvent> OnMessageForthcomingCancelled;

        /// <summary>
        /// Event triggered when a new event is added to the conversation.
        /// </summary>
        public event Action<AbstractConversationEvent> OnEventAdded;

        /// <summary>
        /// Event triggered when a participant joins the conversation.
        /// </summary>
        public event Action<IConversationParticipant> OnParticipantJoined;

        /// <summary>
        /// Event triggered when a participant leaves the conversation.
        /// </summary>
        public event Action<IConversationParticipant> OnParticipantLeft;

        /// <summary>
        /// Event triggered when the conversation history is cleared.
        /// </summary>
        public event Action OnHistoryCleared;

        private readonly Dictionary<IConversationParticipant, MessageConversationEvent> forthcomingMessages = new();

        public IReadOnlyDictionary<IConversationParticipant, MessageConversationEvent> ForthcomingMessages => forthcomingMessages;

        /// <summary>
        /// Gets the collection of participants currently speaking.
        /// </summary>
        public IReadOnlyCollection<IConversationParticipant> SpeakingParticipants => ForthcomingMessages.Keys.ToList();

        /// <summary>
        /// Initializes a new instance of the <see cref="Conversation"/> class with the specified start date.
        /// </summary>
        /// <param name="startDate">The start date of the conversation.</param>
        public Conversation(DateTime startDate)
        {
            StartDate = startDate;
        }

        /// <summary>
        /// Warns about a forthcoming message in the conversation.
        /// </summary>
        /// <param name="messageConversationEvent">The message conversation event.</param>
        public void WarnAboutForthcomingMessage(MessageConversationEvent messageConversationEvent)
        {
            if (messageConversationEvent == null) throw new ArgumentNullException(nameof(messageConversationEvent));

            OnMessageForthcoming?.Invoke(messageConversationEvent);

            if (forthcomingMessages.TryGetValue(messageConversationEvent.Author, out MessageConversationEvent existingForthcomingMessage))
            {
                CancelForthcomingMessage(existingForthcomingMessage);
            }
            forthcomingMessages.Add(messageConversationEvent.Author, messageConversationEvent);
        }

        /// <summary>
        /// Cancels a forthcoming message from a participant.
        /// </summary>
        /// <param name="messageConversationEvent">The message conversation event.</param>
        public void CancelForthcomingMessage(MessageConversationEvent messageConversationEvent)
        {
            if (!forthcomingMessages.TryGetValue(messageConversationEvent?.Author ?? throw new ArgumentNullException(nameof(messageConversationEvent)),
                                                out MessageConversationEvent existingMessageConversationEvent))
                return;

            if (existingMessageConversationEvent != messageConversationEvent) return;

            CancelForthcomingMessage(messageConversationEvent.Author);
        }

        /// <summary>
        /// Cancels a forthcoming message from a participant.
        /// </summary>
        /// <param name="participant">The participant fro which the message should be cancelled.</param>
        public void CancelForthcomingMessage(IConversationParticipant participant)
        {
            if (!forthcomingMessages.TryGetValue(participant ?? throw new ArgumentNullException(nameof(participant)),
                                                out MessageConversationEvent existingMessageConversationEvent))
                return;

            forthcomingMessages.Remove(existingMessageConversationEvent.Author);
            OnMessageForthcomingCancelled?.Invoke(existingMessageConversationEvent);
        }

        /// <summary>
        /// Clears the conversation history, removing all events.
        /// </summary>
        public void ClearHistory()
        {
            history.Clear();
            OnHistoryCleared?.Invoke();
        }

        /// <summary>
        /// Adds a participant to the conversation.
        /// </summary>
        /// <param name="participant">The participant to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when the participant is null.</exception>
        public void AddParticipant(IConversationParticipant participant)
        {
            if (participants.Contains(participant)) return;

            participants.Add(participant ?? throw new ArgumentNullException(nameof(participant)));
            OnParticipantJoined?.Invoke(participant);
        }

        /// <summary>
        /// Removes a participant from the conversation.
        /// </summary>
        /// <param name="participant">The participant to remove.</param>
        /// <exception cref="ArgumentNullException">Thrown when the participant is null.</exception>
        public void RemoveParticipant(IConversationParticipant participant)
        {
            participants.Remove(participant ?? throw new ArgumentNullException(nameof(participant)));

            if (forthcomingMessages.ContainsKey(participant))
                CancelForthcomingMessage(participant);

            OnParticipantLeft?.Invoke(participant);
        }

        /// <summary>
        /// Adds an event to the conversation history.
        /// </summary>
        /// <param name="conversationEvent">The event to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when the conversation event is null.</exception>
        public void AddEvent(AbstractConversationEvent conversationEvent)
        {
            history.Add(conversationEvent ?? throw new ArgumentNullException(nameof(conversationEvent)));
            OnEventAdded?.Invoke(conversationEvent);

            if (conversationEvent is MessageConversationEvent message && forthcomingMessages.ContainsKey(message.Author))
                CancelForthcomingMessage(message.Author);
        }

        /// <summary>
        /// Removes an event from the conversation history.
        /// </summary>
        /// <param name="conversationEvent">The event to remove.</param>
        /// <exception cref="ArgumentNullException">Thrown when the conversation event is null.</exception>
        public void RemoveEvent(AbstractConversationEvent conversationEvent)
        {
            if (!IsEditable) return;
            history.Remove(conversationEvent ?? throw new ArgumentNullException(nameof(conversationEvent)));
        }
    }
}