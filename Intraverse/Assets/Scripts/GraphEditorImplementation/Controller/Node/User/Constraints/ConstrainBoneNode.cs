using DigitalTwinMaker;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.userCapture.tracking.constraint;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Constraints
{
    /// <summary>
    /// Node that allows to force a pose application to a user.
    /// </summary>
    [NodeLabel("User/Bone constraint/Constrain Bone")]
    public class ConstrainBoneNode : AbstractNodeController
    {
        public ConstrainBoneNode(IGraphController controller, IIntraverseLogger consoleLogger, IUMI3DServer umi3dServer) : base(controller)
        {
            this.consoleLogger = consoleLogger;
            this.umi3dServer = umi3dServer;
        }

        public ConstrainBoneNode(IGraphController controller) : this(controller, new ConsoleLogger(), UMI3DServer.Instance)
        {
        }

        private readonly IUMI3DServer umi3dServer;
        private readonly IIntraverseLogger consoleLogger;

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Apply or remove a constraint on user's skeleton.";
        }

        #region Anchors

        // # inputs
        public const string APPLY_CONSTRAINT_ANCHOR_LABEL = "Apply constraint";
        public const string APPLY_CONSTRAINT_ANCHOR_TOOLTIP = "Trigger this to apply the specifed constraint.";

        public const string REMOVE_CONSTRAINT_ANCHOR_LABEL = "Remove constraint";
        public const string REMOVE_CONSTRAINT_ANCHOR_TOOLTIP = "Trigger this to remove the specifed constraint.";

        public const string CONSTRAINT_ANCHOR_LABEL = "Bone constraint";
        public const string CONSTRAINT_ANCHOR_TOOLTIP = "Constraint to apply/remove.";
        private GraphAnchor constraintInput;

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
                CreateTriggerInAnchor(APPLY_CONSTRAINT_ANCHOR_LABEL)
                    .Tooltip(APPLY_CONSTRAINT_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => ChangeBoneConstraintApplication(true))
                    .Build(),

                CreateTriggerInAnchor(REMOVE_CONSTRAINT_ANCHOR_LABEL)
                    .Tooltip(REMOVE_CONSTRAINT_ANCHOR_TOOLTIP)
                    .OnTrigger((_, _) => ChangeBoneConstraintApplication(false))
                    .Build(),

                 CreateValueInAnchor(CONSTRAINT_ANCHOR_LABEL, typeof(UMI3DNodeBoneConstraint))
                    .Tooltip(CONSTRAINT_ANCHOR_TOOLTIP)
                    .Build(out this.constraintInput),

                CreateValueInAnchor(USERS_ANCHOR_LABEL, typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInput)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput)
            };
        }

        #endregion Anchors

        private void ChangeBoneConstraintApplication(bool shouldBeApplied)
        {
            UMI3DNodeBoneConstraint nodeBoneConstraint = GraphObjectConverter.TryConvert<UMI3DNodeBoneConstraint>(this.constraintInput.Value);
            IEnumerable<UMI3DUser> affectedUsers = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersInput.Value);

            if (nodeBoneConstraint == null)
            {
                SkipNode($"Invalid constraint. Constraint is undefined. Please set a constraint as input.");
                return;
            }

            Transaction t = new(true);

            if (affectedUsers == null)
            {
                t.AddIfNotNull(nodeBoneConstraint.ShouldBeApplied.SetValue(shouldBeApplied));
                t.AddIfNotNull(nodeBoneConstraint.ShouldBeApplied.Sync());
            }
            else
                t.AddIfNotNull(affectedUsers.Select(u => nodeBoneConstraint.ShouldBeApplied.SetValue(u, shouldBeApplied)));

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