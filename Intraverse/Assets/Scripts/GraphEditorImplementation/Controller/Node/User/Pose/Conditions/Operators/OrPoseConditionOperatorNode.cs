using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that gives a pose condition that combines two other pose conditions with an OR logic.
    /// </summary>
    [NodeLabel("User/Pose/Conditions/Operators/Or Pose Condition Operator")]
    public class OrPoseConditionOperatorNode : AbstractNodeController
    {
        public OrPoseConditionOperatorNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Gives a pose condition that combines two other pose conditions with an OR logic.";
        }

        #region Anchors

        // # inputs
        public const string POSE_CONDITION_A_ANCHOR_LABEL = "Pose condition A";
        public const string POSE_CONDITION_A_ANCHOR_TOOLTIP = "Pose condition ruling the application of a pose.";
        private GraphAnchor poseConditionAInput;

        public const string POSE_CONDITION_B_ANCHOR_LABEL = "Pose condition B";
        public const string POSE_CONDITION_B_ANCHOR_TOOLTIP = "Pose condition ruling the application of a pose.";
        private GraphAnchor poseConditionBInput;

        // # outputs
        public const string POSE_CONDITION_OR_OUTPUT_ANCHOR_LABEL = "Pose condition (A or B)";
        public const string POSE_CONDITION_OR_OUTPUT_ANCHOR_TOOLTIP = "Pose condition validated if either A or B is validated.";
        private GraphAnchor poseConditionCombinationOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor(POSE_CONDITION_A_ANCHOR_LABEL, typeof(IPoseAnimatorActivationCondition))
                    .OnTrigger(this.OnValueChanged)
                    .Tooltip(POSE_CONDITION_A_ANCHOR_TOOLTIP)
                    .Build(out this.poseConditionAInput),

                CreateValueInAnchor(POSE_CONDITION_B_ANCHOR_LABEL, typeof(IPoseAnimatorActivationCondition))
                    .OnTrigger(this.OnValueChanged)
                    .Tooltip(POSE_CONDITION_B_ANCHOR_TOOLTIP)
                    .Build(out this.poseConditionBInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                 CreateValueOutAnchor(POSE_CONDITION_OR_OUTPUT_ANCHOR_LABEL, typeof(IPoseAnimatorActivationCondition))
                    .Tooltip(POSE_CONDITION_OR_OUTPUT_ANCHOR_TOOLTIP)
                    .Build(out this.poseConditionCombinationOutput),
            };
        }

        #endregion Anchors

        private void OnValueChanged(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            CombinePoseConditions();
        }

        private void CombinePoseConditions()
        {
            IPoseAnimatorActivationCondition poseConditionB = GraphObjectConverter.TryConvert<IPoseAnimatorActivationCondition>(this.poseConditionBInput.Value);
            IPoseAnimatorActivationCondition poseConditionA = GraphObjectConverter.TryConvert<IPoseAnimatorActivationCondition>(this.poseConditionAInput.Value);

            IPoseAnimatorActivationCondition poseConditionCombination;

            if (poseConditionA == null)
                poseConditionCombination = poseConditionA;
            else if (poseConditionB == null)
                poseConditionCombination = poseConditionB;
            else
                poseConditionCombination = poseConditionA | poseConditionB;

            this.poseConditionCombinationOutput.Value = poseConditionCombination;
            this.poseConditionCombinationOutput.TriggerObservers();
        }
    }
}