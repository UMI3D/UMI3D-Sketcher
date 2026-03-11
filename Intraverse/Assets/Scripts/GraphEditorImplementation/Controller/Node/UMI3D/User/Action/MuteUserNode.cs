using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Mute User")]
    public class MuteUserNode : AbstractMicrophoneUserRequestWithUsersNode
    {
        public MuteUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        public MuteUserNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher, server)
        {
        }

        protected override string Tooltip() => "Mute user(s).";

        protected override bool GetStatus() => false;
    }
}
