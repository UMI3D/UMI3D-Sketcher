using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Get Distant Servers")]
    public class GetDistantServersNode : AbstractNodeController
    {
        #region Fields
        GraphAnchor serversOutput;
        #endregion

        #region Methods

        public GetDistantServersNode(GraphController controller) : base(controller)
        { }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Node to get all distant servers";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("Servers", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip("List of distant servers")
                    .DefaultValue(UMI3DEnvironmentClient.Users)
                    .Build(out this.serversOutput),
            };

            UMI3DEnvironmentClient.UsersListUpdated += UpdateUsersList;
        }

        public override void OnDelete()
        {
            UMI3DEnvironmentClient.UsersListUpdated -= UpdateUsersList;
        }

        private void UpdateUsersList()
        {
            this.serversOutput.Value = UMI3DEnvironmentClient.Users;
        }

        #endregion
    }
}