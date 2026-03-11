using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    public abstract class AbstractSkeletonPoseAnimatorComponentModeHandler
    {
        protected UMI3DPoseAnimator poseAnimator;

        public abstract SkeletonPoseAnimatorComponentMode Mode { get; }

        protected AbstractSkeletonPoseAnimatorComponentModeHandler(UMI3DPoseAnimator poseAnimator)
        {
            this.poseAnimator = poseAnimator;
        }

        public virtual float Duration { get; set; }
        public virtual float ActivationDistance
        {
            get => activationDistance;
            set
            {
                activationDistance = value;
                UpdateMagnitudeCondition();
            }
        }
        protected float activationDistance = 1f;

        public virtual bool IgnoreHeightInDistance
        {
            get => ignoreHeightInDistance;
            set
            {
                ignoreHeightInDistance = value;
                UpdateMagnitudeCondition();
            }
        }
        protected bool ignoreHeightInDistance = false;

        public abstract void Set();

        public abstract void Reset();

        protected abstract void Activate(UMI3DUser user);

        protected abstract void Deactivate(UMI3DUser user);

        protected MagnitudeCondition MagnitudeConditionNormal => new()
        {
            RelativeNode = poseAnimator.RelativeNode,
            Distance = ActivationDistance, // bounding sphere
            Bone = BoneType.Hips,
            IgnoreHeight = IgnoreHeightInDistance
        };

        protected MagnitudeCondition MagnitudeConditionLimit
        {
            get
            {
                return new MagnitudeCondition()
                {
                    RelativeNode = poseAnimator.RelativeNode,
                    Distance = ActivationDistance * Mathf.Sqrt(2), // bounding sphere
                    Bone = BoneType.Hips,
                    IgnoreHeight = false
                };
            }
        }

        private void UpdateMagnitudeCondition()
        {
            var otherConditions = poseAnimator.ActivationConditions.GetValue().Where(x => x is not MagnitudeCondition);
            poseAnimator.ActivationConditions.SetValue(otherConditions.Append(MagnitudeConditionNormal).Append(MagnitudeConditionLimit).ToList());
        }
    }
}