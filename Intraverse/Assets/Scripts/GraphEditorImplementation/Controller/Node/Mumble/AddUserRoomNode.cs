using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.AudioConv
{
    //Set color to purple
    [NodeLabel("Mumble/Add User In Audio Room")]
    public class AddUserRoomNode : AbstractNodeController
    {
        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Add a given User list into a given Audio Room";
        }

        public AddUserRoomNode(IGraphController controller) : base(controller)
        {

        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Add User").OnTrigger(AddUser).Build(),
                CreateValueInAnchor("Room",typeof(AudioRoom))
                .Tooltip("Audio Room to add a given User list into")
                .Build(),
                CreateValueInAnchor("User",typeof(IEnumerable<UMI3DUser>))
                .Tooltip("Users to add into a given Audio Room\n"+GraphEditorName.usersTooltip)
                .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void AddUser(GraphAnchor anchor, object arg2)
        {
            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value);

            if (this.Inputs.Count >= 3 
                && this.Inputs[1].Value is AudioRoom room
                && users is not null)
            {
                room.AddUser(users);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}