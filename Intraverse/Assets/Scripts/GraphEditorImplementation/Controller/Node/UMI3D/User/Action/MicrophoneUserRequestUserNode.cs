using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Microphone Status Request")]
    public class MicrophoneUserRequestUserNode : AbstractMicrophoneUserRequestWithUsersNode
    {
        GraphAnchor statusAnchor;

        public MicrophoneUserRequestUserNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        public MicrophoneUserRequestUserNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher, server)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();
            this.InternalInputs.Add(
                CreateValueInAnchor("Status", typeof(bool))
                    .Tooltip("Request to open the microphone on true and close it on false")
                    .ValueInteractable()
                    .Build(out this.statusAnchor));

        }

        protected override string Tooltip() => "Mute or Unmute user(s).\nThis request might be ignored according to the client settings";

        protected override bool GetStatus() => GraphObjectConverter.TryConvert<bool>(this.statusAnchor.Value);
    }
}
