using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Mute All User")]
    public class MuteAllUserNode : AbstractMicrophoneUserRequestUserNode
    {
        private readonly IUMI3DServer server;

        public MuteAllUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        public MuteAllUserNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
        }

        protected override string Tooltip() => "Mute All user(s).";
        protected override bool GetStatus() => false;
        protected override IEnumerable<UMI3DUser> GetUsers() => this.server.UserSetWhenHasJoined();
    }
}
