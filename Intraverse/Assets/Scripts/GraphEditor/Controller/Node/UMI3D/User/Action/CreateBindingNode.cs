using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.collaboration;
using umi3d.edk.userCapture.binding;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Create Binding")]
    public class CreateBindingNode : AbstractNodeController
    {
        public CreateBindingNode(GraphController controller) : base(controller)
        {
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
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
                CreateValueInAnchor("Bone Type", typeof(uint))
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Tooltip("User bone to bind to")
                    .Build(),
                CreateValueInAnchor("Position Offset", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Tooltip("Local binding position offset from user bone")
                    .Build(),
                CreateValueInAnchor("Rotation Offset", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Tooltip("Local binding rotation offset from user bone (degree angle)")
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Binding", typeof(IEnumerable<BoneBinding>))
                    .Build(),
            };
        }

        private void OnTrigger(GraphAnchor anchor, object _)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning)
                return;

            List<BoneBinding> bindings = new();

            try
            {
                UMI3DNode node = GraphObjectConverter.TryConvert<UMI3DNode>(this.Inputs[1].Value);
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value);
                uint bone = GraphObjectConverter.TryConvert<uint>(this.Inputs[3].Value);
                Vector3 positionOffset = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[4].Value);
                Vector3 rotationOffset = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[5].Value);

                bool oneUser = users?.Count() == 1;
                users ??= UMI3DServer.Instance.UserSetWhenHasJoined();

                if (node is not null)
                {
                    Transaction transaction = new() { reliable = true };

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
                            transaction.AddIfNotNull(BindingManager.Instance.AddBinding(binding));
                        else
                            transaction.AddIfNotNull(BindingManager.Instance.AddBinding(binding, new HashSet<UMI3DUser> { user }));
                    }

                    transaction.Dispatch();
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(CreateBindingNode) + "Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[1].Value = bindings;
            this.Outputs[0].TriggerObservers();
        }

        private bool BindToController(UMI3DUser user, uint boneType)
        {
            bool isHeadsetUser = (user as UMI3DCollaborationUser)?.HasHeadMountedDisplay ?? false;

            return (isHeadsetUser && boneType is BoneType.RightHand or BoneType.LeftHand) || (!isHeadsetUser && boneType is BoneType.Viewpoint);
        }
    }
}