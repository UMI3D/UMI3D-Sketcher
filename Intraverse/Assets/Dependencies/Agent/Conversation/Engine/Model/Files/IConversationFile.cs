using System.IO;
using System.Threading.Tasks;

namespace com.inetum.agent.conversation
{
    /// <summary>
    /// Represents an abstraction of a conversation-related file, providing metadata and stream access.
    /// </summary>
    /// <remarks>
    /// Implementations are responsible for supplying file metadata and safe stream operations
    /// for reading or copying file content.
    /// </remarks>
    public interface IConversationFile
    {
        /// <summary>
        /// Gets the MIME content type of the file (e.g., "image/png", "application/pdf").
        /// </summary>
        string ContentType { get; }

        /// <summary>
        /// Gets a human-readable description of the file.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Gets the name of the file, including extension if applicable.
        /// </summary>
        string FileName { get; }

        /// <summary>
        /// Gets the length of the file in bytes.
        /// </summary>
        long Length { get; }

        /// <summary>
        /// Copies the file content to the specified target stream.
        /// </summary>
        /// <param name="target">The destination stream to which the content will be copied.</param>
        /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="target"/> is null.</exception>
        /// <exception cref="System.ObjectDisposedException">Thrown when the source or target stream is disposed.</exception>
        /// <exception cref="System.IO.IOException">Thrown when an I/O error occurs during copy.</exception>
        void CopyTo(Stream target);

        /// <summary>
        /// Asynchronously copies the file content to the specified target stream.
        /// </summary>
        /// <param name="target">The destination stream to which the content will be copied.</param>
        /// <returns>A task that represents the asynchronous copy operation.</returns>
        /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="target"/> is null.</exception>
        /// <exception cref="System.ObjectDisposedException">Thrown when the source or target stream is disposed.</exception>
        /// <exception cref="System.IO.IOException">Thrown when an I/O error occurs during copy.</exception>
        Task CopyToAsync(Stream target);

        /// <summary>
        /// Opens a readable stream for the file content.
        /// </summary>
        /// <returns>A <see cref="Stream"/> instance positioned at the start of the file content.</returns>
        /// <remarks>
        /// The caller is responsible for disposing the returned stream after use.
        /// </remarks>
        /// <exception cref="System.ObjectDisposedException">Thrown when the underlying resource is disposed.</exception>
        /// <exception cref="System.IO.IOException">Thrown when an I/O error prevents opening the stream.</exception>
        Stream OpenReadStream();
    }
}