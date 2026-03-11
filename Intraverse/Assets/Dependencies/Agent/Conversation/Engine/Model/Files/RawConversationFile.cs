using System;
using System.IO;
using System.Threading.Tasks;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Represents a raw file (in memory) attached to a conversation message.
    /// </summary>
    public class RawConversationFile : IConversationFile
    {
        /// <summary>
        /// The original file name (including extension) if available.
        /// </summary>
        public string FileName { get; private set; }

        /// <summary>
        /// The media type (MIME type) if known, e.g. "image/png".
        /// </summary>
        public string ContentType { get; private set; }

        /// <summary>
        /// Raw file bytes.
        /// </summary>
        public byte[] Content { get; private set; }

        /// <summary>
        /// File length in bytes.
        /// </summary>
        public long Length { get { return this.Content != null ? this.Content.LongLength : 0; } }

        /// <summary>
        /// Optional description or caption associated with the file.
        /// </summary>
        public string Description { get; private set; }

        public Stream OpenReadStream()
        {
            byte[] content = this.Content ?? Array.Empty<byte>();
            return new MemoryStream(content, writable: false);
        }

        public void CopyTo(Stream target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            using Stream src = OpenReadStream();
            src.CopyTo(target);
        }

        public Task CopyToAsync(Stream target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            Stream src = OpenReadStream();
            // Ensure disposal after async copy
            return CopyToAsyncInternal(src, target);
        }

        private static async Task CopyToAsyncInternal(Stream src, Stream target)
        {
            using (src)
            {
                await src.CopyToAsync(target).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Creates a new conversation file.
        /// </summary>
        /// <param name="fileName">Original file name (optional but recommended).</param>
        /// <param name="content">Raw file bytes (required).</param>
        /// <param name="contentType">MIME type (optional).</param>
        /// <param name="description">Optional description or caption.</param>
        /// <exception cref="ArgumentNullException">If content is null.</exception>
        public RawConversationFile(string fileName, byte[] content, string contentType = null, string description = null)
        {
            this.Content = content ?? throw new ArgumentNullException(nameof(content));
            this.FileName = fileName ?? string.Empty;
            this.ContentType = contentType ?? string.Empty;
            this.Description = description ?? string.Empty;
        }
    }
}
