using Gfi.Utils.Json;
using System;
using umi3d.common.userCapture.pose;

namespace Dreamtime.Pose
{
    /// <summary>
    /// Message for <see cref="PoseSubcomponent"/>.
    /// </summary>
    [Serializable]
    public class PoseSubcomponentMessage : AbstractSubcomponentMessage
    {
        public class InformationMessage : PoseSubcomponentMessage
        {
            public string PoseAssetName;

            public bool IsAnchored;
            public AnchorSnappingParameters AnchoringParameters = new();
        }

        public class AnchorSnappingParameters : JsonEntity
        {
            public PoseAnchoringType AnchoringType;

            public string RelativeBoneName = string.Empty;

            public SerializableVector3 PositionOffset;
            public SerializableVector3 RotationOffset;
        }

        public class SetPoseAssetMessage : PoseSubcomponentMessage
        {
            public string PoseAssetName;
        }

        public class SetIsAnchoredMessage : PoseSubcomponentMessage
        {
            public bool IsAnchored;
        }

        public class SetAnchoringTypeMessage : PoseSubcomponentMessage
        {
            public PoseAnchoringType AnchoringType;
        }

        public class SetAnchorBoneReferenceMessage : PoseSubcomponentMessage
        {
            public string AnchoringBoneName;
        }

        public class SetAnchorPositionOffsetMessage : PoseSubcomponentMessage
        {
            public SerializableVector3 AnchoringPositionOffset;
        }

        public class SetAnchorRotationOffsetMessage : PoseSubcomponentMessage
        {
            public SerializableVector3 AnchoringRotationOffset;
        }
    }
}
