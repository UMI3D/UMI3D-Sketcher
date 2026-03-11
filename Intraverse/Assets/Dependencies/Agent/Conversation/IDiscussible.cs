using com.inetum.agent.conversation;

using System;
using System.Collections.Generic;

namespace com.inetum.agent
{
    /// <summary>
    /// Represents an entity which can discuss with a user.
    /// </summary>
    public interface IDiscussible
    {
        /// <summary>
        /// Gets a value indicating whether the object is actively listening for conversation inputs.
        /// </summary>
        bool IsListening { get; }

        /// <summary>
        /// This distance is used to determine if the user is close enough to interact with the listener.
        /// </summary>
        float InteractionDistance { get; }

        /// <summary>
        /// The expected language of the discussion.
        /// </summary>
        string Language { get; set; }

        /// <summary>
        /// When a user finishes a sentence, send it to the listener.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="input"></param>
        void DiscussWith(IConversationParticipant participant, string input, IEnumerable<IConversationFile> attachedFiles = null);

        /// <summary>
        /// When a user is currently speaking (sentence not finished), sends current text to the listener
        /// </summary>
        /// <param name="user"></param>
        /// <param name="input"></param>
        void DiscussWithLive(IConversationParticipant participant, string input);

        void FailDiscussion(IConversationParticipant participant, Exception e);

        void CancelDiscussion(IConversationParticipant participant);

        /// <inheritdoc/>
        event Action<ParticipantDiscussEventsArgs> OnDiscussWith;

        /// <inheritdoc/>
        event Action<ParticipantDiscussEventsArgs> OnLiveDiscussWith;

        event Action<ParticipantDiscussEventsArgs> OnFailedDiscussWith;
    }

    public record ParticipantDiscussEventsArgs
    {
        public IDiscussible listener;

        /// <summary>
        /// User who spoke.
        /// </summary>
        public IConversationParticipant participant;

        /// <summary>
        /// User's sentence
        /// </summary>
        public string sentence;


        /// <summary>
        /// Files attached to the sentence.
        /// </summary>
        public List<IConversationFile> attachedFiles = new();
    }
}