using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;
using static AbstractManipulationOperation;
using JSONObject = Gfi.Utils.Json.JSONObject;

// <summary>
/// This component enables users to add a plane contact linkage to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Plane contact")]
public class ComponentManipulationPlaneContact : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    #region Plane Contact parameters


    /// <summary>
    /// Movement center (world position) without the component modification
    /// </summary>
    private Vector3 WorldMovementCenter => ((AbstractAsset)collection).transform.position
                - ((AbstractAsset)collection).transform.TransformDirection(TranslationAxis1 * CurrentRealPositionAxis1)
                - ((AbstractAsset)collection).transform.TransformDirection(TranslationAxis2 * CurrentRealPositionAxis2);

    /// <summary>
    /// First translation axis.
    /// </summary>
    private Vector3 translationAxis1 = Vector3.right;

    private Vector3 TranslationAxis1 => (Quaternion.AngleAxis(-CurrentRealAngle, RotationAxis) * translationAxis1).normalized;

    /// <summary>
    /// Slider range, in meters (from <see cref="movementCenter"/>) along <see cref="translationAxis1"/>.
    /// </summary>
    private Vector2 distanceRangeAxis1 = new Vector2(0, 1);

    /// <summary>
    /// Second translation axis.
    /// </summary>
    private Vector3 translationAxis2 = Vector3.forward;

    private Vector3 TranslationAxis2 => (Quaternion.AngleAxis(-CurrentRealAngle, RotationAxis) * translationAxis2).normalized;

    /// <summary>
    /// Slider range, in meters (from <see cref="movementCenter"/>) along <see cref="translationAxis2"/>.
    /// </summary>
    private Vector2 distanceRangeAxis2 = new Vector2(0, 1);

    /// <summary>
    /// Initial angle; 
    /// </summary>
    private float initialAngle;

    /// <summary>
    /// Defines a range [min; max], in degrees, of angles allowed for <see cref="currentAngle"/>. 
    /// </summary>
    private Vector2 angularRange = new Vector2(0, 90);

    /// <summary>
    /// Is rotation along <see cref="WorldRotationAxis"/> enabled.
    /// </summary>
    private bool enableRotation;

    /// <summary>
    /// Getter for <see cref="enableRotation"/>
    /// </summary>
    public bool IsRotationEnabled => enableRotation;

    /// <summary>
    /// World rotation axis. Computed from <see cref="translationAxis1"/> and <see cref="translationAxis2"/>. Can be (0,0,0).
    /// </summary>
    private Vector3 WorldRotationAxis => ((AbstractAsset)collection).transform.TransformDirection(RotationAxis);

    /// <summary>
    /// Local rotation axis. Computed from <see cref="translationAxis1"/> and <see cref="translationAxis2"/>. Can be (0,0,0).
    /// </summary>
    private Vector3 RotationAxis => Vector3.Cross(translationAxis1, translationAxis2);

    /// <summary>
    /// Minimum delay between 2 updates sent to the server.
    /// </summary>
    private readonly float sendDataFramerate = 1 / 25f;

    /// <summary>
    /// Defines a rotationSpeed when this pivot is rotated by itselft.
    /// </summary>
    private float rotationSpeed = 1f;

    /// <summary>
    /// Defines a speed when this slider translates by itself.
    /// </summary>
    private float translationSpeed = .5f;

    /// <summary>
    /// A tolerance to define that <see cref="translationAxis"/> and user's wrist are aligned.
    /// </summary>
    private readonly float angularWristTolerance = 30;

    #endregion

    #region Plane Contact data

    /// <summary>
    /// DataEntry for plane contact position along axis1. Not null once this object has a Thing not null. Stores <see cref="CurrentRealTranslation"/>
    /// </summary>
    private GenericTopic positionAxis1Topic;

    /// <summary>
    /// DataEntry for plane contact position along axis2. Not null once this object has a Thing not null. Stores <see cref="CurrentRealTranslation"/>
    /// </summary>
    private GenericTopic positionAxis2Topic;

    /// <summary>
    /// DataEntry for pivot angle. Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic angleTopic;

    /// <summary>
    /// Stores currentTranslation along translation1 axis value whitout initialPosition.
    /// </summary>
    private float currentPositionAxis1;

    /// <summary>
    /// Stores currentTranslation along translation2 axis value whitout initialPosition.
    /// </summary>
    private float currentPositionAxis2;

    /// <summary>
    /// Real current translation along translation axis1;
    /// </summary>
    public float CurrentRealPositionAxis1 => currentPositionAxis1;

    /// <summary>
    /// Real current translation along translation axis2;
    /// </summary>
    public float CurrentRealPositionAxis2 => currentPositionAxis2;

    /// <summary>
    /// Plane contact angle without adding initialAngle.
    /// </summary>

    private float currentAngle;

    /// <summary>
    /// Plane contact current Angle;
    /// </summary>
    public float CurrentRealAngle => currentAngle + initialAngle;

    #endregion

    #endregion

    #region AbstractManipulationComponent

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationPlaneContactMessage)
        {
            operation = new PlaneContactOperation(message, this);
            operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationPlaneContactMessage are supported for " + GetType() + " component");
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
        var user = interaction.user as UMI3DCollaborationUser;
        OnManipulationStart(user);
        onHoldCoroutine = ((AbstractAsset)collection).StartCoroutine(OnHold(user, interaction.boneType));
    }

    /// <summary>
    /// Moves (and rotates if enabled) the object while users are holding the interaction.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    private IEnumerator OnHold(UMI3DCollaborationUser user, uint boneType)
    {
        float time = Time.time;

        bool areFirstValuesIntialized = false;
        Vector3 lastPosition = Vector3.zero;
        Quaternion lastRotation = Quaternion.identity;

        Vector3 worldRotationAxis = WorldRotationAxis.normalized;
        Vector3 worldTranslationAxis1 = ((AbstractAsset)collection).transform.TransformDirection(TranslationAxis1);
        Vector3 worldTranslationAxis2 = ((AbstractAsset)collection).transform.TransformDirection(TranslationAxis2);

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (!areFirstValuesIntialized)
            {
                areFirstValuesIntialized = true;
                lastPosition = bone.position;
                lastRotation = bone.rotation;
            }
            else
            {
                if (worldRotationAxis != Vector3.zero)
                {
                    Vector3 deltaPos = bone.position - lastPosition;
                    float deltaPosAxis1 = Vector3.Dot(deltaPos, worldTranslationAxis1);
                    float deltaPosAxis2 = Vector3.Dot(deltaPos, worldTranslationAxis2);

                    currentPositionAxis1 = Mathf.Clamp(currentPositionAxis1 + deltaPosAxis1, distanceRangeAxis1.x, distanceRangeAxis1.y);
                    currentPositionAxis2 = Mathf.Clamp(currentPositionAxis2 + deltaPosAxis2, distanceRangeAxis2.x, distanceRangeAxis2.y);

                    if (enableRotation)
                    {
                        Quaternion deltaRot = bone.rotation * Quaternion.Inverse(lastRotation);

                        deltaRot.ToAngleAxis(out float deltaAngle, out Vector3 rotationAxis);
                        float deltaRotation = Vector3.Project(rotationAxis.normalized * deltaAngle, worldRotationAxis).magnitude;

                        if (Vector3.Dot(rotationAxis.normalized * deltaAngle, worldRotationAxis) < 0)
                            deltaRotation *= -1f;

                        currentAngle = Mathf.Clamp(currentAngle + deltaRotation, angularRange.x, angularRange.y);
                    }

                    if (Time.time > time + sendDataFramerate)
                    {
                        time = Time.time;

                        OnValueChange();
                    }
                }

                lastPosition = bone.position;
                lastRotation = bone.rotation;
            }
            yield return null;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        OnManipulationEnd();

        if (onHoldCoroutine != null)
            ((AbstractAsset)collection).StopCoroutine(onHoldCoroutine);

        PlayAPI.OnComponentModified(this);

        OnValueChange();
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>();


        if (enableRotation)
            operations.Add(collection.AddRotationDelta(this, Quaternion.Euler(((AbstractAsset)collection).Rotation) * RotationAxis.normalized * CurrentRealAngle, !IsUserManipulating));

        operations.Add(collection.AddPositionDelta(this, Quaternion.Euler(((AbstractAsset)collection).Rotation) * (translationAxis1.normalized * CurrentRealPositionAxis1 + translationAxis2.normalized * CurrentRealPositionAxis2), !IsUserManipulating));

        if (positionAxis1Topic != null)
            positionAxis1Topic.Value = new JSONObject(CurrentRealPositionAxis1);
        if (positionAxis2Topic != null)
            positionAxis2Topic.Value = new JSONObject(CurrentRealPositionAxis2);
        if (angleTopic != null)
            angleTopic.Value = new JSONObject(CurrentRealAngle);

        return operations;
    }

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <param name="epsilon"></param>
    /// <param name="targetAngle"></param>
    /// <param name="epsilonAngle"></param>
    /// <returns></returns>
    public void MoveTo(UMI3DCollaborationUser user, Vector2 targetPosition, float epsilon, float targetAngle, float epsilonAngle)
    {
        if (pickCoroutine != null)
            (collection as AbstractAsset).StopCoroutine(pickCoroutine);

        pickCoroutine = (collection as AbstractAsset).StartCoroutine(MoveToCoroutine(user, targetPosition, epsilon, targetAngle, epsilonAngle));
    }

    /// <summary>
    /// Coroutine for <see cref="MoveTo(UMI3DCollaborationUser, Vector2, float, float, float)"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targetPosition"></param>
    /// <param name="epsilon"></param>
    /// <param name="targetAngle"></param>
    /// <param name="epsilonAngle"></param>
    /// <returns></returns>
    public IEnumerator MoveToCoroutine(UMI3DCollaborationUser user, Vector2 targetPosition, float epsilon, float targetAngle, float epsilonAngle)
    {
        if ((distanceRangeAxis1.x <= targetPosition.x && targetPosition.x <= distanceRangeAxis1.y) &&
            (distanceRangeAxis2.x <= targetPosition.y && targetPosition.y <= distanceRangeAxis2.y) &&
            (angularRange.x <= targetAngle && targetAngle <= angularRange.y))
        {
            OnManipulationStart(user);

            var wait = new WaitForSeconds(sendDataFramerate);

            float step = translationSpeed * sendDataFramerate;

            while (Vector3.Distance(targetPosition, new Vector2(currentPositionAxis1, currentPositionAxis2)) > epsilon || (Mathf.Abs(targetAngle - CurrentRealAngle) > epsilonAngle))
            {
                var currentPosition = new Vector2(currentPositionAxis1, currentPositionAxis2);
                var smoothPosition = Vector2.MoveTowards(currentPosition, targetPosition, step);

                currentPositionAxis1 = Mathf.Clamp(smoothPosition.x, distanceRangeAxis1.x, distanceRangeAxis1.y);
                currentPositionAxis2 = Mathf.Clamp(smoothPosition.y, distanceRangeAxis2.x, distanceRangeAxis2.y);


                float smoothRotation = Mathf.Lerp(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
                currentAngle = Mathf.Clamp(smoothRotation, angularRange.x, angularRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));
                yield return wait;
            }

            OnManipulationEnd();

            currentPositionAxis1 = targetPosition.x;
            currentPositionAxis2 = targetPosition.y;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }

        yield return null;

        pickCoroutine = null;
    }

    #endregion

    #region Abstract Component Methods

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        interactable.Display.name = "Plane contact";

        grabEvent.Display.name = "Manipulate plane contact";
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void OnValueChange()
    {
        //If users are manipulating, transactions do not need to be reliable (expect for the last frame of the interaction).

        Transaction transaction = TransactionHelper.Create(IsUserManipulating ? false : true);
        transaction.AddIfNotNull(GetOnValueChangedUMI3DOperations());
        TransactionHelper.Dispatch(transaction);
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        if (message is InformationManipulationPlaneContactMessage informationPlaneContactMsg)
        {
            SetTranslationAxis1(informationPlaneContactMsg.translationAxis1, false);
            SetTranslationAxis2(informationPlaneContactMsg.translationAxis2, false);
            SetDistanceRangeAxis1(informationPlaneContactMsg.distanceRangeAxis1, false);
            SetDistanceRangeAxis2(informationPlaneContactMsg.distanceRangeAxis2, false);
            SetAngularRange(informationPlaneContactMsg.angularRange, false);
            SetInitialPositionAxis1(informationPlaneContactMsg.initialPositionAxis1, false);
            SetInitialPositionAxis2(informationPlaneContactMsg.initialPositionAxis2, false);
            SetEnableRotation(informationPlaneContactMsg.enableRotation, false);
            SetInitialAngle(informationPlaneContactMsg.initialAngle, false);
            SetValueClampAndNotifyIfChanged(ref translationSpeed, informationPlaneContactMsg.translationSpeed, 0, Mathf.Infinity);
            SetValueClampAndNotifyIfChanged(ref rotationSpeed, informationPlaneContactMsg.rotationSpeed, 0, Mathf.Infinity);
        }
        else if (message is SetManipulationTranslationAxis1Message translationAxis1Msg)
        {
            SetTranslationAxis1(translationAxis1Msg.axis);
        }
        else if (message is SetManipulationTranslationAxis1XMessage translationAxis1XMsg)
        {
            SetTranslationAxis1X(translationAxis1XMsg.axisX);
        }
        else if (message is SetManipulationTranslationAxis1YMessage translationAxis1YMsg)
        {
            SetTranslationAxis1Y(translationAxis1YMsg.axisY);
        }
        else if (message is SetManipulationTranslationAxis1ZMessage translationAxis1ZMsg)
        {
            SetTranslationAxis1Z(translationAxis1ZMsg.axisZ);
        }
        else if (message is SetManipulationTranslationAxis2Message translationAxis2Msg)
        {
            SetTranslationAxis2(translationAxis2Msg.axis);
        }
        else if (message is SetManipulationTranslationAxis2XMessage translationAxis2XMsg)
        {
            SetTranslationAxis2X(translationAxis2XMsg.axisX);
        }
        else if (message is SetManipulationTranslationAxis2YMessage translationAxis2YMsg)
        {
            SetTranslationAxis2Y(translationAxis2YMsg.axisY);
        }
        else if (message is SetManipulationTranslationAxis2ZMessage translationAxis2ZMsg)
        {
            SetTranslationAxis2Z(translationAxis2ZMsg.axisZ);
        }
        else if (message is SetManipulationDistanceRangeAxis1Message distanceRangeAxis1Msg)
        {
            SetDistanceRangeAxis1(distanceRangeAxis1Msg.distanceRange);
        }
        else if (message is SetManipulationDistanceRangeAxis1MinMessage distanceRangeAxis1MinMsg)
        {
            SetDistanceRangeAxis1Min(distanceRangeAxis1MinMsg.min);
        }
        else if (message is SetManipulationDistanceRangeAxis1MaxMessage distanceRangeAxis1MaxMsg)
        {
            SetDistanceRangeAxis1Max(distanceRangeAxis1MaxMsg.max);
        }
        else if (message is SetManipulationAngularRangeAxis1Message angularRangeAxis1Msg)
        {
            SetAngularRange(angularRangeAxis1Msg.angularRange);
        }
        else if (message is SetManipulationAngularRangeAxis1MinMessage angularRangeAxis1MinMsg)
        {
            SetAngularRangeMin(angularRangeAxis1MinMsg.min);
        }
        else if (message is SetManipulationAngularRangeAxis1MaxMessage angularRangeAxis1MaxMsg)
        {
            SetAngularRangeMax(angularRangeAxis1MaxMsg.max);
        }
        else if (message is SetManipulationDistanceRangeAxis2Message distanceRangeAxis2Msg)
        {
            SetDistanceRangeAxis2(distanceRangeAxis2Msg.distanceRange);
        }
        else if (message is SetManipulationDistanceRangeAxis2MinMessage distanceRangeAxis2MinMsg)
        {
            SetDistanceRangeAxis2Min(distanceRangeAxis2MinMsg.min);
        }
        else if (message is SetManipulationDistanceRangeAxis2MaxMessage distanceRangeAxis2MaxMsg)
        {
            SetDistanceRangeAxis2Max(distanceRangeAxis2MaxMsg.max);
        }
        else if (message is SetManipulationInitialPositionAxis1Message initialPos1Msg)
        {
            SetInitialPositionAxis1(initialPos1Msg.initialPosition);
        }
        else if (message is SetManipulationInitialPositionAxis2Message initialPos2Msg)
        {
            SetInitialPositionAxis2(initialPos2Msg.initialPosition);
        }
        else if (message is SetManipulationInitialAngleAxis1Message intialAngleMsg)
        {
            SetInitialAngle(intialAngleMsg.initialAngle);
        }
        else if (message is SetEnableRotationPlaneContactMessage enableRotationMsg)
        {
            SetEnableRotation(enableRotationMsg.enable);
        }
        else if (message is SetTranslationSpeedManipulationMessage setTranslationSpeed)
        {
            SetValueClampAndNotifyIfChanged(ref translationSpeed, setTranslationSpeed.speed, 0, Mathf.Infinity);
        }
        else if (message is SetRotationSpeedManipulationMessage setRotationSpeed)
        {
            SetValueClampAndNotifyIfChanged(ref rotationSpeed, setRotationSpeed.speed, 0, Mathf.Infinity);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationPlaneContact();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationPlaneContact component)
        {
            CloneCommonData(component);

            component.translationAxis1 = translationAxis1;
            component.translationAxis2 = translationAxis2;
            component.distanceRangeAxis1 = distanceRangeAxis1;
            component.distanceRangeAxis2 = distanceRangeAxis2;
            component.initialAngle = initialAngle;
            component.enableRotation = enableRotation;
        }
    }

    #endregion

    #region Setters

    private void SetTranslationAxis1(Vector3 v, bool update = true)
    {
        if (translationAxis1 != v)
        {
            translationAxis1 = v;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis1 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis1X(float x)
    {
        if (translationAxis1.x != x)
        {
            translationAxis1.x = x;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis1 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis1Y(float y)
    {
        if (translationAxis1.y != y)
        {
            translationAxis1.y = y;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis1 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis1Z(float z)
    {
        if (translationAxis1.z != z)
        {
            translationAxis1.z = z;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis1 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis2(Vector3 v, bool update = true)
    {
        if (translationAxis2 != v)
        {
            translationAxis2 = v;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis2 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis2X(float x)
    {
        if (translationAxis2.x != x)
        {
            translationAxis2.x = x;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis2 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis2Y(float y)
    {
        if (translationAxis2.y != y)
        {
            translationAxis2.y = y;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis2 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationAxis2Z(float z)
    {
        if (translationAxis2.z != z)
        {
            translationAxis2.z = z;

            ((AbstractAsset)collection).LockPosition(this, (translationAxis2 != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeAxis1(Vector2 v, bool update = true)
    {
        if (distanceRangeAxis1 != v)
        {
            distanceRangeAxis1 = v;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeAxis1Min(float x)
    {
        if (distanceRangeAxis1.x != x)
        {
            distanceRangeAxis1.x = x;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeAxis1Max(float y)
    {
        if (distanceRangeAxis1.y != y)
        {
            distanceRangeAxis1.y = y;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeAxis2(Vector2 v, bool update = true)
    {
        if (distanceRangeAxis2 != v)
        {
            distanceRangeAxis2 = v;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeAxis2Min(float x)
    {
        if (distanceRangeAxis2.x != x)
        {
            distanceRangeAxis2.x = x;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeAxis2Max(float y)
    {
        if (distanceRangeAxis2.y != y)
        {
            distanceRangeAxis2.y = y;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRange(Vector2 v, bool update = true)
    {
        if (angularRange != v)
        {
            angularRange = v;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRangeMin(float x)
    {
        if (angularRange.x != x)
        {
            angularRange.x = x;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRangeMax(float y)
    {
        if (angularRange.y != y)
        {
            angularRange.y = y;

            PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialPositionAxis1(float a, bool update = true)
    {
        if (currentPositionAxis1 != a)
        {
            if (a <= distanceRangeAxis1.x)
                currentPositionAxis1 = distanceRangeAxis1.x;
            else if (a >= distanceRangeAxis1.y)
                currentPositionAxis1 = distanceRangeAxis1.y;
            else
                currentPositionAxis1 = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialPositionAxis2(float a, bool update = true)
    {
        if (currentPositionAxis2 != a)
        {
            if (a <= distanceRangeAxis2.x)
                currentPositionAxis2 = distanceRangeAxis2.x;
            else if (a >= distanceRangeAxis2.y)
                currentPositionAxis2 = distanceRangeAxis2.y;
            else
                currentPositionAxis2 = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialAngle(float a, bool update = true)
    {
        if (initialAngle != a)
        {
            if (a <= angularRange.x)
                initialAngle = angularRange.x;
            else if (a >= angularRange.y)
                initialAngle = angularRange.y;
            else
                initialAngle = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetEnableRotation(bool b, bool update = true)
    {
        if (enableRotation != b)
        {
            enableRotation = b;
            if (!b)
                SetInitialAngle(0);
            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void SetTopics()
    {
        if (thing != null)
        {
            angleTopic = new GenericTopic
            {
                Description = "Angle",
                MetaData = null,
                Name = "Angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(currentAngle)
            };

            thing.LoadEntry(angleTopic);

            positionAxis1Topic = new GenericTopic
            {
                Description = "PositionX",
                MetaData = null,
                Name = "PositionX",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(CurrentRealPositionAxis1)
            };

            thing.LoadEntry(positionAxis1Topic);

            positionAxis2Topic = new GenericTopic
            {
                Description = "PositionY",
                MetaData = null,
                Name = "PositionY",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(CurrentRealPositionAxis2)
            };

            thing.LoadEntry(positionAxis2Topic);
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
        var asset = (AbstractAsset)collection;

        var msg = new InformationManipulationPlaneContactMessage
        {
            translationAxis1 = translationAxis1,
            translationAxis2 = translationAxis2,
            distanceRangeAxis1 = distanceRangeAxis1,
            distanceRangeAxis2 = distanceRangeAxis2,
            angularRange = angularRange,
            initialPositionAxis1 = CurrentRealPositionAxis1,
            initialPositionAxis2 = CurrentRealPositionAxis2,
            initialAngle = initialAngle,
            enableRotation = enableRotation,
            worldMovementCenter = WorldMovementCenter,
            worldTranslationAxis1 = asset.transform.TransformDirection(TranslationAxis1),
            worldTranslationAxis2 = asset.transform.TransformDirection(TranslationAxis2),
            translationSpeed = translationSpeed,
            rotationSpeed = rotationSpeed
        };

        SetInformationMessage(msg);

        return msg;
    }

    #endregion
}

#region Message


public class InformationManipulationPlaneContactMessage : InformationManipulationMessage
{
    public SerializableVector3 worldMovementCenter = Vector3.zero;

    public SerializableVector3 translationAxis1 = Vector3.right;

    public SerializableVector3 worldTranslationAxis1 = Vector3.right;

    public SerializableVector3 translationAxis2 = Vector3.forward;

    public SerializableVector3 worldTranslationAxis2 = Vector3.forward;

    public SerializableVector2 distanceRangeAxis1 = new Vector2(0, 1);

    public SerializableVector2 distanceRangeAxis2 = new Vector2(0, 1);

    public SerializableVector2 angularRange = new Vector2(0, 90);

    public float initialPositionAxis1;

    public float initialPositionAxis2;

    public float initialAngle;

    public bool enableRotation = false;

    public float translationSpeed;

    public float rotationSpeed;
}

public class SetEnableRotationPlaneContactMessage : AbstractComponentMessage
{
    public bool enable;
}


#endregion