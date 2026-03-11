using DigitalTwinMaker.Connector;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.IO;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Flow Read File")]
    public class FlowReadFileNode : AbstractNodeController
    {
        private GraphAnchor triggerAnchorOut;
        private GraphAnchor fileAnchorIn, stringAnchorOut;

        public const string FILE_ANCHOR_LABEL = "File";
        public const string STRING_ANCHOR_LABEL = "String";

        public FlowReadFileNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>() {
                CreateTriggerInAnchor(string.Empty)
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor(FILE_ANCHOR_LABEL, typeof(ResourceInformation))
                    .ValueInteractable()
                    .Build(out this.fileAnchorIn)
            };
            this.InternalOutputs = new List<GraphAnchor>() {
                CreateTriggerOutAnchor(string.Empty)
                    .Build(out this.triggerAnchorOut),
                CreateValueOutAnchor(STRING_ANCHOR_LABEL, typeof(string))
                    .Build(out this.stringAnchorOut)
            };
        }

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            ResourceInformation file = this.fileAnchorIn.TryConvertValue<ResourceInformation>();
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

            this.triggerAnchorOut.TriggerObservers();
        }
    }
}

