using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk.userCapture.pose;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that gives a pose condition that the opposite of another pose condition, following a NOT logic.
    /// </summary>
    [NodeLabel("User/Pose/Conditions/Operators/Not Pose Condition Operator")]
    public class NotPoseConditionOperatorNode : AbstractNodeController
    {
        public NotPoseConditionOperatorNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Gives a pose condition that the opposite of another pose condition, following a NOT logic.";
        }

        #region Anchors

        // # inputs
        public const string POSE_CONDITION_A_ANCHOR_LABEL = "Pose condition A";
        public const string POSE_CONDITION_A_ANCHOR_TOOLTIP = "Pose condition ruling the application of a pose.";
        private GraphAnchor poseConditionAInput;

        // # outputs
        public const string POSE_CONDITION_NOT_A_OUTPUT_ANCHOR_LABEL = "Pose condition (not A)";
        public const string POSE_CONDITION_NOT_A_OUTPUT_ANCHOR_TOOLTIP = "Pose condition validated when A is not validated.";
        private GraphAnchor poseConditionNotAOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor(POSE_CONDITION_A_ANCHOR_LABEL, typeof(IPoseAnimatorActivationCondition))
                    .OnTrigger(this.OnValueChanged)
                    .Tooltip(POSE_CONDITION_A_ANCHOR_TOOLTIP)
                    .Build(out this.poseConditionAInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                 CreateValueOutAnchor("Pose condition (not A)", typeof(IPoseAnimatorActivationCondition))
                    .Tooltip("Pose condition validated when A is not validated.")
                    .Build(out this.poseConditionNotAOutput),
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
            IPoseAnimatorActivationCondition poseCondition = GraphObjectConverter.TryConvert<IPoseAnimatorActivationCondition>(this.poseConditionAInput.Value);

            IPoseAnimatorActivationCondition poseConditionCombination = !poseCondition;

            this.poseConditionNotAOutput.Value = poseConditionCombination;
            this.poseConditionNotAOutput.TriggerObservers();
        }
    }
}