using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.userCapture.binding;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Create Binding")]
    public class CreateBindingNode : AbstractUMI3DNodeController
    {
        private GraphAnchor objectInAnchor, usersInAnchor, boneTypeInAnchor, positionOffsetInAnchor, rotationOffsetInAnchor;

        private GraphAnchor triggerOutAnchor, bindingOutAnchor;

        private readonly IUMI3DServer server;

        public CreateBindingNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        public CreateBindingNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Binds a 3D Object to user(s).";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .ValueInteractable()
                    .Tooltip("Object to bind to users")
                    .Build(out this.objectInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
                CreateValueInAnchor("Bone Type", typeof(uint))
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Tooltip("User bone to bind to")
                    .Build(out this.boneTypeInAnchor),
                CreateValueInAnchor("Position Offset", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Tooltip("Local binding position offset from user bone")
                    .Build(out this.positionOffsetInAnchor),
                CreateValueInAnchor("Rotation Offset", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Tooltip("Local binding rotation offset from user bone (degree angle)")
                    .Build(out this.rotationOffsetInAnchor),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Binding", typeof(IEnumerable<BoneBinding>))
                    .Build(out this.bindingOutAnchor),
            };
        }

        private void OnTrigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            List<BoneBinding> bindings = new();

            try
            {
                UMI3DNode node = this.objectInAnchor.TryConvertValue<UMI3DNode>();
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();
                uint bone = this.boneTypeInAnchor.TryConvertValue<uint>();
                Vector3 positionOffset = this.positionOffsetInAnchor.TryConvertValue<Vector3>();
                Vector3 rotationOffset = this.rotationOffsetInAnchor.TryConvertValue<Vector3>();

                bool oneUser = users?.Count() == 1;
                users ??= this.server.UserSetWhenHasJoined();

                if (node != null)
                {
                    foreach (UMI3DUser user in users)
                    {
                        BoneBinding binding = new(node.Id(), user.Id(), bone)
                        {
                            syncPosition = true,
                            syncRotation = true,
                            offsetRotation = Quaternion.Euler(rotationOffset),
                            offsetPosition = positionOffset,
                            bindToController = BindToController(user, bone)
                        };

                        bindings.Add(binding);

                        if (oneUser)
                            this.TransactionDispatcher.AddIfNotNull(BindingManager.Instance.AddBinding(binding), true);
                        else
                            this.TransactionDispatcher.AddIfNotNull(BindingManager.Instance.AddBinding(binding, new HashSet<UMI3DUser> { user }), true);
                    }
                }
            }
            catch (System.Exception ex)
            {
                this.GraphController.Logger.LogError(nameof(CreateBindingNode) + "Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.bindingOutAnchor.Value = bindings;
            this.triggerOutAnchor.TriggerObservers();
        }

        private bool BindToController(UMI3DUser user, uint boneType)
        {
            bool isHeadsetUser = user?.HasHeadMountedDisplay ?? false;

            return (isHeadsetUser && boneType is BoneType.RightHand or BoneType.LeftHand) || (!isHeadsetUser && boneType is BoneType.Viewpoint);
        }
    }
}