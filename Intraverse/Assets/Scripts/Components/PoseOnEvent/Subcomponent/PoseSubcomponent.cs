using DigitalTwinMaker.Scene;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.tracking.constraint;
using UnityEngine;

namespace Dreamtime.Pose
{
    /// <summary>
    /// Subcomponent able to handle poses.
    /// </summary>
    /// Message : <see cref="PoseSubcomponentMessage"/>.
    /// Inspector : <see cref="PoseSubcomponentInspector"/>.
    public class PoseSubcomponent : AbstractSubcomponent
    {
        /// <summary>
        /// Pose animation used in this mode.
        /// </summary>
        public PoseAnimation PoseAnimation;

        /// <summary>
        /// Controls the animation of the pose.
        /// </summary>
        public UMI3DPoseAnimator PoseAnimator;

        /// <summary>
        /// If true, the pose is anchored and will be snapped to the node or a bone.
        /// </summary>
        public bool IsAnchored;

        /// <summary>
        /// Parameters for anchoring.
        /// </summary>
        public AnchorSnappingParameters snappingParameters = new();

        /// <summary>
        /// Name of the pose asset used in this pose.
        /// </summary>
        /// Using name instead of ID since ID are paths.
        protected string poseAssetName = string.Empty;

        public class AnchorSnappingParameters
        {
            public PoseAnchoringType AnchoringType;
            public UMI3DNode AnchoringNode;
            public uint RelativeBoneType = BoneType.Hips;
            public Vector3 PositionOffset;
            public Vector3 RotationOffset;

            public UMI3DNodeBoneConstraint nodeBoneConstraint;
            public BoneBoneConstraint boneBoneConstraint;

            public IBoneConstraint Constraint
            {
                get
                {
                    return this.AnchoringType switch
                    {
                        PoseAnchoringType.Node => this.nodeBoneConstraint,
                        PoseAnchoringType.Bone => this.boneBoneConstraint,
                        _ => null
                    };
                }
            }
        }

        public PoseSubcomponent(AbstractComponent parentComponent, string iD) : base(parentComponent, iD)
        {
        }

        public override void Setup()
        {
            AbstractAsset asset = this.parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            this.snappingParameters.AnchoringNode = gameObject.GetComponent<UMI3DNode>();

            this.PoseAnimation = IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
            this.PoseAnimator = gameObject.AddComponent<UMI3DPoseAnimator>();
            this.PoseAnimator.Init();
            this.PoseAnimator.Pose = this.PoseAnimation.poseResource;
            this.PoseAnimator.PoseClip.SetValue(this.PoseAnimation.poseClip);

            // initialise both type of constraints
            this.snappingParameters.nodeBoneConstraint = gameObject.AddComponent<UMI3DNodeBoneConstraint>();
            this.snappingParameters.nodeBoneConstraint.Init();
            this.snappingParameters.nodeBoneConstraint.ShouldBeApplied.SetValue(false);
            this.snappingParameters.boneBoneConstraint = new BoneBoneConstraint();
            this.snappingParameters.boneBoneConstraint.ShouldBeApplied.SetValue(false);

            if (this.PoseAnimation.poseClip != null)
            {
                this.snappingParameters.nodeBoneConstraint.ConstrainedBone.SetValue(this.PoseAnimation.poseClip.Anchor.bone);
                this.snappingParameters.boneBoneConstraint.ConstrainedBone.SetValue(this.PoseAnimation.poseClip.Anchor.bone);
            }

            this.snappingParameters.nodeBoneConstraint.ConstrainingNode.SetValue(gameObject.GetComponent<UMI3DNode>());
            this.snappingParameters.boneBoneConstraint.ConstrainingBone.SetValue(this.snappingParameters.RelativeBoneType);

            this.PoseAnimator.AnchoringConstraint.SetValue(this.snappingParameters.Constraint);
        }

        public override void OnClear()
        {
            UnityEngine.Object.Destroy(this.PoseAnimator);
        }

        #region Messaging

        public override AbstractSubcomponentMessage GetInformation()
        {
            PoseSubcomponentMessage.InformationMessage message = new()
            {
                ID = this.ID,
                PoseAssetName = this.poseAssetName,
                IsAnchored = this.IsAnchored,
                AnchoringParameters = new()
                {
                    AnchoringType = this.snappingParameters.AnchoringType,
                    RelativeBoneName = BoneTypeHelper.GetBoneName(this.snappingParameters.RelativeBoneType),
                    PositionOffset = this.snappingParameters.PositionOffset,
                    RotationOffset = this.snappingParameters.RotationOffset
                }
            };
            return message;
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (this.ID != subcomponentMessage.ID || subcomponentMessage is not PoseSubcomponentMessage poseMessage)
                return;

            switch (poseMessage)
            {
                case PoseSubcomponentMessage.SetPoseAssetMessage message:
                    {
                        SetPoseResourceAsset(message.PoseAssetName);
                        return;
                    }

                case PoseSubcomponentMessage.SetIsAnchoredMessage poseAnchoredMessage:
                    {
                        SetIsAnchored(poseAnchoredMessage.IsAnchored);
                        return;
                    }

                case PoseSubcomponentMessage.SetAnchoringTypeMessage poseAnchoringTypeMessage:
                    {
                        SetAnchoringType(poseAnchoringTypeMessage.AnchoringType);
                        return;
                    }

                case PoseSubcomponentMessage.SetAnchorBoneReferenceMessage poseBoneReferenceMessage:
                    {
                        SetAnchoringBoneReference(poseBoneReferenceMessage.AnchoringBoneName);
                        return;
                    }

                case PoseSubcomponentMessage.SetAnchorPositionOffsetMessage posePosOffsetMessage:
                    {
                        SetAnchoringPositionOffset(posePosOffsetMessage.AnchoringPositionOffset);
                        return;
                    }

                case PoseSubcomponentMessage.SetAnchorRotationOffsetMessage poseRotOffsetMessage:
                    {
                        SetAnchoringRotationOffset(poseRotOffsetMessage.AnchoringRotationOffset);
                        return;
                    }

                case PoseSubcomponentMessage.InformationMessage message:
                    {
                        SetPoseResourceAsset(message.PoseAssetName);

                        SetIsAnchored(message.IsAnchored);
                        SetAnchoringType(message.AnchoringParameters.AnchoringType);
                        SetAnchoringBoneReference(message.AnchoringParameters.RelativeBoneName);
                        SetAnchoringPositionOffset(message.AnchoringParameters.PositionOffset);
                        SetAnchoringRotationOffset(message.AnchoringParameters.RotationOffset);
                        return;
                    }
            }
        }

        #region Setters

        protected virtual void SetPoseResourceAsset(string poseAssetName)
        {
            if (!IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(poseAssetName, out PoseAnimation newPoseAnimation))
                return;

            this.PoseAnimator.Pose = newPoseAnimation.poseResource;
            this.PoseAnimator.PoseClip.SetValue(newPoseAnimation.poseClip);

            if (newPoseAnimation.poseClip != null)
                this.PoseAnimator.AnchoringConstraint.GetValue().ConstrainedBone.SetValue(newPoseAnimation.poseClip.Anchor.bone);

            this.parentComponent.SetValueAndNotifyIfChanged(ref this.PoseAnimation, newPoseAnimation);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.poseAssetName, poseAssetName);
        }

        protected virtual void SetIsAnchored(bool isAnchored) => SetIsAnchored(this.PoseAnimator, isAnchored);

        protected void SetIsAnchored(UMI3DPoseAnimator poseAnimator, bool isAnchored)
        {
            poseAnimator.IsAnchored.SetValue(isAnchored);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.IsAnchored, isAnchored);
        }

        protected virtual void SetAnchoringType(PoseAnchoringType poseAnchoringType) => SetAnchoringType(this.PoseAnimator, poseAnchoringType);

        protected void SetAnchoringType(UMI3DPoseAnimator poseAnimator, PoseAnchoringType poseAnchoringType)
        {
            IBoneConstraint constraintDefined = this.snappingParameters.AnchoringType switch
            {
                PoseAnchoringType.Node => this.snappingParameters.nodeBoneConstraint,
                PoseAnchoringType.Bone => this.snappingParameters.boneBoneConstraint,
                _ => null,
            };

            poseAnimator.AnchoringConstraint.SetValue(constraintDefined);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.snappingParameters.AnchoringType, poseAnchoringType);
        }

        protected virtual void SetAnchoringBoneReference(string boneName) => SetAnchoringBoneReference(this.PoseAnimator, boneName);

        protected void SetAnchoringBoneReference(UMI3DPoseAnimator poseAnimator, string boneName)
        {
            uint boneType = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == boneName).Key;
            this.snappingParameters.boneBoneConstraint.ConstrainingBone.SetValue(boneType);
            (poseAnimator.AnchoringConstraint.GetValue() as BoneBoneConstraint)?.ConstrainingBone.SetValue(boneType);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.snappingParameters.RelativeBoneType, boneType);
        }

        protected virtual void SetAnchoringPositionOffset(Vector3 posOffset) => SetAnchoringPositionOffset(this.PoseAnimator, posOffset);

        protected void SetAnchoringPositionOffset(UMI3DPoseAnimator poseAnimator, Vector3 posOffset)
        {
            this.snappingParameters.Constraint.PositionOffset.SetValue(posOffset);
            poseAnimator.AnchoringConstraint.GetValue()?.PositionOffset.SetValue(posOffset);
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.snappingParameters.PositionOffset, posOffset);
        }

        protected virtual void SetAnchoringRotationOffset(Vector3 rotOffset) => SetAnchoringRotationOffset(this.PoseAnimator, rotOffset);

        protected void SetAnchoringRotationOffset(UMI3DPoseAnimator poseAnimator, Vector3 rotOffset)
        {
            this.snappingParameters.Constraint.RotationOffset.SetValue(Quaternion.Euler(rotOffset));
            poseAnimator.AnchoringConstraint.GetValue()?.RotationOffset.SetValue(Quaternion.Euler(rotOffset));
            this.parentComponent.SetValueAndNotifyIfChanged(ref this.snappingParameters.RotationOffset, rotOffset);
        }

        #endregion Setters

        #endregion Messaging
    }
}