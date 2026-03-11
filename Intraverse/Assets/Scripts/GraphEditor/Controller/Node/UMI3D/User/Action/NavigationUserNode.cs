using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/User Navigation")]
    public class NavigationUserNode : AbstractNodeController
    {
        public NavigationUserNode(GraphController controller) : base(controller)
        {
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
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
            };
        }

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning)
                return;

            try
            {
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value) ?? UMI3DServer.Instance.UserSetWhenHasJoined();

                if (users is not null)
                {
                    Transaction t = new() { reliable = true };

                    NavigationModeRequest navigationModeRequest;

                    if (GraphObjectConverter.TryConvert<bool>(this.Inputs[1].Value))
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

                    t.AddIfNotNull(navigationModeRequest);
                    t.Dispatch();
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(TeleportUserNode) + "Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}
