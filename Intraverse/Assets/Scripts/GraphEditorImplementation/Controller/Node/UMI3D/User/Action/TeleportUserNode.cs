using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Teleport User")]
    public class TeleportUserNode : AbstractUMI3DNodeController
    {
        private readonly IUMI3DServer server;

        private GraphAnchor positionInAnchor, rotationInAnchor, usersInAnchor, teleportViewpointInAnchor, triggerOutAnchor;

        public TeleportUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        public TeleportUserNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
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
                    .Build(out this.positionInAnchor),
                CreateValueInAnchor("Rotation", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Tooltip("User(s) orientation (world space, degree angles)")
                    .DefaultValue(Vector3.zero)
                    .Build(out this.rotationInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
                CreateValueInAnchor("Teleport Viewpoint ?", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("Specify if user(s) are teleported relatively to the floor or their viewpoint.")
                    .DefaultValue(false)
                    .Build(out this.teleportViewpointInAnchor),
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
                    TeleportRequest tp;

                    bool teleportViewpoint = this.teleportViewpointInAnchor.TryConvertValue<bool>();
                    Vector3 position = this.positionInAnchor.TryConvertValue<Vector3>();
                    Quaternion rotation = Quaternion.Euler(this.rotationInAnchor.TryConvertValue<Vector3>());

                    if (teleportViewpoint)
                    {
                        tp = new ViewpointTeleportRequest(position, rotation)
                        {
                            users = new HashSet<UMI3DUser>(users)
                        };
                    }
                    else
                    {
                        tp = new TeleportRequest(position, rotation)
                        {
                            users = new HashSet<UMI3DUser>(users)
                        };
                    }

                    this.TransactionDispatcher.AddIfNotNull(tp, true);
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
