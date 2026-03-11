using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Teleport User")]
    public class TeleportUserNode : AbstractNodeController
    {
        public TeleportUserNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Teleport user(s).\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Position", typeof(Vector3))
                    .ValueInteractable()
                    .Tooltip("Where user(s) will be teleported (world space)")
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueInAnchor("Rotation", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Tooltip("User(s) orientation (world space, degree angles)")
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
                CreateValueInAnchor("Teleport Viewpoint ?", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("Specify if user(s) are teleported relatively to the floor or their viewpoint.")
                    .DefaultValue(false)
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
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value) ?? UMI3DServer.Instance.UserSetWhenHasJoined();

                if (users is not null)
                {
                    Transaction t = new() { reliable = true };

                    TeleportRequest tp;

                    if (GraphObjectConverter.TryConvert<bool>(this.Inputs[4].Value))
                        tp = new ViewpointTeleportRequest(GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value),
                        Quaternion.Euler(GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value)))
                        {
                            users = new HashSet<UMI3DUser>(users)
                        };

                    else
                        tp = new(GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value),
                        Quaternion.Euler(GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value)))
                        {
                            users = new HashSet<UMI3DUser>(users)
                        };

                    t.AddIfNotNull(tp);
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
