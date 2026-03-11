using System.Collections.Generic;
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
            this.poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>()
            {
                this.MagnitudeConditionNormal,
                this.MagnitudeConditionLimit,
            });
            this.poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);
        }

        public override void Reset()
        {
            this.poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>());
            this.poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);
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