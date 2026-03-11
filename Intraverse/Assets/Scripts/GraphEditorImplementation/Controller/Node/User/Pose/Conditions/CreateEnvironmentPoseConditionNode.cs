using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that create a pose condition validated by the server.
    /// </summary>
    [NodeLabel("User/Pose/Conditions/Create Environment Pose Condition")]
    public class CreateEnvironmentPoseConditionNode : AbstractNodeController
    {
        public CreateEnvironmentPoseConditionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Create a pose condition validated by the server.";
        }

        #region Anchors

        // # inputs
        public const string IS_VALIDATED_ANCHOR_LABEL = "Is validated";
        public const string IS_VALIDATED_ANCHOR_TOOLTIP = "If true, the pose condition is validated at its creation.";
        private GraphAnchor isValidatedInput;

        // # outputs
        private GraphAnchor triggerOutput;

        public const string POSE_CONDITION_OUT_ANCHOR_LABEL = "Pose condition";
        public const string POSE_CONDITION_OUT_ANCHOR_TOOLTIP = "Condition that should be validated to apply a pose.";
        private GraphAnchor poseConditionOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger((_, _) => CreateEnvironmentPoseCondition())
                    .Build(),

                CreateValueInAnchor(IS_VALIDATED_ANCHOR_LABEL, typeof(bool))
                    .Tooltip(IS_VALIDATED_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.isValidatedInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                  CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutput),

                  CreateValueOutAnchor(POSE_CONDITION_OUT_ANCHOR_LABEL, typeof(UMI3DEnvironmentPoseCondition))
                    .Tooltip(POSE_CONDITION_OUT_ANCHOR_TOOLTIP)
                    .Build(out this.poseConditionOutput),
            };
        }

        #endregion Anchors

        private void CreateEnvironmentPoseCondition()
        {
            bool isValidated = GraphObjectConverter.TryConvert<bool>(this.isValidatedInput.Value);

            UMI3DEnvironmentPoseCondition poseCondition = new(isValidated);

            this.poseConditionOutput.Value = poseCondition;
            this.triggerOutput.TriggerObservers();
        }
    }
}