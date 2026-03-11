using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Can Unmute User Request")]
    public class CanUnmuteMicrophoneRequestNode : AbstractUMI3DNodeController
    {
        GraphAnchor usersAnchor;
        GraphAnchor statusAnchor;
        public CanUnmuteMicrophoneRequestNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = $"{Tooltip()}\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected string Tooltip() => "Set the right to unmute itself to a user";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersAnchor),
                CreateValueInAnchor("Status", typeof(bool))
                    .Tooltip("Can the user unmute itself")
                    .Build(out this.statusAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
            };
        }

        protected bool GetStatus() => GraphObjectConverter.TryConvert<bool>(this.statusAnchor.Value);
        protected IEnumerable<UMI3DUser> GetUsers() => GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersAnchor.Value) ?? UMI3DServer.Instance.UserSetWhenHasJoined();

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context == null)
                return;

            try
            {
                IEnumerable<UMI3DUser> users = GetUsers();

                if (users is not null)
                {
                    CanUnmuteMicrophoneRequest tp = new(this.GetStatus())
                    {
                        users = new HashSet<UMI3DUser>(users)
                    };

                    this.TransactionDispatcher.AddIfNotNull(tp, true);
                }
            }
            catch (System.Exception ex)
            {
                this.GraphController.Logger.LogError(nameof(MicrophoneStateRequest) + "Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}
