using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.IO;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Files/File To String"), NodeFilters(NodeFilters.CORE)]
    public class FileToStringNode : AbstractNodeController
    {
        private GraphAnchor anchorOut;

        public const string FILE_ANCHOR_LABEL = "File";

        public FileToStringNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Read the content of a file as string.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>() {
            CreateValueInAnchor(FILE_ANCHOR_LABEL, typeof(IFile))
                .Tooltip("File to read content as string.")
                .OnTrigger(OnFileChanged)
                .Build()
            };
            this.InternalOutputs = new List<GraphAnchor>() {
                CreateValueOutAnchor(string.Empty, typeof(string))
                    .Build(out this.anchorOut)
            };
        }

        private async void OnFileChanged(GraphAnchor anchor, object newValue)
        {
            IFile file = GraphObjectConverter.TryConvert<IFile>(newValue);
            if (file != null)
            {
                try
                {
                    using Stream stream = file.OpenReadStream();
                    using StreamReader reader = new(stream);
                    string fileContent = await reader.ReadToEndAsync();
                    this.anchorOut.Value = fileContent;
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
    }
}