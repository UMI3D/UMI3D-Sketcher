using BeardedManStudios;
using DigitalTwinMaker.Inspector;
using Dreamtime.Pose;
using Gfi.Utils.Json;
using umi3d.common.userCapture.pose;
using UnityEngine;

public class SkeletonPoseAnimatorComponentMessage : AbstractComponentMessage
{
    public class InformationMessage : SkeletonPoseAnimatorComponentMessage
    {
        public string PoseName;
        public SkeletonPoseAnimatorComponentMode PoseConditionsMode;
        public float ActivationDistance;
        public bool IgnoreHeightInDistance;

        public float PoseDuration;

        public bool IsAnchored;
        public PoseAnchoringType AnchoringType;
        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="TwinAsset"/> or <see cref="GenericProduct"/>, storing its id is enough.
        /// </summary>
        public int assetId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/>, we need to store its product id.
        /// </summary>
        public int assetProductId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/> its name.
        /// </summary>
        public string assetName = string.Empty;
        public int RelativeBoneType;
        public SerializableVector3 PosOffset;
        public SerializableVector3 RotOffset;
    }

    public class SetPoseMessage : SkeletonPoseAnimatorComponentMessage
    {
        public string PoseName;
    }

    public class SetPoseConditionModeMessage : SkeletonPoseAnimatorComponentMessage
    {
        public SkeletonPoseAnimatorComponentMode PoseConditionsMode;
    }

    public class SetPoseActivationDistanceMessage : SkeletonPoseAnimatorComponentMessage
    {
        public float ActivationDistance;
    }

    public class SetIgnoreHeightInDistanceMessage : SkeletonPoseAnimatorComponentMessage
    {
        public bool IgnoreHeightInDistance;
    }

    public class SetPoseDurationMessage : SkeletonPoseAnimatorComponentMessage
    {
        public float PoseDuration;
    }

    public class SetPoseAnchoredMessage : SkeletonPoseAnimatorComponentMessage
    {
        public bool IsAnchored;
    }

    public class SetPoseAnchoringTypeMessage : SkeletonPoseAnimatorComponentMessage
    {
        public PoseAnchoringType AnchoringType;
    }

    public class SetPoseNodeReferenceMessage : SkeletonPoseAnimatorComponentMessage
    {
        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="TwinAsset"/> or <see cref="GenericProduct"/>, storing its id is enough.
        /// </summary>
        public int assetId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/>, we need to store its product id.
        /// </summary>
        public int assetProductId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/> its name.
        /// </summary>
        public string assetName = string.Empty;
    }

    public class SetPoseBoneReferenceMessage : SkeletonPoseAnimatorComponentMessage
    {
        public int BoneType;
    }

    public class SetPosePosOffsetMessage : SkeletonPoseAnimatorComponentMessage
    {
        public SerializableVector3 PosOffset;
    }

    public class SetPoseRotOffsetMessage : SkeletonPoseAnimatorComponentMessage
    {
        public SerializableVector3 RotOffset;
    }
}