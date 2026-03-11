using DigitalTwinMaker;
using Dreamtime.AvatarManagement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Avatar
{
    /// <summary>
    /// Node that is triggered when an avatar is attributed to a user.
    /// </summary>
    [NodeLabel("User/Avatar/On Avatar Instanciated")]
    public class OnAvatarInstanciatedNode : AbstractNodeController
    {
        #region DI

        private IAvatarManager avatarManager;

        public OnAvatarInstanciatedNode(IGraphController controller,
                                   IAvatarManager avatarManager)
            : base(controller)
        {
            this.avatarManager = avatarManager;

            if (this.avatarManager != null)
                this.avatarManager.Handled += OnAvatarInstanciated;

            TwinPlayer.Instance.AvatarManagerChanged += ChangeAvatarManager;
        }

        private void ChangeAvatarManager(IAvatarManager oldAvatarMabager, IAvatarManager newAvatarManager)
        {
            if (oldAvatarMabager != null)
                oldAvatarMabager.Handled -= OnAvatarInstanciated;

            if (newAvatarManager == null)
                throw new System.ArgumentNullException(nameof(newAvatarManager));

            newAvatarManager.Handled += OnAvatarInstanciated;
            this.avatarManager = newAvatarManager;
        }

        #endregion DI

        public OnAvatarInstanciatedNode(IGraphController controller) : this(controller,
                                                                avatarManager: TwinPlayer.Instance?.AvatarManager)
        {
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Triggered when an avatar is attributed to a user";
        }

        public override void OnDelete()
        {
            TwinPlayer.Instance.AvatarManagerChanged -= ChangeAvatarManager;
            base.OnDelete();
        }

        #region Anchors

        // # inputs
        // no inputs, listen to a manager

        // # outputs
        public const string TRIGGER_OUTPUT_ANCHOR_LABEL = "On Avatar Instanciated";

        public const string TRIGGER_OUTPUT_ANCHOR_TOOLTIP = "Triggered when an avatar instance has been created for a user.";
        private GraphAnchor triggerOutput;

        public const string USER_OUTPUT_ANCHOR_LABEL = "User";
        public const string USER_OUTPUT_ANCHOR_TOOLTIP = "User for which the avatar has been created.";
        private GraphAnchor userOutput;

        public const string AVATAR_MODEL_OUTPUT_ANCHOR_LABEL = "Avatar Model";
        public const string AVATAR_MODEL_OUTPUT_ANCHOR_TOOLTIP = "3D model being the avatar of the user.";
        private GraphAnchor avatarModelOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor(TRIGGER_OUTPUT_ANCHOR_LABEL)
                    .Tooltip(TRIGGER_OUTPUT_ANCHOR_TOOLTIP)
                    .Build(out this.triggerOutput),
                CreateValueOutAnchor(USER_OUTPUT_ANCHOR_LABEL, typeof(UMI3DUser))
                    .Tooltip(USER_OUTPUT_ANCHOR_TOOLTIP)
                    .Build(out this.userOutput),
                CreateValueOutAnchor(AVATAR_MODEL_OUTPUT_ANCHOR_LABEL, typeof(UMI3DModel))
                    .Tooltip(AVATAR_MODEL_OUTPUT_ANCHOR_TOOLTIP)
                    .Build(out this.avatarModelOutput)
            };
        }

        #endregion Anchors

        private void OnAvatarInstanciated(AvatarInstance createdAvatar)
        {
            if (this.GraphController.Context is null) // check if a graph is defined, otherwise server is not running
                return;

            if (createdAvatar == null)
                throw new System.ArgumentNullException(nameof(createdAvatar), "Avatar manager sent an undefined avatar instance.");

            this.userOutput.Value = createdAvatar.user;
            this.avatarModelOutput.Value = createdAvatar.model;

            this.triggerOutput.TriggerObservers();
            this.userOutput.TriggerObservers();
            this.avatarModelOutput.TriggerObservers();
        }
    }
}