using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    public abstract class AbstractMicrophoneUserRequestWithUsersNode : AbstractMicrophoneUserRequestUserNode
    {
        private GraphAnchor usersAnchor;

        private readonly IUMI3DServer server;

        public AbstractMicrophoneUserRequestWithUsersNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        public AbstractMicrophoneUserRequestWithUsersNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();
            this.InternalInputs.Add(
                 CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersAnchor)
                    );

        }

        protected override IEnumerable<UMI3DUser> GetUsers()
            => this.usersAnchor.TryConvertValue<IEnumerable<UMI3DUser>>()
            ?? this.server.UserSetWhenHasJoined();

    }
}
