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

        public PoseAnchorDto Anchor => poseDto.anchor;

        public IList<BoneDto> Bones => poseDto.bones;

        public string name;

        public PoseResource(PoseDto poseDto, string name)
        {
            this.poseDto = poseDto;
            this.name = name;
        }

        public PoseDto ToPoseDto()
        {
            return poseDto;
        }


        public PoseDto ToPoseDto(PoseAnchoringType anchoringType, ulong poseRelativeNodeId, uint poseRelativeBone, Vector3 posOffset, Quaternion rotOffset)
        {
            PoseAnchorDto newAnchor;

            switch (anchoringType)
            {
                case PoseAnchoringType.Node:
                    newAnchor = new NodePoseAnchorDto() { bone = Anchor.bone, position = posOffset.Dto(), rotation = rotOffset.Dto(), node = poseRelativeNodeId };
                    break;

                case PoseAnchoringType.Bone:
                    newAnchor = new BonePoseAnchorDto() { bone = Anchor.bone, position = posOffset.Dto(), rotation = rotOffset.Dto(), otherBone = poseRelativeBone };
                    break;

                case PoseAnchoringType.Floor:
                    newAnchor = new FloorPoseAnchorDto() { bone = Anchor.bone, position = posOffset.Dto(), rotation = rotOffset.Dto() };
                    break;

                default:
                    throw new System.Exception("AnchoringType not supported.");
            }

            //soucis ici
            return new PoseDto { bones = poseDto.bones, anchor = newAnchor };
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

        public string Name => poseResource.name;

        public PoseAnimation(PoseResource poseResource, PoseClip poseClip, bool? isLeftBased)
        {
            this.poseResource = poseResource;
            this.poseClip = poseClip;
            this.isLeftBased = isLeftBased;
        }

        public override string ToString()
        {
            return $"[Pose Animation : { Name } ]";
        }
    }
}