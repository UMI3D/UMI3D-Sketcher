using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;
using umi3d.edk.userCapture.tracking;
using static AbstractManipulationOperation;

/// <summary>
/// This class is the base for all manipulation components.
/// </summary>
public abstract class AbstractManipulationComponent : AbstractComponent
{
    #region Fields

    /// <summary>
    /// Name of the instance, must be unique.
    /// </summary>
    protected string name = string.Empty;

    /// <summary>
    /// The area where users can use this component. For now, only used for VR browsers.
    /// </summary>
    private InteractionSphere interactionBox = new InteractionSphere();

    /// <summary>
    /// Returns the world position of the interaction box
    /// </summary>
    public Vector3 InteractionBoxWorldPosition
    {
        get
        {
            Transform t = ((AbstractAsset)collection).transform;

            return t.position + t.TransformDirection(interactionBox.position);
        }
    }

    /// <summary>
    /// For devices with no hand tracking, if the interaction radius defined in <see cref="interactionBox"/> is too low, use this value instead. In meter.
    /// </summary>
    public const float minimumInteractionRadius = 2.5f;

    /// <summary>
    /// List of all operations that can be performed by this component. They are stored by AbstractManipulationOperation.Id.
    /// </summary>
    protected Dictionary<string, AbstractManipulationOperation> operations = new Dictionary<string, AbstractManipulationOperation>();

    /// <summary>
    /// Connector used for all AbstractManipulationComponent and ProcessManagerComponent.
    /// </summary>
    private ManipulationDataConnector connector = null;

    /// <summary>
    /// Thing which stores a Topic for each AbstractManipulationOperation contained in operations.
    /// Not null once this component has a unique name different from string.Empty.
    /// </summary>
    protected GenericThing thing;

    /// <summary>
    /// Interactable which stores all interactions.
    /// </summary>
    protected UMI3DInteractable interactable;

    /// <summary>
    /// Getter for <see cref="interactable"/>
    /// </summary>
    public UMI3DInteractable Interactable => interactable;

    /// <summary>
    /// Event use to interact with the component (if hands are tracked, so HDM only)
    /// </summary>
    protected UMI3DEvent grabEvent;

    /// <summary>
    /// On browsers whith no hands tracked, each operation can be perform with a "pick" event. <Operation.Id, pickEvent>.
    /// </summary>
    protected Dictionary<string, UMI3DEvent> pickEvents = new Dictionary<string, UMI3DEvent>();

    /// <summary>
    /// Must be true when a user manipulates except for the last frame of this interaction.
    /// </summary>
    public bool IsUserManipulating { get; private set; } = false;

    /// <summary>
    /// User who is manipulating.
    /// </summary>
    public UMI3DCollaborationUser user;

    /// <summary>
    /// Stores all users and if they hand are tracked or not.
    /// </summary>
    protected readonly Dictionary<UMI3DCollaborationUser, bool> users = new Dictionary<UMI3DCollaborationUser, bool>();

    /// <summary>
    /// Coroutine which checks which interactions to enable and to disable.
    /// </summary>
    private Coroutine updateInteractionAvailableCoroutine = null;

    /// <summary>
    /// In second
    /// </summary>
    private readonly float updateInteractionAvailablerRate = 1 / 15f;

    /// <summary>
    /// 3D Object to display an helper.
    /// </summary>
    private UMI3DAbstractNode arrowNode;

    /// <summary>
    /// Coroutine used to perform an operation by picking.
    /// </summary>
    protected Coroutine pickCoroutine;

    /// <summary>
    /// Game object this component is on
    /// </summary>
    GameObject linked_go;

    /// <summary>
    /// Hand pose which is linked to this component 
    /// </summary>
   // protected UMI3DHandPose current_HandPose;

    #endregion

    #region Abstract Component 

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void Setup(IComponentCollection collection)
    {
        IsUserManipulating = false;

        base.Setup(collection);

        if (connector == null)
        {
            connector = ProcessOperationManager.ProvideConnector();
            connector.onThingRemoved.AddListener(OnThingRemoved);
        }

        Debug.Assert(connector != null);

        Transaction transaction = TransactionHelper.Create(true);

        interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
       
        transaction.AddIfNotNull(operation);
        interactable.objectActive.SetValue(false);

        //Grab event for HMD Devices
        grabEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        grabEvent.Hold = true;
        grabEvent.onHold.AddListener(OnHold);
        grabEvent.onHold.AddListener(PlayAnimation);
        grabEvent.onRelease.AddListener(OnRelease);

        transaction.AddIfNotNull(grabEvent.GetLoadEntity());
        transaction.AddIfNotNull(GetOnValueChangedUMI3DOperations());

        transaction.AddIfNotNull(CreateArrow());

        users.Clear();
        foreach (UMI3DCollaborationUser user in UMI3DCollaborationServer.Instance.UserSetWhenHasJoined())
        {
            var areUserHandsTracked = TwinPlayer.AreUserHandsTracked(user);
            users.Add(user, areUserHandsTracked);

            if (areUserHandsTracked)
                interactable.objectInteractions.SetValue(user, new List<AbstractInteraction> { grabEvent });
        }

        linked_go = (collection as AbstractAsset).gameObject;
        CheckForHandAnim();

        TransactionHelper.Dispatch(transaction);

        UMI3DCollaborationServer.Instance.OnUserActive.AddListener(OnUserActive);
        UMI3DCollaborationServer.Instance.OnUserLeave.AddListener(OnUserLeave);
        UMI3DCollaborationServer.Instance.OnServerStop.AddListener(OnServerStop);

        updateInteractionAvailableCoroutine = ((AbstractAsset)collection).StartCoroutine(UpdateEventsAvailable());
    }

    private void PlayAnimation(AbstractInteraction.InteractionEventContent arg0)
    {
        Debug.Log("i'm playing an handpose");
    }

    protected void CheckForHandAnim()
    {
        //Action<UMI3DHandPose> hp_set = (hp) => { current_HandPose = hp; };

        //if (linked_go.GetComponent<HandPoseSetter_V2>() is HandPoseSetter_V2 hp_setter) hp_setter.SetHP_event(hp_set);
        //TODO
    }


    #region Helper

    private List<Operation> CreateArrow()
    {
        var operations = new List<Operation>();

        var arrow = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("ValveArrow"), TwinPlayer.Instance.root);
        arrowNode = arrow.GetComponent<UMI3DAbstractNode>();
        arrow.GetComponent<ArrowPosition>().Follow((collection as AbstractAsset).gameObject);
        arrow.GetComponent<ArrowPosition>().Move();
        arrowNode.objectActive.SetValue(false);

        foreach (UMI3DLoadableEntity node in arrow.GetComponentsInChildren<UMI3DLoadableEntity>())
            operations.Add(node.GetLoadEntity());

        arrowNode.gameObject.transform.position = InteractionBoxWorldPosition;
        operations.Add(arrowNode.objectPosition.SetValue(arrowNode.transform.localPosition));

        return operations;
    }

    public List<Operation> DisplayHelper(bool value)
    {
        var op = new List<Operation>
        {
            arrowNode.objectActive.SetValue(value)
        };
        return op;
    }


    #endregion
    /// <summary>
    /// Clones all fields common to AbstarctManipulationComponent.
    /// </summary>
    /// <param name="newComponent"></param>
    protected virtual void CloneCommonData(AbstractManipulationComponent newComponent)
    {
        newComponent.interactionBox = new InteractionSphere(interactionBox);
        newComponent.connector = connector;
        newComponent.name = string.Empty;
    }

    public override void CopyComponent(AbstractComponent original)
    {
        base.CopyComponent(original);
        if (original is AbstractManipulationComponent comp)
        {
            this.SetName(comp.name + "_Copy");
        }
        else
        {
            Debug.LogError("Trying to copy an AbstractManipulationComponent from something else");
        }

    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        connector.DeleteThing(thing);
        connector.onThingRemoved.RemoveListener(OnThingRemoved);

        thing = null;

        foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in users.Where(e => e.Value))
            transaction.AddIfNotNull(interactable.objectInteractions.Remove(grabEvent));
        UnityEngine.Object.Destroy(grabEvent);

        foreach (UMI3DEvent pick in pickEvents.Values)
        {
            transaction.AddIfNotNull(interactable.objectInteractions.Remove(pick));
            UnityEngine.Object.Destroy(pick);
        }

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable = null;

        if (arrowNode != null)
        {
            transaction.AddIfNotNull(arrowNode.GetDeleteEntity());
            GameObject.Destroy(arrowNode.gameObject);
        }

        TransactionHelper.Dispatch(transaction);

        foreach (AbstractManipulationOperation op in operations.Values)
            op.Clear();
        operations.Clear();

        users.Clear();

        if (UMI3DCollaborationServer.Exists)
        {
            UMI3DCollaborationServer.Instance?.OnUserActive?.RemoveListener(OnUserActive);
            UMI3DCollaborationServer.Instance?.OnUserLeave?.RemoveListener(OnUserLeave);
        }

        if (updateInteractionAvailableCoroutine != null)
            ((AbstractAsset)collection).StopCoroutine(updateInteractionAvailableCoroutine);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void OnDataEntryChange(DataEntry entry)
    {
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void OnDataEntryDeleted(DataEntry entry)
    {
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationManipulationMessage infoMsg)
        {
            SetName(infoMsg.name, false);
            SetInteractionPosition(infoMsg.interactionSpherePosition, false);
            SetInteractionRadius(infoMsg.interactionSphereRadius, false);

            foreach (AbstractManipulationOperation op in operations.Values.ToList())
                RemoveOperation(op.Id);
            foreach (InformationManipulationOperationMessage op in infoMsg.operations)
            {
                AbstractManipulationOperation operation = AddOperation(op, false);
                AddPickEvent(operation);
            }
            CheckForHandAnim();
        }
        else if (message is InformationManipulationOperationMessage opMessage)
        {
            if (string.IsNullOrEmpty(opMessage.id))
            {
                AbstractManipulationOperation operation = AddOperation(opMessage, true);
                AddPickEvent(operation);
            }
            else
            {
                UpdateOperation(opMessage);
            }
            CheckForHandAnim();
        }
        else if (message is RemoveManipulationOperationMessage removeMsg)
        {
            RemoveOperation(removeMsg.operationId);
        }
        else if (message is SetNameManipulationMessage setNameManipMsg)
        {
            SetName(setNameManipMsg.name);
        }
        else if (message is SetInteractionSpherePositionManipulationMessage setInteractionPositionMsg)
        {
            SetInteractionPosition(setInteractionPositionMsg.position);
        }
        else if (message is SetInteractionSpherePositionXManipulationMessage setInteractionPositionXMsg)
        {
            SetInteractionPositionX(setInteractionPositionXMsg.positionX);
        }
        else if (message is SetInteractionSpherePositionYManipulationMessage setInteractionPositionYMsg)
        {
            SetInteractionPositionY(setInteractionPositionYMsg.positionY);
        }
        else if (message is SetInteractionSpherePositionZManipulationMessage setInteractionPositionZMsg)
        {
            SetInteractionPositionZ(setInteractionPositionZMsg.positionZ);
        }
        else if (message is SetInteractionSphereRadiusManipulationMessage setInteractionRadiusMsg)
        {
            SetInteractionRadius(setInteractionRadiusMsg.radius);
        }
        else if (message is OperationEditionCancel)
        {
            PlayAPI.OnComponentModified(this);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnEnable()
    {
        base.OnEnable();

        var asset = collection as AbstractAsset;

        if (updateInteractionAvailableCoroutine == null && asset != null && (asset.gameObject?.activeInHierarchy ?? false))
        {
            updateInteractionAvailableCoroutine = asset.StartCoroutine(UpdateEventsAvailable());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnDisable()
    {
        base.OnDisable();

        if (updateInteractionAvailableCoroutine != null)
        {
            ((AbstractAsset)collection).StopCoroutine(updateInteractionAvailableCoroutine);
            updateInteractionAvailableCoroutine = null;
        }

        if (!UMI3DEnvironment.Exists)
            return;

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(interactable.objectActive.SetValue(false, true));
        transaction.AddIfNotNull(interactable.objectActive.Sync());

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Adds an new operation.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="update"></param>
    /// <returns>The new operation</returns>
    protected abstract AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update);

    public new IComponentCollection GetCollection()
    {
        return collection;
    }

    /// <summary>
    /// Updates an existing operation.
    /// </summary>
    /// <param name="message"></param>
    protected void UpdateOperation(InformationManipulationOperationMessage message)
    {
        if (operations.ContainsKey(message.id))
        {
            operations[message.id].UpdateData(message);
            PlayAPI.OnComponentModified(this);
        }
        else
        {
            Debug.LogError("Trying to update operation but this component has no operation with this id " + message.id);
        }
    }

    /// <summary>
    /// Removes an operation.
    /// </summary>
    /// <param name="id"></param>
    public void RemoveOperation(string id)
    {
        if (operations.ContainsKey(id))
        {
            AbstractManipulationOperation manipulationOperation = operations[id];
            manipulationOperation.Clear();
            operations.Remove(id);
            pickEvents.Remove(manipulationOperation.Id);

            Transaction transaction = TransactionHelper.Create(true);

            foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in users.Where(e => !e.Value))
            {
                if (interactable.objectInteractions.GetValue(entry.Key).Contains(manipulationOperation.pickEvent))
                {
                    transaction.AddIfNotNull(interactable.objectInteractions.Remove(entry.Key, manipulationOperation.pickEvent));
                }
            }

            transaction.AddIfNotNull(interactable.objectInteractions.Remove(manipulationOperation.pickEvent));
            UnityEngine.Object.Destroy(manipulationOperation.pickEvent);

            TransactionHelper.Dispatch(transaction);

            PlayAPI.OnComponentModified(this);
        }
        else
        {
            Debug.Log("Impossible to remove the operation with id " + id + " because it does not exist.");
        }
    }

    /// <summary>
    /// Gets all <see cref="AbstractManipulationOperation"/> associated to this manipulation.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<AbstractManipulationOperation> GetOperations()
    {
        return operations.Values;
    }

    /// <summary>
    /// Returns a list of UMI3D operations to dispatch modifications when this component changes.
    /// </summary>
    /// <returns></returns>
    public abstract List<Operation> GetOnValueChangedUMI3DOperations();

    /// <summary>
    /// Callback called when users start holding the UMI3DEvent which manipulates this component (only if hands are tracked).
    /// </summary>
    /// <param name="interaction"></param>
    public abstract void OnHold(AbstractInteraction.InteractionEventContent interaction);

    /// <summary>
    /// Callback called when users releases the UMI3DEvent which manipulates this component (only if hands are tracked).
    /// </summary>
    /// <param name="interaction"></param>
    public abstract void OnRelease(AbstractInteraction.InteractionEventContent interaction);

    /// <summary>
    /// Must be called when a user starts interacting with this component.
    /// </summary>
    public void OnManipulationStart(UMI3DCollaborationUser user = null)
    {
        IsUserManipulating = true;
        this.user = user;

        foreach (AbstractManipulationOperation op in operations.Values)
            op.OnManipulationStart();

    }

    /// <summary>
    /// Must be called when a user is interacting with this component
    /// </summary>
    /// <param name="deltaTime"></param>
    /// <param name="needToCheckValidationTime">If the manipualtion is perform by a user without hand tracking, a detectionTime should be used</param>
    /// <param name="restartOperationDetection">To allow to du multiple operations with the same movement.</param>
    /// <param name="interaction">Data about current interaction</param>
    protected void OnManipulationUpdate(float deltaTime, bool needToCheckValidationTime, bool restartOperationDetection, ManipulationInteractionData interaction)
    {
        foreach (AbstractManipulationOperation op in operations.Values)
            op.OnManipulationChanged(deltaTime, needToCheckValidationTime, restartOperationDetection, interaction);
    }

    /// <summary>
    /// Must be called when a user stops interacting with this component.
    /// </summary>
    protected void OnManipulationEnd()
    {
        IsUserManipulating = false;
        user = null;

        foreach (AbstractManipulationOperation op in operations.Values)
            op.OnManipulationEnd();
    }

    /// <summary>
    /// When users connects, removed grab event for them if they have no hand tracking or remove all pick event if they use a headset device.
    /// </summary>
    /// <param name="u"></param>
    private async void OnUserActive(UMI3DUser u)
    {
        var user = u as UMI3DCollaborationUser;

        if (user == null)
        {
            Debug.LogError("Error, not collaborative user");
        }
        else
        {
            Transaction transaction = TransactionHelper.Create(true);

            while ((user as UMI3DTrackedUser)?.CurrentTrackingFrame == null)
                await UMI3DAsyncManager.Yield();

            await UMI3DAsyncManager.Yield();

            bool areHandsTracked = TwinPlayer.AreUserHandsTracked(user);

            if (areHandsTracked)
            {
                foreach (UMI3DEvent pickEvent in pickEvents.Values)
                    transaction.AddIfNotNull(interactable.objectInteractions.Remove(user, pickEvent));

                transaction.AddIfNotNull(interactable.objectInteractions.SetValue(user, new List<AbstractInteraction> { grabEvent }));
            }
            else
            {
                transaction.AddIfNotNull(interactable.objectInteractions.Remove(user, grabEvent));
            }
            users.Add(user, areHandsTracked);

            TransactionHelper.Dispatch(transaction);
        }
    }

    private void OnUserLeave(UMI3DUser u)
    {
        var user = u as UMI3DCollaborationUser;

        if (user == null)
        {
            Debug.LogError("Error, not collaborative user");
        }
        else
        {
            if (users.ContainsKey(user))
            {
                users.Remove(user);
            }
        }
    }

    private void OnServerStop()
    {
        users.Clear();
    }

    /// <summary>
    /// If ths manipulation operation has not a pickEvent for it, add one for all users.
    /// </summary>
    /// <param name="operation"></param>
    public void AddPickEvent(AbstractManipulationOperation operation)
    {
        if (pickEvents.ContainsKey(operation.Id))
            return;

        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(GetAddPickEventOperation(operation));
        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Returns an operation whick add a pick event for an AbstractManipualtionOperation (null if this event was already set).
    /// </summary>
    /// <param name="operation"></param>
    /// <returns></returns>
    private List<Operation> GetAddPickEventOperation(AbstractManipulationOperation operation)
    {
        List<Operation> operations = new List<Operation>();

        UMI3DEvent pickEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        operation.pickEvent = pickEvent;
        pickEvent.Display.name = string.IsNullOrEmpty(operation.displayName) ? operation.name : operation.displayName;
        pickEvent.onTrigger.AddListener(operation.OnPick);
        pickEvent.onHold.AddListener(operation.OnPick);
        pickEvent.onRelease.AddListener(operation.OnPick);
        operations.Add(pickEvent.GetLoadEntity());

        if (!pickEvents.ContainsKey(operation.Id))
            pickEvents.Add(operation.Id, pickEvent);

        operations.Add(interactable.objectInteractions.Add(pickEvent));

        return operations;
    }

    /// <summary>
    /// Check each frame if some interactions should be disabled or enabled.
    /// </summary>
    /// <returns></returns>
    private IEnumerator UpdateEventsAvailable()
    {
        while (true)
        {
            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractManipulationOperation op in operations.Values)
            {
                //1. Update interactables for users who do not have hand tracked.
                if (op.CheckStartState())
                {
                    float distance = interactionBox.radius < minimumInteractionRadius ? minimumInteractionRadius : interactionBox.radius;

                    foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in users.Where(e => !e.Value))
                    {
                        var position = AvatarTrackingManager.Instance.GetPositionFor(entry.Key);
                        if (position.HasValue && Vector3.Distance(position.Value, InteractionBoxWorldPosition) <= distance)
                        {
                            if (IsUserManipulating && entry.Key != user)
                            {
                                transaction.AddIfNotNull(interactable.objectInteractions.Remove(entry.Key, op.pickEvent));
                            }
                            else
                            {
                                if (!interactable.objectInteractions.GetValue(entry.Key).Contains(op.pickEvent))
                                {
                                    transaction.AddIfNotNull(interactable.objectInteractions.Add(entry.Key, op.pickEvent));
                                }

                                if (!interactable.objectActive.GetValue(entry.Key))
                                {
                                    transaction.AddIfNotNull(interactable.objectActive.SetValue(entry.Key, true));
                                }
                            }
                        }
                        else
                        {
                            transaction.AddIfNotNull(interactable.objectInteractions.Remove(entry.Key, op.pickEvent));
                        }
                    }
                }
                else
                {

                    foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in users.Where(e => !e.Value))
                    {
                        if (interactable.objectInteractions.GetValue(entry.Key).Contains(op.pickEvent))
                        {
                            transaction.AddIfNotNull(interactable.objectInteractions.Remove(entry.Key, op.pickEvent));
                        }

                    }
                }
            }

            //Updates for users who have hand tracking
            foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in users.Where(e => e.Value))
            {
                float distanceToLeftHand = -1f;
                float distanceToRightHand = -1f;
                UMI3DCollaborationUser user = entry.Key;

                var left = AvatarTrackingManager.Instance.GetPositionFor(user, BoneType.LeftHand);
                if (left.HasValue)
                {
                    distanceToLeftHand = Vector3.Distance(left.Value, InteractionBoxWorldPosition);
                }

                var right = AvatarTrackingManager.Instance.GetPositionFor(user, BoneType.RightHand);
                if (right.HasValue)
                {
                    distanceToRightHand = Vector3.Distance(right.Value, InteractionBoxWorldPosition);
                }

                if (((distanceToLeftHand > 0 && distanceToLeftHand <= interactionBox.radius) || (distanceToRightHand > 0 && distanceToRightHand <= interactionBox.radius)))
                {
                    if (IsUserManipulating && entry.Key != user)
                        transaction.AddIfNotNull(interactable.objectActive.SetValue(entry.Key, false));
                    else
                        transaction.AddIfNotNull(interactable.objectActive.SetValue(entry.Key, true));
                }
                else
                {
                    transaction.AddIfNotNull(interactable.objectActive.SetValue(entry.Key, false));
                }
            }

            if (transaction.Count() > 0)
                TransactionHelper.Dispatch(transaction);

            yield return new WaitForSeconds(updateInteractionAvailablerRate);
        }
    }

    /// <summary>
    /// When a thing is removed, updates <see cref="operations"/>.
    /// </summary>
    /// <param name="thing"></param>
    private void OnThingRemoved(GenericThing thing)
    {
        foreach (AbstractManipulationOperation op in operations.Values)
            op.OnThingRemoved(thing);
    }

    #endregion

    #region Setters

    /// <summary>
    /// Sets name and upates associated thing name (or creates one if it does not exist).
    /// </summary>
    /// <param name="str"></param>
    /// <param name="update"></param>
    public void SetName(string str, bool update = true)
    {
        if (!string.IsNullOrEmpty(str) && name != str)
        {
            if (!connector.ContainsThing(str))
            {
                name = str;

                if (thing == null)
                {
                    thing = connector.CreateNewThing(name);
                    SetTopics();
                }
                else
                    thing.name = name;

                OnValueChange();

                if (update)
                    PlayAPI.OnComponentModified(this);
            }
            else
            {
                PlayAPI.Log("Invalid name : there is already a manipulation named " + str, DigitalTwinMaker.LOG_SEVERITY.Medium);
            }
        }
        else if (str == string.Empty && name != string.Empty)
        {
            if (thing != null)
                connector.DeleteThing(thing);

            name = string.Empty;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetInteractionPosition(Vector3 v, bool update = true)
    {
        if (v != interactionBox.position)
        {
            interactionBox.position = v;

            OnValueChange();

            Transaction transaction = TransactionHelper.Create(true);
            arrowNode.transform.position = InteractionBoxWorldPosition;
            transaction.AddIfNotNull(arrowNode.objectPosition.SetValue(arrowNode.transform.localPosition));
            TransactionHelper.Dispatch(transaction);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInteractionPositionX(float x)
    {
        if (x != interactionBox.position.x)
        {
            interactionBox.position.x = x;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInteractionPositionY(float y)
    {
        if (y != interactionBox.position.y)
        {
            interactionBox.position.y = y;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInteractionPositionZ(float z)
    {
        if (z != interactionBox.position.z)
        {
            interactionBox.position.z = z;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInteractionRadius(float r, bool update = true)
    {
        if (r != interactionBox.radius)
        {
            interactionBox.radius = r;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    /// <summary>
    /// Sets topics for each degrees of freedom of the component.
    /// Pre-conditon : - thing must be not null.
    /// </summary>
    protected abstract void SetTopics();

    /// <summary>
    /// Fills fields of an InformationManipulationMessage which are common to all AbtractManipulationComponent.
    /// </summary>
    /// <param name="msg"></param>
    protected void SetInformationMessage(InformationManipulationMessage msg)
    {
        msg.name = name;
        msg.interactionSpherePosition = interactionBox.position;
        msg.interactionSphereRadius = interactionBox.radius;

        var operationMessages = new List<InformationManipulationOperationMessage>();
        foreach (AbstractManipulationOperation op in operations.Values)
        {
            operationMessages.Add(op.GetInformation() as InformationManipulationOperationMessage);
        }

        msg.operations = operationMessages;
    }

    #endregion
}

/// <summary>
/// This class defines a sphere in 3D.
/// </summary>
public class InteractionSphere
{
    public Vector3 position = Vector3.zero;
    public float radius = 0.1f;

    public InteractionSphere(InteractionSphere copy)
    {
        this.position = copy.position;
        this.radius = copy.radius;
    }

    public InteractionSphere()
    {

    }
}

public enum RotationMode
{
    WithHand,
    WithWrist
}

#region Information Messages

public class InformationManipulationMessage : AbstractComponentMessage
{
    public string name = string.Empty;

    public SerializableVector3 interactionSpherePosition = Vector3.zero;
    public float interactionSphereRadius = 0f;

    public List<InformationManipulationOperationMessage> operations = new List<InformationManipulationOperationMessage>();
}

public class RemoveManipulationOperationMessage : AbstractComponentMessage
{
    public string operationId;
}

public class SetNameManipulationMessage : AbstractComponentMessage
{
    public string name = string.Empty;
}
public class SetInteractionSpherePositionManipulationMessage : AbstractComponentMessage
{
    public SerializableVector3 position;
}

public class SetInteractionSpherePositionXManipulationMessage : AbstractComponentMessage
{
    public float positionX;
}
public class SetInteractionSpherePositionYManipulationMessage : AbstractComponentMessage
{
    public float positionY;
}
public class SetInteractionSpherePositionZManipulationMessage : AbstractComponentMessage
{
    public float positionZ;
}
public class SetInteractionSphereRadiusManipulationMessage : AbstractComponentMessage
{
    public float radius;
}

public class OperationEditionCancel : AbstractComponentMessage
{

}

#endregion

#region DOF message 

// Manipualtion center
public class SetManipulationCenterMessage : AbstractComponentMessage
{
    public SerializableVector3 center;
}

public class SetManipulationCenterXMessage : AbstractComponentMessage
{
    public float centerX;
}

public class SetManipulationCenterYMessage : AbstractComponentMessage
{
    public float centerY;
}

public class SetManipulationCenterZMessage : AbstractComponentMessage
{
    public float centerZ;
}

public class SetTranslationSpeedManipulationMessage : AbstractComponentMessage
{
    public float speed;
}

public class SetRotationSpeedManipulationMessage : AbstractComponentMessage
{
    public float speed;
}

// Translation along 1st axis

public class SetManipulationTranslationAxis1Message : AbstractComponentMessage
{
    public SerializableVector3 axis;
}

public class SetManipulationTranslationAxis1XMessage : AbstractComponentMessage
{
    public float axisX;
}

public class SetManipulationTranslationAxis1YMessage : AbstractComponentMessage
{
    public float axisY;
}

public class SetManipulationTranslationAxis1ZMessage : AbstractComponentMessage
{
    public float axisZ;
}
public class SetManipulationInitialPositionAxis1Message : AbstractComponentMessage
{
    public float initialPosition;
}

public class SetManipulationDistanceRangeAxis1Message : AbstractComponentMessage
{
    public SerializableVector2 distanceRange;
}
public class SetManipulationDistanceRangeAxis1MinMessage : AbstractComponentMessage
{
    public float min;
}
public class SetManipulationDistanceRangeAxis1MaxMessage : AbstractComponentMessage
{
    public float max;
}

// Translation along 2nd axis

public class SetManipulationTranslationAxis2Message : AbstractComponentMessage
{
    public SerializableVector3 axis;
}

public class SetManipulationTranslationAxis2XMessage : AbstractComponentMessage
{
    public float axisX;
}

public class SetManipulationTranslationAxis2YMessage : AbstractComponentMessage
{
    public float axisY;
}

public class SetManipulationTranslationAxis2ZMessage : AbstractComponentMessage
{
    public float axisZ;
}
public class SetManipulationInitialPositionAxis2Message : AbstractComponentMessage
{
    public float initialPosition;
}

public class SetManipulationDistanceRangeAxis2Message : AbstractComponentMessage
{
    public SerializableVector2 distanceRange;
}
public class SetManipulationDistanceRangeAxis2MinMessage : AbstractComponentMessage
{
    public float min;
}
public class SetManipulationDistanceRangeAxis2MaxMessage : AbstractComponentMessage
{
    public float max;
}

// Translation along 3th axis

public class SetManipulationTranslationAxis3Message : AbstractComponentMessage
{
    public SerializableVector3 axis;
}

public class SetManipulationTranslationAxis3XMessage : AbstractComponentMessage
{
    public float axisX;
}

public class SetManipulationTranslationAxis3YMessage : AbstractComponentMessage
{
    public float axisY;
}

public class SetManipulationTranslationAxis3ZMessage : AbstractComponentMessage
{
    public float axisZ;
}
public class SetManipulationInitialPositionAxis3Message : AbstractComponentMessage
{
    public float initialPosition;
}

public class SetManipulationDistanceRangeAxis3Message : AbstractComponentMessage
{
    public SerializableVector2 dstanceRange;
}
public class SetManipulationDistanceRangeAxis3MinMessage : AbstractComponentMessage
{
    public float min;
}
public class SetManipulationDistanceRangeAxis3MaxMessage : AbstractComponentMessage
{
    public float max;
}

// Rotation around 1st axis
public class SetManipulationRotationAxis1Message : AbstractComponentMessage
{
    public SerializableVector3 axis;
}

public class SetManipulationRotationAxis1XMessage : AbstractComponentMessage
{
    public float axisX;
}

public class SetManipulationRotationAxis1YMessage : AbstractComponentMessage
{
    public float axisY;
}

public class SetManipulationRotationAxis1ZMessage : AbstractComponentMessage
{
    public float axisZ;
}
public class SetManipulationInitialAngleAxis1Message : AbstractComponentMessage
{
    public float initialAngle;
}

public class SetManipulationAngularRangeAxis1Message : AbstractComponentMessage
{
    public SerializableVector2 angularRange;
}

public class SetManipulationAngularRangeAxis1MinMessage : AbstractComponentMessage
{
    public float min;
}
public class SetManipulationAngularRangeAxis1MaxMessage : AbstractComponentMessage
{
    public float max;
}

// Rotation around 2nd axis
public class SetManipulationRotationAxis2Message : AbstractComponentMessage
{
    public SerializableVector3 axis;
}

public class SetManipulationRotationAxis2XMessage : AbstractComponentMessage
{
    public float axisX;
}

public class SetManipulationRotationAxis2YMessage : AbstractComponentMessage
{
    public float axisY;
}

public class SetManipulationRotationAxis2ZMessage : AbstractComponentMessage
{
    public float axisZ;
}
public class SetManipulationInitialAngleAxis2Message : AbstractComponentMessage
{
    public float initialAngle;
}

public class SetManipulationAngularRangeAxis2Message : AbstractComponentMessage
{
    public SerializableVector2 angularRange;
}

public class SetManipulationAngularRangeAxis2MinMessage : AbstractComponentMessage
{
    public float min;
}
public class SetManipulationAngularRangeAxis2MaxMessage : AbstractComponentMessage
{
    public float max;
}

// Rotation around 3th axis
public class SetManipulationRotationAxis3Message : AbstractComponentMessage
{
    public SerializableVector3 axis;
}

public class SetManipulationRotationAxis3XMessage : AbstractComponentMessage
{
    public float axisX;
}

public class SetManipulationRotationAxis3YMessage : AbstractComponentMessage
{
    public float axisY;
}

public class SetManipulationRotationAxis3ZMessage : AbstractComponentMessage
{
    public float axisZ;
}
public class SetManipulationInitialAngleAxis3Message : AbstractComponentMessage
{
    public float initialAngle;
}

public class SetManipulationAngularRangeAxis3Message : AbstractComponentMessage
{
    public SerializableVector2 angularRange;
}

public class SetManipulationAngularRangeAxis3MinMessage : AbstractComponentMessage
{
    public float min;
}
public class SetManipulationAngularRangeAxis3MaxMessage : AbstractComponentMessage
{
    public float max;
}

#endregion

