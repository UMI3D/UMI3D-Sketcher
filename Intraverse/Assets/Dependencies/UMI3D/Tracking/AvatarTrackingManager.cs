using Dreamtime.Tracking;
using inetum.unityUtils;
using inetum.unityUtils.lifeCycle;
using MainThreadDispatcher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.cdk.userCapture.pose;
using umi3d.cdk.userCapture.tracking;
using umi3d.common;
using umi3d.common.core;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.tracking;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.userCapture.tracking;
using UnityEngine;

/// <summary>
/// Service to access skeleton tracking infos
/// </summary>
public class AvatarTrackingManager : Singleton<AvatarTrackingManager>, IViewportTrackingManager
{
    private readonly Dictionary<UMI3DUser, HandledInfos> HandledSkeletons = new();

    /// <summary>
    /// Scene where avatars are stored.
    /// </summary>
    public UMI3DScene AvatarScene { get; private set; } = null;

    /// <summary>
    /// UMI3D hierarchy of skeletons.
    /// </summary>
    public UMI3DSkeletonHierarchy SkeletonHierarchy { get; private set; } = null;

    /// <summary>
    /// Viewport skeleton template.
    /// </summary>
    public GameObject ViewportTrackedSkeleton { get; private set; } = null;

    private bool destroyed = false;

    protected static readonly List<IAvatarManager> managers = new();

    public static void Subscribe(IAvatarManager manager)
    {
        managers.Add(manager);
    }

    public static void UnSubscribe(IAvatarManager manager)
    {
        managers.Remove(manager);
    }

    private readonly IUMI3DCollaborationServer umi3dServer;
    private readonly UMI3DTrackingManager umi3dTrackingManager;

    public AvatarTrackingManager() : base()
    {
        this.AvatarScene = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>();

        this.umi3dTrackingManager = UMI3DTrackingManager.Instance;
        this.umi3dTrackingManager.AvatarFrameReceived += UpdateUserSkeletonTracking;

        this.umi3dServer = UMI3DCollaborationServer.Instance;
        this.umi3dServer.OnUserJoin.AddListener(RegisterNewUser);
        this.umi3dServer.OnUserLeave.AddListener(Unhandle);
        this.umi3dServer.OnUserMissing.AddListener(Unhandle);
        this.umi3dServer.OnUserUnregistered.AddListener(Unhandle);

        BindingsApplicationRoutine();
    }

    public AvatarTrackingManager(UMI3DScene avatarScene, UMI3DSkeletonHierarchy skeletonHierarchy, GameObject viewportTrackedSkeleton) : this()
    {
        this.AvatarScene = avatarScene;
        this.SkeletonHierarchy = skeletonHierarchy;
        this.ViewportTrackedSkeleton = viewportTrackedSkeleton;
    }

    private class HandledInfos
    {
        public bool toHandle = false;
        public bool handled = false;
        public UMI3DNode node;
        public ViewportSkeleton viewportSkeleton = null;

        public Vector3 position;
        public Quaternion rotation;
        public UserTrackingFrameDto lastFrame;

        public Transform boneTransform;

        public Dictionary<uint, BindBoneObject?> bones = new();
        public BindBoneObject? leftHand;
        public BindBoneObject? rightHand;
    }

    #region Handling

    private void RegisterNewUser(UMI3DUser user)
    {
        if (!this.HandledSkeletons.ContainsKey(user) && user is UMI3DCollaborationUser)
        {
            this.HandledSkeletons[user] = new();
            Handle(user);
        }
    }

    private void Handle(UMI3DUser user)
    {
        if (user is not UMI3DCollaborationUser)
            return;

        if (!this.HandledSkeletons.ContainsKey(user))
        {
            this.HandledSkeletons.Add(user, new());
            this.HandledSkeletons[user].handled = true;
            CreateViewportSkeleton(user);
        }
        else if (!this.HandledSkeletons[user].handled)
        {
            this.HandledSkeletons[user].handled = true;
            CreateViewportSkeleton(user);
        }
    }

    private void CreateViewportSkeleton(UMI3DUser user)
    {
        HandledInfos info = this.HandledSkeletons[user];

        GameObject avatarModelnode = new($"Avatar_User-{user.Id()}");
        avatarModelnode.transform.SetParent(this.AvatarScene.transform);
        avatarModelnode.transform.localPosition = Vector3.zero;
        avatarModelnode.transform.localRotation = Quaternion.identity;
        avatarModelnode.transform.localScale = (user as UMI3DCollaborationUser)?.userSize.GetValue(user).Struct() ?? Vector3.zero;

        ViewportSkeleton vs = avatarModelnode.AddComponent<ViewportSkeleton>();
        vs.UserId = user.Id();
        vs.SkeletonHierarchy = this.SkeletonHierarchy;

        GameObject trackedSkeletonPrefab = this.ViewportTrackedSkeleton;
        TrackedSubskeleton trackedSkeleton = UnityEngine.Object.Instantiate(trackedSkeletonPrefab, vs.transform).GetComponent<TrackedSubskeleton>();
        var poseSkeleton = new PoseSubskeleton(UMI3DGlobalID.EnvironmentId, vs);

        Transform boneTransform = new GameObject("boneTransform").transform;
        boneTransform.SetParent(vs.transform);
        info.boneTransform = boneTransform;

        vs.Init(trackedSkeleton, poseSkeleton);

        var bones = new List<BindBoneObject>();

        foreach (uint bone in this.SkeletonHierarchy.Relations.Keys)
        {
            vs.Bones[bone].Rotation = Quaternion.identity;

            //TODO Add a list of needed bones
            if (!info.bones.ContainsKey(bone))
            {
                BindBoneObject b = ComputeBone(bone, boneTransform);

                //if (bone == BoneType.Viewpoint)
                //{
                //    b.syncPosition = false;
                //    b.syncRotation = false;

                //    b.nodeTransform.SetParent(bones.Find(b => b.boneType == BoneType.Head).nodeTransform);
                //    b.nodeTransform.localRotation = Quaternion.identity;
                //    b.nodeTransform.localPosition = new Vector3(0, 0.08f, 0.1f);
                //}

                bones.Add(b);
                info.bones.Add(bone, b);
                if (bone == BoneType.LeftHand)
                {
                    BindBoneObject l = ComputeHandBone(bone, boneTransform);
                    bones.Add(l);
                    info.leftHand = l;
                }
                else if (bone == BoneType.RightHand)
                {
                    BindBoneObject r = ComputeHandBone(bone, boneTransform);
                    bones.Add(r);
                    info.rightHand = r;
                }
            }
        }

        if (bones.Count > 0 && user is UMI3DTrackedUser tracked)
        {
            BindNodes(tracked, bones);
        }

        this.HandledSkeletons[user].viewportSkeleton = vs;
    }

    private void Unhandle(UMI3DUser user)
    {
        UnityMainThreadDispatcher.Instance().Enqueue(_Unhandle);

        void _Unhandle()
        {
            if (this.HandledSkeletons.ContainsKey(user))
            {
                Transaction t = new() { reliable = true };

                foreach (IAvatarManager manager in managers)
                {
                    try
                    {
                        manager.UnHandle(t, user);
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogException(e);
                    }
                }

                //t.AddIfNotNull(HandledAvatars[user].node.GetDeleteEntity());

                UnityEngine.Object.Destroy(this.HandledSkeletons[user].viewportSkeleton.gameObject);

                t.Dispatch();
                this.HandledSkeletons.Remove(user);
                this.userBindings.Remove(user);
            }
        }
    }

    /// <summary>
    /// Reset the whole manager.
    /// </summary>
    public void ResetAll()
    {
        if (UMI3DServer.Instance == null)
            return;

        foreach (UMI3DUser user in UMI3DServer.Instance.Users())
        {
            try
            {
                Unhandle(user);
            }
            catch (Exception) { }
        }
    }

    #endregion Handling

    #region Viewport Bindings

    private BindBoneObject ComputeHandBone(uint wrist, Transform parent)
    {
        GameObject gameObject = new("Middle hand " + wrist);
        gameObject.transform.SetParent(parent);
        return new BindBoneObject()
        {
            syncPosition = true,
            syncRotation = true,
            offsetPosition = Vector3.right * 0.2f,
            offsetRotation = Quaternion.identity,
            nodeTransform = gameObject.transform,
            boneType = wrist
        };
    }

    private BindBoneObject ComputeBone(uint boneId, Transform parent)
    {
        GameObject gameObject = new(boneId.ToString());
        gameObject.transform.SetParent(parent);
        return new BindBoneObject()
        {
            boneType = boneId,
            syncPosition = true,
            syncRotation = true,
            nodeTransform = gameObject.transform,
            offsetRotation = Quaternion.identity,
            offsetPosition = Vector3.zero
        };
    }

    private Dictionary<UMI3DUser, List<BindBoneObject>> userBindings = new();

    public struct BindBoneObject
    {
        public uint boneType;

        public bool syncPosition;
        public bool syncRotation;

        public Vector3 offsetPosition;
        public Quaternion offsetRotation;
        public Transform nodeTransform;
    }

    [System.Serializable]
    public class Bind
    {
        [ConstEnum(typeof(BoneType), typeof(uint))]
        public uint boneType;

        public Transform nodeToBind;
        public Vector3 positionOffset;
        public Vector3 rotationOffset;
    }

    public void BindNode(UMI3DTrackedUser user, BindBoneObject bind)
    {
        BindNodes(user, new BindBoneObject[] { bind });
    }

    public void BindNodes(UMI3DTrackedUser user, IEnumerable<BindBoneObject> binds)
    {
        if (this.userBindings.ContainsKey(user))
        {
            this.userBindings[user].AddRange(binds);
        }
        else
            this.userBindings.Add(user, binds.ToList());
    }

    public void UnbindViewportAvatar(UMI3DTrackedUser user)
    {
        this.userBindings.Remove(user);
    }

    public void UnbindNode(UMI3DTrackedUser user, BindBoneObject bind)
    {
        if (this.userBindings.ContainsKey(user))
        {
            this.userBindings[user].Remove(bind);
        }
    }

    public void UnbindNodes(UMI3DTrackedUser user, IEnumerable<BindBoneObject> binds)
    {
        if (this.userBindings.ContainsKey(user))
        {
            foreach (BindBoneObject bind in binds)
                this.userBindings[user].Remove(bind);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="user"></param>
    /// <param name="avatarModel"></param>
    /// <param name="avatar"></param>
    /// <param name="tag"></param>
    public void BindViewportAvatar(UMI3DTrackedUser user, UMI3DModel avatarModel, Avatar avatar, UMI3DAbstractNode tag)
    {
        Transform[] modelChildren = avatarModel.transform.GetComponentsInChildren<Transform>();

        List<BindBoneObject> binds = avatar.binds.Select(bind =>
            new BindBoneObject()
            {
                boneType = bind.boneType,
                syncPosition = true,
                offsetPosition = bind.positionOffset,
                syncRotation = true,
                offsetRotation = Quaternion.Euler(bind.rotationOffset),
                nodeTransform = modelChildren.FirstOrDefault(t => t.name == bind.rigName) ?? avatarModel.transform,
            }).ToList();

        int index = binds.FindIndex(b => b.boneType == BoneType.Hips);
        BindBoneObject b = binds[index];
        b.syncPosition = true;
        binds[index] = b;

        if (tag)
        {
            binds.Add(new BindBoneObject()
            {
                syncPosition = true,
                offsetPosition = avatar.TagBindOffset,
                syncRotation = false,
                nodeTransform = tag.transform,
                boneType = BoneType.Head
            });
        }

        BindNodes(user, binds);
    }

    /// <summary>
    /// Update binded viewport  avatars
    /// </summary>
    protected async void BindingsApplicationRoutine()
    {
        while (!this.destroyed && !Quitting.instance)
        {
            foreach (KeyValuePair<UMI3DUser, List<BindBoneObject>> userBindingsCollection in this.userBindings)
            {
                foreach (BindBoneObject bind in userBindingsCollection.Value)
                {
                    ViewportSkeleton userSkeleton = this.HandledSkeletons[userBindingsCollection.Key].viewportSkeleton;

                    if (bind.syncPosition && bind.syncRotation)
                    {
                        Quaternion rotation = userSkeleton.Bones[bind.boneType].Rotation * bind.offsetRotation;
                        Vector3 position = userSkeleton.Bones[bind.boneType].Position + rotation * (bind.offsetPosition);
                        bind.nodeTransform.SetPositionAndRotation(position, rotation);
                    }
                    else if (bind.syncPosition)
                    {
                        bind.nodeTransform.position = userSkeleton.Bones[bind.boneType].Position + bind.offsetPosition;
                    }
                    else if (bind.syncRotation)
                    {
                        bind.nodeTransform.rotation = userSkeleton.Bones[bind.boneType].Rotation * bind.offsetRotation;
                    }
                }
            }

            await Task.Delay(25);
        }
    }

    #endregion Viewport Bindings

    #region User Skeleton Tracking

    protected void UpdateUserSkeletonTracking(UserTrackingFrameDto trackingFrameDto, ulong period)
    {
        UMI3DCollaborationAbstractContentUser user = UMI3DCollaborationServer.Collaboration.GetUser(trackingFrameDto.userId);
        if (user != null && this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            info.position = trackingFrameDto.position.Struct();
            info.rotation = trackingFrameDto.rotation.Quaternion();
            info.lastFrame = trackingFrameDto;
            info.toHandle = true;
            info.viewportSkeleton.UpdateBones(trackingFrameDto);
        }
    }

    public Transform GetNode(UMI3DUser user)
    {
        if (user == null)
            return null;

        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            return info.viewportSkeleton.transform;
        }

        return null;
    }

    public ViewportSkeleton GetSkeleton(UMI3DUser user)
    {
        if (user == null)
            return null;

        if (this.HandledSkeletons.TryGetValue(user, out HandledInfos info))
        {
            return info.viewportSkeleton;
        }

        return null;
    }

    /// <summary>
    /// Checks whether the hands of a users are a part of its tracking frames.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public bool AreUserHandsTracked(UMI3DUser user)
    {
        if (user == null)
            return false;

        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            if (info?.lastFrame != null)
            {
                return info.lastFrame.trackedBones.Any(b => b.boneType == BoneType.LeftHand || b.boneType == BoneType.RightHand);
            }
        }

        return false;
    }

    /// <summary>
    /// If tracking info are available on that bone, return the associated transform. Otherwise, return null.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="bone"></param>
    /// <returns></returns>
    public ITransformation GetTrackedBoneTransformation(UMI3DUser user, uint bone)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            if (info?.lastFrame != null)
            {
                ControllerDto trackedBone = info.lastFrame.trackedBones.FirstOrDefault(b => b.boneType == bone);
                return new PureTransformation()
                {
                    Position = trackedBone.position.Struct(),
                    Rotation = trackedBone.rotation.Quaternion(),
                    LocalRotation = Quaternion.identity,
                    Scale = Vector3.zero
                };
            }
        }

        return null;
    }

    public Vector3? GetPositionFor(UMI3DUser user, uint bone)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            if (info?.lastFrame != null)
            {
                return info.lastFrame.trackedBones.FirstOrDefault(b => b.boneType == bone)?.position.Struct();
            }
        }

        return null;
    }

    public Quaternion? GetRotationFor(UMI3DUser user, uint bone)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            if (info?.lastFrame != null)
            {
                return info.lastFrame.trackedBones.FirstOrDefault(b => b.boneType == bone)?.rotation.Quaternion();
            }
        }

        return null;
    }

    public (Vector3, Quaternion)? GetPoseFor(UMI3DUser user, uint bone)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            if (info?.lastFrame != null)
            {
                ControllerDto res = info.lastFrame.trackedBones.FirstOrDefault(b => b.boneType == bone);
                if (res != null)
                    return (res.position.Struct(), res.rotation.Quaternion());
            }
        }

        return null;
    }

    public Vector3? GetPositionFor(UMI3DUser user)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            return info.position;
        }

        return null;
    }

    public Quaternion? GetRotationFor(UMI3DUser user)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            return info.rotation;
        }

        return null;
    }

    public (Vector3, Quaternion)? GetPoseFor(UMI3DUser user)
    {
        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];

            return (info.position, info.rotation);
        }

        return null;
    }

    /// <summary>
    /// Return the bone transform, but corrected for hands to be centered.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    public Transform GetBoneTransform(UMI3DUser user, uint boneType)
    {
        if (user == null)
            return null;

        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];
            if (boneType == BoneType.LeftHand && info.leftHand.HasValue)
            {
                return info.leftHand.Value.nodeTransform;
            }
            else if (boneType == BoneType.RightHand && info.rightHand.HasValue)
            {
                return info.rightHand.Value.nodeTransform;
            }
            else if (info.bones.ContainsKey(boneType) && info.bones[boneType].HasValue)
            {
                return info.bones[boneType].Value.nodeTransform;
                // Might need a case for the viewpoint
            }
        }

        return null;
    }

    /// <summary>
    /// Return the bone transform with no correction.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    public Transform GetRealBoneTransform(UMI3DUser user, uint boneType)
    {
        if (user == null)
            return null;

        if (this.HandledSkeletons.ContainsKey(user))
        {
            HandledInfos info = this.HandledSkeletons[user];

            if (boneType == BoneType.Viewpoint)
            {
                return info.viewportSkeleton.TrackedSubskeleton.TrackedBones[boneType].transform;
            }

            if (info.bones.ContainsKey(boneType) && info.bones[boneType].HasValue)
            {
                return info.bones[boneType].Value.nodeTransform;
            }
            // Might need a case for the viewpoint
        }

        return null;
    }

    protected override void _Destroy()
    {
        this.destroyed = true;
        base._Destroy();
    }

    #endregion User Skeleton Tracking
}