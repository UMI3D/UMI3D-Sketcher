using System.Collections.Generic;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.pose;

namespace Dreamtime.Pose
{
    public class TriggerSkeletonPoseAnimatorComponentModeHandler : AbstractSkeletonPoseAnimatorComponentModeHandler
    {
        public UMI3DInteractable interactable;
        public UMI3DEvent[] umi3dEvents;

        public override SkeletonPoseAnimatorComponentMode Mode => SkeletonPoseAnimatorComponentMode.TRIGGER;

        public override float Duration
        {
            get => base.Duration;
            set
            {
                base.Duration = value;
                this.poseAnimator.PoseApplicationDuration.SetValue(new()
                {
                    duration = (ulong)this.Duration,
                    hasMin = true,
                    min = (ulong)this.Duration,
                    hasMax = true,
                    max = (ulong)this.Duration,
                });
            }
        }

        public TriggerSkeletonPoseAnimatorComponentModeHandler(UMI3DPoseAnimator poseAnimator, UMI3DInteractable interactable)
            : base(poseAnimator)
        {
            this.interactable = interactable;
        }

        public override void Set()
        {
            this.umi3dEvents = this.interactable.gameObject.GetComponents<UMI3DEvent>();
            if (this.umi3dEvents.Length == 0)
            {
                string message = "No interaction on node. Please add an interaction component on node first.";
                DigitalTwinMaker.Console.Log(message, DigitalTwinMaker.LOG_SEVERITY.Medium);
                UnityEngine.Debug.LogWarning(message);
            }

            this.poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST);

            this.poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>()
            {
                this.MagnitudeConditionNormal,
                this.MagnitudeConditionLimit
            });

            foreach (UMI3DEvent umi3dEvent in this.umi3dEvents)
            {
                umi3dEvent.onTrigger.AddListener(Activate);
            }

            this.poseAnimator.PoseApplicationDuration.SetValue(new()
            {
                duration = (ulong)this.Duration,
                hasMin = true,
                min = (ulong)this.Duration,
                hasMax = true,
                max = (ulong)this.Duration,
            });
        }

        public override void Reset()
        {
            foreach (UMI3DEvent umi3dEvent in this.umi3dEvents)
            {
                umi3dEvent.onTrigger.RemoveListener(Activate);
            }

            this.poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);

            this.poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>());

            this.poseAnimator.PoseApplicationDuration.SetValue(new()
            {
                duration = 0,
                hasMin = false,
                min = 0,
                hasMax = false,
                max = 0,
            });
        }

        private void Activate(AbstractInteraction.InteractionEventContent content) => Activate(content.user);

        protected override void Activate(UMI3DUser user)
        {
            Transaction t = new(true);
            t.AddIfNotNull(new CheckPoseAnimatorConditionsRequest(this.poseAnimator.Id()) { users = new() { user }, ShouldActivate = true });
            t.Dispatch();
        }

        protected override void Deactivate(UMI3DUser user)
        {
            Transaction t = new(true);
            t.AddIfNotNull(new CheckPoseAnimatorConditionsRequest(this.poseAnimator.Id()) { users = new() { user }, ShouldActivate = false });
            t.Dispatch();
        }
    }
}