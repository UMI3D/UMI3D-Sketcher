using DigitalTwinMaker;
using Dreamtime.Pose;
using inetum.unityUtils;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.pose;
using umi3d.edk.userCapture.pose;
using UnityEngine;
using UnityEngine.Assertions;

public class IntraversePoseRegister : SingleBehaviour<IntraversePoseRegister>, IIntraversePoseRegister
{
    private bool isDeserialized = false;

    [Tooltip("First pose should be the default pose")]
    [SerializeField]
    private List<PoseFileField> poseDecorators = new();

    private List<PoseAnimation> poses = new();
    private List<(PoseAnimation leftPose, PoseAnimation rightPose)> poseCouples = new();

    [SerializeField]
    private UMI3DSkeletonHierarchyDefinition skeletonHierarchyDefinition;

    public UMI3DSkeletonHierarchy StandardSkeletonHierarchy
    {
        get
        {
            if (this.standardHierarchy == null)
            {
                Assert.IsNotNull(this.skeletonHierarchyDefinition);
                this.standardHierarchy = new UMI3DSkeletonHierarchy(this.skeletonHierarchyDefinition);
            }

            return this.standardHierarchy;
        }
    }
    private UMI3DSkeletonHierarchy standardHierarchy;

    public IReadOnlyList<PoseAnimation> PoseAnimations
    {
        get
        {
            if (!this.isDeserialized)
            {
                List<PoseResourceCouple> deserializedPoses = DeserializePoseTextAssets();
                foreach (PoseResourceCouple poseCouple in deserializedPoses)
                {
                    if (poseCouple.symmetricalPoseResource is not null)
                        RegisterPoses(poseCouple);
                    else
                        RegisterPose(poseCouple.poseResource);
                }

                this.isDeserialized = true;
            }

            return this.poses;
        }
    }

    /// <summary>
    /// Provide a link between pose assets and pose animations.
    /// </summary>
    public IReadOnlyDictionary<string, PoseAnimation> PoseAnimationByAssetName => this._poseAnimationByAssetName;

    private Dictionary<string, PoseAnimation> _poseAnimationByAssetName = new();

    public void RegisterPoseAsset(string assetName, PoseResource poseResource)
    {
        PoseAnimation poseAnimation = RegisterPose(poseResource, IsLeftBasedFromName(poseResource.name));
        if (!this._poseAnimationByAssetName.ContainsKey(assetName))
            this._poseAnimationByAssetName.Add(assetName, poseAnimation);
    }

    public void RegisterPoseAsset(string assetName, PoseResource poseResource, bool? isLeftOriented)
    {
        PoseAnimation poseAnimation = RegisterPose(poseResource, isLeftOriented);
        if (!this._poseAnimationByAssetName.ContainsKey(assetName))
            this._poseAnimationByAssetName.Add(assetName, poseAnimation);
    }

    private List<PoseResourceCouple> DeserializePoseTextAssets()
    {
        UMI3DPose_so pose_so = ScriptableObject.CreateInstance<UMI3DPose_so>();

        return this.poseDecorators.Select(p =>
        {
            PoseDto poseDto = (pose_so.JsonDeserializeScriptableObject(p.poseJson.text) as UMI3DPose_so).ToPoseDto();
            PoseResource poseResource = new(poseDto, p.poseName);

            PoseResource symmetricPoseResource = null;
            if (p.symmetricalPoseJson != null)
            {
                PoseDto symmetricPoseDto = (pose_so.JsonDeserializeScriptableObject(p.symmetricalPoseJson.text) as UMI3DPose_so).ToPoseDto();
                string symmetricalPoseName = p.symmetricalPoseName != string.Empty ? p.symmetricalPoseName : $"{p.poseName} (Symmetric)";
                symmetricPoseResource = new PoseResource(symmetricPoseDto, symmetricalPoseName);
            }
            else if (p.createSymmetricalPoseAutomatically)
            {
                symmetricPoseResource = CreateSymmetricPoseResource(poseResource, p.isLeftBased);
            }

            return new PoseResourceCouple()
            {
                poseResource = poseResource,
                symmetricalPoseResource = symmetricPoseResource,
                isLeftBased = p.isLeftBased
            };
        }).ToList();
    }

    public PoseAnimation RegisterPose(PoseResource poseResource, bool? isLeftBased = null)
    {
        PoseAnimation existingPose = this.poses.Find(pA => pA.Name == poseResource.name);
        if (existingPose != null)
            return existingPose;

        var poseAnimation = new PoseAnimation(poseResource, PoseManager.Instance.RegisterEnvironmentPose(poseResource), isLeftBased);
        this.poses.Add(poseAnimation);

        if (isLeftBased.HasValue)
        {
            string coupleName = poseResource.name.ToLower().Replace("left", "").Replace("right", "");

            PoseAnimation symmetricalPoseAnimation = this.poses.FirstOrDefault(x => x.Name.ToLower().Replace("left", "").Replace("right", "") == coupleName && x.Name.ToLower() != poseAnimation.Name.ToLower());
            if (symmetricalPoseAnimation != default)
                SetPoseAnimationsAsSymmetrical(poseAnimation, symmetricalPoseAnimation);
        }

        return poseAnimation;
    }

    public (PoseAnimation leftPoseAnimation, PoseAnimation rightPoseAnimation) RegisterPoses(PoseResourceCouple poseResourceCouple)
    {
        (PoseAnimation, PoseAnimation) existingCouple = (this.poses.Find(pA => pA.Name == poseResourceCouple.poseResource.name), this.poses.Find(pA => pA.Name == poseResourceCouple.symmetricalPoseResource.name));
        if (existingCouple.Item1 != null || existingCouple.Item2 != null)
            return existingCouple;

        PoseAnimation poseAnimation = RegisterPose(poseResourceCouple.poseResource, poseResourceCouple.isLeftBased);
        PoseAnimation symmetricalPoseAnimation = RegisterPose(poseResourceCouple.symmetricalPoseResource, !poseResourceCouple.isLeftBased);

        (PoseAnimation leftPoseAnimation, PoseAnimation rightPoseAnimation) couple = poseResourceCouple.isLeftBased ?
                                                                                (poseAnimation, symmetricalPoseAnimation)
                                                                                : (symmetricalPoseAnimation, poseAnimation);

        SetPoseAnimationsAsSymmetrical(couple.leftPoseAnimation, couple.rightPoseAnimation);
        return couple;
    }

    public PoseAnimation GetPoseAnimation(IUMI3DPoseData resource)
            => this.PoseAnimations.FirstOrDefault(x => x.poseResource == resource);

    public PoseAnimation GetPoseAnimation(PoseClip clip)
            => this.PoseAnimations.FirstOrDefault(x => x.poseClip == clip);

    private readonly Dictionary<PoseAnimation, PoseAnimation> symmetricPoses = new();

    public PoseAnimation GetSymmetricPose(PoseAnimation poseAnimation)
    {
        if (this.symmetricPoses.ContainsKey(poseAnimation))
            return this.symmetricPoses[poseAnimation];

        if (!poseAnimation.isLeftBased.HasValue)
            return poseAnimation;

        else return CreateSymmetricPose(poseAnimation, poseAnimation.isLeftBased.Value);
    }

    private PoseResource CreateSymmetricPoseResource(PoseResource poseResource, bool? createRightPose)
    {
        PoseDto symmetricPose = CopyPose(poseResource.poseDto);

        Dictionary<uint, umi3d.common.Vector4Dto> poseRotations = new();
        poseResource.Bones.ForEach(x =>
        {
            poseRotations[x.boneType] = x.rotation;
        });
        symmetricPose.anchor.rotation.Struct();
        symmetricPose.anchor.bone = BoneTypeHelper.GetSymmetricBoneType(poseResource.poseDto.anchor.bone);
        symmetricPose.anchor.rotation = new umi3d.common.Vector4Dto()
        {
            X = symmetricPose.anchor.rotation.X,
            Y = -symmetricPose.anchor.rotation.Y,
            Z = -symmetricPose.anchor.rotation.Z,
            W = symmetricPose.anchor.rotation.W
        };
        foreach (BoneDto bone in symmetricPose.bones)
        {
            bone.rotation = new umi3d.common.Vector4Dto()
            {
                X = poseRotations[bone.boneType].X,
                Y = -poseRotations[bone.boneType].Y,
                Z = -poseRotations[bone.boneType].Z,
                W = poseRotations[bone.boneType].W
            };
            bone.boneType = BoneTypeHelper.GetSymmetricBoneType(bone.boneType);
        }

        string suffix = (createRightPose.HasValue ? $" - Auto symmetric {(createRightPose.Value ? "right" : "left")}" : "");
        return new PoseResource(symmetricPose, poseResource.name + suffix);
    }

    private void SetPoseAnimationsAsSymmetrical(PoseAnimation poseAnimation, PoseAnimation symmetricalPoseAnimation)
    {
        if (!poseAnimation.isLeftBased.HasValue
            || !symmetricalPoseAnimation.isLeftBased.HasValue
            || poseAnimation.isLeftBased == symmetricalPoseAnimation.isLeftBased)
        {
            Debug.LogWarning("Cannot register symmetrical pose. Poses are not correctly oriented.");
            return;
        }

        PoseAnimation leftPoseAnimation = poseAnimation.isLeftBased.Value ? poseAnimation : symmetricalPoseAnimation;
        PoseAnimation rightPoseAnimation = poseAnimation.isLeftBased.Value ? symmetricalPoseAnimation : poseAnimation;

        if (this.symmetricPoses.ContainsKey(leftPoseAnimation) && this.symmetricPoses.ContainsKey(rightPoseAnimation))
            return;

        this.symmetricPoses.Add(leftPoseAnimation, rightPoseAnimation);
        if (leftPoseAnimation != rightPoseAnimation)
            this.symmetricPoses.Add(rightPoseAnimation, leftPoseAnimation);
        this.poseCouples.Add(new(leftPoseAnimation, rightPoseAnimation));
    }

    private PoseAnimation CreateSymmetricPose(PoseAnimation poseAnimation, bool createRightPose)
    {
        if (this.symmetricPoses.ContainsKey(poseAnimation))
            return this.symmetricPoses[poseAnimation];

        PoseResource symmetricPoseDecorator = CreateSymmetricPoseResource(poseAnimation.poseResource, !createRightPose);
        PoseAnimation symmetricPoseAnimation = RegisterPose(symmetricPoseDecorator, !createRightPose);
        SetPoseAnimationsAsSymmetrical(poseAnimation, symmetricPoseAnimation);

        return symmetricPoseAnimation;
    }

    private PoseDto CopyPose(PoseDto pose)
    {
        return new PoseDto()
        {
            anchor = new()
            {
                bone = pose.anchor.bone,
                position = pose.anchor.position.Clone(),
                rotation = pose.anchor.rotation.Clone()
            },
            bones = pose.bones.Select(x => new BoneDto()
            {
                boneType = x.boneType,
                rotation = x.rotation.Clone()
            }).ToList()
        };
    }

    /// <summary>
    /// Get a pose Animation by name.
    /// </summary>
    /// <param name="poseName"></param>
    /// <returns>Searched pose Animation or default one if not found.</returns>
    public PoseAnimation FindPoseAnimation(string poseName)
    {
        PoseAnimation newPoseAnimation = this.PoseAnimations.FirstOrDefault(p => p.Name == poseName);

        if (newPoseAnimation == null)
        {
            string message = "Pose not found. Reset to default pose instead.";
            DigitalTwinMaker.Console.Log(message, LOG_SEVERITY.Medium);
            UnityEngine.Debug.LogWarning(message);
            newPoseAnimation = this.PoseAnimations.First();
        }

        return newPoseAnimation;
    }

    public static bool? IsLeftBasedFromName(string name)
    {
        if (name.ToLower().EndsWith("left"))
            return true;
        else if (name.ToLower().EndsWith("right"))
            return false;
        else
            return null;
    }
}