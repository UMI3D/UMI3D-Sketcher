using Dreamtime.Pose;
using System.Collections.Generic;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk.userCapture.pose;

public interface IIntraversePoseRegister
{
    IReadOnlyDictionary<string, PoseAnimation> PoseAnimationByAssetName { get; }
    IReadOnlyList<PoseAnimation> PoseAnimations { get; }
    UMI3DSkeletonHierarchy StandardSkeletonHierarchy { get; }

    PoseAnimation FindPoseAnimation(string poseName);
    PoseAnimation GetPoseAnimation(IUMI3DPoseData resource);
    PoseAnimation GetPoseAnimation(PoseClip clip);
    PoseAnimation GetSymmetricPose(PoseAnimation poseAnimation);
    PoseAnimation RegisterPose(PoseResource poseResource, bool? isLeftBased = null);
    void RegisterPoseAsset(string assetName, PoseResource poseResource);
    void RegisterPoseAsset(string assetName, PoseResource poseResource, bool? isLeftOriented);
    (PoseAnimation leftPoseAnimation, PoseAnimation rightPoseAnimation) RegisterPoses(PoseResourceCouple poseResourceCouple);
}