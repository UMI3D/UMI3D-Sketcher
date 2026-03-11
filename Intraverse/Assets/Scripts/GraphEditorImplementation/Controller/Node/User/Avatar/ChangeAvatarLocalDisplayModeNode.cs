using DigitalTwinMaker;
using Dreamtime.AvatarManagement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Avatar
{
    /// <summary>
    /// Node that is triggered when an avatar is attributed to a user.
    /// </summary>
    [NodeLabel("User/Avatar/Change Avatar Local Display Mode")]
    public class ChangeAvatarLocalDisplayModeNode : AbstractNodeController
    {
        #region DI

        private readonly UMI3DCollaborationServer collaborationServerService;
        private readonly IUMI3DServer umi3dServer;
        private readonly IAvatarManager avatarManager;

        public ChangeAvatarLocalDisplayModeNode(IGraphController controller,
                                   IUMI3DServer umi3dServer,
                                   IAvatarManager avatarManager)
            : base(controller)
        {
            this.umi3dServer = umi3dServer;
            this.avatarManager = avatarManager;
        }

        #endregion DI

        public ChangeAvatarLocalDisplayModeNode(IGraphController controller) : this(controller,
                                                                umi3dServer: UMI3DCollaborationServer.Exists ? UMI3DCollaborationServer.Instance : null,
                                                                avatarManager: TwinPlayer.Instance != null ? TwinPlayer.Instance.AvatarManager : null)
        {
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Change the avatar visibility of a user on their own browser.";
        }

        #region Anchors

        // # inputs
        public const string TRIGGER_ANCHOR_LABEL = "";

        public const string TRIGGER_ANCHOR_TOOLTIP = "Trigger this to change the avatar visibility.";

        public const string LOCAL_DISPLAY_MODE_ANCHOR_LABEL = "Display mode";
        public const string LOCAL_DISPLAY_MODE_ANCHOR_TOOLTIP = "Way that their own avatar appears on the user browser.";
        private GraphAnchor displayModeInput;

        public const string USER_ANCHOR_LABEL = "Users";
        public const string USER_ANCHOR_TOOLTIP = "User to change the avatar visibility for. " + GraphEditorName.usersTooltip;
        private GraphAnchor usersInput;

        // # outputs
        public const string TRIGGER_OUTPUT_ANCHOR_LABEL = "";

        private GraphAnchor triggerOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor(TRIGGER_ANCHOR_LABEL)
                    .Tooltip(TRIGGER_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => OnTrigger())
                    .Build(),

                CreateValueInAnchor(LOCAL_DISPLAY_MODE_ANCHOR_LABEL, typeof(AvatarLocalDisplayMode))
                    .Tooltip(LOCAL_DISPLAY_MODE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(AvatarLocalDisplayMode.FULL_BODY)
                    .Build(out this.displayModeInput),

                CreateValueInAnchor(USER_ANCHOR_LABEL, typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(USER_ANCHOR_TOOLTIP)
                    .Build(out this.usersInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor(TRIGGER_OUTPUT_ANCHOR_LABEL)
                    .Build(out this.triggerOutput)
            };
        }

        #endregion Anchors

        private void OnTrigger()
        {
            if (this.GraphController.Context is null) // check if a graph is defined, otherwise server is not running
                return;

            AvatarLocalDisplayMode avatarLocalDisplayMode = GraphObjectConverter.TryConvert<AvatarLocalDisplayMode>(this.displayModeInput.Value);
            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersInput.Value);

            users ??= this.umi3dServer.UserSetWhenHasJoined();

            Transaction t = new(true);

            foreach (UMI3DUser user in users)
            {
                AvatarInstance avatarInstance = this.avatarManager.GetAvatarInstance(user);

                if ((avatarInstance.displayMode?.ModeType ?? default) == avatarLocalDisplayMode)
                    continue;

                t.AddIfNotNull(avatarInstance.model?.objectActive.SetValue(user, false));
                t.AddIfNotNull(this.avatarManager.ChangeLocalDisplayMode(user, avatarLocalDisplayMode));
                t.AddIfNotNull(avatarInstance.model?.objectActive.SetValue(user, true));
            }

            this.umi3dServer.DispatchTransaction(t);

            this.triggerOutput.TriggerObservers();
        }
    }
}