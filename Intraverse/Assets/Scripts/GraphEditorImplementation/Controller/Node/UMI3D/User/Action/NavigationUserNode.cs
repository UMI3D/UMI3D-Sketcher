using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/User Navigation")]
    public class NavigationUserNode : AbstractUMI3DNodeController
    {
        private GraphAnchor canNavigateInAnchor, usersInAnchor, triggerOutAnchor;

        private readonly IUMI3DServer server;

        public NavigationUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        public NavigationUserNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Allow user(s) navigation.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Can navigate ?", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("Specify if user(s) can navigate.")
                    .DefaultValue(true)
                    .Build(out this.canNavigateInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
            };
        }

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context == null)
                return;

            try
            {
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>()
                    ?? this.server.UserSetWhenHasJoined();

                if (users is not null)
                {
                    NavigationModeRequest navigationModeRequest;

                    bool canNavigate = this.canNavigateInAnchor.TryConvertValue<bool>();

                    if (canNavigate)
                        navigationModeRequest = new FpsNavigationModeRequest()
                        {
                            crouching = new umi3d.common.SpeedDto() { backwardSpeed = 0f, forwardSpeed = 0f, sideSpeed = 0f },
                            jumpHeigth = 0f,
                            fishingRoadMaxDistance = 0f,
                            running = new umi3d.common.SpeedDto() { backwardSpeed = 0f, forwardSpeed = 0f, sideSpeed = 0f },
                            runningCrouching = new umi3d.common.SpeedDto() { backwardSpeed = 0f, forwardSpeed = 0f, sideSpeed = 0f },
                            walking = new umi3d.common.SpeedDto() { backwardSpeed = 0f, forwardSpeed = 0f, sideSpeed = 0f }
                        };
                    else
                        navigationModeRequest = new LockedNavigationModeRequest();

                    navigationModeRequest.users = new HashSet<UMI3DUser>(users);

                    this.TransactionDispatcher.AddIfNotNull(navigationModeRequest, true);
                }
            }
            catch (System.Exception ex)
            {
                this.GraphController.Logger.LogError(nameof(TeleportUserNode) + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}
