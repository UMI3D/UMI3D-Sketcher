using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Request/Get user token")]
    [DebugNode]
    public class GetUserTokenNode : AbstractUMI3DNodeController
    {
        GraphAnchor usersAnchor;
        GraphAnchor tokenAnchor;

        public GetUserTokenNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.interactionColor;
            this.Node.Tooltip = $"{Tooltip()}\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected string Tooltip() => "Send a request to a user to upload a file to the given url";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Token", typeof(string))
                    .Tooltip("Token return by the request")
                    .Build(out this.tokenAnchor)
            };
        }

        protected IEnumerable<UMI3DUser> GetUsers()
            => this.usersAnchor.TryConvertValue<IEnumerable<UMI3DUser>>()
            ?? UMI3DServer.Instance.UserSetWhenHasJoined();

        private async void OnTrigger(GraphAnchor anchor, object value)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning)
                return;

            if (this.GraphController.Context == null)
                return;

            var user = GetUsers().FirstOrDefault() as UMI3DCollaborationUser;

            try
            {
                string token = await DTMWorldController.GetUserTokenAsync(user);
                this.tokenAnchor.Value = token;
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(MicrophoneStateRequest) + "Exception");
                UnityEngine.Debug.LogException(ex);
                this.tokenAnchor.Value = null;
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}