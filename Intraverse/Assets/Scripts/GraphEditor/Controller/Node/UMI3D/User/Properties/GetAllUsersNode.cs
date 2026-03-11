using Intraverse.GraphEditor.Common;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties
{
    [NodeLabel("User/Get All Users")]
    public class GetAllUsersNode : AbstractNodeController
    {
        public GetAllUsersNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Return the collection of connected users.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            { };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Users", typeof(List<UMI3DUser>))
                    .DefaultValue(new List<UMI3DUser>())
                    .Build(),
            };

            UMI3DServer.Instance?.OnUserActive.AddListener(UpdateUsersList);
            UMI3DServer.Instance?.OnUserLeave.AddListener(UpdateUsersList);
        }

        public override void OnDelete()
        {
            UMI3DServer.Instance?.OnUserActive.RemoveListener(UpdateUsersList);
            UMI3DServer.Instance?.OnUserLeave.RemoveListener(UpdateUsersList);
        }

        private void UpdateUsersList(UMI3DUser u)
        {
            this.Outputs[0].Value = UMI3DServer.Instance.Users();
        }
    }
}
