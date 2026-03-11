using System;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Represents a conversation event that includes a state and its details.
    /// </summary>
    public class StateConversationEvent : AbstractConversationEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StateConversationEvent"/> class.
        /// </summary>
        /// <param name="date">The date of the conversation event.</param>
        /// <param name="details">The details of the state conversation event.</param>
        public StateConversationEvent(DateTime date, string details)
            : base(date)
        {
            Content = details;
        }

        /// <summary>
        /// Displays the state conversation event details.
        /// </summary>
        /// <returns>A string representation of the state conversation event.</returns>
        public override string Display()
        {
            return $"[{Date}] State: {Content}";
        }
    }
}