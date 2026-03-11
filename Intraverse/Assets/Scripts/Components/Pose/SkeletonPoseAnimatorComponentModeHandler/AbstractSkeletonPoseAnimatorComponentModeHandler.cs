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
            get => this.activationDistance;
            set
            {
                this.activationDistance = value;
                UpdateMagnitudeCondition();
            }
        }
        protected float activationDistance = 1f;

        public virtual bool IgnoreHeightInDistance
        {
            get => this.ignoreHeightInDistance;
            set
            {
                this.ignoreHeightInDistance = value;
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
            RelativeNode = this.poseAnimator.RelativeNode,
            Distance = this.ActivationDistance, // bounding sphere
            Bone = BoneType.Hips,
            IgnoreHeight = this.IgnoreHeightInDistance
        };

        protected MagnitudeCondition MagnitudeConditionLimit
        {
            get
            {
                return new MagnitudeCondition()
                {
                    RelativeNode = this.poseAnimator.RelativeNode,
                    Distance = this.ActivationDistance * Mathf.Sqrt(2), // bounding sphere
                    Bone = BoneType.Hips,
                    IgnoreHeight = false
                };
            }
        }

        private void UpdateMagnitudeCondition()
        {
            System.Collections.Generic.IEnumerable<IPoseAnimatorActivationCondition> otherConditions = this.poseAnimator.ActivationConditions.GetValue().Where(x => x is not MagnitudeCondition);
            this.poseAnimator.ActivationConditions.SetValue(otherConditions.Append(this.MagnitudeConditionNormal).Append(this.MagnitudeConditionLimit).ToList());
        }
    }
}