using DigitalTwinMaker;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that update the validation value of an environment pose condition.
    /// </summary>
    [NodeLabel("User/Pose/Conditions/Update Environment Pose Condition")]
    public class UpdateEnvironmentPoseConditionNode : AbstractNodeController
    {
        private readonly IUMI3DServer umi3dServer;
        private readonly IDreamtimeLogger consoleLogger;

        public UpdateEnvironmentPoseConditionNode(IGraphController controller, IDreamtimeLogger consoleLogger, IUMI3DServer umi3dServer) : base(controller)
        {
            this.consoleLogger = consoleLogger;
            this.umi3dServer = umi3dServer;
        }

        public UpdateEnvironmentPoseConditionNode(IGraphController controller) : this(controller, new ConsoleLogger(), UMI3DServer.Instance)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Change the validation value of a environment pose condititon for some users.";
        }

        #region Anchors

        // # inputs
        public const string ENVIRONMENT_POSE_CONDITION_ANCHOR_LABEL = "Environment pose condition";
        public const string ENVIRONMENT_POSE_CONDITION_ANCHOR_TOOLTIP = "Environment pose condition to change validation value for.";
        private GraphAnchor environmentPoseConditionInput;

        public const string SHOULD_BE_VALIDATED_ANCHOR_LABEL = "Should be validated";
        public const string SHOULD_BE_VALIDATED_ANCHOR_TOOLTIP = "If true, the pose condition is validated when this node is triggered.";
        private GraphAnchor shouldBeValidatedInput;

        public const string USERS_ANCHOR_LABEL = "Users";
        public const string USERS_ANCHOR_TOOLTIP = "Users affected by the validation of the condition.\n " +
                                                   "When not specified, all users are affected.";
        private GraphAnchor usersInput;

        // # outputs
        private GraphAnchor triggerOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => UpdateEnvironmentPoseConditionValidation())
                    .Build(),

                CreateValueInAnchor(ENVIRONMENT_POSE_CONDITION_ANCHOR_LABEL, typeof(UMI3DEnvironmentPoseCondition))
                    .Tooltip(ENVIRONMENT_POSE_CONDITION_ANCHOR_TOOLTIP)
                    .Build(out this.environmentPoseConditionInput),

                CreateValueInAnchor(SHOULD_BE_VALIDATED_ANCHOR_LABEL, typeof(bool))
                    .Tooltip(SHOULD_BE_VALIDATED_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.shouldBeValidatedInput),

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

        private void UpdateEnvironmentPoseConditionValidation()
        {
            UMI3DEnvironmentPoseCondition environmentPoseCondition = GraphObjectConverter.TryConvert<UMI3DEnvironmentPoseCondition>(this.environmentPoseConditionInput.Value);
            bool shouldBeValidated = GraphObjectConverter.TryConvert<bool>(this.shouldBeValidatedInput.Value);
            IEnumerable<UMI3DUser> affectedUsers = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersInput.Value);

            if (environmentPoseCondition == null)
            {
                SkipNode("Invalid value. Environment pose condition is null.");
                return;
            }

            affectedUsers ??= this.umi3dServer.UserSetWhenHasJoined();

            if (affectedUsers.Count() == 0)
                return;

            Queue<Operation> operations = new();

            Operation operation;
            foreach (UMI3DUser user in affectedUsers)
            {
                if (shouldBeValidated)
                    operation = environmentPoseCondition.Validate(user);
                else
                    operation = environmentPoseCondition.Invalidate(user);

                if (operation == null)
                    continue;

                operations.Enqueue(operation);
            }

            Transaction t = new(true);
            t.AddIfNotNull(operations);
            this.umi3dServer.DispatchTransaction(t);

            this.triggerOutput.TriggerObservers();
        }

        private string GenericErrorMessage => $"Graph Error: Graph {this.GraphController.Graph.Name} node {this.Node.Name}\n";
        private string NodeSkippedMessage => $"Node skipped. No pose condition created.";

        private void SkipNode(string errorMessage)
        {
            this.consoleLogger.Log(this.GenericErrorMessage + errorMessage + "\n" + this.NodeSkippedMessage, LOG_SEVERITY.Medium);
            this.triggerOutput.TriggerObservers();
        }
    }
}