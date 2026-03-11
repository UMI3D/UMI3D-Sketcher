using DigitalTwinMaker;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.pose;

namespace Dreamtime.Pose
{
    public class HoldSkeletonPoseAnimatorComponentModeHandler : AbstractSkeletonPoseAnimatorComponentModeHandler
    {
        public UMI3DEnvironmentPoseCondition poseCondition;
        public UMI3DInteractable interactable;
        public UMI3DEvent[] umi3dEvents;

        public override SkeletonPoseAnimatorComponentMode Mode => SkeletonPoseAnimatorComponentMode.HOLD;


        public HoldSkeletonPoseAnimatorComponentModeHandler(UMI3DPoseAnimator poseAnimator, UMI3DInteractable interactable)
            : base(poseAnimator)
        {
            this.poseCondition = new UMI3DEnvironmentPoseCondition();
            this.interactable = interactable;
        }

        public override void Set()
        {
            umi3dEvents = interactable.gameObject.GetComponents<UMI3DEvent>();
            if (umi3dEvents.Length == 0)
            {
                string message = "No interaction on node. Please add an interaction component on node first.";
                DigitalTwinMaker.Console.Log(message, LOG_SEVERITY.Medium);
                UnityEngine.Debug.LogWarning(message);
            }
                

            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>()
            {
                MagnitudeConditionNormal,
                MagnitudeConditionLimit,
                poseCondition
            });
            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST);

            foreach (var umi3dEvent in umi3dEvents)
            {
                umi3dEvent.onHold.AddListener(Activate);
                umi3dEvent.onRelease.AddListener(Deactivate);
            }
        }

        public override void Reset()
        {
            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>());
            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);

            foreach (var umi3dEvent in umi3dEvents)
            {
                umi3dEvent.onHold.RemoveListener(Activate);
                umi3dEvent.onRelease.RemoveListener(Deactivate);
            }
        }

        private void Activate(AbstractInteraction.InteractionEventContent content) => Activate(content.user);

        private void Deactivate(AbstractInteraction.InteractionEventContent content) => Deactivate(content.user);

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