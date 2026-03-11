using Dreamtime.AvatarManagement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.User.Avatar
{
    [NodeLabel("User/Avatar/Get User Avatar")]
    public class GetUserAvatarNode : AbstractNodeController
    {
        private GraphAnchor userInAnchor, triggerOutAnchor, avatarOurAnchor;

        private readonly IAvatarManager avatarManager;

        public GetUserAvatarNode(IGraphController controller) : this(controller, AvatarManager.Instance)
        {
        }

        public GetUserAvatarNode(IGraphController controller, IAvatarManager avatarManager) : base(controller)
        {
            this.avatarManager = avatarManager;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Return the avatar 3D model of the user.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(GetAvatar)
                    .Build(),
                CreateValueInAnchor("User", typeof(UMI3DUser))
                    .Build(out this.userInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Avatar", typeof(UMI3DModel))
                    .Build(out this.avatarOurAnchor)
            };
        }

        private void GetAvatar(GraphAnchor anchor, object _)
        {
            UMI3DUser user = this.userInAnchor.TryConvertValue<UMI3DUser>();

            if (user != null)
            {
                AvatarInstance instance = this.avatarManager.GetAvatarInstance(user);
                this.avatarOurAnchor.Value = instance?.model;
            }
            else
            {
                this.avatarOurAnchor.Value = null;
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}
