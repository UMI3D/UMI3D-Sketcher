using Intraverse.Common;
using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Files/File From path")]
    public class FileFromPathNode : AbstractNodeController
    {
        private GraphAnchor anchorOut;

        public FileFromPathNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "Get a file from a given path.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>() {
            CreateValueInAnchor("Path", typeof(string))
                .Tooltip("path to get file from")
                .ValueInteractable()
                .OnTrigger(OnPathChanged)
                .Build()
            };
            this.InternalOutputs = new List<GraphAnchor>() {
                CreateValueOutAnchor("File", typeof(IFile))
                    .Build(out this.anchorOut)
            };
        }

        /// <summary>
        /// Read input as string, try to get file from path and set output value.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="newValue"></param>
        private void OnPathChanged(GraphAnchor anchor, object newValue)
        {
            string file = GraphObjectConverter.TryConvert<string>(newValue);

            if (file != null)
            {
                try
                {
                    if (File.Exists(file))
                    {
                        using StreamReader reader = new(file);
                        this.anchorOut.Value = new FileFromPath(file);
                    }
                    else
                    {
                        this.GraphController.Logger.LogError($"File at path {file} does not exist.");
                        this.anchorOut.Value = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    this.GraphController.Logger.LogError(ex.Message);
                }
            }
            else
                this.anchorOut.Value = string.Empty;

            anchor.Value = newValue;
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

            async Task IFile.CopyToAsync(Stream target)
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