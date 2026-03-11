using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Dreamtime.Pose;
using Gfi.Utils.Json;
using inetum.unityUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using umi3d.common.userCapture;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.binding;
using UnityEngine;

[AssetPath("Components/Misc.")]
[ComponentLabel("Avatar Sitting")]
public class ComponentAvatarSitting : AbstractComponent, IMultiEditable
{
    #region Fields

    private UMI3DNode node;
    private UMI3DInteractable interactable;
    private Vector3 posOffset;
    private Quaternion rotOffset;
    private MultiBinding sitBinding;

    private bool hasUserSitted;
    private UMI3DUser sittedUser;
    private UMI3DModel userAvatar;
    private Transform SittedModel;
    private Transform SittedModelRoot;
    private UMI3DModel avatarCopy;

    private static List<ulong> sittedUsers = new List<ulong>();

    public static UMI3DUserEvent onAvatarSeated = new UMI3DUserEvent();
    public static UMI3DUserEvent onAvatarUp = new UMI3DUserEvent();

    #endregion Fields

    #region Dependencies

    private IBindingService umi3dBindingService;
    private IAvatarManager avatarManager;

    #endregion Dependencies

    #region Component

    /// <summary>
    /// Ask for an instance of the ComponentHandPoseAnimator
    /// </summary>
    /// <returns>Returns a new ComponentHandPoseAnimator</returns>
    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentPoseSelector();
    }

    /// <summary>
    /// Ask for the list of dependencies of the ComponantHandPoseAnimator
    /// </summary>
    /// <returns>Returns a list of dependencies</returns>
    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    /// <summary>
    /// Check if the component is compatible with an other components
    /// </summary>
    /// <param name="otherComponent"></param>
    /// <returns></returns>
    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    #endregion Component

    #region Lifecycle

    public override void OnValueChange() { }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (SittedModel != null)
        {
            GameObject.Destroy(SittedModel.gameObject);
        }

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        AbstractAsset asset = collection as AbstractAsset;
        GameObject gameObject = asset.gameObject;

        node = gameObject.GetComponent<UMI3DNode>();

        asset.DeclareInteraction(this, true, out _);
        interactable = gameObject.GetComponent<UMI3DInteractable>();
        UMI3DEvent sitEvent = gameObject.GetOrAddComponent<UMI3DEvent>();
        interactable.Interactions.Add(sitEvent);
        sitEvent.onTrigger.AddListener(c => SittingBehavior(c));

        SittedModel = GameObject.Instantiate(IntraverseSittingManager.Instance.SittedModelPrefab, (this.collection as AbstractAsset).transform).transform;
        SittedModel.transform.localScale = new Vector3(1f / SittedModel.transform.parent.localScale.x, 1f / SittedModel.transform.parent.localScale.y, 1f / SittedModel.transform.parent.localScale.z);
        SittedModel.transform.localRotation = rotOffset;
        SittedModelRoot = SittedModel.GetChild(0).Find("mixamorig:Hips");

        foreach (UMI3DNode node in SittedModel.GetComponentsInChildren<UMI3DNode>())
        {
            node.Register();
        }
    }

    private void SittingBehavior(AbstractInteraction.InteractionEventContent contentEvent)
    {
        if (!hasUserSitted && !sittedUsers.Contains(contentEvent.user.Id()))
        {
            CopyAvatarModel(contentEvent);
        }
        else if (hasUserSitted && sittedUser == contentEvent.user)
        {
            DeleteAvatar(contentEvent);
        }
    }

    private void CopyAvatarModel(AbstractInteraction.InteractionEventContent contentEvent)
    {
        if (!hasUserSitted)
        {
            hasUserSitted = true;
            sittedUsers.Add(contentEvent.user.Id());
            onAvatarSeated?.Invoke(contentEvent.user);

            List<Operation> ops = new List<Operation>();
            Transaction t = new Transaction() { reliable = true };

            sittedUser = contentEvent.user;
            UMI3DScene avatarScene = AvatarTrackingManager.Instance.AvatarScene;

            userAvatar = avatarScene.transform.GetComponentsInChildren<UMI3DModel>().First(m => m.name.Contains($"AvatarModel_User-{sittedUser.Id()}"));

            avatarCopy = new GameObject().GetOrAddComponent<UMI3DModel>();
            avatarCopy.name = userAvatar.name + "_Copy";
            avatarCopy.objectModel.SetValue(userAvatar.objectModel.GetValue());
            avatarCopy.objectScale.SetValue(userAvatar.transform.localScale);
            avatarCopy.Register();

            ops.Add(userAvatar.objectActive.SetValue(false));

            TeleportRequest tpRequest = new TeleportRequest(SittedModel.position, SittedModel.rotation)
            {
                users = new HashSet<UMI3DUser>() { sittedUser }
            };
            ops.Add(tpRequest);

            ops.Add(avatarCopy.GetLoadEntity());

            t.AddIfNotNull(ops);

            // add binding
            sitBinding = new MultiBinding(avatarCopy.Id());

            foreach (UMI3DNode node in SittedModelRoot.GetComponentsInChildren<UMI3DNode>())
            {
                if (node.name.Contains("Head"))
                    sitBinding.bindings.Add(new RigBoneBinding(avatarCopy.Id(), node.name.Replace("mixamorig:", ""), sittedUser.Id(), BoneType.Head) { syncRotation = true });
                else
                    sitBinding.bindings.Add(new RigNodeBinding(avatarCopy.Id(), node.name.Replace("mixamorig:", ""), node.Id()) { syncRotation = true });
            }

            sitBinding.bindings.First(b => (b as RigNodeBinding).rigName.Contains("Hips")).syncPosition = true;

            umi3dBindingService = BindingManager.Instance;

            t.AddIfNotNull(umi3dBindingService.AddBinding(sitBinding));

            // send transaction
            t.Dispatch();
        }
    }


    private void DeleteAvatar(AbstractInteraction.InteractionEventContent contentEvent)
    {
        if (hasUserSitted)
        {
            List<Operation> ops = new List<Operation>();
            Transaction t = new Transaction() { reliable = true };

            // remove binding
            t.AddIfNotNull(umi3dBindingService.RemoveBinding(sitBinding));

            // delete model
            ops.Add(avatarCopy.GetDeleteEntity());
            GameObject.Destroy(avatarCopy.gameObject);

            // enable user avatar
            ops.Add(userAvatar.objectActive.SetValue(true));

            // send transaction
            t.AddIfNotNull(ops);
            t.Dispatch();

            userAvatar = null;
            avatarCopy = null;
            sittedUser = null;
            sittedUsers.Remove(contentEvent.user.Id());
            onAvatarUp?.Invoke(contentEvent.user);
            hasUserSitted = false;
        }
    }

    #endregion Lifecycle

    #region Messaging

    /// <summary>
    /// Get all the need information about the state of the HandposeAnimator
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        var information = new AvatarSittingComponentMessage.InformationMessage
        {
            PosOffset = posOffset,
            RotOffset = rotOffset.eulerAngles
        };

        return information;
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is AvatarSittingComponentMessage avatarSittingMessage)
        {
            switch (avatarSittingMessage)
            {
                case AvatarSittingComponentMessage.InformationMessage InformationAvatarSittingMessage:
                    SetSittingPosOffset(InformationAvatarSittingMessage.PosOffset);
                    SetSittingRotOffset(InformationAvatarSittingMessage.RotOffset);
                    break;

                case AvatarSittingComponentMessage.SetSittingPosOffsetMessage PosOffsetAvatarSittingMessage:
                    SetSittingPosOffset(PosOffsetAvatarSittingMessage.PosOffset);
                    break;

                case AvatarSittingComponentMessage.SetSittingRotOffsetMessage RotOffsetAvatarSittingMessage:
                    SetSittingRotOffset(RotOffsetAvatarSittingMessage.RotOffset);
                    break;

                default:
                    DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(message, this), false);
                    break;
            }
        }
    }

    private void SetSittingPosOffset(SerializableVector3 posOffsetData)
    {
        posOffset = posOffsetData;
        SittedModel.transform.localPosition = posOffset;
        SittedModel.GetComponent<UMI3DNode>().objectPosition.SetValue(posOffset);

        SetValueAndNotifyIfChanged(ref this.posOffset, posOffsetData);
    }

    private void SetSittingRotOffset(SerializableVector3 rotOffsetData)
    {
        rotOffset = Quaternion.Euler(rotOffsetData);
        SittedModel.transform.localRotation = rotOffset;
        SittedModel.GetComponent<UMI3DNode>().objectRotation.SetValue(rotOffset);

        SetValueAndNotifyIfChanged(ref this.rotOffset, Quaternion.Euler(rotOffsetData));
    }

    #endregion Messaging
}
