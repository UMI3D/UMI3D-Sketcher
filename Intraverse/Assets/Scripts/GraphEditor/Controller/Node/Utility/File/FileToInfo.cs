using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.IO;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Files/File get informations"), NodeFilters(NodeFilters.CORE)]
    public class FileToInfo : AbstractNodeController
    {
        private GraphAnchor anchorContent, anchorName, anchorSize, anchorCanSeek;

        public const string FILE_ANCHOR_LABEL = "File";

        public FileToInfo(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Get information about a file.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>() {
            CreateValueInAnchor(FILE_ANCHOR_LABEL, typeof(IFile))
                .Tooltip("File to retrieve information from.")
                .OnTrigger(OnFileChanged)
                .Build()
            };
            this.InternalOutputs = new List<GraphAnchor>() {
                CreateValueOutAnchor("Media type", typeof(string))
                    .Tooltip("File media type")
                    .Build(out this.anchorContent),
                CreateValueOutAnchor("Name", typeof(string))
                    .Tooltip("File name")
                    .Build(out this.anchorName),
                CreateValueOutAnchor("Size", typeof(long))
                    .Tooltip("File size in bytes. The value is -1 when there is no file given or when the file stream 'CanSeek' property is false")
                    .Build(out this.anchorSize),
                CreateValueOutAnchor("Can Seek", typeof(bool))
                    .Tooltip("The file stream CanSeek property")
                    .Build(out this.anchorCanSeek)
            };
        }

        private async void OnFileChanged(GraphAnchor anchor, object newValue)
        {
            IFile file = GraphObjectConverter.TryConvert<IFile>(newValue);
            if (file != null)
            {
                try
                {
                    using MemoryStream ms = new();
                    await file.CopyToAsync(ms);

                    this.anchorContent.Value = file.MediaType;
                    this.anchorName.Value = file.FileName;
                    long size = ms.CanSeek ? ms.Length : -1L;
                    this.anchorSize.Value = size;
                    this.anchorCanSeek.Value = ms.CanSeek;
                }
                catch (Exception ex)
                {
                    this.GraphController.Logger.LogError(ex.Message);
                    this.anchorContent.Value = string.Empty;
                    this.anchorName.Value = string.Empty;
                    this.anchorSize.Value = -1L;
                    this.anchorCanSeek.Value = false;
                }
            }
            else
            {
                this.anchorContent.Value = string.Empty;
                this.anchorName.Value = string.Empty;
                this.anchorSize.Value = -1L;
                this.anchorCanSeek.Value = false;
            }

            anchor.Value = newValue;
        }
    }
}