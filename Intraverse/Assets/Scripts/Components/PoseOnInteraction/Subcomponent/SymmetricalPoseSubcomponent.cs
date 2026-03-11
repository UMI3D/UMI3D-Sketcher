using DigitalTwinMaker.Scene;
using System.Linq;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk.userCapture.tracking.constraint;
using UnityEngine;

namespace Dreamtime.Pose
{
    public class SymmetricalPoseSubcomponent : PoseSubcomponent
    {
        /// <summary>
        /// If a symmetrical pose should be applied when other hand perform the interaction.
        /// </summary>
        public bool useSymmetricalPose;

        /// <summary>
        /// If the symmetrical pose should be automatically created.
        /// </summary>
        /// Not used at the moment.
        public bool createSymmetricalPoseAutomatically;

        public UMI3DPoseAnimator symmetricalPoseAnimator;

        /// <summary>
        /// Pose applied on the other part of the body.
        /// </summary>
        public PoseAnimation symmetricalPoseAnimation;

        protected string symmetricalPoseAssetName = string.Empty;
        protected PoseResource symmetricalPoseResource;

        public SymmetricalPoseSubcomponent(AbstractComponent parentComponent, string iD) : base(parentComponent, iD)
        {
        }

        public override void Setup()
        {
            base.Setup();
            AbstractAsset asset = this.parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;

            this.symmetricalPoseAnimation = IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
            this.symmetricalPoseAnimator = gameObject.AddComponent<UMI3DPoseAnimator>();
            this.symmetricalPoseAnimator.Pose = this.symmetricalPoseAnimation.poseResource;
            this.symmetricalPoseAnimator.PoseClip.SetValue(this.symmetricalPoseAnimation.poseClip);

            UMI3DNodeBoneConstraint constraint = gameObject.AddComponent<UMI3DNodeBoneConstraint>();
            this.symmetricalPoseAnimator.AnchoringConstraint.SetValue(constraint);
        }

        public override void OnClear()
        {
            base.OnClear();
            UnityEngine.Object.Destroy(this.symmetricalPoseAnimator);
        }

        protected virtual void SetUseSymmetricalPose(bool useSymmetricalPose)
        {
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.useSymmetricalPose, useSymmetricalPose);
            UpdateAutoSymmetricalPose();
        }

        protected virtual void UpdateAutoSymmetricalPose() { }

        protected virtual void SetCreateSymmetricalPoseAutomatically(bool createSymmetricalPoseAutomatically)
        {
            // does nothing for now, need drag & drop field
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.createSymmetricalPoseAutomatically, createSymmetricalPoseAutomatically);
        }

        protected virtual void SetSymmetricalPoseAsset(string poseAssetName) { }

        protected override void SetIsAnchored(bool isAnchored)
        {
            base.SetIsAnchored(isAnchored);
            SetIsAnchored(this.symmetricalPoseAnimator, isAnchored);
        }

        protected override void SetAnchoringType(PoseAnchoringType poseAnchoringType)
        {
            base.SetAnchoringType(poseAnchoringType);
            SetAnchoringType(this.symmetricalPoseAnimator, poseAnchoringType);
        }

        protected override void SetAnchoringBoneReference(string boneName)
        {
            base.SetAnchoringBoneReference(boneName);
            SetAnchoringBoneReference(this.symmetricalPoseAnimator, boneName);
        }

        protected override void SetAnchoringPositionOffset(Vector3 posOffset)
        {
            base.SetAnchoringPositionOffset(posOffset);
            SetAnchoringPositionOffset(this.symmetricalPoseAnimator, posOffset);
        }

        protected override void SetAnchoringRotationOffset(Vector3 rotOffset)
        {
            base.SetAnchoringRotationOffset(rotOffset);
            SetAnchoringRotationOffset(this.symmetricalPoseAnimator, rotOffset);
        }

        public override AbstractSubcomponentMessage GetInformation()
        {
            SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage message = new();
            FillInformation(message);
            return message;
        }

        protected void FillInformation(SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage message)
        {
            message.ID = this.ID;
            message.PoseAssetName = this.poseAssetName;
            message.UseSymmetricalPose = this.useSymmetricalPose;
            message.CreateSymmetricalPoseAutomatically = this.createSymmetricalPoseAutomatically;
            message.SymmetricalPoseAssetName = this.symmetricalPoseAssetName;
            message.IsAnchored = this.IsAnchored;
            message.AnchoringParameters = new()
            {
                AnchoringType = this.snappingParameters.AnchoringType,
                RelativeBoneName = BoneTypeHelper.GetBoneName(this.snappingParameters.RelativeBoneType),
                PositionOffset = this.snappingParameters.PositionOffset,
                RotationOffset = this.snappingParameters.RotationOffset
            };
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (subcomponentMessage.ID != this.ID)
                return;

            switch (subcomponentMessage)
            {
                case SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage message:
                    {
                        base.ReceiveMessage(subcomponentMessage);
                        SetUseSymmetricalPose(message.UseSymmetricalPose);
                        SetCreateSymmetricalPoseAutomatically(message.CreateSymmetricalPoseAutomatically);
                        SetSymmetricalPoseAsset(message.SymmetricalPoseAssetName);

                        return;
                    }
                case SymmetricalPoseSubcomponentMessage.SetUseSymmetricalPoseMessage message:
                    {
                        SetUseSymmetricalPose(message.UseSymmetricalPose);
                        return;
                    }
                case SymmetricalPoseSubcomponentMessage.SetCreateSymmetricalPoseAutomaticallyMessage message:
                    {
                        SetCreateSymmetricalPoseAutomatically(message.CreateSymmetricalPoseAutomatically);
                        return;
                    }
                case SymmetricalPoseSubcomponentMessage.SetSymmetricalPoseAssetMessage message:
                    {
                        SetSymmetricalPoseAsset(message.SymmetricalPoseAssetName);
                        return;
                    }
                default:
                    base.ReceiveMessage(subcomponentMessage);
                    return;
            }
        }
    }
}
