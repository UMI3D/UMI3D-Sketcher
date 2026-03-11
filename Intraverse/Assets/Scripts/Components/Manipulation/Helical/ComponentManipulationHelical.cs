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
    private Vector2 distanceRange = new(0, 1);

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
    public float CurrentRealPosition => this.currentPosition;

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
        AbstractManipulationOperation operation;
        if (message is InformationOperationHelicalMessage)
        {
            operation = new HelicalOperation(message, this);
            this.operations.Add(operation.Id, operation);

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
        this.onHoldCoroutine = ((AbstractAsset)this.collection).StartCoroutine(OnHold(user, interaction.boneType));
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

        Vector3 worldRotationAxis = ((AbstractAsset)this.collection).transform.TransformDirection(this.translationAxis).normalized;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (this.interactionMode == HelicalInteractionMode.Translation)
            {
                if (!this.areFirstValuesInitialzed)
                {
                    this.lastPosition = bone.position;
                    this.areFirstValuesInitialzed = true;
                }
                else
                {
                    float deltaPos = Vector3.Dot((bone.position - this.lastPosition), ((AbstractAsset)this.collection).transform.TransformDirection(this.translationAxis.normalized));

                    Translate(deltaPos);

                    this.lastPosition = bone.position;
                }
            }
            else
            {
                if (this.rotationMode == RotationMode.WithWrist)
                    RotateWithWrist(bone.rotation, worldRotationAxis);
                else if (this.rotationMode == RotationMode.WithHand)
                    RotateWithHand(bone.position);
            }

            if (Time.time > time + this.sendDataFramerate)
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
        if (!this.areFirstValuesInitialzed)
        {
            this.lastRotation = boneWorldRotation;
            this.areFirstValuesInitialzed = true;
        }
        else
        {
            Quaternion deltaRot = boneWorldRotation * Quaternion.Inverse(this.lastRotation);

            deltaRot.ToAngleAxis(out float deltaAngle, out Vector3 rotationAxis);
            float deltaRotation = Vector3.Project(rotationAxis.normalized * deltaAngle, worldRotationAxis).magnitude;

            if (Vector3.Dot(rotationAxis.normalized * deltaAngle, worldRotationAxis) < 0)
                deltaRotation *= -1f;

            Rotate(deltaRotation);

            this.lastRotation = boneWorldRotation;
        }
    }

    /// <summary>
    /// Rotates the Abstract Asset based on a hand movement around the axis.
    /// </summary>
    /// <param name="boneWorldPosition"></param>
    private void RotateWithHand(Vector3 boneWorldPosition)
    {
        Vector3 movementWorldDirection = ((AbstractAsset)this.collection).transform.TransformDirection(this.translationAxis).normalized;
        Vector3 movementWorldCenter = ((AbstractAsset)this.collection).transform.TransformPoint(this.translationCenter);

        var interactionPlane1 = new Plane(movementWorldDirection, movementWorldCenter + movementWorldDirection * this.distanceRange.x);
        var interactionPlane2 = new Plane(movementWorldDirection, movementWorldCenter + movementWorldDirection * this.distanceRange.y);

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

        if (!this.areFirstValuesInitialzed)
        {
            this.lastHitPoint = hitPoint;
            this.areFirstValuesInitialzed = true;
        }
        else
        {
            float deltaAngle = Vector3.SignedAngle(this.lastHitPoint - this.helper.transform.position, hitPoint - this.helper.transform.position, movementWorldDirection);

            Rotate(deltaAngle);

            this.lastHitPoint = hitPoint;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        var asset = ((AbstractAsset)this.collection);

        OnManipulationEnd();

        if (this.onHoldCoroutine != null)
            asset.StopCoroutine(this.onHoldCoroutine);

        this.areFirstValuesInitialzed = false;

        PlayAPI.OnComponentModified(this);

        OnValueChange();
    }

    /// <summary>
    /// Performs a delta translation (an rotates at the same time according to <see cref="screwPitch"/>
    /// </summary>
    /// <param name="deltaPos"></param>
    private void Translate(float deltaPos)
    {
        float previousPosition = this.currentPosition;

        this.currentPosition = Mathf.Clamp(this.currentPosition + deltaPos, this.distanceRange.x, this.distanceRange.y);

        float realDelta = this.currentPosition - previousPosition;
        this.CurrentRealAngle += this.screwPitch != 0 ? 360 * (realDelta / this.screwPitch) : 0;
    }

    /// <summary>
    /// Performs a delta rotation (an translates at the same time according to <see cref="screwPitch"/>
    /// </summary>
    /// <param name="deltaPos"></param>
    private void Rotate(float deltaAngle)
    {
        float deltaPos = this.screwPitch != 0 ? -(deltaAngle / 360) * this.screwPitch : 0;
        Translate(deltaPos);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>();

        var asset = ((AbstractAsset)this.collection);

        //1.Compute rotation without axe center offset.
        this.screwHelper.transform.localPosition = asset.Position;
        this.screwHelper.transform.localEulerAngles = asset.Rotation;
        this.screwHelper.transform.Rotate(this.translationAxis, -this.CurrentRealAngle);

        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, this.screwHelper.transform.localRotation.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, this.screwHelper.transform.localRotation.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, this.screwHelper.transform.localRotation.eulerAngles.z));

        operations.Add(this.collection.AddRotationDelta(this, diffAngle, !this.IsUserManipulating));

        this.helper.transform.SetParent(asset.transform.parent);
        this.helper.transform.localPosition = asset.Position;
        this.helper.transform.localRotation = Quaternion.Euler(asset.Rotation);
        Vector3 centerOffset = this.helper.transform.TransformDirection(this.translationCenter);
        Vector3 v = this.helper.transform.position;

        this.helper.transform.LookAt(this.helper.transform.position + asset.transform.TransformDirection(this.translationAxis));

        this.helper.transform.position += centerOffset;

        this.helicalTargetTransform.transform.position = v;

        this.helper.transform.Rotate(this.helper.transform.forward, this.CurrentRealAngle, Space.World);

        Vector3 position = this.helicalTargetTransform.transform.position;

        Vector3 delta = this.helper.transform.parent.InverseTransformPoint(position) - asset.Position;

        if (this.angleTopic != null)
            this.angleTopic.Value = new JSONObject(this.CurrentRealAngle);

        //Translation operation
        operations.Add(this.collection.AddPositionDelta(this, delta + Quaternion.Euler(((AbstractAsset)this.collection).Rotation) * (this.translationAxis.normalized * this.CurrentRealPosition), !this.IsUserManipulating));

        if (this.angleTopic != null)
            this.angleTopic.Value = new JSONObject(this.CurrentRealAngle);

        if (this.positionTopic != null)
            this.positionTopic.Value = new JSONObject(this.CurrentRealPosition);

        return operations;
    }

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <returns></returns>
    public void MoveTo(UMI3DCollaborationUser user, float targetPosition, float epsilon)
    {
        if (this.pickCoroutine != null)
            (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

        this.pickCoroutine = (this.collection as AbstractAsset).StartCoroutine(MoveToCoroutine(user, targetPosition, epsilon));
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
        if (this.distanceRange.x <= targetPosition && targetPosition <= this.distanceRange.y)
        {
            OnManipulationStart(user);

            float step = this.translationSpeed * this.sendDataFramerate;

            var wait = new WaitForSeconds(this.sendDataFramerate);

            while (Mathf.Abs(targetPosition - this.CurrentRealPosition) > epsilon)
            {
                float smoothPosition = Mathf.MoveTowards(this.currentPosition, targetPosition, step);

                Translate(smoothPosition - this.currentPosition);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));

                yield return wait;
            }

            OnManipulationEnd();

            Translate(targetPosition - this.currentPosition);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }

        this.pickCoroutine = null;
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
        this.helper = new GameObject("helicalHelper");
        this.helper.transform.SetParent(assetTransform);
        this.helper.transform.localPosition = Vector3.zero;

        this.helicalTargetTransform = new GameObject("helicalargetTransform");
        this.helicalTargetTransform.transform.SetParent(this.helper.transform);
        this.helicalTargetTransform.transform.localPosition = Vector3.zero;
        this.helicalTargetTransform.transform.localRotation = Quaternion.identity;

        this.screwHelper = new GameObject("screwHelper");
        this.screwHelper.transform.SetParent(assetTransform.parent);

        base.Setup(collection);

        this.interactable.Display.name = "Helical";

        this.grabEvent.Display.name = "Manipulate helical";
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    [System.Obsolete]
    public override void OnValueChange()
    {
        //If users are manipulating, transactions do not need to be reliable (expect for the last frame of the interaction).

        Transaction transaction = TransactionHelper.Create(!this.IsUserManipulating);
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
            SetValueClampAndNotifyIfChanged(ref this.translationSpeed, informationHelicalMsg.translationSpeed, 0, Mathf.Infinity);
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
        }
        else if (message is SetTranslationSpeedManipulationMessage translationSpeedManipulationMsg)
        {
            SetValueClampAndNotifyIfChanged(ref this.translationSpeed, translationSpeedManipulationMsg.speed, 0, Mathf.Infinity);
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

            component.translationCenter = this.translationCenter;
            component.translationAxis = this.translationAxis;
            component.distanceRange = this.distanceRange;
            component.screwPitch = this.screwPitch;
            component.interactionMode = this.interactionMode;
            component.rotationMode = this.rotationMode;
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

        Object.Destroy(this.helper);
        Object.Destroy(this.helicalTargetTransform);
        Object.Destroy(this.screwHelper);
    }

    #endregion

    #region Setters

    private void SetTranslationCenter(Vector3 v, bool update = true)
    {
        if (this.translationCenter != v)
        {
            this.translationCenter = v;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationCenterX(float x)
    {
        if (this.translationCenter.x != x)
        {
            this.translationCenter.x = x;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationCenterY(float y)
    {
        if (this.translationCenter.y != y)
        {
            this.translationCenter.y = y;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTranslationCenterZ(float z)
    {
        if (this.translationCenter.z != z)
        {
            this.translationCenter.z = z;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != this.translationAxis)
        {
            this.translationAxis = v;

            ((AbstractAsset)this.collection).LockRotation(this, this.translationAxis);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeX(float x)
    {
        if (this.translationAxis.x != x)
        {
            this.translationAxis.x = x;

            ((AbstractAsset)this.collection).LockPosition(this, this.translationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (this.translationAxis.y != y)
        {
            this.translationAxis.y = y;

            ((AbstractAsset)this.collection).LockPosition(this, this.translationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (this.translationAxis.z != z)
        {
            this.translationAxis.z = z;

            ((AbstractAsset)this.collection).LockPosition(this, this.translationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRange(Vector2 range, bool update = true)
    {
        if (range != this.distanceRange)
        {
            this.distanceRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeMin(float min)
    {
        if (min != this.distanceRange.x)
        {
            this.distanceRange.x = min;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetDistanceRangeMax(float max)
    {
        if (max != this.distanceRange.y)
        {
            this.distanceRange.y = max;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialPosition(float a, bool update = true)
    {
        if (this.currentPosition != a)
        {
            if (a <= this.distanceRange.x)
                this.currentPosition = this.distanceRange.x;
            else if (a >= this.distanceRange.y)
                this.currentPosition = this.distanceRange.y;
            else
                this.currentPosition = a;

            this.CurrentRealAngle = this.screwPitch != 0 ? 360 * (this.currentPosition / this.screwPitch) : 0;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetScrewPitch(float pitch, bool update = true)
    {
        if (this.screwPitch != pitch)
        {
            this.screwPitch = pitch;
            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationMode(RotationMode mode, bool update = true)
    {
        if (this.rotationMode != mode)
        {
            this.rotationMode = mode;
            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetInteractionMode(HelicalInteractionMode mode, bool update = true)
    {
        if (mode != this.interactionMode)
        {
            this.interactionMode = mode;
            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void SetTopics()
    {
        if (this.thing != null)
        {
            this.angleTopic = new GenericTopic
            {
                Description = "Angle",
                MetaData = null,
                Name = "Angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.CurrentRealAngle)
            };

            this.thing.LoadEntry(this.angleTopic);

            this.positionTopic = new GenericTopic
            {
                Description = "PositionX",
                MetaData = null,
                Name = "PositionX",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.CurrentRealPosition)
            };

            this.thing.LoadEntry(this.positionTopic);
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
            translationCenter = this.translationCenter,
            translationAxis = this.translationAxis,
            distanceRange = this.distanceRange,
            initialPosition = this.CurrentRealPosition,
            screwPitch = this.screwPitch,
            interactionMode = this.interactionMode,
            rotationMode = this.rotationMode,
            worldTranslationAxis = ((AbstractAsset)this.collection).transform.TransformDirection(this.translationAxis),
            worldTranslationCenter = this.helper.transform.position,
            translationSpeed = this.translationSpeed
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