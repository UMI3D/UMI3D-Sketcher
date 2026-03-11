using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.pose;

namespace Dreamtime.Pose
{
    public class HoverSkeletonPoseAnimatorComponentModeHandler : AbstractSkeletonPoseAnimatorComponentModeHandler
    {
        public UMI3DEnvironmentPoseCondition poseCondition;
        public UMI3DInteractable interactable;

        public override SkeletonPoseAnimatorComponentMode Mode => SkeletonPoseAnimatorComponentMode.HOVER;

        public HoverSkeletonPoseAnimatorComponentModeHandler(UMI3DPoseAnimator poseAnimator, UMI3DInteractable interactable)
            : base(poseAnimator)
        {
            this.poseCondition = new UMI3DEnvironmentPoseCondition();
            this.interactable = interactable;
        }

        public override void Set()
        {
            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>()
            {
                MagnitudeConditionNormal,
                MagnitudeConditionLimit,
                poseCondition
            });
            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST);
            interactable.onProjection.AddListener(Activate);
            interactable.onRelease.AddListener(Deactivate);
        }

        public override void Reset()
        {
            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>());
            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);
            interactable.onProjection.RemoveListener(Activate);
            interactable.onRelease.RemoveListener(Deactivate);
        }

        private void Activate(AbstractTool.ProjectionContent content) => Activate(content.user);

        private void Deactivate(AbstractTool.ProjectionContent content) => Deactivate(content.user);

        protected override void Activate(UMI3DUser user)
        {
            Transaction t = new(true);
            t.AddIfNotNull(poseCondition.Validate(user));
            t.AddIfNotNull(new CheckPoseAnimatorConditionsRequest(poseAnimator.Id()) { users = new() { user }, ShouldActivate = true });
            t.Dispatch();
        }

        protected override void Deactivate(UMI3DUser user)
        {
            Transaction t = new(true);
            t.AddIfNotNull(poseCondition.Invalidate(user));
            t.AddIfNotNull(new CheckPoseAnimatorConditionsRequest(poseAnimator.Id()) { users = new() { user }, ShouldActivate = false });
            t.Dispatch();
        }
    }
}