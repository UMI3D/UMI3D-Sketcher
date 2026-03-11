using Intraverse.GraphEditor.Common;
using umi3d.common.userCapture;

namespace Intraverse.GraphEditor.Controller.Node.Utility
{
    [NodeLabel("Utility/Bone Type Enum")]
    public class BoneTypeEnumNode : AbstractNodeController
    {
        public BoneTypeEnumNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "List all available user avatar bones.";

        private enum BoneTypeEnum
        {
            Viewpoint = (int)BoneType.Viewpoint,
            Head = (int)BoneType.Head,
            Hips = (int)BoneType.Hips,
            Spine = (int)BoneType.Spine,
            Chest = (int)BoneType.Chest,
            LeftHand = (int)BoneType.LeftHand,
            RightHand = (int)BoneType.RightHand,
            LeftElbow = (int)BoneType.LeftForearm,
            RightElbow = (int)BoneType.RightForearm,
            LeftShoulder = (int)BoneType.LeftShoulder,
            RightShoulder = (int)BoneType.RightShoulder,
            LeftKnee = (int)BoneType.LeftKnee,
            RightKnee = (int)BoneType.RightKnee,
            LeftFoot = (int)BoneType.LeftAnkle,
            RightFoot = (int)BoneType.RightAnkle,
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Bone", typeof(BoneTypeEnum))
                    .ValueInteractable()
                    .DefaultValue(BoneTypeEnum.Viewpoint)
                    .OnTrigger((anchor, val) =>
                    {
                        anchor.Value = val;
                        this.Outputs[0].Value = (uint)GraphObjectConverter.TryConvert<BoneTypeEnum>(val);
                    })
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Bone Type", typeof(uint))
                .Build()
            };
        }
    }
}