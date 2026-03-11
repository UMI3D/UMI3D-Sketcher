using DigitalTwinMaker.Scene;
using System.Linq;
using umi3d.cdk.userCapture.tracking;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.tracking;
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
                    return AnchoringType switch
                    {
                        PoseAnchoringType.Node => nodeBoneConstraint,
                        PoseAnchoringType.Bone => boneBoneConstraint,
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
            AbstractAsset asset = parentComponent.GetCollection() as AbstractAsset;
            GameObject gameObject = asset.gameObject;
            snappingParameters.AnchoringNode = gameObject.GetComponent<UMI3DNode>();

            PoseAnimation = IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
            PoseAnimator = gameObject.AddComponent<UMI3DPoseAnimator>();
            PoseAnimator.Init();
            PoseAnimator.Pose = PoseAnimation.poseResource;
            PoseAnimator.PoseClip.SetValue(PoseAnimation.poseClip);

            // initialise both type of constraints
            snappingParameters.nodeBoneConstraint = gameObject.AddComponent<UMI3DNodeBoneConstraint>();
            snappingParameters.nodeBoneConstraint.Init();
            snappingParameters.nodeBoneConstraint.ShouldBeApplied.SetValue(false);
            snappingParameters.boneBoneConstraint = new BoneBoneConstraint();
            snappingParameters.boneBoneConstraint.ShouldBeApplied.SetValue(false);

            if (PoseAnimation.poseClip != null)
            {
                snappingParameters.nodeBoneConstraint.ConstrainedBone.SetValue(PoseAnimation.poseClip.Anchor.bone);
                snappingParameters.boneBoneConstraint.ConstrainedBone.SetValue(PoseAnimation.poseClip.Anchor.bone);
            }
            snappingParameters.nodeBoneConstraint.ConstrainingNode.SetValue(gameObject.GetComponent<UMI3DNode>());
            snappingParameters.boneBoneConstraint.ConstrainingBone.SetValue(snappingParameters.RelativeBoneType);

            PoseAnimator.AnchoringConstraint.SetValue(snappingParameters.Constraint);
        }

        public override void OnClear()
        {
            UnityEngine.Object.Destroy(PoseAnimator);
        }

        #region Messaging

        public override AbstractSubcomponentMessage GetInformation()
        {
            PoseSubcomponentMessage.InformationMessage message = new()
            {
                ID = ID,
                PoseAssetName = poseAssetName,
                IsAnchored = IsAnchored,
                AnchoringParameters = new()
                {
                    AnchoringType = snappingParameters.AnchoringType,
                    RelativeBoneName = BoneTypeHelper.GetBoneName(snappingParameters.RelativeBoneType),
                    PositionOffset = snappingParameters.PositionOffset,
                    RotationOffset = snappingParameters.RotationOffset
                }
            };
            return message;
        }

        public override void ReceiveMessage(AbstractSubcomponentMessage subcomponentMessage)
        {
            if (ID != subcomponentMessage.ID || subcomponentMessage is not PoseSubcomponentMessage poseMessage)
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

            PoseAnimator.Pose = newPoseAnimation.poseResource;
            PoseAnimator.PoseClip.SetValue(newPoseAnimation.poseClip);

            if (newPoseAnimation.poseClip != null)
                PoseAnimator.AnchoringConstraint.GetValue().ConstrainedBone.SetValue(newPoseAnimation.poseClip.Anchor.bone);

            parentComponent.SetValueAndNotifyIfChanged(ref this.PoseAnimation, newPoseAnimation);
            parentComponent.SetValueAndNotifyIfChanged(ref this.poseAssetName, poseAssetName);
        }

        protected virtual void SetIsAnchored(bool isAnchored) => SetIsAnchored(PoseAnimator, isAnchored);

        protected void SetIsAnchored(UMI3DPoseAnimator poseAnimator, bool isAnchored)
        {
            poseAnimator.IsAnchored.SetValue(isAnchored);
            parentComponent.SetValueAndNotifyIfChanged(ref IsAnchored, isAnchored);
        }

        protected virtual void SetAnchoringType(PoseAnchoringType poseAnchoringType) => SetAnchoringType(PoseAnimator, poseAnchoringType);

        protected void SetAnchoringType(UMI3DPoseAnimator poseAnimator, PoseAnchoringType poseAnchoringType)
        {
            IBoneConstraint constraintDefined = snappingParameters.AnchoringType switch
            {
                PoseAnchoringType.Node => snappingParameters.nodeBoneConstraint,
                PoseAnchoringType.Bone => snappingParameters.boneBoneConstraint,
                _ => null,
            };

            poseAnimator.AnchoringConstraint.SetValue(constraintDefined);
            parentComponent.SetValueAndNotifyIfChanged(ref snappingParameters.AnchoringType, poseAnchoringType);
        }

        protected virtual void SetAnchoringBoneReference(string boneName) => SetAnchoringBoneReference(PoseAnimator, boneName);

        protected void SetAnchoringBoneReference(UMI3DPoseAnimator poseAnimator, string boneName)
        {
            uint boneType = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == boneName).Key;
            snappingParameters.boneBoneConstraint.ConstrainingBone.SetValue(boneType);
            (poseAnimator.AnchoringConstraint.GetValue() as BoneBoneConstraint)?.ConstrainingBone.SetValue(boneType);
            parentComponent.SetValueAndNotifyIfChanged(ref snappingParameters.RelativeBoneType, boneType);
        }

        protected virtual void SetAnchoringPositionOffset(Vector3 posOffset) => SetAnchoringPositionOffset(PoseAnimator, posOffset);

        protected void SetAnchoringPositionOffset(UMI3DPoseAnimator poseAnimator, Vector3 posOffset)
        {
            snappingParameters.Constraint.PositionOffset.SetValue(posOffset);
            poseAnimator.AnchoringConstraint.GetValue()?.PositionOffset.SetValue(posOffset);
            parentComponent.SetValueAndNotifyIfChanged(ref snappingParameters.PositionOffset, posOffset);
        }

        protected virtual void SetAnchoringRotationOffset(Vector3 rotOffset) => SetAnchoringRotationOffset(PoseAnimator, rotOffset);

        protected void SetAnchoringRotationOffset(UMI3DPoseAnimator poseAnimator, Vector3 rotOffset)
        {
            snappingParameters.Constraint.RotationOffset.SetValue(Quaternion.Euler(rotOffset));
            poseAnimator.AnchoringConstraint.GetValue()?.RotationOffset.SetValue(Quaternion.Euler(rotOffset));
            parentComponent.SetValueAndNotifyIfChanged(ref snappingParameters.RotationOffset, rotOffset);
        }

        #endregion Setters

        #endregion Messaging
    }
}