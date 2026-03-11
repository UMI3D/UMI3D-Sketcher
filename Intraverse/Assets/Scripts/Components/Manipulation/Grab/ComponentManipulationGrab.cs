using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;


using JSONObject = Gfi.Utils.Json.JSONObject;
using umi3d.edk.userCapture.binding;
using umi3d.edk.binding;
using dtm.process.manager;
using UnityEngine.Events;
using static AbstractManipulationOperation;
using Intraverse.EventModule.Common;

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

    /// <summary>
    /// Event sent when a user starts grabbing or release.
    /// </summary>
    [Obsolete("Old event, kept for save compatibility")]
    public ProcessEvent oldOnGrabEvent, oldOnReleaseEvent = null;

    internal UnityEvent<UMI3DUser> unityOnGrabEvent = new(), unityOnReleaseEvent = new();

    private IntraverseEvent onGrabEvent, onReleaseEvent;

    private GameObject linked_go;

    public Transform AssetTransform => ((AbstractAsset)collection).transform;

    public AbstractAsset Asset => ((AbstractAsset)collection);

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
            operations.Add(operation.Id, operation);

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
        user = (interaction.user as UMI3DCollaborationUser);

        if (user != null)
        {
            OnManipulationStart(user);
            hasUserSuccedeed = false;

            Transaction transaction = TransactionHelper.Create(true);

            (Vector3 bonePos, Quaternion boneRot) bone = TwinPlayer.Instance.GetControllerTransform(user, interaction.boneType);

            Vector3 localDistanceFromUser = Matrix4x4.TRS(bone.bonePos, bone.boneRot, Vector3.one).inverse.MultiplyPoint(Asset.transform.position);
            Quaternion rotationOffset = Quaternion.Inverse(bone.boneRot) * Asset.transform.rotation;

            binding = new BoneBinding((Asset.object3D as UMI3DNode).Id(), user.Id(), interaction.boneType)
            {
                offsetRotation = rotationOffset,
                offsetPosition = localDistanceFromUser,
                syncPosition = true,
                syncRotation = true,
                bindToController = true
            };

            transaction.AddIfNotNull(BindingManager.Instance.AddBinding(binding));

            TransactionHelper.Dispatch(transaction);

            StartUpdatePositionCoroutine(interaction.user as UMI3DCollaborationUser, interaction.boneType, localDistanceFromUser, rotationOffset);

            oldOnGrabEvent.RaiseEvent(user.Id(), false);
            unityOnGrabEvent?.Invoke(user);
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
        if (onHoldCoroutine != null)
        {
            ((AbstractAsset)collection).StopCoroutine(onHoldCoroutine);
        }
        onHoldCoroutine = ((AbstractAsset)collection).StartCoroutine(UpdatePosition(user, boneType, positionOffset, rotationOffset));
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

            Asset.transform.position = bone.bonePos + bone.boneRot * positionOffset;
            Asset.transform.rotation = bone.boneRot * rotationOffset;

            data.bonePosition = bone.bonePos;
            data.boneRotation = bone.boneRot;

            if (releaseMode == ManipulationOperationGrabReleaseMode.Automatic)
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

        oldOnReleaseEvent.RaiseEvent(user.Id(), false);
        unityOnReleaseEvent?.Invoke(user);

        if (!(releaseMode == ManipulationOperationGrabReleaseMode.Automatic && hasUserSuccedeed))
        {
            if (user != null)
            {
                Vector3 newPosition = Asset.transform.localPosition;
                Vector3 newRotation = Asset.transform.localRotation.eulerAngles;

                RemoveBinding(user);

                PlayAPI.SetRotation(Asset, newRotation, false);
                PlayAPI.SetPosition(Asset, newPosition, false);
            }

            OnManipulationUpdate(Time.deltaTime, true, false, new(interaction));

            OnManipulationEnd();
        }

        if (onHoldCoroutine != null)
        {
            ((AbstractAsset)collection).StopCoroutine(onHoldCoroutine);
            onHoldCoroutine = null;
        }
    }

    public void RemoveBinding(UMI3DCollaborationUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(BindingManager.Instance.RemoveBinding(binding));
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
        var grabOp = op as GrabOperation;

        if (grabOp != null)
        {
            PlayAPI.Move(Asset, grabOp.ReferentialFrame, false, false);


            Vector3 localTargetPosition = grabOp.ReferentialFrame == null
                ? grabOp.TargetPosition
                : grabOp.ReferentialFrame.transform.InverseTransformPoint(grabOp.TargetPosition);

            Vector3 localTargetRotation = grabOp.ReferentialFrame == null
                ? grabOp.TargetRotation.eulerAngles
                : (Quaternion.Inverse(grabOp.ReferentialFrame.transform.rotation) * grabOp.TargetRotation).eulerAngles;

            hasUserSuccedeed = true;

            PlayAPI.SetPosition(Asset, localTargetPosition, false);
            PlayAPI.SetRotation(Asset, localTargetRotation, false);

            RemoveBinding(user);

            if (releaseMode == ManipulationOperationGrabReleaseMode.Automatic) //for users without hand tracking.
            {
                Transaction t = TransactionHelper.Create(true);
                t.AddIfNotNull(releaseTool.GetReleaseTool(new HashSet<UMI3DUser> { user }));
                TransactionHelper.Dispatch(t);
            }

            OnManipulationEnd();

            if (onHoldCoroutine != null)
            {
                ((AbstractAsset)collection).StopCoroutine(onHoldCoroutine);
                onHoldCoroutine = null;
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

        interactable.Display.name = "Grab";

        grabEvent.Display.name = "Grab";

        Transaction transaction = TransactionHelper.Create(true);

        releaseGrabObj = new GameObject("ReleaseGrab");
        releaseGrabObj.transform.SetParent(TwinPlayer.Instance.root);
        UMI3DNode node = null;
        if (releaseGrabObj.GetComponent<UMI3DNode>())
        {
            node = releaseGrabObj.GetComponent<UMI3DNode>();
        }
        else if (releaseGrabObj.GetComponent<UMI3DModel>() is UMI3DNode umi_node)
        {
            node = umi_node;
        }
        else
        {
            node = releaseGrabObj.AddComponent<UMI3DNode>();
        }

        releaseTool = releaseGrabObj.AddComponent<UMI3DInteractable>();
        transaction.AddIfNotNull(node.GetLoadEntity());
        releaseTool.objectNodeId.SetValue(node);

        UMI3DEvent releaseEvent = releaseGrabObj.AddComponent<UMI3DEvent>();
        releaseEvent.Hold = false;
        releaseEvent.Display.name = "Release";
        releaseEvent.onTrigger.AddListener((i) =>
        {
            Transaction t = TransactionHelper.Create(true);
            t.AddIfNotNull(releaseTool.GetReleaseTool(new HashSet<UMI3DUser> { user }));
            TransactionHelper.Dispatch(t);
            OnRelease(i);
        });

        releaseTool.objectInteractions.Add(releaseEvent);
        transaction.AddIfNotNull(releaseTool.GetLoadEntity());

        TransactionHelper.Dispatch(transaction);

        oldOnGrabEvent = ProcessEventManager.CreateNewEvent("Grab-OnGrab-");
        oldOnReleaseEvent = ProcessEventManager.CreateNewEvent("Grab-OnRelease-");

        onGrabEvent = IntraverseEvent.GetOrCreate("Grab-OnGrab-", unityOnGrabEvent, 0, "User");
        onReleaseEvent = IntraverseEvent.GetOrCreate("Grab-OnRelease-", unityOnReleaseEvent, 0, "User");
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void OnValueChange()
    {   //If users are manipulating, transactions do not need to be reliable (expect for the last frame of the interaction).
        Transaction transaction = TransactionHelper.Create(IsUserManipulating ? false : true);
        transaction.AddIfNotNull(GetOnValueChangedUMI3DOperations());
        TransactionHelper.Dispatch(transaction);

        if (positionX != null)
            positionX.Value = new JSONObject(Asset.transform.position.x);
        if (positionY != null)
            positionY.Value = new JSONObject(Asset.transform.position.y);
        if (positionZ != null)
            positionZ.Value = new JSONObject(Asset.transform.position.z);
        if (rotationX != null)
            rotationX.Value = new JSONObject(Asset.transform.rotation.eulerAngles.x);
        if (rotationY != null)
            rotationY.Value = new JSONObject(Asset.transform.rotation.eulerAngles.y);
        if (rotationZ != null)
            rotationZ.Value = new JSONObject(Asset.transform.rotation.eulerAngles.z);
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
        transaction.AddIfNotNull(releaseTool.GetDeleteEntity());

        oldOnGrabEvent.Delete();
        oldOnReleaseEvent.Delete();

        onGrabEvent.Dispose();
        onReleaseEvent.Dispose();

        base.OnClear(transaction, notifyPlayAPI);
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        switch (message)
        {
            case SetManipulationGrabAutoRelease autoReleaseMsg:
                SetAutoRelease(autoReleaseMsg.releaseMode);
                break;
            case InformationManipulationGrabMessage grabMsg:
                SetAutoRelease(grabMsg.releaseMode);

                if (!TwinPlayer.Instance.IsSceneLoading() && !TwinPlayer.Instance.IsSceneDiffLoading())
                    PlayAPI.OnComponentModified(this);

                if (!string.IsNullOrEmpty(grabMsg.grabEventId))
                {
                    ulong id = Convert.ToUInt64(grabMsg.grabEventId);
                    if (oldOnGrabEvent.Id != id)
                    {
                        oldOnGrabEvent.Delete();
                        oldOnGrabEvent = ProcessEventManager.CreateNewEvent(id, "Grab-OnGrab-" + name, false);
                    }
                    id = Convert.ToUInt64(grabMsg.releaseEventId);
                    if (oldOnReleaseEvent.Id != id)
                    {
                        oldOnReleaseEvent.Delete();
                        oldOnReleaseEvent = ProcessEventManager.CreateNewEvent(id, "Grab-OnRelease-" + name, false);
                    }
                }

                if (ulong.TryParse(grabMsg.grabEventUlongId, out ulong grabId))
                {
                    onGrabEvent.Dispose();
                    onGrabEvent = Intraverse.EventModule.Common.IntraverseEvent.GetOrCreate("Grab-OnGrab-" + name, unityOnGrabEvent, grabId, "User");
                }

                if (ulong.TryParse(grabMsg.releaseEventUlongId, out ulong releaseId))
                {
                    onReleaseEvent.Dispose();
                    onReleaseEvent = Intraverse.EventModule.Common.IntraverseEvent.GetOrCreate("Grab-OnRelease-" + name, unityOnReleaseEvent, releaseId, "User");
                }

                return;
            case SetNameManipulationMessage setNameMsg:
                oldOnReleaseEvent.Name = "Grab-OnGrab-" + setNameMsg.name;
                oldOnGrabEvent.Name = "Grab-OnRelease-" + name;

                onGrabEvent.Name = "Grab-OnGrab-" + setNameMsg.name;
                onReleaseEvent.Name = "Grab-OnRelease-" + name;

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
        if (thing != null)
        {
            positionX = new GenericTopic
            {
                Description = "Position X",
                MetaData = null,
                Name = "Position X",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(AssetTransform.position.x)
            };

            thing.LoadEntry(positionX);

            positionY = new GenericTopic
            {
                Description = "Position Y",
                MetaData = null,
                Name = "Position Y",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(AssetTransform.position.x)
            };

            thing.LoadEntry(positionY);

            positionZ = new GenericTopic
            {
                Description = "Position Z",
                MetaData = null,
                Name = "Position Z",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(AssetTransform.position.x)
            };

            thing.LoadEntry(positionZ);


            rotationX = new GenericTopic
            {
                Description = "Rotation X",
                MetaData = null,
                Name = "Rotation X",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(AssetTransform.rotation.eulerAngles.x)
            };

            thing.LoadEntry(rotationX);

            rotationY = new GenericTopic
            {
                Description = "Rotation Y",
                MetaData = null,
                Name = "Rotation Y",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(AssetTransform.rotation.eulerAngles.y)
            };

            thing.LoadEntry(rotationY);

            rotationZ = new GenericTopic
            {
                Description = "Rotation Z",
                MetaData = null,
                Name = "Rotation Z",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(AssetTransform.rotation.eulerAngles.z)
            };

            thing.LoadEntry(rotationZ);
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
            releaseMode = releaseMode,
            grabEventId = oldOnGrabEvent.Id.ToString(),
            releaseEventId = oldOnReleaseEvent.Id.ToString(),
            grabEventUlongId = onGrabEvent.Id.ToString(),
            releaseEventUlongId = onReleaseEvent.Id.ToString(),
        };

        SetInformationMessage(msg);

        return msg;
    }


    public void SetOperationTargetTransform(SetGrabOperationTarget msg)
    {
        if (operations.ContainsKey(msg.operationId))
        {
            var op = operations[msg.operationId] as GrabOperation;
            op.SetTargetTransform(msg.targetPosition, msg.targetRotation);
        }
        else
        {
            Debug.LogError("Cannot update grab operation " + msg.operationId + " because it does not exist for the component");
        }
    }

    private void SetAutoRelease(ManipulationOperationGrabReleaseMode mode)
    {
        releaseMode = mode;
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

    [Obsolete("Save old event, kept for save compatibility")]
    public string grabEventId = string.Empty;

    [Obsolete("Save old event, kept for save compatibility")]
    public string releaseEventId = string.Empty;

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