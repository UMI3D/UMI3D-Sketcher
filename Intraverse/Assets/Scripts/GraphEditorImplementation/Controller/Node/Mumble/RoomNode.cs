using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.AudioConv
{
    //Set color to purple
    [NodeLabel("Mumble/Create Audio Room")]
    public class RoomNode : AbstractNodeController
    {
        protected AudioRoom room;

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Create an Audio Room";
        }

        public RoomNode(IGraphController controller) : base(controller)
        {

        }

        protected override void DefineInputsAndOutputs()
        {
            this.room = new AudioRoom();

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("Room",typeof(AudioRoom))
                .Tooltip("Audio Room created by this node")
                .DefaultValue(this.room)
                .Build()
            };
        }

        public override void OnDelete()
        {
            base.OnDelete();
            this.room.OnDelete();
        }
    }
}