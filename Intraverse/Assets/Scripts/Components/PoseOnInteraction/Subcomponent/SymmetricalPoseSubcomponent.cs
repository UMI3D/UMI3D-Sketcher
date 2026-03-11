using DigitalTwinMaker.Scene;
using System.Linq;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk.userCapture.tracking;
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
            AbstractAsset asset = parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;

            symmetricalPoseAnimation = IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
            symmetricalPoseAnimator = gameObject.AddComponent<UMI3DPoseAnimator>();
            symmetricalPoseAnimator.Pose = symmetricalPoseAnimation.poseResource;
            symmetricalPoseAnimator.PoseClip.SetValue(symmetricalPoseAnimation.poseClip);

            UMI3DNodeBoneConstraint constraint = gameObject.AddComponent<UMI3DNodeBoneConstraint>();
            symmetricalPoseAnimator.AnchoringConstraint.SetValue(constraint);
        }

        public override void OnClear()
        {
            base.OnClear();
            UnityEngine.Object.Destroy(symmetricalPoseAnimator);
        }

        protected virtual void SetUseSymmetricalPose(bool useSymmetricalPose) 
        {
            parentComponent.SetValueAndNotifyIfChanged(ref this.useSymmetricalPose, useSymmetricalPose);
            UpdateAutoSymmetricalPose();
        }

        protected virtual void UpdateAutoSymmetricalPose() { }

        protected virtual void SetCreateSymmetricalPoseAutomatically(bool createSymmetricalPoseAutomatically) 
        {
            // does nothing for now, need drag & drop field
            parentComponent.SetValueAndNotifyIfChanged(ref this.createSymmetricalPoseAutomatically, createSymmetricalPoseAutomatically);
        }

        protected virtual void SetSymmetricalPoseAsset(string poseAssetName) { }

        protected override void SetIsAnchored(bool isAnchored)
        {
            base.SetIsAnchored(isAnchored);
            SetIsAnchored(symmetricalPoseAnimator, isAnchored);
        }

        protected override void SetAnchoringType(PoseAnchoringType poseAnchoringType)
        {
            base.SetAnchoringType(poseAnchoringType);
            SetAnchoringType(symmetricalPoseAnimator, poseAnchoringType);
        }

        protected override void SetAnchoringBoneReference(string boneName)
        {
            base.SetAnchoringBoneReference(boneName);
            SetAnchoringBoneReference(symmetricalPoseAnimator, boneName);
        }

        protected override void SetAnchoringPositionOffset(Vector3 posOffset)
        {
            base.SetAnchoringPositionOffset(posOffset);
            SetAnchoringPositionOffset(symmetricalPoseAnimator, posOffset);
        }

        protected override void SetAnchoringRotationOffset(Vector3 rotOffset)
        {
            base.SetAnchoringRotationOffset(rotOffset);
            SetAnchoringRotationOffset(symmetricalPoseAnimator, rotOffset);
        }

        public override AbstractSubcomponentMessage GetInformation()
        {
            SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage message = new();
            FillInformation(message);
            return message;
        }

        protected void FillInformation(SymmetricalPoseSubcomponentMessage.InformationSymmetricalPoseSubcomponentMessage message)
        {
            message.ID = ID;
            message.PoseAssetName = poseAssetName;
            message.UseSymmetricalPose = useSymmetricalPose;
            message.CreateSymmetricalPoseAutomatically = createSymmetricalPoseAutomatically;
            message.SymmetricalPoseAssetName = symmetricalPoseAssetName;
            message.IsAnchored = IsAnchored;
            message.AnchoringParameters = new()
            {
                AnchoringType = snappingParameters.AnchoringType,
                RelativeBoneName = BoneTypeHelper.GetBoneName(snappingParameters.RelativeBoneType),
                PositionOffset = snappingParameters.PositionOffset,
                RotationOffset = snappingParameters.RotationOffset
            };
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (subcomponentMessage.ID != ID)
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
