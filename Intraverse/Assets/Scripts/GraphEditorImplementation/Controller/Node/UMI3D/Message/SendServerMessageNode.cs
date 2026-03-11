using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Send Message To Server")]
    public class SendServerMessageNode : AbstractNodeController
    {
        #region Fields
        GraphAnchor serversInput;
        GraphAnchor messageInput;
        GraphAnchor triggerOutput;
        #endregion

        #region Methods

        public SendServerMessageNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Node to send a message to a server";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("").OnTrigger(OnTrigger).Build(),
                CreateValueInAnchor("Server", typeof(IEnumerable<UMI3DUser>))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Server to send the message to")
                    .Build(out this.serversInput),
                CreateValueInAnchor("Message", typeof(string))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Message to send")
                    .Build(out this.messageInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Trigger when event listened is trigger")
                    .Build(out this.triggerOutput)
            };
        }

        private void OnTrigger(GraphAnchor anchor, object arg2)
        {
            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.serversInput.Value);
            string message = GraphObjectConverter.TryConvert<string>(this.messageInput.Value);
            foreach (UMI3DUser user in users)
                if (user is UMI3DServerUser server)
                {
                    server.SendMessageToThisServer(message);
                }

            this.triggerOutput.TriggerObservers();
        }

        public override void OnDelete()
        {

        }

        #endregion
    }
}