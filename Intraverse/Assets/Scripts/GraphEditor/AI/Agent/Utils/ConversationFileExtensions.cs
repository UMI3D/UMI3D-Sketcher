using com.inetum.agent.conversation;
using Intraverse.Common.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.AI.Agent
{
    public static class ConversationFileExtensions
    {
        // Convert IConversationFile -> IFile
        public static IFile ToIFile(this IConversationFile source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            return new ConversationFileAdapter(source);
        }

        // Convert IFile -> IConversationFile
        public static IConversationFile ToConversationFile(this IFile source, string description = null)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            return new FileAdapter(source);
        }

        private sealed class ConversationFileAdapter : IFile
        {
            private readonly IConversationFile source;

            public ConversationFileAdapter(IConversationFile source)
            {
                this.source = source ?? throw new ArgumentNullException(nameof(source));
            }

            public string MediaType => this.source.ContentType ?? string.Empty;
            public string FileName => this.source.FileName ?? string.Empty;

            public Stream OpenReadStream() => this.source.OpenReadStream();

            public void CopyTo(Stream target) => this.source.CopyTo(target);

            public Task CopyToAsync(Stream target) => this.source.CopyToAsync(target);
        }

        private sealed class FileAdapter : IConversationFile
        {
            private readonly IFile source;

            public FileAdapter(IFile source)
            {
                this.source = source ?? throw new ArgumentNullException(nameof(source));
            }

            public string ContentType => this.source.MediaType ?? string.Empty;
            public string FileName => this.source.FileName ?? string.Empty;
            public string Description => this.source.FileName ?? string.Empty;

            public long Length => -1;

            public Stream OpenReadStream() => this.source.OpenReadStream();

            public void CopyTo(Stream target) => this.source.CopyTo(target);

            public Task CopyToAsync(Stream target) => this.source.CopyToAsync(target);
        }
    }
}