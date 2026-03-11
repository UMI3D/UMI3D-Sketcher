using System.Linq;
using umi3d.common.userCapture.pose;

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

        private UMI3DPoseAnimator RightPoseAnimator => this.state.poseAnimators[0];
        private UMI3DPoseAnimator LeftPoseAnimator => this.state.poseAnimators[1];

        protected override void SetPoseResourceAsset(string poseAssetName)
        {
            if (!IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(poseAssetName, out PoseAnimation newPoseAnimation))
                return;

            UMI3DPoseAnimator animator = (newPoseAnimation.isLeftBased ?? false) ? this.LeftPoseAnimator : this.RightPoseAnimator;
            animator.Pose = newPoseAnimation.poseResource;
            animator.PoseClip.SetValue(newPoseAnimation.poseClip);

            if (newPoseAnimation.poseClip != null)
                this.PoseAnimator.AnchoringConstraint.GetValue().ConstrainedBone.SetValue(newPoseAnimation.poseClip.Anchor.bone);

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.PoseAnimation, newPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.poseAssetName, poseAssetName);

            if (newPoseAnimation.isLeftBased == null)
                this.parentComponent.SetValueAndNotifyIfChanged(ref this.useSymmetricalPose, false);

            UpdateAutoSymmetricalPose();
        }

        protected override void SetUseSymmetricalPose(bool useSymmetricalPose)
        {
            // desktop (not HMD) will only apply the default pose and not the symmetrical one
            if (useSymmetricalPose != this.useSymmetricalPose)
            {
                if (useSymmetricalPose)
                {
                    if (this.symmetricalPoseAnimation.isLeftBased ?? true)
                    {
                        this.RightPoseAnimator.ActivationConditions.Add(this.parentComponent.HMDCondition);
                    }

                    if (!this.symmetricalPoseAnimation.isLeftBased ?? false)
                    {
                        this.LeftPoseAnimator.ActivationConditions.Add(this.parentComponent.HMDCondition);
                    }
                }
                else
                {
                    this.RightPoseAnimator.ActivationConditions.SetValue(this.RightPoseAnimator.ActivationConditions.GetValue().Where(x => x != this.parentComponent.HMDCondition).ToList());
                    this.LeftPoseAnimator.ActivationConditions.SetValue(this.LeftPoseAnimator.ActivationConditions.GetValue().Where(x => x != this.parentComponent.HMDCondition).ToList());
                }

                this.parentComponent.SetValueAndNotifyIfChanged(ref this.useSymmetricalPose, useSymmetricalPose);
                UpdateAutoSymmetricalPose();
            }
        }

        protected override void UpdateAutoSymmetricalPose()
        {
            UMI3DPoseAnimator animator;
            PoseAnimation symmetricalPoseAnimation;

            if (this.useSymmetricalPose)
            {
                symmetricalPoseAnimation = IntraversePoseRegister.Instance.GetSymmetricPose(this.PoseAnimation);
                animator = (symmetricalPoseAnimation.isLeftBased ?? true) ? this.LeftPoseAnimator : this.RightPoseAnimator;
            }
            else
            {
                symmetricalPoseAnimation = this.PoseAnimation;
                animator = (this.PoseAnimation.isLeftBased ?? false) ? this.RightPoseAnimator : this.LeftPoseAnimator;
            }

            animator.Pose = symmetricalPoseAnimation.poseResource;
            animator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, symmetricalPoseAnimation.Name);
        }

        protected override void SetSymmetricalPoseAsset(string poseAssetName)
        {
            if (!this.useSymmetricalPose)
            {
                UpdateAutoSymmetricalPose();
                return;
            }

            PoseAnimation symmetricalPoseAnimation = IntraversePoseRegister.Instance.PoseAnimationByAssetName[poseAssetName];

            if (this.PoseAnimation.isLeftBased ?? false)
            {
                this.RightPoseAnimator.Pose = symmetricalPoseAnimation.poseResource;
                this.RightPoseAnimator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            }

            if (!this.PoseAnimation.isLeftBased ?? true)
            {
                this.LeftPoseAnimator.Pose = symmetricalPoseAnimation.poseResource;
                this.LeftPoseAnimator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            }

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, poseAssetName);
        }
    }
}