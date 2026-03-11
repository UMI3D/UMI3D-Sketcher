using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.AudioConv
{
    //Set color to purple
    [NodeLabel("Mumble/Remove User In Audio Room")]
    public class RemoveUserRoomNode : AbstractNodeController
    {
        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Remove a given User list from a given Audio Room";
        }

        public RemoveUserRoomNode(IGraphController controller) : base(controller)
        {

        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Remove User").OnTrigger(RemoveUser).Build(),
                CreateValueInAnchor("Room",typeof(AudioRoom))
                .Tooltip("Audio Room to remove a given User list from")
                .Build(),
                CreateValueInAnchor("Users",typeof(IEnumerable<UMI3DUser>))
                .Tooltip("Users to remove from a given Audio Room\n"+GraphEditorName.usersTooltip)
                .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void RemoveUser(GraphAnchor anchor, object arg2)
        {
            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value);

            if (this.Inputs.Count >= 3
                && this.Inputs[1].Value is AudioRoom room
                && users is not null)
            {
                room.RemoveUser(users);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}