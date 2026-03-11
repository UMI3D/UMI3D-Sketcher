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
            StateNameRight = stateNameRight;
            StateNameLeft = stateNameLeft;
        }

        public override void Setup()
        {
            base.Setup();
            AbstractAsset asset = parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            UMI3DNode node = gameObject.GetComponent<UMI3DNode>();

            rightState = PoseOnInteractionState.Create(StateNameRight, node, PoseAnimator);
            rightState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            rightState.AddCondition((IPoseAnimatorActivationCondition)parentComponent.MagnitudeConditionRight & parentComponent.MagnitudeConditionBoundingSphereRight);

            leftState = PoseOnInteractionState.Create(StateNameLeft, node, symmetricalPoseAnimator);
            leftState.poseAnimators.ForEach(x => x.ActivationMode.SetValue(PoseAnimatorActivationMode.ON_REQUEST));
            leftState.AddCondition((IPoseAnimatorActivationCondition)parentComponent.MagnitudeConditionLeft & parentComponent.MagnitudeConditionBoundingSphereLeft);
        }

        public PoseOnInteractionState rightState
        {
            get => state;
            set => state = value;
        }

        protected override void SetPoseResourceAsset(string poseAssetName)
        {
            if (!IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(poseAssetName, out PoseAnimation newPoseAnimation))
                return;

            PoseOnInteractionState state = (newPoseAnimation.isLeftBased ?? false) ? leftState : rightState;

            state.poseAnimators.ForEach(pA =>
            {
                pA.Pose = newPoseAnimation.poseResource;
                pA.PoseClip.SetValue(newPoseAnimation.poseClip);

                if (newPoseAnimation.poseClip != null)
                    pA.AnchoringConstraint.GetValue().ConstrainedBone.SetValue(newPoseAnimation.poseClip.Anchor.bone);
            });

            parentComponent.SetValueAndNotifyIfChanged(ref this.PoseAnimation, newPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.poseAssetName, poseAssetName);
            UpdateAutoSymmetricalPose();
        }

        protected override void SetSymmetricalPoseAsset(string poseAssetName)
        {
            if (!useSymmetricalPose)
            {
                UpdateAutoSymmetricalPose();
                return;
            }

            PoseAnimation symmetricalPoseAnimation = IntraversePoseRegister.Instance.PoseAnimationByAssetName[poseAssetName];

            if (symmetricalPoseAnimation == default)
                symmetricalPoseAnimation = IntraversePoseRegister.Instance.GetSymmetricPose(PoseAnimation);

            PoseOnInteractionState state = (symmetricalPoseAnimation.isLeftBased ?? false) ? leftState : rightState;

            state.poseAnimators.ForEach(pA =>
            {
                pA.Pose = symmetricalPoseAnimation.poseResource;
                pA.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            });
            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, poseAssetName);
        }

        protected override void UpdateAutoSymmetricalPose()
        {
            PoseAnimation symmetricalPoseAnimation;
            PoseOnInteractionState state;

            if (useSymmetricalPose)
            {
                symmetricalPoseAnimation = IntraversePoseRegister.Instance.GetSymmetricPose(PoseAnimation);
                state = (symmetricalPoseAnimation.isLeftBased ?? true) ? leftState : rightState;
            }
            else
            {
                symmetricalPoseAnimation = PoseAnimation;
                state = (PoseAnimation.isLeftBased ?? false) ? rightState : leftState;
            }
            state.poseAnimators.ForEach(pA =>
            {
                pA.Pose = symmetricalPoseAnimation.poseResource;
                pA.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);
            });

            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAnimation, symmetricalPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.symmetricalPoseAssetName, symmetricalPoseAnimation.Name);
        }
    }
}