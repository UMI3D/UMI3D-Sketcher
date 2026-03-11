using inetum.unityUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using UnityEngine;
using static AvatarManager;

[CreateAssetMenu(fileName = "Avatar", menuName = "DTM UMI3D /Avatar")]
public class Avatar : ScriptableObject, IAvatarTemplate
{
    public string Name;
    public string TemplateName => this.Name;

    public bool available;
    public bool Available => this.available;

    public float size;
    public float Size => this.size;

    public UMI3DResource avatar;
    public UMI3DResource AvatarModelResource => this.avatar;

    public List<AvatarManager.Bind> binds;
    public IReadOnlyList<AvatarManager.Bind> Binds => this.binds;

    public bool hasCustomRiggingOffsets;
    public bool HasCustomRiggingOffsets => this.hasCustomRiggingOffsets;

    [Serializable]
    public struct ForcedSyncBone
    {
        [ConstEnum(typeof(BoneType), typeof(uint))]
        public uint bone;
    }

    public List<ForcedSyncBone> bonesToForcePositionSyncFor;
    public IReadOnlyList<uint> BonesToForcePositionSyncFor => this.bonesToForcePositionSyncFor.Select(x => x.bone).ToList();

    public Vector3 TagBindOffset;
    public SubskeletonDescription movementSubskeletonData;
    public EmotesSubskeletonDescription emotesSubskeletonData;
}

/// <summary>
/// Define the structure of a template of avatar to be instanciated.
/// </summary>
public interface IAvatarTemplate
{
    public string TemplateName { get; }
    public bool Available { get; }

    public float Size { get; }
    public UMI3DResource AvatarModelResource { get; }
    public IReadOnlyList<AvatarManager.Bind> Binds { get; }

    /// <summary>
    /// If true, the avatar is not standardized 
    /// and cannot be handled correctly without considering the original rotation of each bone.
    /// </summary>
    public bool HasCustomRiggingOffsets { get; }

    /// <summary>
    /// Even with custom rigging, those bone will be sync in position.
    /// </summary>
    public IReadOnlyList<uint> BonesToForcePositionSyncFor { get; }
}