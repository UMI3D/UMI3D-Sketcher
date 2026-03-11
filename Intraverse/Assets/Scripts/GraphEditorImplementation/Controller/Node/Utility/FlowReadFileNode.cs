using DigitalTwinMaker.Connector;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.IO;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Read File")]
    public class ReadFileNode : AbstractNodeController
    {
        private GraphAnchor fileAnchorIn, stringAnchorOut;

        public const string FILE_ANCHOR_LABEL = "File";
        public const string STRING_ANCHOR_LABEL = "String";

        public ReadFileNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>() {
            CreateValueInAnchor(FILE_ANCHOR_LABEL, typeof(ResourceInformation))
                .ValueInteractable()
                .OnTrigger(OnTrigger)
                .Build(out this.fileAnchorIn)
            };
            this.InternalOutputs = new List<GraphAnchor>() {
                CreateValueOutAnchor(STRING_ANCHOR_LABEL, typeof(string))
                    .Build(out this.stringAnchorOut)
            };
        }

        private void OnTrigger(GraphAnchor anchor, object newValue)
        {
            ResourceInformation file = GraphObjectConverter.TryConvert<ResourceInformation>(newValue);
            if (file != null)
            {
                string path = inetum.unityUtils.systemIO.Path.Combine(Application.dataPath, UMI3DServer.dataPath, UMI3DServer.privateDataPath, "/default", file.filePath);
                if (File.Exists(path))
                {
                    this.stringAnchorOut.Value = File.ReadAllText(path);
                }
                else
                {
                    this.GraphController.Logger.LogError("File not found : " + path);
                    this.stringAnchorOut.Value = string.Empty;
                }
            } 
            else
            {
                this.GraphController.Logger.LogError("File is null.");
                this.stringAnchorOut.Value = string.Empty;
            }

            this.fileAnchorIn.Value = newValue;
        }
    }
}

