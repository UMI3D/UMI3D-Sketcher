using Dreamtime.Pose;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.common.userCapture;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose
{
    /// <summary>
    /// Node that allows to force a pose application to a user.
    /// </summary>
    [NodeLabel("User/Pose/Get Pose Root")]
    public class GetPoseRootNode : AbstractNodeController
    {
        public GetPoseRootNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "Extract the bone that is the root of a pose.";
        }

        #region Anchors

        // # inputs
        public const string POSE_RESOURCE_ANCHOR_LABEL = "Pose";
        public const string POSE_RESOURCE_ANCHOR_TOOLTIP = "Pose resource played by users' skeleton.";
        private GraphAnchor poseInput;

        // # outputs
        public const string ROOT_BONE_ANCHOR_ANCHOR_OUTPUT_LABEL = "Root Bone Type";
        public const string ROOT_BONE_ANCHOR_ANCHOR_OUTPUT_TOOLTIP = "Bone that is the root of the pose ressource.";
        private GraphAnchor rootBoneAnchorOutput;

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor(POSE_RESOURCE_ANCHOR_LABEL, typeof(PoseAnimation))
                    .Tooltip(POSE_RESOURCE_ANCHOR_TOOLTIP)
                    .ValueInteractable()
                    .Filter(GraphEditorFilter.poseResourceFilter)
                    .OnTrigger(this.OnTrigger)
                    .Build(out this.poseInput)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                  CreateValueOutAnchor(ROOT_BONE_ANCHOR_ANCHOR_OUTPUT_LABEL, typeof(uint))
                    .Tooltip(ROOT_BONE_ANCHOR_ANCHOR_OUTPUT_TOOLTIP)
                    .DefaultValue(BoneType.None)
                    .Build(out this.rootBoneAnchorOutput)
            };
        }

        #endregion Anchors


        private void OnTrigger(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            this.ChangePoseRootValue();
        }

        private void ChangePoseRootValue()
        {
            PoseAnimation poseAnimation = GraphObjectConverter.TryConvert<PoseAnimation>(this.poseInput.Value);

            this.rootBoneAnchorOutput.Value = poseAnimation?.poseResource?.Anchor?.bone ?? BoneType.None;
            this.rootBoneAnchorOutput.TriggerObservers();
        }
    }
}