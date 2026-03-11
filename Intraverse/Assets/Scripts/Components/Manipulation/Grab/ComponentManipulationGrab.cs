using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using Intraverse.EventModule.Common;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.binding;
using UnityEngine;
using UnityEngine.Events;
using static AbstractManipulationOperation;
using JSONObject = Gfi.Utils.Json.JSONObject;

/// <summary>
/// This component enables users to add a grab to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Grab")]
public class ComponentManipulationGrab : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    /// <summary>
    /// Release the grab when the user is close to the destination automatically or not.
    /// </summary>
    private ManipulationOperationGrabReleaseMode releaseMode = ManipulationOperationGrabReleaseMode.Action;

    /// <summary>
    /// Used wen <see cref="autoRelease"/> is equal to True to know is users succedded an operation while manipulating.
    /// </summary>
    private bool hasUserSuccedeed = false;

    /// <summary>
    /// DataEntry for transform.position.x .Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic positionX;

    /// <summary>
    /// DataEntry for transform.position.y .Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic positionY;

    /// <summary>
    /// DataEntry for transform.position.z .Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic positionZ;

    /// <summary>
    /// DataEntry for transform.rotaton.x .Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic rotationX;

    /// <summary>
    /// DataEntry for transform.rotaton.y .Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic rotationY;

    /// <summary>
    /// DataEntry for transform.rotaton.z .Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic rotationZ;

    /// <summary>
    /// Gameobject which contains a releaseTool for user without a hand tracking.
    /// </summary>
    private GameObject releaseGrabObj;

    /// <summary>
    /// Release tool.
    /// </summary>
    public UMI3DInteractable releaseTool;

    /// <summary>
    /// Binding used to grab the object.
    /// </summary>
    public BoneBinding binding;

    internal UnityEvent<UMI3DUser> unityOnGrabEvent = new(), unityOnReleaseEvent = new();

    private IntraverseEvent onGrabEvent, onReleaseEvent;

    private GameObject linked_go;

    public Transform AssetTransform => ((AbstractAsset)this.collection).transform;

    public AbstractAsset Asset => ((AbstractAsset)this.collection);

    #endregion

    #region Abstract Manipulation Component

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationGrabMessage grabMsg)
        {
            operation = new GrabOperation(message, this);
            this.operations.Add(operation.Id, operation);

            operation.OnOperationDone += OnGrabSucess;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationGrabMessage are supported for " + GetType() + " component");
        }

        return operation;
    }

    private Coroutine onHoldCoroutine = null;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnHold(AbstractInteraction.InteractionEventContent interaction)
    {
        this.user = (interaction.user as UMI3DCollaborationUser);

        if (this.user != null)
        {
            OnManipulationStart(this.user);
            this.hasUserSuccedeed = false;

            Transaction transaction = TransactionHelper.Create(true);

            (Vector3 bonePos, Quaternion boneRot) = TwinPlayer.Instance.GetControllerTransform(this.user, interaction.boneType);

            Vector3 localDistanceFromUser = Matrix4x4.TRS(bonePos, boneRot, Vector3.one).inverse.MultiplyPoint(this.Asset.transform.position);
            Quaternion rotationOffset = Quaternion.Inverse(boneRot) * this.Asset.transform.rotation;

            this.binding = new BoneBinding((this.Asset.object3D as UMI3DNode).Id(), this.user.Id(), interaction.boneType)
            {
                offsetRotation = rotationOffset,
                offsetPosition = localDistanceFromUser,
                syncPosition = true,
                syncRotation = true,
                bindToController = true
            };

            transaction.AddIfNotNull(BindingManager.Instance.AddBinding(this.binding));

            TransactionHelper.Dispatch(transaction);

            StartUpdatePositionCoroutine(interaction.user as UMI3DCollaborationUser, interaction.boneType, localDistanceFromUser, rotationOffset);

            this.unityOnGrabEvent?.Invoke(this.user);
        }
        else
        {
            Debug.LogError("Manipualtion Grab only works with UMI3DCollaborationUser");
        }
    }

    /// <summary>
    /// Starts updating grabbed object transform (only for the server).
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <param name="positionOffset"></param>
    /// <param name="rotationOffset"></param>
    public void StartUpdatePositionCoroutine(UMI3DCollaborationUser user, uint boneType, Vector3 positionOffset, Quaternion rotationOffset)
    {
        if (this.onHoldCoroutine != null)
        {
            ((AbstractAsset)this.collection).StopCoroutine(this.onHoldCoroutine);
        }

        this.onHoldCoroutine = ((AbstractAsset)this.collection).StartCoroutine(UpdatePosition(user, boneType, positionOffset, rotationOffset));
    }

    /// <summary>
    /// Updates grabbed object transform (only for the server).
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <param name="positionOffset"></param>
    /// <param name="rotationOffset"></param>
    /// <returns></returns>
    private IEnumerator UpdatePosition(UMI3DCollaborationUser user, uint boneType, Vector3 positionOffset, Quaternion rotationOffset)
    {
        (Vector3 bonePos, Quaternion boneRot) bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

        ManipulationInteractionData data = new(user, bone.bonePos, bone.boneRot, boneType);

        while (user != null)
        {
            //Update only for the server
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            this.Asset.transform.position = bone.bonePos + bone.boneRot * positionOffset;
            this.Asset.transform.rotation = bone.boneRot * rotationOffset;

            data.bonePosition = bone.bonePos;
            data.boneRotation = bone.boneRot;

            if (this.releaseMode == ManipulationOperationGrabReleaseMode.Automatic)
                OnManipulationUpdate(Time.deltaTime, true, true, data);

            yield return null;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        var user = (interaction.user as UMI3DCollaborationUser);

        this.unityOnReleaseEvent?.Invoke(user);

        if (!(this.releaseMode == ManipulationOperationGrabReleaseMode.Automatic && this.hasUserSuccedeed))
        {
            if (user != null)
            {
                Vector3 newPosition = this.Asset.transform.localPosition;
                Vector3 newRotation = this.Asset.transform.localRotation.eulerAngles;

                RemoveBinding(user);

                PlayAPI.SetRotation(this.Asset, newRotation, false);
                PlayAPI.SetPosition(this.Asset, newPosition, false);
            }

            OnManipulationUpdate(Time.deltaTime, true, false, new(interaction));

            OnManipulationEnd();
        }

        if (this.onHoldCoroutine != null)
        {
            ((AbstractAsset)this.collection).StopCoroutine(this.onHoldCoroutine);
            this.onHoldCoroutine = null;
        }
    }

    public void RemoveBinding(UMI3DCollaborationUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(BindingManager.Instance.RemoveBinding(this.binding));
        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        return null;
    }

    /// <summary>
    /// When a <see cref="GrabOperation"/> is done, sets the object in the right position, rotation and parent.
    /// </summary>
    /// <param name="op"></param>
    private void OnGrabSucess(AbstractProcessOperation op, ulong userId)
    {
        if (op is GrabOperation grabOp)
        {
            PlayAPI.Move(this.Asset, grabOp.ReferentialFrame, false, false);

            Vector3 localTargetPosition = grabOp.ReferentialFrame == null
                ? grabOp.TargetPosition
                : grabOp.ReferentialFrame.transform.InverseTransformPoint(grabOp.TargetPosition);

            Vector3 localTargetRotation = grabOp.ReferentialFrame == null
                ? grabOp.TargetRotation.eulerAngles
                : (Quaternion.Inverse(grabOp.ReferentialFrame.transform.rotation) * grabOp.TargetRotation).eulerAngles;

            this.hasUserSuccedeed = true;

            PlayAPI.SetPosition(this.Asset, localTargetPosition, false);
            PlayAPI.SetRotation(this.Asset, localTargetRotation, false);

            RemoveBinding(this.user);

            if (this.releaseMode == ManipulationOperationGrabReleaseMode.Automatic) //for users without hand tracking.
            {
                Transaction t = TransactionHelper.Create(true);
                t.AddIfNotNull(this.releaseTool.GetReleaseTool(new HashSet<UMI3DUser> { this.user }));
                TransactionHelper.Dispatch(t);
            }

            OnManipulationEnd();

            if (this.onHoldCoroutine != null)
            {
                ((AbstractAsset)this.collection).StopCoroutine(this.onHoldCoroutine);
                this.onHoldCoroutine = null;
            }
        }
        else
        {
            Debug.Log("Internal error, this component only accepts GrabOperation, not " + op.GetType() + " .");
        }
    }

    #endregion

    #region AbstractComponent Methods

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        this.interactable.Display.name = "Grab";

        this.grabEvent.Display.name = "Grab";

        Transaction transaction = TransactionHelper.Create(true);

        this.releaseGrabObj = new GameObject("ReleaseGrab");
        this.releaseGrabObj.transform.SetParent(TwinPlayer.Instance.root);
        UMI3DNode node = null;
        if (this.releaseGrabObj.GetComponent<UMI3DNode>())
        {
            node = this.releaseGrabObj.GetComponent<UMI3DNode>();
        }
        else if (this.releaseGrabObj.GetComponent<UMI3DModel>() is UMI3DNode umi_node)
        {
            node = umi_node;
        }
        else
        {
            node = this.releaseGrabObj.AddComponent<UMI3DNode>();
        }

        this.releaseTool = this.releaseGrabObj.AddComponent<UMI3DInteractable>();
        transaction.AddIfNotNull(node.GetLoadEntity());
        this.releaseTool.objectNodeId.SetValue(node);

        UMI3DEvent releaseEvent = this.releaseGrabObj.AddComponent<UMI3DEvent>();
        releaseEvent.Hold = false;
        releaseEvent.Display.name = "Release";
        releaseEvent.onTrigger.AddListener((i) =>
        {
            Transaction t = TransactionHelper.Create(true);
            t.AddIfNotNull(this.releaseTool.GetReleaseTool(new HashSet<UMI3DUser> { this.user }));
            TransactionHelper.Dispatch(t);
            OnRelease(i);
        });

        this.releaseTool.objectInteractions.Add(releaseEvent);
        transaction.AddIfNotNull(this.releaseTool.GetLoadEntity());

        TransactionHelper.Dispatch(transaction);

#if UNITY_REFERENCES
        IInternalEventController eventController = EventModuleController.Controller as IInternalEventController;
        this.onGrabEvent = eventController.GetOrCreateEvent("Grab-OnGrab-", this.unityOnGrabEvent, 0, "User");
        this.onReleaseEvent = eventController.GetOrCreateEvent("Grab-OnRelease-", this.unityOnReleaseEvent, 0, "User");
#endif
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    [Obsolete]
    public override void OnValueChange()
    {   //If users are manipulating, transactions do not need to be reliable (expect for the last frame of the interaction).
        Transaction transaction = TransactionHelper.Create(!this.IsUserManipulating);
        transaction.AddIfNotNull(GetOnValueChangedUMI3DOperations());
        TransactionHelper.Dispatch(transaction);

        if (this.positionX != null)
            this.positionX.Value = new JSONObject(this.Asset.transform.position.x);
        if (this.positionY != null)
            this.positionY.Value = new JSONObject(this.Asset.transform.position.y);
        if (this.positionZ != null)
            this.positionZ.Value = new JSONObject(this.Asset.transform.position.z);
        if (this.rotationX != null)
            this.rotationX.Value = new JSONObject(this.Asset.transform.rotation.eulerAngles.x);
        if (this.rotationY != null)
            this.rotationY.Value = new JSONObject(this.Asset.transform.rotation.eulerAngles.y);
        if (this.rotationZ != null)
            this.rotationZ.Value = new JSONObject(this.Asset.transform.rotation.eulerAngles.z);
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationGrab();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationGrab component)
        {
            CloneCommonData(component);
        }
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        transaction.AddIfNotNull(this.releaseTool.GetDeleteEntity());

        IInternalEventController eventController = TwinPlayer.Instance.ServiceProvider.GetService<IInternalEventController>();
        eventController.ForceDeleteEvent(this.onGrabEvent.Id.Value);
        eventController.ForceDeleteEvent(this.onReleaseEvent.Id.Value);

        base.OnClear(transaction, notifyPlayAPI);
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        IInternalEventController eventController = TwinPlayer.Instance.ServiceProvider.GetService<IInternalEventController>();

        switch (message)
        {
            case SetManipulationGrabAutoRelease autoReleaseMsg:
                SetAutoRelease(autoReleaseMsg.releaseMode);
                break;
            case InformationManipulationGrabMessage grabMsg:
                SetAutoRelease(grabMsg.releaseMode);

                if (!TwinPlayer.Instance.IsSceneLoading() && !TwinPlayer.Instance.IsSceneDiffLoading())
                    PlayAPI.OnComponentModified(this);

#if UNITY_REFERENCES
                if (ulong.TryParse(grabMsg.grabEventUlongId, out ulong grabId))
                {
                    eventController.ForceDeleteEvent(this.onGrabEvent.Id.Value);
                    this.onGrabEvent = eventController.GetOrCreateEvent("Grab-OnGrab-" + this.name, this.unityOnGrabEvent, grabId, "User");
                }

                if (ulong.TryParse(grabMsg.releaseEventUlongId, out ulong releaseId))
                {
                    eventController.ForceDeleteEvent(this.onReleaseEvent.Id.Value);
                    this.onReleaseEvent = eventController.GetOrCreateEvent("Grab-OnRelease-" + this.name, this.unityOnReleaseEvent, releaseId, "User");
                }
#endif
                return;
            case SetNameManipulationMessage setNameMsg:
                eventController.SetEventName(this.onGrabEvent.Id.Value, "Grab-OnGrab-" + setNameMsg.name);
                eventController.SetEventName(this.onReleaseEvent.Id.Value, "Grab-OnRelease-" + this.name);

                break;
            case SetGrabOperationTarget setTargetMsg:
                SetOperationTargetTransform(setTargetMsg);
                return;
        }
    }

    #endregion

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void SetTopics()
    {
        if (this.thing != null)
        {
            this.positionX = new GenericTopic
            {
                Description = "Position X",
                MetaData = null,
                Name = "Position X",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.AssetTransform.position.x)
            };

            this.thing.LoadEntry(this.positionX);

            this.positionY = new GenericTopic
            {
                Description = "Position Y",
                MetaData = null,
                Name = "Position Y",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.AssetTransform.position.x)
            };

            this.thing.LoadEntry(this.positionY);

            this.positionZ = new GenericTopic
            {
                Description = "Position Z",
                MetaData = null,
                Name = "Position Z",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.AssetTransform.position.x)
            };

            this.thing.LoadEntry(this.positionZ);

            this.rotationX = new GenericTopic
            {
                Description = "Rotation X",
                MetaData = null,
                Name = "Rotation X",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.AssetTransform.rotation.eulerAngles.x)
            };

            this.thing.LoadEntry(this.rotationX);

            this.rotationY = new GenericTopic
            {
                Description = "Rotation Y",
                MetaData = null,
                Name = "Rotation Y",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.AssetTransform.rotation.eulerAngles.y)
            };

            this.thing.LoadEntry(this.rotationY);

            this.rotationZ = new GenericTopic
            {
                Description = "Rotation Z",
                MetaData = null,
                Name = "Rotation Z",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.AssetTransform.rotation.eulerAngles.z)
            };

            this.thing.LoadEntry(this.rotationZ);
        }
        else
        {
            Debug.Log("Impossible to set topics because thing is null");
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        var msg = new InformationManipulationGrabMessage
        {
            releaseMode = this.releaseMode,
            grabEventUlongId = this.onGrabEvent.Id.ToString(),
            releaseEventUlongId = this.onReleaseEvent.Id.ToString(),
        };

        SetInformationMessage(msg);

        return msg;
    }

    public void SetOperationTargetTransform(SetGrabOperationTarget msg)
    {
        if (this.operations.ContainsKey(msg.operationId))
        {
            var op = this.operations[msg.operationId] as GrabOperation;
            op.SetTargetTransform(msg.targetPosition, msg.targetRotation);
        }
        else
        {
            Debug.LogError("Cannot update grab operation " + msg.operationId + " because it does not exist for the component");
        }
    }

    private void SetAutoRelease(ManipulationOperationGrabReleaseMode mode)
    {
        this.releaseMode = mode;
    }
}

public enum ManipulationOperationGrabReleaseMode
{
    Action, Automatic
}

#region Message 

public class InformationManipulationGrabMessage : InformationManipulationMessage
{
    public ManipulationOperationGrabReleaseMode releaseMode = ManipulationOperationGrabReleaseMode.Automatic;

    public string grabEventUlongId = "0";

    public string releaseEventUlongId = "0";
}

public class SetGrabOperationTarget : AbstractComponentMessage
{
    public string operationId;

    public SerializableVector3 targetPosition;

    public SerializableQuaternion targetRotation;
}

public class SetManipulationGrabAutoRelease : AbstractComponentMessage
{
    public ManipulationOperationGrabReleaseMode releaseMode = ManipulationOperationGrabReleaseMode.Automatic;
}

#endregion