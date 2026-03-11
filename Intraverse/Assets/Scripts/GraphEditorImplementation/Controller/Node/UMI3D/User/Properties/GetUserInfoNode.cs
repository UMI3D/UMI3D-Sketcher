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
        private GraphAnchor userInAnchor, loginOutAnchor, displayNameOutAnchor, languageOutAnchor, useHeadsetOutAnchor, sizeOutAnchor;

        public GetUserInfoNode(IGraphController controller) : base(controller)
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
                    .OnTrigger(SetUser)
                    .Build(out this.userInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Login", typeof(string))
                    .Tooltip("User login")
                    .Build(out this.loginOutAnchor),
                CreateValueOutAnchor("Display Name", typeof(string))
                    .Tooltip("User name displayed on top of avatar")
                    .Build(out this.displayNameOutAnchor),
                CreateValueOutAnchor("Language", typeof(string))
                    .Tooltip("User language")
                    .Build(out this.languageOutAnchor),
                CreateValueOutAnchor("Use headset", typeof(bool))
                    .Tooltip("Is user using a VR headset ?")
                    .Build(out this.useHeadsetOutAnchor),
                CreateValueOutAnchor("Size", typeof(Vector3))
                    .Tooltip("Size")
                    .DefaultValue(Vector3.zero)
                    .Build(out this.sizeOutAnchor)
            };
        }

        private void SetUser(GraphAnchor anchor, object newValue)
        {
            anchor.Value = newValue;
            UMI3DUser user = this.userInAnchor.TryConvertValue<UMI3DUser>();

            if (user is not UMI3DCollaborationUser cUser)
            {
                this.loginOutAnchor.Value = this.displayNameOutAnchor.Value = this.languageOutAnchor.Value = string.Empty;
                this.useHeadsetOutAnchor.Value = false;
                this.sizeOutAnchor.Value = Vector3.zero;
            }
            else
            {
                this.loginOutAnchor.Value = cUser.login;
                this.displayNameOutAnchor.Value = cUser.displayName;
                this.languageOutAnchor.Value = cUser.language;
                this.useHeadsetOutAnchor.Value = cUser.HasHeadMountedDisplay;
                this.sizeOutAnchor.Value = cUser.userSize.GetValue().Struct();
            }
        }
    }
}
