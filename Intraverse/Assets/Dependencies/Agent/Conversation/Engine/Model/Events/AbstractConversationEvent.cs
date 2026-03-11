using System;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Represents an abstract base class for conversation events.
    /// </summary>
    public abstract class AbstractConversationEvent
    {
        /// <summary>
        /// Gets or sets the date of the conversation event.
        /// </summary>
        public DateTime Date { get; protected set; }

        /// <summary>
        /// Gets or sets the content of the conversation event.
        /// </summary>
        public string Content { get; protected set; } = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractConversationEvent"/> class with the specified date.
        /// </summary>
        /// <param name="date">The date of the conversation event.</param>
        protected AbstractConversationEvent(DateTime date)
        {
            Date = date;
        }

        /// <summary>
        /// Displays the conversation event as a string.
        /// </summary>
        /// <returns>A string representation of the conversation event.</returns>
        public abstract string Display();
    }
}