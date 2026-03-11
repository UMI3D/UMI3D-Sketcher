using System;
using System.Collections.Generic;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Dreamtime.Pose
{
    [Serializable]
    public class PoseFileField
    {
        public TextAsset poseJson;

        public string poseName;

        public bool isLeftBased;

        public bool createSymmetricalPoseAutomatically;

        public TextAsset symmetricalPoseJson;

        public string symmetricalPoseName;
    }

    public class PoseResource : IUMI3DPoseData
    {
        public PoseDto poseDto = new();

        public PoseAnchorDto Anchor => this.poseDto.anchor;

        public IList<BoneDto> Bones => this.poseDto.bones;

        public string name;

        public PoseResource(PoseDto poseDto, string name)
        {
            this.poseDto = poseDto;
            this.name = name;
        }

        public PoseDto ToPoseDto()
        {
            return this.poseDto;
        }

        public PoseDto ToPoseDto(PoseAnchoringType anchoringType, ulong poseRelativeNodeId, uint poseRelativeBone, Vector3 posOffset, Quaternion rotOffset)
        {
            PoseAnchorDto newAnchor = anchoringType switch
            {
                PoseAnchoringType.Node => new NodePoseAnchorDto() { bone = this.Anchor.bone, position = posOffset.Dto(), rotation = rotOffset.Dto(), node = poseRelativeNodeId },
                PoseAnchoringType.Bone => new BonePoseAnchorDto() { bone = this.Anchor.bone, position = posOffset.Dto(), rotation = rotOffset.Dto(), otherBone = poseRelativeBone },
                PoseAnchoringType.Floor => new FloorPoseAnchorDto() { bone = this.Anchor.bone, position = posOffset.Dto(), rotation = rotOffset.Dto() },
                _ => throw new System.Exception("AnchoringType not supported."),
            };

            //soucis ici
            return new PoseDto { bones = this.poseDto.bones, anchor = newAnchor };
        }
    }

    public class PoseResourceCouple
    {
        public PoseResource poseResource;
        public PoseResource symmetricalPoseResource;
        public bool isLeftBased;
    }

    public class PoseAnimation
    {
        public PoseResource poseResource;
        public PoseClip poseClip;
        public bool? isLeftBased;

        public string Name => this.poseResource.name;

        public PoseAnimation(PoseResource poseResource, PoseClip poseClip, bool? isLeftBased)
        {
            this.poseResource = poseResource;
            this.poseClip = poseClip;
            this.isLeftBased = isLeftBased;
        }

        public override string ToString()
        {
            return $"[Pose Animation : {this.Name} ]";
        }
    }
}