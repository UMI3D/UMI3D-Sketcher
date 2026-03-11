using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Unmute User")]
    public class UnmuteUserNode : AbstractMicrophoneUserRequestWithUsersNode
    {
        public UnmuteUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        public UnmuteUserNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher, server)
        {
        }

        protected override string Tooltip() => "Unmute user(s).\nThis request might be ignored according to the client settings";

        protected override bool GetStatus() => true;
    }
}
