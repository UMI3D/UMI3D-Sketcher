using DigitalTwinMaker.Connector;
using Intraverse.Common;
using Intraverse.Common.Services;
using System;
using System.IO;
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Intraverse.GraphEditor.Implementation
{
    public class FileObjectConverter : GraphObjectConverterModule
    {
        public override bool CanHandle(Type from, Type to)
        {
            if (!typeof(IFile).IsAssignableFrom(to)) return false;

            return typeof(ResourceInformation).IsAssignableFrom(from);
        }

        public override object TryConvert(object value)
        {
            if (value is ResourceInformation resource)
                return new FileFromPath(resource.filePath);

            return null;
        }

        private class FileFromPath : IFile
        {
            private string mediaType;
            private string name;
            private string path;

            public FileFromPath(string path)
            {
                this.mediaType = FileExtensionToMediaType.GetMediaType(Path.GetExtension(path));
                this.name = Path.GetFileName(path);
                this.path = path;

            }

            string IFile.MediaType => this.mediaType;

            string IFile.FileName => this.name;

            void IFile.CopyTo(Stream target)
            {
                using (FileStream sourceStream = new(this.path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    sourceStream.CopyTo(target);
                }
            }

            async System.Threading.Tasks.Task IFile.CopyToAsync(Stream target)
            {
                using (FileStream sourceStream = new(this.path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    await sourceStream.CopyToAsync(target).ConfigureAwait(false);
                }
            }

            Stream IFile.OpenReadStream()
            {
                return new FileStream(this.path, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
        }
    }
}