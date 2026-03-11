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
/// This component enables users to add a helical linkage to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Helical")]
public class ComponentManipulationHelical : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    #region Helical parameters

    /// <summary>
    /// Translation center.
    /// </summary>
    private Vector3 translationCenter = Vector3.zero;

    /// <summary>
    /// Translation axis.
    /// </summary>
    private Vector3 translationAxis = Vector3.right;

    /// <summary>
    /// helical range, in meters (from <see cref="translationCenter"/>).
    /// </summary>
    private Vector2 distanceRange = new Vector2(0, 1);

    /// <summary>
    /// Defines a speed when this slider translates by itself.
    /// </summary>
    private float translationSpeed = 0;

    /// <summary>
    /// Helical screwPitch, in meters.
    /// </summary>
    private float screwPitch = 0.1f;

    /// <summary>
    /// Define how users interacts with the component.
    /// </summary>
    private HelicalInteractionMode interactionMode;

    /// <summary>
    /// If <see cref="interactionMode"/> is set to rotation , defines how users rotate the component.
    /// </summary>
    private RotationMode rotationMode;

    /// <summary>
    /// Minimum delay between 2 updates sent to the server.
    /// </summary>
    private readonly float sendDataFramerate = 1 / 25f;

    /// <summary>
    /// A tolerance to define that <see cref="translationAxis"/> and user's wrist are aligned.
    /// </summary>
    private readonly float angularWristTolerance = 30;

    #endregion

    #region Helical Data

    /// <summary>
    /// DataEntry for helical position. Not null once this object has a Thing not null. Stores <see cref="CurrentRealTranslation"/>
    /// </summary>
    private GenericTopic positionTopic;

    /// <summary>
    /// Stores currentTranslation along translation axis value whitout initialPosition.
    /// </summary>
    private float currentPosition;

    /// <summary>
    /// Real current translation along translation axis;
    /// </summary>
    public float CurrentRealPosition => currentPosition;


    /// <summary>
    /// DataEntry for helical angle. Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic angleTopic;

    /// <summary>
    /// Real current Angle;
    /// </summary>
    public float CurrentRealAngle
    {
        get;
        set;
    }

    /// <summary>
    /// Gameobject to help rotating the AbstractAsset which has this component with transaltionCenter and translationAxis.
    /// </summary>
    private GameObject helper;

    /// <summary>
    /// This object represents the target rotation and position of the AbstractAsset to avoid a lot of transform.SetParent.
    /// </summary>
    private GameObject helicalTargetTransform;
    private GameObject screwHelper;

    #endregion

    #endregion

    #region Abstract Manipulation Component

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationHelicalMessage)
        {
            operation = new HelicalOperation(message, this);
            operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationHelicalMessage are supported for " + GetType() + " component");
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

    private bool areFirstValuesInitialzed = false;
    private Quaternion lastRotation = Quaternion.identity;
    private Vector3 lastPosition = Vector3.zero;
    private Vector3 lastHitPoint = Vector3.zero;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    private IEnumerator OnHold(UMI3DCollaborationUser user, uint boneType)
    {
        float time = Time.time;

        Vector3 worldRotationAxis = ((AbstractAsset)collection).transform.TransformDirection(translationAxis).normalized;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (interactionMode == HelicalInteractionMode.Translation)
            {
                if (!areFirstValuesInitialzed)
                {
                    lastPosition = bone.position;
                    areFirstValuesInitialzed = true;
                }
                else
                {
                    float deltaPos = Vector3.Dot((bone.position - lastPosition), ((AbstractAsset)collection).transform.TransformDirection(translationAxis.normalized));

                    Translate(deltaPos);

                    lastPosition = bone.position;
                }

            }
            else
            {
                if (rotationMode == RotationMode.WithWrist)
                    RotateWithWrist(bone.rotation, worldRotationAxis);
                else if (rotationMode == RotationMode.WithHand)
                    RotateWithHand(bone.position);
            }

            if (Time.time > time + sendDataFramerate)
            {
                time = Time.time;

                OnValueChange();
            }

            yield return null;
        }
    }

    /// <summary>
    /// Rotates the Abstract Asset based on a wrist twist.
    /// </summary>
    /// <param name="boneWorldRotation"></param>
    /// <param name="worldRotationAxis"></param>
    private void RotateWithWrist(Quaternion boneWorldRotation, Vector3 worldRotationAxis)
    {
        if (!areFirstValuesInitialzed)
        {
            lastRotation = boneWorldRotation;
            areFirstValuesInitialzed = true;
        }
        else
        {
            Quaternion deltaRot = boneWorldRotation * Quaternion.Inverse(lastRotation);

            deltaRot.ToAngleAxis(out float deltaAngle, out Vector3 rotationAxis);
            float deltaRotation = Vector3.Project(rotationAxis.normalized * deltaAngle, worldRotationAxis).magnitude;

            if (Vector3.Dot(rotationAxis.normalized * deltaAngle, worldRotationAxis) < 0)
                deltaRotation *= -1f;

            Rotate(deltaRotation);

            lastRotation = boneWorldRotation;
        }
    }

    /// <summary>
    /// Rotates the Abstract Asset based on a hand movement around the axis.
    /// </summary>
    /// <param name="boneWorldPosition"></param>
    private void RotateWithHand(Vector3 boneWorldPosition)
    {
        Vector3 movementWorldDirection = ((AbstractAsset)collection).transform.TransformDirection(translationAxis).normalized;
        Vector3 movementWorldCenter = ((AbstractAsset)collection).transform.TransformPoint(translationCenter);

        var interactionPlane1 = new Plane(movementWorldDirection, movementWorldCenter + movementWorldDirection * distanceRange.x);
        var interactionPlane2 = new Plane(movementWorldDirection, movementWorldCenter + movementWorldDirection * distanceRange.y);

        var ray = new Ray(boneWorldPosition, movementWorldDirection);

        if (interactionPlane1.Raycast(ray, out float enter))
        {
            Rotate(ray, enter, movementWorldDirection);
        }
        else if (interactionPlane2.Raycast(ray, out float enter2))
        {

            Rotate(ray, enter2, movementWorldDirection);
        }
    }

    private void Rotate(Ray ray, float enter, Vector3 movementWorldDirection)
    {
        Vector3 hitPoint = ray.GetPoint(enter);

        if (!areFirstValuesInitialzed)
        {
            lastHitPoint = hitPoint;
            areFirstValuesInitialzed = true;
        }
        else
        {
            float deltaAngle = Vector3.SignedAngle(lastHitPoint - helper.transform.position, hitPoint - helper.transform.position, movementWorldDirection);

            Rotate(deltaAngle);

            lastHitPoint = hitPoint;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        var asset = ((AbstractAsset)collection);

        OnManipulationEnd();

        if (onHoldCoroutine != null)
            asset.StopCoroutine(onHoldCoroutine);

        areFirstValuesInitialzed = false;

        PlayAPI.OnComponentModified(this);

        OnValueChange();
    }

    /// <summary>
    /// Performs a delta translation (an rotates at the same time according to <see cref="screwPitch"/>
    /// </summary>
    /// <param name="deltaPos"></param>
    private void Translate(float deltaPos)
    {
        float previousPosition = currentPosition;

        currentPosition = Mathf.Clamp(currentPosition + deltaPos, distanceRange.x, distanceRange.y);

        float realDelta = currentPosition - previousPosition;
        CurrentRealAngle += screwPitch != 0 ? 360 * (realDelta / screwPitch) : 0;
    }

    /// <summary>
    /// Performs a delta rotation (an translates at the same time according to <see cref="screwPitch"/>
    /// </summary>
    /// <param name="deltaPos"></param>
    private void Rotate(float deltaAngle)
    {
        float deltaPos = screwPitch != 0 ? -(deltaAngle / 360) * screwPitch : 0;
        Translate(deltaPos);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>();

        var asset = ((AbstractAsset)collection);

        //1.Compute rotation without axe center offset.
        screwHelper.transform.localPosition = asset.Position;
        screwHelper.transform.localEulerAngles = asset.Rotation;
        screwHelper.transform.Rotate(translationAxis, -CurrentRealAngle);

        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, screwHelper.transform.localRotation.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, screwHelper.transform.localRotation.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, screwHelper.transform.localRotation.eulerAngles.z));

        operations.Add(collection.AddRotationDelta(this, diffAngle, !IsUserManipulating));

        helper.transform.SetParent(asset.transform.parent);
        helper.transform.localPosition = asset.Position;
        helper.transform.localRotation = Quaternion.Euler(asset.Rotation);
        Vector3 centerOffset = helper.transform.TransformDirection(translationCenter);
        Vector3 v = helper.transform.position;

        helper.transform.LookAt(helper.transform.position + asset.transform.TransformDirection(translationAxis));

        helper.transform.position += centerOffset;

        helicalTargetTransform.transform.position = v;

        helper.transform.Rotate(helper.transform.forward, CurrentRealAngle, Space.World);

        Vector3 position = helicalTargetTransform.transform.position;

        Vector3 delta = helper.transform.parent.InverseTransformPoint(position) - asset.Position;

        if (angleTopic != null)
            angleTopic.Value = new JSONObject(CurrentRealAngle);

        //Translation operation
        operations.Add(collection.AddPositionDelta(this, delta + Quaternion.Euler(((AbstractAsset)collection).Rotation) * (translationAxis.normalized * CurrentRealPosition), !IsUserManipulating));

        if (angleTopic != null)
            angleTopic.Value = new JSONObject(CurrentRealAngle);

        if (positionTopic != null)
            positionTopic.Value = new JSONObject(CurrentRealPosition);

        return operations;
    }

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <returns></returns>
    public void MoveTo(UMI3DCollaborationUser user, float targetPosition, float epsilon)
    {
        if (pickCoroutine != null)
            (collection as AbstractAsset).StopCoroutine(pickCoroutine);

        pickCoroutine = (collection as AbstractAsset).StartCoroutine(MoveToCoroutine(user, targetPosition, epsilon));
    }

    /// <summary>
    /// Coroutine for <see cref="MoveTo(UMI3DCollaborationUser, float, float)"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targetPosition"></param>
    /// <param name="epsilon"></param>
    /// <returns></returns>
    private IEnumerator MoveToCoroutine(UMI3DCollaborationUser user, float targetPosition, float epsilon)
    {
        if (distanceRange.x <= targetPosition && targetPosition <= distanceRange.y)
        {
            OnManipulationStart(user);

            float step = translationSpeed * sendDataFramerate;

            var wait = new WaitForSeconds(sendDataFramerate);

            while (Mathf.Abs(targetPosition - CurrentRealPosition) > epsilon)
            {
                float smoothPosition = Mathf.MoveTowards(currentPosition, targetPosition, step);

                Translate(smoothPosition - currentPosition);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));

                yield return wait;
            }

            OnManipulationEnd();

            Translate(targetPosition - currentPosition);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }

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
        Transform assetTransform = ((AbstractAsset)collection).transform;
        helper = new GameObject("helicalHelper");
        helper.transform.SetParent(assetTransform);
        helper.transform.localPosition = Vector3.zero;

        helicalTargetTransform = new GameObject("helicalargetTransform");
        helicalTargetTransform.transform.SetParent(helper.transform);
        helicalTargetTransform.transform.localPosition = Vector3.zero;
        helicalTargetTransform.transform.localRotation = Quaternion.identity;

        screwHelper = new GameObject("screwHelper");
        screwHelper.transform.SetParent(assetTransform.parent);

        base.Setup(collection);

        interactable.Display.name = "Helical";

        grabEvent.Display.name = "Manipulate helical";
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

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        if (message is InformationManipulationHelicalMessage informationHelicalMsg)
        {
            SetTranslationCenter(informationHelicalMsg.translationCenter, false);
            SetAxe(informationHelicalMsg.translationAxis, false);
            SetInitialPosition(informationHelicalMsg.initialPosition, false);
            SetDistanceRange(informationHelicalMsg.distanceRange, false);
            SetScrewPitch(informationHelicalMsg.screwPitch, false);
            SetRotationMode(informationHelicalMsg.rotationMode, false);
            SetInteractionMode(informationHelicalMsg.interactionMode, false);
            SetValueClampAndNotifyIfChanged(ref translationSpeed, informationHelicalMsg.translationSpeed, 0, Mathf.Infinity);
        }
        else if (message is SetManipulationCenterMessage centerMessage)
        {
            SetTranslationCenter(centerMessage.center);
        }
        else if (message is SetManipulationCenterXMessage centerXMessage)
        {
            SetTranslationCenterX(centerXMessage.centerX);
        }
        else if (message is SetManipulationCenterYMessage centerYMessage)
        {
            SetTranslationCenterY(centerYMessage.centerY);
        }
        else if (message is SetManipulationCenterZMessage centerZMessage)
        {
            SetTranslationCenterZ(centerZMessage.centerZ);
        }
        else if (message is SetManipulationTranslationAxis1Message translationAxisMsg)
        {
            SetAxe(translationAxisMsg.axis);
        }
        else if (message is SetManipulationTranslationAxis1XMessage translationAxisXMsg)
        {
            SetAxeX(translationAxisXMsg.axisX);
        }
        else if (message is SetManipulationTranslationAxis1YMessage translationAxisYMsg)
        {
            SetAxeY(translationAxisYMsg.axisY);
        }
        else if (message is SetManipulationTranslationAxis1ZMessage translationAxisZMsg)
        {
            SetAxeZ(translationAxisZMsg.axisZ);
        }
        else if (message is SetManipulationDistanceRangeAxis1Message distanceRangeMsg)
        {
            SetDistanceRange(distanceRangeMsg.distanceRange);
        }
        else if (message is SetManipulationDistanceRangeAxis1MinMessage distanceRangeMinMsg)
        {
            SetDistanceRangeMin(distanceRangeMinMsg.min);
        }
        else if (message is SetManipulationDistanceRangeAxis1MaxMessage distanceRangeMaxMsg)
        {
            SetDistanceRangeMax(distanceRangeMaxMsg.max);
        }
        else if (message is SetManipulationInitialPositionAxis1Message initialPositionMsg)
        {
            SetInitialPosition(initialPositionMsg.initialPosition);
        }
        else if (message is SetHelicalScrewPitchMessage screwPitchMsg)
        {
            SetScrewPitch(screwPitchMsg.screwPitch);
        }
        else if (message is SetHelicalInteractionModeMessage interatcionModeMsg)
        {
            SetInteractionMode(interatcionModeMsg.interactionMode);
        }
        else if (message is SetHelicalRotationModeMessage rotationModeMsg)
        {
            SetRotationMode(rotationModeMsg.rotationMode);
        } else if (message is SetTranslationSpeedManipulationMessage translationSpeedManipulationMsg)
        {
            SetValueClampAndNotifyIfChanged(ref translationSpeed, translationSpeedManipulationMsg.speed, 0, Mathf.Infinity);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationHelical();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationHelical component)
        {
            CloneCommonData(component);

            component.translationCenter = translationCenter;
            component.translationAxis = translationAxis;
            component.distanceRange = distanceRange;
            component.screwPitch = screwPitch;
            component.interactionMode = interactionMode;
            component.rotationMode = rotationMode;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(helper);
        Object.Destroy(helicalTargetTransform);
        Object.Destroy(screwHelper);
    }

    #endregion

    #region Setters

    private void SetTranslationCenter(Vector3 v, bool update = true)
    {
        if (translationCenter != v)
        {
            translationCenter = v;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationCenterX(float x)
    {
        if (translationCenter.x != x)
        {
            translationCenter.x = x;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationCenterY(float y)
    {
        if (translationCenter.y != y)
        {
            translationCenter.y = y;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationCenterZ(float z)
    {
        if (translationCenter.z != z)
        {
            translationCenter.z = z;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != translationAxis)
        {
            translationAxis = v;

            ((AbstractAsset)collection).LockRotation(this, translationAxis);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeX(float x)
    {
        if (translationAxis.x != x)
        {
            translationAxis.x = x;

            ((AbstractAsset)collection).LockPosition(this, translationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (translationAxis.y != y)
        {
            translationAxis.y = y;

            ((AbstractAsset)collection).LockPosition(this, translationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (translationAxis.z != z)
        {
            translationAxis.z = z;

            ((AbstractAsset)collection).LockPosition(this, translationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRange(Vector2 range, bool update = true)
    {
        if (range != distanceRange)
        {
            distanceRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeMin(float min)
    {
        if (min != distanceRange.x)
        {
            distanceRange.x = min;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeMax(float max)
    {
        if (max != distanceRange.y)
        {
            distanceRange.y = max;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialPosition(float a, bool update = true)
    {
        if (currentPosition != a)
        {
            if (a <= distanceRange.x)
                currentPosition = distanceRange.x;
            else if (a >= distanceRange.y)
                currentPosition = distanceRange.y;
            else
                currentPosition = a;

            CurrentRealAngle = screwPitch != 0 ? 360 * (currentPosition / screwPitch) : 0;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetScrewPitch(float pitch, bool update = true)
    {
        if (screwPitch != pitch)
        {
            screwPitch = pitch;
            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationMode(RotationMode mode, bool update = true)
    {
        if (rotationMode != mode)
        {
            rotationMode = mode;
            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetInteractionMode(HelicalInteractionMode mode, bool update = true)
    {
        if (mode != interactionMode)
        {
            interactionMode = mode;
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
                Value = new JSONObject(CurrentRealAngle)
            };

            thing.LoadEntry(angleTopic);

            positionTopic = new GenericTopic
            {
                Description = "PositionX",
                MetaData = null,
                Name = "PositionX",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(CurrentRealPosition)
            };

            thing.LoadEntry(positionTopic);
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
        var msg = new InformationManipulationHelicalMessage
        {
            translationCenter = translationCenter,
            translationAxis = translationAxis,
            distanceRange = distanceRange,
            initialPosition = CurrentRealPosition,
            screwPitch = screwPitch,
            interactionMode = interactionMode,
            rotationMode = rotationMode,
            worldTranslationAxis = ((AbstractAsset)collection).transform.TransformDirection(translationAxis),
            worldTranslationCenter = helper.transform.position,
            translationSpeed = translationSpeed
        };

        SetInformationMessage(msg);

        return msg;
    }

    #endregion
}

#region Message

public class InformationManipulationHelicalMessage : InformationManipulationMessage
{
    public SerializableVector3 translationCenter = Vector3.zero;

    public SerializableVector3 worldTranslationCenter = Vector3.zero;

    public SerializableVector3 translationAxis = Vector3.right;

    public SerializableVector3 worldTranslationAxis = Vector3.right;

    public float translationSpeed = 0f;

    public SerializableVector2 distanceRange = new Vector2(0, 1);

    public float initialPosition;

    public float screwPitch = 0.1f;

    public HelicalInteractionMode interactionMode = HelicalInteractionMode.Translation;

    public RotationMode rotationMode = RotationMode.WithWrist;
}

public enum HelicalInteractionMode
{
    Rotation,
    Translation
}

public class SetHelicalScrewPitchMessage : AbstractComponentMessage
{
    public float screwPitch = 0;
}

public class SetHelicalInteractionModeMessage : AbstractComponentMessage
{
    public HelicalInteractionMode interactionMode = HelicalInteractionMode.Translation;
}

public class SetHelicalRotationModeMessage : AbstractComponentMessage
{
    public RotationMode rotationMode = RotationMode.WithWrist;
}

#endregion