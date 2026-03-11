using System.Linq;
using umi3d.common.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    /// <summary>
    /// A mode that can enable a pose on the two sides of the body at the same time.
    /// </summary>
    public abstract class AbstractSymmetricalInclusivePoseMode : AbstractPoseModeSubcomponent
    {
        protected AbstractSymmetricalInclusivePoseMode(ComponentSkeletonPoseOnInteraction parentComponent, string iD) : base(parentComponent, iD)
        {
        }

        private UMI3DPoseAnimator RightPoseAnimator => state.poseAnimators[0];
        private UMI3DPoseAnimator LeftPoseAnimator => state.poseAnimators[1];

        protected override void SetPoseResourceAsset(string poseAssetName)
        {
            if (!IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(poseAssetName, out PoseAnimation newPoseAnimation))
                return;

            UMI3DPoseAnimator animator = (newPoseAnimation.isLeftBased ?? false) ? LeftPoseAnimator : RightPoseAnimator;
            animator.Pose = newPoseAnimation.poseResource;
            animator.PoseClip.SetValue(newPoseAnimation.poseClip);

            if (newPoseAnimation.poseClip != null)
                PoseAnimator.AnchoringConstraint.GetValue().ConstrainedBone.SetValue(newPoseAnimation.poseClip.Anchor.bone);

            parentComponent.SetValueAndNotifyIfChanged(ref this.PoseAnimation, newPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.poseAssetName, poseAssetName);

            if (newPoseAnimation.isLeftBased == null)
                parentComponent.SetValueAndNotifyIfChanged(ref this.useSymmetricalPose, false);

            UpdateAutoSymmetricalPose();
        }

        protected override void SetUseSymmetricalPose(bool useSymmetricalPose)
        {
            // desktop (not HMD) will only apply the default pose and not the symmetrical one
            if (useSymmetricalPose != this.useSymmetricalPose)
            {
                if (useSymmetricalPose)
                {
                    if (symmetricalPoseAnimation.isLeftBased ?? true)
                    {
                        RightPoseAnimator.ActivationConditions.Add(parentComponent.HMDCondition);
                    }
                    if (!symmetricalPoseAnimation.isLeftBased ?? false)
                    {
                        LeftPoseAnimator.ActivationConditions.Add(parentComponent.HMDCondition);
                    }
                }
                else
                {
                    RightPoseAnimator.ActivationConditions.SetValue(RightPoseAnimator.ActivationConditions.GetValue().Where(x => x != parentComponent.HMDCondition).ToList());
                    LeftPoseAnimator.ActivationConditions.SetValue(LeftPoseAnimator.ActivationConditions.GetValue().Where(x => x != parentComponent.HMDCondition).ToList());
                }
                parentComponent.SetValueAndNotifyIfChanged(ref this.useSymmetricalPose, useSymmetricalPose);
                UpdateAutoSymmetricalPose();
            }
        }

        protected override void UpdateAutoSymmetricalPose()
        {
            UMI3DPoseAnimator animator;
            PoseAnimation symmetricalPoseAnimation;

            if (useSymmetricalPose)
            {
                symmetricalPoseAnimation = IntraversePoseRegister.Instance.GetSymmetricPose(PoseAnimation);
                animator = (symmetricalPoseAnimation.isLeftBased ?? true) ? LeftPoseAnimator : RightPoseAnimator;
            }
            else
            {
                symmetricalPoseAnimation = PoseAnimation;
                animator = (PoseAnimation.isLeftBased ?? false) ? RightPoseAnimator : LeftPoseAnimator;
            }
            animator.Pose = symmetricalPoseAnimation.poseResource;
            animator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);

            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, symmetricalPoseAnimation.Name);
        }

        protected override void SetSymmetricalPoseAsset(string poseAssetName)
        {
            if (!useSymmetricalPose)
            {
                UpdateAutoSymmetricalPose();
                return;
            }

            PoseAnimation symmetricalPoseAnimation = IntraversePoseRegister.Instance.PoseAnimationByAssetName[poseAssetName];

            if (PoseAnimation.isLeftBased ?? false)
            {
                RightPoseAnimator.Pose = symmetricalPoseAnimation.poseResource;
                RightPoseAnimator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            }
            if (!PoseAnimation.isLeftBased ?? true)
            {
                LeftPoseAnimator.Pose = symmetricalPoseAnimation.poseResource;
                LeftPoseAnimator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            }

            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, poseAssetName);
        }
    }
}