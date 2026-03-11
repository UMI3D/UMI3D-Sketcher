using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Dreamtime.Pose
{
    public class DistanceOnlySkeletonPoseAnimatorComponentModeHandler : AbstractSkeletonPoseAnimatorComponentModeHandler
    {
        public override SkeletonPoseAnimatorComponentMode Mode => SkeletonPoseAnimatorComponentMode.DEFAULT;

        public DistanceOnlySkeletonPoseAnimatorComponentModeHandler(UMI3DPoseAnimator poseAnimator) : base(poseAnimator)
        {
        }

        public override void Set()
        {
            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>()
            {
                MagnitudeConditionNormal,
                MagnitudeConditionLimit,
            });
            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);
        }

        public override void Reset()
        {
            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>());
            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);
        }

        protected override void Activate(UMI3DUser user)
        {
            // nothing
        }

        protected override void Deactivate(UMI3DUser user)
        {
            // nothing
        }
    }
}