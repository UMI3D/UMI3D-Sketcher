using System;
using System.Collections.Generic;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Class representing a message conversation event.
    /// </summary>
    public class MessageConversationEvent : AbstractConversationEvent
    {
        /// <summary>
        /// Gets the author of the message.
        /// </summary>
        public IConversationParticipant Author { get; private set; }

        private readonly IConversationParticipant[] recipients;

        /// <summary>
        /// Gets the list of recipients of the message.
        /// </summary>
        public IReadOnlyList<IConversationParticipant> Recipients => this.recipients;

        /// <summary>
        /// Attached files for this message.
        /// </summary>
        private readonly List<IConversationFile> files = new();

        /// <summary>
        /// Gets the files attached to the message.
        /// </summary>
        public IReadOnlyList<IConversationFile> Files => this.files;

        /// <summary>
        /// Time when the message was started to be redacted.
        /// </summary>
        public DateTime CreationDate { get; private set; }

        /// <summary>
        /// Event triggered when the message content is updated.
        /// </summary>
        public event System.Action<string> OnMessageUpdated;

        /// <summary>
        /// Event triggered when a file is attached to the message.
        /// </summary>
        public event System.Action<IConversationFile> OnFileAttached;

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageConversationEvent"/> class with the specified date, content, author, recipients and files.
        /// </summary>
        /// <param name="date">The date of the message event.</param>
        /// <param name="content">The content of the message.</param>
        /// <param name="author">The author of the message.</param>
        /// <param name="recipients">The list of recipients of the message.</param>
        /// <param name="files">Optional files attached to the message.</param>
        /// <exception cref="ArgumentNullException">Thrown when the content or author are null.</exception>
        public MessageConversationEvent(DateTime date, string content, IConversationParticipant author, IConversationParticipant[] recipients = default, IConversationFile[] files = default)
            : base(date)
        {
            this.Content = content ?? throw new ArgumentNullException(nameof(content));
            this.Author = author ?? throw new ArgumentNullException(nameof(author));
            this.recipients = recipients ?? new IConversationParticipant[0];
            this.CreationDate = date;

            if (files != null && files.Length > 0)
            {
                this.files.AddRange(files);
            }
        }

        /// <summary>
        /// Displays the message event as a string.
        /// </summary>
        /// <returns>A string representation of the message event.</returns>
        public override string Display()
        {
            return $"[{this.Date}] User {this.Author.Name}: {this.Content}";
        }

        /// <summary>
        /// Updates the content of the message.
        /// </summary>
        /// <param name="updateDate">The date when the message was updated.</param>
        /// <param name="content">The new content of the message.</param>
        public void UpdateContent(string content, DateTime updateDate = default)
        {
            this.Date = updateDate == default ? DateTime.Now : updateDate;
            this.Content = content ?? throw new ArgumentNullException(nameof(content));
            this.OnMessageUpdated?.Invoke(this.Content);
        }

        /// <summary>
        /// Appends additional content to the existing message content.
        /// </summary>
        /// <param name="updateDate">The date when the message was updated.</param>
        /// <param name="content">The additional content to append to the message.</param>
        public void AppendContent(string content, DateTime updateDate = default)
        {
            this.UpdateContent(this.Content + content, updateDate);
        }

        /// <summary>
        /// Attaches a file to this message.
        /// </summary>
        /// <param name="file">The file to attach.</param>
        /// <param name="updateDate">Optional date to set as the update time for this message.</param>
        public void AttachFile(IConversationFile file, DateTime updateDate = default)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));
            this.files.Add(file);
            this.Date = updateDate == default ? DateTime.Now : updateDate;
            this.OnFileAttached?.Invoke(file);
        }

        /// <summary>
        /// Attaches multiple files to this message.
        /// </summary>
        /// <param name="files">The files to attach.</param>
        /// <param name="updateDate">Optional date to set as the update time for this message.</param>
        public void AttachFiles(IEnumerable<IConversationFile> files, DateTime updateDate = default)
        {
            if (files == null) throw new ArgumentNullException(nameof(files));
            foreach (var f in files)
            {
                if (f == null) continue;
                this.files.Add(f);
                this.OnFileAttached?.Invoke(f);
            }
            this.Date = updateDate == default ? DateTime.Now : updateDate;
        }
    }
}