using DigitalTwinMaker.Scene;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    /// <summary>
    /// A mode that can enable a pose on a side of the body or the other but not the two at the same time.
    /// </summary>
    public abstract class AbstractSymmetricalExclusivePoseMode : AbstractPoseModeSubcomponent
    {
        public PoseOnInteractionState leftState;

        protected readonly string StateNameRight;
        protected readonly string StateNameLeft;

        protected AbstractSymmetricalExclusivePoseMode(ComponentSkeletonPoseOnInteraction parentComponent, string iD, string stateNameRight, string stateNameLeft) : base(parentComponent, iD)
        {
            this.StateNameRight = stateNameRight;
            this.StateNameLeft = stateNameLeft;
        }

        public override void Setup()
        {
            base.Setup();
            AbstractAsset asset = this.parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            UMI3DNode node = gameObject.GetComponent<UMI3DNode>();

            this.rightState = PoseOnInteractionState.Create(this.StateNameRight, node, this.PoseAnimator);
            this.rightState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            this.rightState.AddCondition((IPoseAnimatorActivationCondition)this.parentComponent.MagnitudeConditionRight & this.parentComponent.MagnitudeConditionBoundingSphereRight);

            this.leftState = PoseOnInteractionState.Create(this.StateNameLeft, node, this.symmetricalPoseAnimator);
            this.leftState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            this.leftState.AddCondition((IPoseAnimatorActivationCondition)this.parentComponent.MagnitudeConditionLeft & this.parentComponent.MagnitudeConditionBoundingSphereLeft);
        }

        public PoseOnInteractionState rightState
        {
            get => this.state;
            set => this.state = value;
        }

        protected override void SetPoseResourceAsset(string poseAssetName)
        {
            if (!IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(poseAssetName, out PoseAnimation newPoseAnimation))
                return;

            PoseOnInteractionState state = (newPoseAnimation.isLeftBased ?? false) ? this.leftState : this.rightState;

            state.poseAnimators.ForEach(pA =>
            {
                pA.Pose = newPoseAnimation.poseResource;
                pA.PoseClip.SetValue(newPoseAnimation.poseClip);

                if (newPoseAnimation.poseClip != null)
                    pA.AnchoringConstraint.GetValue().ConstrainedBone.SetValue(newPoseAnimation.poseClip.Anchor.bone);
            });

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.PoseAnimation, newPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.poseAssetName, poseAssetName);
            UpdateAutoSymmetricalPose();
        }

        protected override void SetSymmetricalPoseAsset(string poseAssetName)
        {
            if (!this.useSymmetricalPose)
            {
                UpdateAutoSymmetricalPose();
                return;
            }

            PoseAnimation symmetricalPoseAnimation = IntraversePoseRegister.Instance.PoseAnimationByAssetName[poseAssetName];

            if (symmetricalPoseAnimation == default)
                symmetricalPoseAnimation = IntraversePoseRegister.Instance.GetSymmetricPose(this.PoseAnimation);

            PoseOnInteractionState state = (symmetricalPoseAnimation.isLeftBased ?? false) ? this.leftState : this.rightState;

            state.poseAnimators.ForEach(pA =>
            {
                pA.Pose = symmetricalPoseAnimation.poseResource;
                pA.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            });
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, poseAssetName);
        }

        protected override void UpdateAutoSymmetricalPose()
        {
            PoseAnimation symmetricalPoseAnimation;
            PoseOnInteractionState state;

            if (this.useSymmetricalPose)
            {
                symmetricalPoseAnimation = IntraversePoseRegister.Instance.GetSymmetricPose(this.PoseAnimation);
                state = (symmetricalPoseAnimation.isLeftBased ?? true) ? this.leftState : this.rightState;
            }
            else
            {
                symmetricalPoseAnimation = this.PoseAnimation;
                state = (this.PoseAnimation.isLeftBased ?? false) ? this.rightState : this.leftState;
            }

            state.poseAnimators.ForEach(pA =>
            {
                pA.Pose = symmetricalPoseAnimation.poseResource;
                pA.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            });

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, symmetricalPoseAnimation.Name);
        }
    }
}