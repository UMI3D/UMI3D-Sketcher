using DigitalTwinMaker;
using Dreamtime.AvatarManagement;
using Dreamtime.Tracking;
using inetum.unityUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using umi3d.cdk;
using umi3d.common;
using umi3d.common.collaboration.dto.signaling;
using umi3d.common.interaction;
using umi3d.common.userCapture;
using umi3d.common.userCapture.animation;
using umi3d.common.userCapture.description;
using umi3d.common.userCapture.tracking;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.collaboration;
using umi3d.edk.collaboration.emotes;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.animation;
using umi3d.edk.userCapture.binding;
using umi3d.edk.userCapture.tracking;
using UnityEngine;
using UnityEngine.UI;
using UMI3DAbstractAnimation = umi3d.edk.UMI3DAbstractAnimation;
using UMI3DAnimatorAnimation = umi3d.edk.UMI3DAnimatorAnimation;

/// <summary>
/// Manage a new user join and bind them a new avatar.
/// </summary>
[RequireComponent(typeof(AvatarForm))]
[RequireComponent(typeof(StringEnumParameter))]
[RequireComponent(typeof(ResourcesToSave))]
public class AvatarManager : SingleBehaviour<AvatarManager>, IAvatarManager
{
    #region Parameters

    [Header("Default Settings")]
    [SerializeField, EditorReadOnly]
    private UMI3DScene avatarScene;

    public UMI3DScene AvatarScene => avatarScene;

    [SerializeField, EditorReadOnly]
    private UMI3DSkeletonHierarchyDefinition skeletonHierarchy;

    /// <summary>
    /// Template for viewport skeleton.
    /// </summary>
    [SerializeField, EditorReadOnly]
    private GameObject ViewportTrackedSkeleton;

    [SerializeField, EditorReadOnly]
    private bool avatarPreview;

    //[SerializeField, EditorReadOnly]
    private AvatarForm form;

    //[SerializeField, EditorReadOnly]
    private ResourcesToSave resourcesToSave;

    [Header("Bindings")]
    [SerializeField, EditorReadOnly]
    public bool bindRig;

    [SerializeField, EditorReadOnly]
    private List<Avatar> avatarChoice;

    public IReadOnlyList<Avatar> AvatarChoices => avatarChoice;

    //[SerializeField, EditorReadOnly]
    private StringEnumParameter enumParameter;

    [System.Serializable]
    public class Bind
    {
        [ConstEnum(typeof(BoneType), typeof(uint))]
        public uint boneType;

        public string rigName;
        public Vector3 positionOffset;
        public Vector3 rotationOffset;
    }

    [Serializable]
    public class SubskeletonDescription
    {
        [SerializeField, EditorReadOnly]
        public UMI3DResource animatedSubkeletonBundleResource;

        [SerializeField, EditorReadOnly]
        public List<string> animatorStateNames;
    }

    [Serializable]
    public class EmotesSubskeletonDescription : SubskeletonDescription
    {
        [SerializeField, EditorReadOnly]
        public UMI3DEmotesConfig emoteConfig;
    }

    [Header("Movement animation")]
    [SerializeField, EditorReadOnly]
    public bool sendWalkingAnimator;

    [Header("Emotes")]
    [SerializeField, EditorReadOnly]
    public bool sendEmotes;

    [Header("Name Tag")]
    [SerializeField, EditorReadOnly]
    public bool displayTag;

    [SerializeField, EditorReadOnly]
    private GameObject nameTag;

    [SerializeField, EditorReadOnly]
    private Vector3 tagPositionOffset;

    [SerializeField, EditorReadOnly]
    private Vector3 tagRotationOffset;

    #endregion Parameters

    public class HandledInfos
    {
        public UMI3DUser user;
        public bool handled = false;
        public UMI3DNode userNode;
        public UMI3DModel avatar;
        public UMI3DNode tag;
        public Transform model;
        public UMI3DSkeletonAnimationNode emotesSkeletonNode;
        public UMI3DSkeletonAnimationNode walkingSkeletonNode;
        public AvatarManagerForm form;
        public Quaternion modelStartingLocalRotation;

        public AvatarInstance avatarInstance;
    }

    public AvatarInstance GetAvatarInstance(UMI3DUser user) => HandledAvatars.TryGetValue(user, out var info) ? info?.avatarInstance : null;

    public IReadOnlyDictionary<UMI3DUser, HandledInfos> HandledAvatars => handledAvatars;
    public readonly Dictionary<UMI3DUser, HandledInfos> handledAvatars = new Dictionary<UMI3DUser, HandledInfos>();

    #region Dependencies

    private IBindingService bindingHelperServer;
    private IViewportTrackingManager trackingManager;
    private IUMI3DCollaborationServer umi3dServer;

    #endregion Dependencies

    #region LifeCycle

    private void OnEnable()
    {
        this.form = this.GetComponent<AvatarForm>();
        this.enumParameter = this.GetComponent<StringEnumParameter>();
        this.resourcesToSave = this.GetComponent<ResourcesToSave>();
    }

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        if (!AvatarTrackingManager.Exists)
        {
            trackingManager = new AvatarTrackingManager(avatarScene, new UMI3DSkeletonHierarchy(skeletonHierarchy), ViewportTrackedSkeleton);
        }

        bindingHelperServer = BindingManager.Instance;
        PlayAPI.onUMI3DStopped.AddListener(() => BindingManager.Instance.bindings.SetValue(new()));

        umi3dServer = UMI3DCollaborationServer.Instance;
        umi3dServer.OnUserCreated.AddListener(RegisterNewUser);
        umi3dServer.OnUserActive.AddListener(Handle);
        AvatarTrackingManager.Subscribe(this);

        enumParameter.options = avatarChoice.Where(a => a.available).Select(a => a.Name).ToList();
        enumParameter.value = enumParameter.options.First();

        if (resourcesToSave == null)
        {
            resourcesToSave = GetComponent<ResourcesToSave>();

            if (resourcesToSave == null)
                Debug.LogError("Resources To Save null on AvatarManager.");
        }

        if (resourcesToSave != null)
        {
            List<string> lst = new List<string>();

            foreach (var avatar in avatarChoice)
            {
                foreach (var variant in avatar.avatar.variants)
                    if (variant.isLocalFile)
                        lst.Add(variant.path);
                if (sendWalkingAnimator)
                    foreach (var variant in avatar.movementSubskeletonData.animatedSubkeletonBundleResource.variants)
                        if (variant.isLocalFile)
                            lst.Add(variant.path);
                if (sendEmotes)
                    foreach (var variant in avatar.emotesSubskeletonData.animatedSubkeletonBundleResource.variants)
                        if (variant.isLocalFile)
                            lst.Add(variant.path);
            }

            resourcesToSave.SetupResourcesToSave(lst);
        }

        TwinPlayer.Instance.SetAvatarManager(this);
    }

    #endregion LifeCycle

    #region Public Methods

    private bool isActive = true;

    public void SetActive(bool active)
    {
        if (isActive && !active)
        {
            Deactivate();
        }
        else if (!isActive && active)
        {
            Activate();
        }
    }

    public void Activate()
    {
        if (isActive)
            return;

        isActive = true;

        umi3dServer.OnUserCreated.AddListener(RegisterNewUser);
        umi3dServer.OnUserActive.AddListener(Handle);
        AvatarTrackingManager.Subscribe(this);
        resourcesToSave?.Activate();

        form.SetForm();
    }

    public void Deactivate()
    {
        if (!isActive)
            return;

        isActive = false;

        umi3dServer.OnUserCreated.RemoveListener(RegisterNewUser);
        umi3dServer.OnUserActive.RemoveListener(Handle);
        AvatarTrackingManager.UnSubscribe(this);
        resourcesToSave?.Deactivate();
    }

    public static void ReceiveAvatarForm(UserConnectionAnswerDto formDto)
    {
        UMI3DUser user = UMI3DEnvironment.GetEntityInstance<UMI3DUser>(formDto.id);
        if (Instance.handledAvatars.ContainsKey(user))
            Instance.handledAvatars[user].form = new AvatarManagerForm(formDto);
    }

    #endregion Public Methods

    #region Handling

    /// <summary>
    /// Create a new user infos.
    /// </summary>
    /// <param name="user"></param>
    private void RegisterNewUser(UMI3DUser user)
    {
        if (user is not UMI3DCollaborationUser trackedUser)
            return;

        if (!HandledAvatars.ContainsKey(user))
        {
            handledAvatars[user] = new HandledInfos() { user = user };
        }
    }

    public void Handle(UMI3DUser user)
    {
        if (user is not UMI3DCollaborationUser trackedUser)
            return;

        if (!HandledAvatars.ContainsKey(user))
        {
            handledAvatars.Add(user, new());
            HandledAvatars[user].handled = true;
            SendAvatar(trackedUser);
        }
        else if (!HandledAvatars[user].handled)
        {
            HandledAvatars[user].handled = true;
            SendAvatar(trackedUser);
        }
    }

    public void UnHandle(Transaction t, UMI3DUser user)
    {
        if (HandledAvatars.ContainsKey(user))
        {
            // walking animation
            if (sendWalkingAnimator)
            {
                t.AddIfNotNull(HandledAvatars[user]?.walkingSkeletonNode?.GetDeleteAnimations());
                t.AddIfNotNull(HandledAvatars[user]?.walkingSkeletonNode?.GetDeleteEntity());
                UnityEngine.Object.Destroy(HandledAvatars[user]?.walkingSkeletonNode?.gameObject);
            }

            if (sendEmotes)
            {
                // emotes
                t.AddIfNotNull(HandledAvatars[user].emotesSkeletonNode.GetDeleteAnimations());
                t.AddIfNotNull(HandledAvatars[user].emotesSkeletonNode.GetDeleteEntity());
                UnityEngine.Object.Destroy(HandledAvatars[user].emotesSkeletonNode.gameObject);
            }

            // bindings
            t.AddIfNotNull(bindingHelperServer.RemoveAllBindings(HandledAvatars[user].avatar.Id()));
            if (displayTag)
            {
                t.AddIfNotNull(bindingHelperServer.RemoveAllBindings(HandledAvatars[user].tag.Id()));
            }

            // avatar model
            t.AddIfNotNull(HandledAvatars[user].avatar.GetDeleteEntity());

            t.AddIfNotNull(HandledAvatars[user].userNode.GetDeleteEntity());

            UnityEngine.Object.Destroy(HandledAvatars[user].userNode.gameObject);

            handledAvatars.Remove(user);
        }
    }

    #endregion Handling

    /// <summary>
    /// Load model and bind it. Send all the required transaction to the user.
    /// </summary>
    /// <param name="user"></param>
    private void SendAvatar(UMI3DUser user)
    {
        var collabUser = user as UMI3DCollaborationUser;

        Transaction t = new() { reliable = true };

        var _avatar = ChooseAvatarTemplate(collabUser);

        UMI3DNode userNode = new GameObject($"User-{user.Id()}").AddComponent<UMI3DNode>();

        userNode.transform.SetParent(trackingManager.AvatarScene.transform);

        HandledAvatars[user].userNode = userNode;

        t.AddIfNotNull(userNode.GetLoadEntity());
        t.AddIfNotNull(SendAvatarModel(collabUser, out UMI3DModel avatarModel));
        AvatarInstance avatarInstance = new(user, _avatar, avatarModel);
        HandledAvatars[user].avatarInstance = avatarInstance;
        t.AddIfNotNull(avatarInstance.Hide());

        if (sendWalkingAnimator)
        {
            foreach (var avatar in HandledAvatars.Where(x => x.Key != user))
            {
                if (avatar.Value.walkingSkeletonNode != null)
                    t.AddIfNotNull(avatar.Value.walkingSkeletonNode.GetLoadAnimations(user));
            }
            if ((_avatar?.movementSubskeletonData?.animatedSubkeletonBundleResource?.variants?.Count ?? 0) != 0)
                t.AddIfNotNull(SendWalkingAnimations(collabUser, userNode, _avatar.movementSubskeletonData));
        }

        if (sendEmotes)
        {
            foreach (var avatar in HandledAvatars.Where(x => x.Key != user))
            {
                if (avatar.Value.emotesSkeletonNode != null)
                    t.AddIfNotNull(avatar.Value.emotesSkeletonNode.GetLoadAnimations(user));
            }
            if ((_avatar?.emotesSubskeletonData?.animatedSubkeletonBundleResource?.variants?.Count ?? 0) != 0)
                t.AddIfNotNull(SendEmotes(collabUser, userNode, _avatar.emotesSubskeletonData));
        }

        umi3dServer.DispatchTransaction(t);

        Handled?.Invoke(avatarInstance);

        WaitAvatarReady(avatarInstance, DisplayAvatarWhenReady);

        void DisplayAvatarWhenReady()
        {
            Transaction t = new() { reliable = true };
            t.AddIfNotNull(BindAvatar(collabUser, avatarInstance));
            t.AddIfNotNull(avatarInstance.Display());
            umi3dServer.DispatchTransaction(t);
        };
    }

    /// <inheritdoc/>
    public event Action<AvatarInstance> Handled;

    /// <inheritdoc/>
    public event System.Action<AvatarInstance> AvatarReady;

    /// <summary>
    /// Wait for an avatar to be considered as ready before calling a callback.
    /// </summary>
    /// <param name="avatarInstance"></param>
    /// <param name="callcack"></param>
    private void WaitAvatarReady(AvatarInstance avatarInstance, System.Action callcack)
    {
        int counter = 0;

        UMI3DTrackingManager.Instance.AvatarFrameReceived += CheckWhenAvatarReady;

        void CheckWhenAvatarReady(UserTrackingFrameDto frame, ulong period)
        {
            if (frame == null)
                return;

            if (frame.userId != avatarInstance.user.Id())
                return;

            if (frame.trackedBones.Count == 0)
                return;

            counter++;

            if (counter < 20) // wait to have enough frames for the animated subskeleton to launch itself
                return;

            callcack?.Invoke();
            AvatarReady?.Invoke(avatarInstance);

            UMI3DTrackingManager.Instance.AvatarFrameReceived -= CheckWhenAvatarReady;
        };
    }

    /// <summary>
    /// Send the avatar model for a user.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="avatarModel"></param>
    /// <returns></returns>
    private Operation SendAvatarModel(UMI3DCollaborationUser user, out UMI3DModel avatarModel)
    {
        var avatar = ChooseAvatarTemplate(user);
        GameObject avatarModelnode = new($"AvatarModel_User-{user.Id()}");

        avatarModelnode.transform.SetParent(HandledAvatars[user].userNode.transform);
        //avatarModelnode.transform.localScale = Vector3.one.Unscaled(t.lossyScale);

        avatarModel = avatarModelnode.AddComponent<UMI3DModel>();
        avatarModel.objectModel.SetValue(avatar.avatar);
        avatarModel.objectScale.SetValue((user.userSize.GetValue(user).Struct()) / 1.85f);
        avatarModel.objectPosition.SetValue(new Vector3(0, -10_000, 0));
        avatarModel.objectRotation.SetValue(Quaternion.identity);
        avatarModel.updateSkinnedMeshRendererWhenOffscreen = true;

        HandledAvatars[user].avatar = avatarModel;

        Load(avatarModel.transform,
            (g) =>
            {
                HandledAvatars[user].model = g.transform;
                //Transform t = HandledAvatars[user].model;
                //TODO display movement base on tracking frame. import usercapture ?
                //StartCoroutine(Binding(avatarModel,tag, avatarnode, user, avatar));

                if (avatarPreview)
                {
                    trackingManager.BindViewportAvatar(user, HandledAvatars[user].avatar, avatar, HandledAvatars[user].tag);
                }
            },
            avatar);

        return avatarModel.GetLoadEntity();
    }

    /// <summary>
    /// Bind an avatar model to a user.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="avatarModel"></param>
    /// <returns></returns>
    private List<Operation> BindAvatar(UMI3DTrackedUser user, AvatarInstance avatarInstance)
    {
        List<Operation> ops = new();

        if (!bindRig)
            return ops;

        var avatar = ChooseAvatarTemplate(user);

        // -- Bind avatar for other users
        var bindingsForOthers = avatar.binds.Select(bind =>
                new RigBoneBinding(avatarInstance.model.Id(), bind.rigName, user.Id(), bind.boneType)
                {
                    syncPosition = true,
                    offsetPosition = bind.positionOffset,
                    syncRotation = true,
                    offsetRotation = Quaternion.Euler(bind.rotationOffset),
                    resetWhenRemoved = true
                }).Cast<AbstractSingleBinding>().ToList();

        if (user.HasHeadMountedDisplay) // hand scaling for hand tracking
        {
            bindingsForOthers.Add(new RigBoneBinding(avatarInstance.model.Id(), "mixamorig:LeftHand", user.Id(), BoneType.LeftHand)
            {
                syncScale = true,
                offsetScale = Vector3.one,
                bindToController = true,
                resetWhenRemoved = true
            });
            bindingsForOthers.Add(new RigBoneBinding(avatarInstance.model.Id(), "mixamorig:RightHand", user.Id(), BoneType.RightHand)
            {
                syncScale = true,
                offsetScale = Vector3.one,
                bindToController = true,
                resetWhenRemoved = true
            });
        }

        MultiBinding multiBindingForOthers = new(avatarInstance.model.Id())
        {
            partialFit = false,
            priority = 100,
            bindings = bindingsForOthers,
            resetWhenRemoved = true
        };

        var op = BindingManager.Instance.AddBinding(multiBindingForOthers); //set value as synchronized one

        // -- Bind for self using local display mode

        // prepare
        foreach (var item in op)
        {
            item.users.Remove(user);
        }

        ops.AddRange(op);

        BindingManager.Instance.RemoveBinding(multiBindingForOthers, new UMI3DUser[1] { user });

        // set local binding

        AbstractAvatarLocalDisplayMode displayMode = (user.HasHeadMountedDisplay) ? new UpperBodyNoHeadAvatarDisplayMode() : new FullBodyNoHeadAvatarDisplayMode();
        ops.AddRange(displayMode.Enable(avatarInstance));
        avatarInstance.displayMode = displayMode;

        // -- tag management
        var tag = HandledAvatars[user].tag = (displayTag) ? GenerateNameTag(user as UMI3DCollaborationUser) : null;

        if (tag)
        {
            foreach (var entity in tag.GetComponentsInChildren<UMI3DLoadableEntity>())
            {
                LoadEntity top = entity.GetLoadEntity();
                //top.users.Remove(user);
                if (top != null)
                    ops.Add(top);
            }
            ops.Add(tag.objectActive.SetValue(user, false));

            var tagBinding = new BoneBinding(HandledAvatars[user].tag.Id(), user.Id(), BoneType.Head)
            {
                syncPosition = true,
                offsetPosition = avatar.TagBindOffset,
            };

            ops.AddRange(bindingHelperServer.AddBinding(tagBinding));
        }
        

        return ops;
    }

    #region Utilitary

    private Avatar ChooseAvatarTemplate(UMI3DUser user)
    {
        if (HandledAvatars.ContainsKey(user))
        {
            string AvatarType = HandledAvatars[user].form.avatarType;

            var avatar = avatarChoice.Find(a => a.Name == AvatarType);
            return avatar ?? avatarChoice.First();
        }
        return avatarChoice.First();
    }

    private UMI3DNode GenerateNameTag(UMI3DCollaborationUser user)
    {
        if (HandledAvatars.ContainsKey(user))
        {
            string UserName = HandledAvatars[user].form.name;

            var tag = Instantiate(nameTag, HandledAvatars[user].avatar.transform);
            tag.transform.position = Vector3.zero;
            tag.GetComponentInChildren<Text>().text = UserName;
            return tag.GetComponent<UMI3DNode>();
        }
        return null;
    }

    private async void Load(Transform transform, Action<GameObject> callback, Avatar avatar)
    {
        try
        {
            FileDto fileToLoad = UMI3DEnvironmentLoader.AbstractParameters.ChooseVariant(avatar.avatar.variants.Select(
                v =>
                {
                    var dto = v.ToDto();
                    if (v.isLocalFile)
                        dto.url = inetum.unityUtils.Path.Combine(Application.dataPath, UMI3DServer.dataPath, v.path);
                    return dto;
                }
                ).ToList());

            string url = fileToLoad.url;
            string ext = fileToLoad.extension;
            string authorization = fileToLoad.authorization;

            IResourcesLoader loader = UMI3DEnvironmentLoader.AbstractParameters.SelectLoader(ext);
            if (loader != null)
            {
                var o = await UMI3DResourcesManager.LoadFile(UMI3DGlobalID.EnvironmentId, fileToLoad, loader);
                var _obj = o as GameObject;

                if (_obj == null) return;

                var obj = Instantiate<GameObject>(_obj, transform);

                callback?.Invoke(obj);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    /// <summary>
    /// Send walinkg animations to a user.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="avatarNode"></param>
    /// <param name="walkingSubskeleton"></param>
    /// <returns></returns>
    private List<Operation> SendWalkingAnimations(UMI3DCollaborationUser user, UMI3DNode avatarNode, SubskeletonDescription walkingSubskeleton)
    {
        List<Operation> ops = new();

        // Create skeleton node for animations
        GameObject subskeletonNodeGo = new("Movement animation subskeleton");
        subskeletonNodeGo.transform.SetParent(avatarNode.transform);
        subskeletonNodeGo.transform.localPosition = Vector3.zero;
        subskeletonNodeGo.transform.localRotation = Quaternion.identity;

        UMI3DSkeletonAnimationNode skeletonNode = subskeletonNodeGo.AddComponent<UMI3DSkeletonAnimationNode>();

        skeletonNode.objectModel.SetValue(walkingSubskeleton.animatedSubkeletonBundleResource);
        skeletonNode.userId = user.Id();
        skeletonNode.priority = -10;
        skeletonNode.animationStates = walkingSubskeleton.animatorStateNames;
        skeletonNode.isInterpolable = false;
        skeletonNode.animatorSelfTrackedParameters = new SkeletonAnimationParameter[] {
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.SPEED_Z.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.SPEED_Z,
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.SPEED_X.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.SPEED_X,
                ranges = new List<SkeletonAnimationParameter.Range>()
                {
                    new () { startBound = -0.2f,   endBound = 0.2f,      result = 0f},
                }
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.SPEED_X_Z.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.SPEED_X_Z,
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.JUMP.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.JUMP,
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.CROUCH.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.CROUCH,
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.SPEED_Y.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.SPEED_Y,
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.SPEED_ABS_Y.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.SPEED_ABS_Y,
            },
            new()
            {
                parameterName = SkeletonAnimatorParameterKeys.GROUNDED.ToString(),
                parameterKey = (uint)SkeletonAnimatorParameterKeys.GROUNDED,
            },
        };

        // Create Animator animations
        skeletonNode.GenerateAnimations(areLooping: true);
        HandledAvatars[user].walkingSkeletonNode = skeletonNode;

        HashSet<UMI3DUser> targetUsers = !user.HasHeadMountedDisplay ? null : UMI3DCollaborationServer.Instance.Users().Except(new UMI3DUser[1] { user })?.ToHashSet();
        ops.AddRange(skeletonNode.GetLoadAnimations(targetUsers));
        ops.Add(skeletonNode.GetLoadEntity(targetUsers));

        return ops;
    }

    private List<Operation> SendEmotes(UMI3DCollaborationUser user, UMI3DNode avatarNode, EmotesSubskeletonDescription emoteSubskeleton)
    {
        List<Operation> ops = new();

        // Create skeleton node for animations
        GameObject subskeletonGo = new("Emote animation subskeleton");
        subskeletonGo.transform.SetParent(avatarNode.transform);
        subskeletonGo.transform.localPosition = Vector3.zero;
        subskeletonGo.transform.localRotation = Quaternion.identity;

        UMI3DSkeletonAnimationNode skeletonNode = subskeletonGo.AddComponent<UMI3DSkeletonAnimationNode>();

        var usedAnimationState = emoteSubskeleton.animatorStateNames.Take(emoteSubskeleton.emoteConfig.IncludedEmotes.Count).ToList();

        // Create skeleton node as a UMI3D component
        skeletonNode.objectModel.SetValue(emoteSubskeleton.animatedSubkeletonBundleResource);
        skeletonNode.userId = user.Id();
        skeletonNode.priority = 100;
        skeletonNode.animationStates = usedAnimationState;

        // Create animations
        ops.AddRange(skeletonNode.GenerateAnimations(stateNames: usedAnimationState, arePlaying: false));

        HandledAvatars[user].emotesSkeletonNode = skeletonNode;
        ops.Add(skeletonNode.GetLoadEntity());

        // Associate animation with emotes
        EmoteDispatcher.Instance.EmotesConfigs[user.Id()] = emoteSubskeleton.emoteConfig;

        int indexAnim = 0;
        foreach (var emote in emoteSubskeleton.emoteConfig.IncludedEmotes)
        {
            UMI3DAbstractAnimation animation = UMI3DEnvironment.Instance._GetEntityInstance<UMI3DAbstractAnimation>(skeletonNode.relatedAnimationIds[indexAnim++]);

            if (string.IsNullOrEmpty(emote.label) && animation is UMI3DAnimatorAnimation animatorAnimation)
                emote.label = animatorAnimation.objectStateName.GetValue();

            emote.AnimationId.SetValue(user, animation.Id());
            emote.Available.SetValue(user, emoteSubskeleton.emoteConfig.allAvailableAtStartByDefault || emote.availableAtStart);

            ops.Add(animation.GetLoadEntity());
        }

        ops.Add(emoteSubskeleton.emoteConfig.GetLoadEntity(new() { user }));

        return ops;
    }

    public IEnumerable<Operation> ChangeLocalDisplayMode(UMI3DUser user, AvatarLocalDisplayMode displayMode)
    {
        List<Operation> ops = new List<Operation>();

        if (!HandledAvatars.TryGetValue(user, out var infos))
            return ops;

        ops.AddRange(infos.avatarInstance.displayMode?.Disable(infos.avatarInstance));

        AbstractAvatarLocalDisplayMode newDisplayMode = displayMode switch
        {
            AvatarLocalDisplayMode.FULL_BODY => new FullBodyAvatarDisplayMode(),
            AvatarLocalDisplayMode.NO_BODY => new NoBodyAvatarDisplayMode(),
            AvatarLocalDisplayMode.FULL_BODY_NO_HEAD => new FullBodyNoHeadAvatarDisplayMode(),
            AvatarLocalDisplayMode.UPPER_BODY_NO_HEAD => new UpperBodyNoHeadAvatarDisplayMode(),
            _ => new FullBodyNoHeadAvatarDisplayMode()
        };

        infos.avatarInstance.displayMode = newDisplayMode;
        ops.AddRange(infos.avatarInstance.displayMode.Enable(infos.avatarInstance));

        return ops;
    }

    #endregion Utilitary

    public struct AvatarManagerForm
    {
        public string name;
        public string avatarType;
        public UserConnectionAnswerDto dto;

        public AvatarManagerForm(UserConnectionAnswerDto userConnectionDto)
        {
            dto = userConnectionDto;

            FormAnswerDto formDto = userConnectionDto?.parameters;
            if (formDto == null || formDto.answers.Count < 2)
            {
                name = "";
                avatarType = "";
            }
            else
            {
                name = (string)(formDto.answers[0])?.parameter ?? "";
                avatarType = (string)(formDto.answers[1])?.parameter ?? "";
            }
        }
    }
}