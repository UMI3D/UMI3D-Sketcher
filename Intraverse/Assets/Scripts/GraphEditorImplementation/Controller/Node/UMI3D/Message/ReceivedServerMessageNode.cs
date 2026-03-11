using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Received Message from Server")]
    public class ReceivedServerMessageNode : AbstractNodeController
    {
        #region Fields

        private GraphAnchor serversOutput;

        private GraphAnchor messageOutput;

        private GraphAnchor triggerOutput;

        #endregion

        #region Methods

        public ReceivedServerMessageNode(IGraphController controller) : base(controller)
        {
            UMI3DServerUser.OnMessage += OnTrigger;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Node to listen to any message from a server";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Triggered when a message is received. Other outputs are set before this output is triggered.")
                    .Build(out this.triggerOutput),
                CreateValueOutAnchor("Server", typeof(UMI3DUser))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Server that sent the message")
                    .Build(out this.serversOutput),
                CreateValueOutAnchor("Message", typeof(string))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Message received")
                    .Build(out this.messageOutput),
            };
        }

        private void OnTrigger(UMI3DServerUser server, string message)
        {
            this.serversOutput.Value = server;
            this.messageOutput.Value = message;

            this.triggerOutput.TriggerObservers();
        }

        public override void OnDelete()
        {
            UMI3DServerUser.OnMessage -= OnTrigger;
        }

        #endregion
    }
}