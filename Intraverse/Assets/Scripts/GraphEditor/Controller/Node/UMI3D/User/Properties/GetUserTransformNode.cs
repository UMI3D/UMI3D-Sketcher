using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties
{
    [NodeLabel("User/Properties/Get User Transform")]
    public class GetUserTransformNode : AbstractNodeController
    {
        GraphAnchor positionAnchor, rotationAnchor;

        public GetUserTransformNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Return user position and rotation";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(GetTransform)
                    .Build(),
                CreateValueInAnchor("User", typeof(UMI3DUser))
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Position", typeof(Vector3))
                    .Tooltip("World user position")
                    .Build(out this.positionAnchor),
                CreateValueOutAnchor("Rotation", typeof(Quaternion))
                    .Tooltip("World user rotation")
                    .Build(out this.rotationAnchor)
            };
        }

        private void GetTransform(GraphAnchor anchor, object _)
        {
            UMI3DCollaborationUser user = this.Inputs[1].TryConvertValue<UMI3DCollaborationUser>();

            Vector3 pos = Vector3.zero;
            Quaternion rot = Quaternion.identity;

            if (user is not null)
            {
                pos = user.CurrentTrackingFrame?.position.Struct() ?? Vector3.zero;
                rot = user.CurrentTrackingFrame?.rotation.Quaternion() ?? Quaternion.identity;
            }

            this.positionAnchor.Value = pos;
            this.rotationAnchor.Value = rot;

            this.Outputs[0].TriggerObservers();
        }
    }
}
