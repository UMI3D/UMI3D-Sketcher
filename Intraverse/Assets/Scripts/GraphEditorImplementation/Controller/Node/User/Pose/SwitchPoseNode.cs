using DigitalTwinMaker;
using Dreamtime.Pose;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that allows to switch smoothly two poses on a user.
    /// </summary>
    /// Required because to do into a single transaction to avoid sluttering.
    [NodeLabel("User/Pose/Switch Pose")]
    public class SwitchPoseNode : AbstractNodeController
    {
        #region DI

        private readonly IUMI3DServer umi3dServer;
        private readonly IDreamtimeLogger consoleLogger;

        public SwitchPoseNode(IGraphController controller, IDreamtimeLogger consoleLogger, IUMI3DServer umi3dServer) : base(controller)
        {
            this.consoleLogger = consoleLogger;
            this.umi3dServer = umi3dServer;
        }

        #endregion DI

        public SwitchPoseNode(IGraphController controller) : this(controller, new ConsoleLogger(), UMI3DServer.Instance)
        {
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Switch smoothly two poses on a user.";
        }

        #region Anchors

        // # inputs
        public const string POSE_TO_STOP_ANCHOR_LABEL = "Pose to stop";
        public const string POSE_TO_STOP_ANCHOR_TOOLTIP = "Pose ressource played by users' skeleton and which should be stopped.";
        private GraphAnchor poseToStopInput;

        public const string POSE_TO_PLAY_ANCHOR_LABEL = "Pose to play";
        public const string POSE_TO_PLAY_ANCHOR_TOOLTIP = "Pose ressource to play on users' skeleton.";
        private GraphAnchor poseToPlayInput;

        public const string USERS_ANCHOR_LABEL = "Users";
        public const string USERS_ANCHOR_TOOLTIP = GraphEditorName.usersTooltip;
        private GraphAnchor usersInput;

        // # outputs
        private GraphAnchor triggerOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => this.OnTrigger())
                    .Build(),

                CreateValueInAnchor(POSE_TO_STOP_ANCHOR_LABEL, typeof(PoseAnimation))
                    .Tooltip(POSE_TO_STOP_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .Filter(GraphEditorFilter.poseResourceFilter)
                    .Build(out this.poseToStopInput),

                CreateValueInAnchor(POSE_TO_PLAY_ANCHOR_LABEL, typeof(PoseAnimation))
                    .Tooltip(POSE_TO_PLAY_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .Filter(GraphEditorFilter.poseResourceFilter)
                    .Build(out this.poseToPlayInput),

                CreateValueInAnchor(USERS_ANCHOR_LABEL, typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(USERS_ANCHOR_TOOLTIP)
                    .Build(out this.usersInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput)
            };
        }

        #endregion Anchors

        private void OnTrigger()
        {
            if (this.GraphController.Context is null) // check if a graph is defined, otherwise server is not running
                return;

            PoseAnimation poseAnimationToStop = GraphObjectConverter.TryConvert<PoseAnimation>(this.poseToStopInput.Value);
            PoseAnimation poseAnimationToPlay = GraphObjectConverter.TryConvert<PoseAnimation>(this.poseToPlayInput.Value);
            IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersInput.Value);

            users ??= this.umi3dServer.UserSetWhenHasJoined();

            SwitchPose(poseAnimationToStop, poseAnimationToPlay, users);
        }

        private void SwitchPose(PoseAnimation poseAnimationToStop, PoseAnimation poseAnimationToPlay, IEnumerable<UMI3DUser> users)
        {
            Transaction transaction = new() { reliable = true };

            PoseClip poseClipToStop = poseAnimationToStop?.poseClip;
            PoseClip poseClipToPlay = poseAnimationToPlay?.poseClip;

            if (poseClipToStop == null && poseClipToPlay == null)
            {
                SkipNode("No pose input.");
                return;
            }

            if (poseClipToStop != null)
            {
                transaction.AddIfNotNull(new PlayPoseClipRequest(poseClipToStop.Id(), true) { users = new HashSet<UMI3DUser>(users) });
            }
            else
                this.consoleLogger.Log(this.GenericWarningMessage + "Unspecified input on Pose to stop anchor. Please provide one, or prefer node InstantPose.", LOG_SEVERITY.Low);

            if (poseClipToPlay != null)
            {
                transaction.AddIfNotNull(new PlayPoseClipRequest(poseClipToPlay.Id(), false) { users = new HashSet<UMI3DUser>(users) });
            }
            else
                this.consoleLogger.Log(this.GenericWarningMessage + "Unspecified input on Pose to play anchor. Please provide one, or prefer node InstantPose.", LOG_SEVERITY.Low);

            this.umi3dServer.DispatchTransaction(transaction);
            this.triggerOutput.TriggerObservers();
        }

        private string GenericWarningMessage => $"Graph Warning: Graph {this.GraphController.Graph.Name} node {this.Node.Name}\n";
        private string GenericErrorMessage => $"Graph Error: Graph {this.GraphController.Graph.Name} node {this.Node.Name}\n";
        private string NodeSkippedMessage => $"Node skipped. No pose switched.";

        private void SkipNode(string errorMessage)
        {
            this.consoleLogger.Log(this.GenericErrorMessage + errorMessage + "\n" + this.NodeSkippedMessage, LOG_SEVERITY.Medium);
            this.triggerOutput.TriggerObservers();
        }
    }
}