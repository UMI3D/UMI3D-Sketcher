using Intraverse.GraphEditor.Common;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties
{
    [NodeLabel("User/Get All Servers Users")]
    public class GetAllServerUsersNode : AbstractNodeController
    {
        private readonly IUMI3DServer server;

        public GetAllServerUsersNode(IGraphController controller) : this(controller, UMI3DServer.Instance)
        {
        }

        public GetAllServerUsersNode(IGraphController controller, IUMI3DServer server) : base(controller)
        {
            this.server = server;

            this.server.OnUserActive.AddListener(UpdateUsersList);
            this.server.OnUserLeave.AddListener(UpdateUsersList);
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Return the collection of connected server users.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            { };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Servers", typeof(IEnumerable<UMI3DUser>))
                    .DefaultValue(new List<UMI3DUser>())
                    .Build(),
            };
        }

        public override void OnDelete()
        {
            this.server.OnUserActive.RemoveListener(UpdateUsersList);
            this.server.OnUserLeave.RemoveListener(UpdateUsersList);
        }

        private void UpdateUsersList(UMI3DUser _)
        {
            this.Outputs[0].Value = this.server.Users().Where(u => u is UMI3DServerUser);
        }
    }
}
