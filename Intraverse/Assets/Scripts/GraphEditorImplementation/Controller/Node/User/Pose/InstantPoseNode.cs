using Dreamtime.Pose;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that allows to force a pose application or stop to a user.
    /// </summary>
    [NodeLabel("User/Pose/Instant Pose")]
    public class InstantPoseNode : AbstractNodeController
    {
        #region DI

        private readonly IUMI3DServer umi3dServer;

        public InstantPoseNode(IGraphController controller,
                            IUMI3DServer umi3dServer)
            : base(controller)
        {
            this.umi3dServer = umi3dServer;
        }

        #endregion DI

        public InstantPoseNode(IGraphController controller) : this(controller,
                                                                umi3dServer: UMI3DCollaborationServer.Instance)
        {
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Play or stop instantaneously a pose to user(s).";
        }

        #region Anchors

        // # inputs
        public const string PLAY_TRIGGER_ANCHOR_LABEL = "Play";
        public const string PLAY_TRIGGER_ANCHOR_TOOLTIP = "Trigger this to make users play the pose.";

        public const string STOP_TRIGGER_ANCHOR_LABEL = "Stop";
        public const string STOP_TRIGGER_ANCHOR_TOOLTIP = "Trigger this to make users stop the pose.";

        public const string POSE_RESOURCE_ANCHOR_LABEL = "Pose";
        public const string POSE_RESOURCE_ANCHOR_TOOLTIP = "Pose resource played by users' skeleton.";
        private GraphAnchor poseInput;

        public const string USERS_ANCHOR_LABEL = "Users";
        public const string USERS_ANCHOR_TOOLTIP = GraphEditorName.usersTooltip;
        private GraphAnchor usersInput;

        public const string TRANSITION_DURATION_ANCHOR_LABEL = "Transition duration (s)";
        public const string TRANSITION_DURATION_ANCHOR_TOOLTIP = "Transition duration in seconds when playing/stopping pose.";
        private GraphAnchor transitionDurationInput;

        // # outputs
        private GraphAnchor triggerOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor(PLAY_TRIGGER_ANCHOR_LABEL)
                    .Tooltip(PLAY_TRIGGER_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => this.OnTrigger(true))
                    .Build(),

                CreateTriggerInAnchor(STOP_TRIGGER_ANCHOR_LABEL)
                    .Tooltip(STOP_TRIGGER_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => this.OnTrigger(false))
                    .Build(),

                CreateValueInAnchor(POSE_RESOURCE_ANCHOR_LABEL, typeof(PoseAnimation))
                    .Tooltip(POSE_RESOURCE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .Filter(GraphEditorFilter.poseResourceFilter)
                    .Build(out this.poseInput),

                CreateValueInAnchor(USERS_ANCHOR_LABEL, typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(USERS_ANCHOR_TOOLTIP)
                    .Build(out this.usersInput),

                CreateValueInAnchor(TRANSITION_DURATION_ANCHOR_LABEL, typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0.25f)
                    .Tooltip(TRANSITION_DURATION_ANCHOR_TOOLTIP)
                    .Build(out this.transitionDurationInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput)
            };
        }

        #endregion Anchors

        private void OnTrigger(bool triggerPlay)
        {
            if (this.GraphController.Context is null) // check if a graph is defined, otherwise server is not running
                return;

            try
            {
                PoseAnimation poseAnimation = GraphObjectConverter.TryConvert<PoseAnimation>(this.poseInput.Value);
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersInput.Value);
                float transitionDuration = GraphObjectConverter.TryConvert<float>(this.transitionDurationInput.Value);

                users ??= this.umi3dServer.UserSetWhenHasJoined();

                if (poseAnimation != null)
                    MakePose(poseAnimation, users, !triggerPlay, transitionDuration);
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.triggerOutput.TriggerObservers();
        }

        private void MakePose(PoseAnimation poseAnimation, IEnumerable<UMI3DUser> users, bool shouldStopPose, float transitionDuration)
        {
            PoseClip poseClip = poseAnimation?.poseClip;
            if (poseClip is null)
                return;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(poseClip.GetLoadEntity(new HashSet<UMI3DUser>(users)));

            Operation request = new PlayPoseClipRequest(poseClip.Id(), stopPose: shouldStopPose) 
            { 
                users = new HashSet<UMI3DUser>(users), 
                transitionDuration = transitionDuration 
            };
            transaction.AddIfNotNull(request);

            this.umi3dServer.DispatchTransaction(transaction);
        }
    }
}