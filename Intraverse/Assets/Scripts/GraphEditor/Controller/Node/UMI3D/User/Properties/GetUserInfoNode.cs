using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties
{
    [NodeLabel("User/Properties/Get User Info")]
    public class GetUserInfoNode : AbstractNodeController
    {
        public GetUserInfoNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Return some information about a user.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("User", typeof(UMI3DUser))
                    .OnTrigger(SetUser). Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Login", typeof(string))
                    .Tooltip("User login")
                    .Build(),
                CreateValueOutAnchor("Display Name", typeof(string))
                    .Tooltip("User name displayed on top of avatar")
                    .Build(),
                CreateValueOutAnchor("Language", typeof(string))
                    .Tooltip("User language")
                    .Build(),
                CreateValueOutAnchor("Use headset", typeof(bool))
                    .Tooltip("Is user using a VR headset ?")
                    .Build(),
                CreateValueOutAnchor("Size", typeof(Vector3))
                    .Tooltip("Size")
                    .DefaultValue(Vector3.zero)
                    .Build()
            };
        }

        private void SetUser(GraphAnchor anchor, object newValue)
        {
            UMI3DUser user = GraphObjectConverter.TryConvert<UMI3DUser>(newValue);

            if (user is not UMI3DCollaborationUser cUser)
                return;

            this.Outputs[0].Value = cUser.login;
            this.Outputs[1].Value = cUser.displayName;
            this.Outputs[2].Value = cUser.language;
            this.Outputs[3].Value = cUser.HasHeadMountedDisplay;
            this.Outputs[4].Value = cUser.userSize.GetValue().Struct();
        }
    }
}
