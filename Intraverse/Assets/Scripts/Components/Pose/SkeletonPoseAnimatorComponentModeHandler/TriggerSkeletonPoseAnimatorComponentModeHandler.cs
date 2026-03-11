using System.Collections.Generic;
using System.Diagnostics;
using umi3d.common.userCapture;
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
                poseAnimator.PoseApplicationDuration.SetValue(new()
                {
                    duration = (ulong)Duration,
                    hasMin = true,
                    min = (ulong)Duration,
                    hasMax = true,
                    max = (ulong)Duration,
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
            umi3dEvents = interactable.gameObject.GetComponents<UMI3DEvent>();
            if (umi3dEvents.Length == 0)
            {
                string message = "No interaction on node. Please add an interaction component on node first.";
                DigitalTwinMaker.Console.Log(message, DigitalTwinMaker.LOG_SEVERITY.Medium);
                UnityEngine.Debug.LogWarning(message);
            }

            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST);

            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>()
            {
                MagnitudeConditionNormal,
                MagnitudeConditionLimit
            });

            foreach (var umi3dEvent in umi3dEvents)
            {
                umi3dEvent.onTrigger.AddListener(Activate);
            }

            poseAnimator.PoseApplicationDuration.SetValue(new()
            {
                duration = (ulong)Duration,
                hasMin = true,
                min = (ulong)Duration,
                hasMax = true,
                max = (ulong)Duration,
            });
        }

        public override void Reset()
        {
            foreach (var umi3dEvent in umi3dEvents)
            {
                umi3dEvent.onTrigger.RemoveListener(Activate);
            }

            poseAnimator.ActivationMode.SetValue(PoseAnimatorActivationMode.AUTO);

            poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>());

            poseAnimator.PoseApplicationDuration.SetValue(new()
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
            t.AddIfNotNull(new CheckPoseAnimatorConditionsRequest(poseAnimator.Id()) { users = new() { user }, ShouldActivate = true });
            t.Dispatch();
        }

        protected override void Deactivate(UMI3DUser user)
        {
            Transaction t = new(true);
            t.AddIfNotNull(new CheckPoseAnimatorConditionsRequest(poseAnimator.Id()) { users = new() { user }, ShouldActivate = false });
            t.Dispatch();
        }
    }
}