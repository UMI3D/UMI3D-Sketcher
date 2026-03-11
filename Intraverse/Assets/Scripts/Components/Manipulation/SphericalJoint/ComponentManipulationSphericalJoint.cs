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

/// <summary>
/// This component enables users to add a spherical joint to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Spherical Joint")]
public class ComponentManipulationSphericalJoint : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    #region Spherical Joint parameters

    /// <summary>
    /// Rotation center.
    /// </summary>
    private Vector3 rotationCenter = Vector3.zero;

    /// <summary>
    /// Main rotation axis (corresponds to the spin angle).
    /// </summary>
    private Vector3 rotationAxis = Vector3.up;

    /// <summary>
    /// Defines a range [min; max], in degrees, of angles allowed for <see cref="currentRealTiltAngle"/>. 
    /// Conditions : 
    ///     - min >= 0,
    ///     - max <= 180.
    /// </summary>
    private Vector2 tiltAngularRange = new Vector2(0, 90);

    /// <summary>
    /// Defines a range [min; max], in degrees, of angles allowed for <see cref="currentRealSpinAngle"/>. 
    /// Conditions : 
    ///     - min >= 0,
    ///     - max <= 360 (if max = 360, it means it can loop).
    /// </summary>
    private Vector2 spinAngularRange = new Vector2(0, 90);

    /// <summary>
    /// Initial twist angle; 
    /// </summary>
    public float InitialTwistAngle
    {
        get;
        private set;
    }

    private bool enableTwistRotation = true;

    /// <summary>
    /// Defines a rotationSpeed when this pivot is rotated by itselft.
    /// </summary>
    private float rotationSpeed = 5f;


    #endregion

    #region Spherical Joint data

    /// <summary>
    /// DataEntry for tilt angle. Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic tiltTopic;

    /// <summary>
    /// Tilt angle without adding <see cref="initialTiltAngle"/>.
    /// </summary>
    private float currentTiltAngle;

    /// <summary>
    /// Real current Angle;
    /// </summary>
    public float CurrentRealTiltAngle => currentTiltAngle;

    // <summary>
    /// DataEntry for spin angle. Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic spinTopic;

    /// <summary>
    /// Tilt angle without adding <see cref="initialSPinAngle"/>.
    /// </summary>
    private float currentSpinAngle;

    /// <summary>
    /// Real current Angle;
    /// </summary>
    public float CurrentRealSpinAngle => currentSpinAngle;


    /// <summary>
    /// Gameobject to help rotating the AbstractAsset which has this component with rotationCenter and rotationAxis.
    /// </summary>
    private GameObject helper;

    /// <summary>
    /// This object represents the target rotation and position of the AbstractAsset to avoid a lot of transform.SetParent.
    /// </summary>
    private GameObject sphericalJointTargetTransform;

    /// <summary>
    /// Gameobject to help find the delta angle to add to the AbstractAsset to get the correct rotation.
    /// </summary>
    private GameObject rotationTiltHelper;

    /// <summary>
    /// Gameobject to help find the delta angle to add to the AbstractAsset to get the correct rotation.
    /// </summary>
    private GameObject rotationSpinHelper;

    /// <summary>
    /// Gameobject to help find the delta angle to add to the AbstractAsset to get the correct rotation.
    /// </summary>
    private GameObject rotationTwistHelper;
    private readonly float sendDataFramerate = 1 / 25f;
    private readonly float holdCoroutineFramerate = 1 / 25f;

    #endregion

    #endregion

    #region Abstract Manipulation Component

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationSphericalJointMessage)
        {
            operation = new SphericalJointOperation(message, this);
            operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationSphericalJointMessage are supported for " + GetType() + " component");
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
        onHoldCoroutine = ((AbstractAsset)collection).StartCoroutine(RotateCoroutine(user, interaction.boneType));
    }


    /// <summary>
    /// Runs while user manipulates the joint
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    private IEnumerator RotateCoroutine(UMI3DCollaborationUser user, uint boneType)
    {
        bool areFirstValuesInitialized = false;
        lastTimeUpdated = Time.time;

        Transform t = ((AbstractAsset)collection).transform;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (!areFirstValuesInitialized)
            {
                areFirstValuesInitialized = true;
            }
            else
            {
                Vector3 direction = bone.position - (t.transform.position + t.TransformDirection(rotationCenter));

                //1.Compute spin angle
                float deltaSpin = Vector3.SignedAngle(rotationSpinHelper.transform.right,
                    Vector3.ProjectOnPlane(direction, rotationSpinHelper.transform.up),
                    rotationSpinHelper.transform.up);

                float newSpinAngle = ((currentSpinAngle + deltaSpin) + ((int)((currentSpinAngle + deltaSpin) / 360)) * 360) % 360;

                currentSpinAngle = Mathf.Clamp(newSpinAngle, spinAngularRange.x, spinAngularRange.y);

                //2.Compute tilt angle
                float deltaTilt = -Vector3.SignedAngle(rotationTiltHelper.transform.up,
                    Vector3.ProjectOnPlane(direction, rotationTiltHelper.transform.forward),
                    rotationTiltHelper.transform.forward);

                currentTiltAngle = Mathf.Clamp(currentTiltAngle + deltaTilt, tiltAngularRange.x, tiltAngularRange.y);


                OnValueChange();
            }

            yield return new WaitForSeconds(holdCoroutineFramerate);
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

        OnValueChange();

        PlayAPI.OnComponentModified(this);
    }

    private double lastTimeUpdated;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>();

        var asset = ((AbstractAsset)collection);

        //1.Compute main rotation axis.
        asset.AddRotationDelta(this, Vector3.zero);
        Vector3 worldRotationAxis = asset.transform.TransformDirection(rotationAxis);

        rotationSpinHelper.transform.position = asset.transform.position;
        rotationSpinHelper.transform.localRotation = Quaternion.identity;
        rotationSpinHelper.transform.rotation = Quaternion.LookRotation(worldRotationAxis);
        rotationSpinHelper.transform.Rotate(90, 0, 0);
        rotationSpinHelper.transform.Rotate(0, -rotationSpinHelper.transform.localEulerAngles.y, 0);
        rotationTiltHelper.transform.localRotation = Quaternion.identity;
        rotationTiltHelper.transform.localPosition = Vector3.zero;
        rotationTwistHelper.transform.localRotation = Quaternion.identity;

        Quaternion temp = rotationSpinHelper.transform.rotation;
        rotationSpinHelper.transform.Rotate(Vector3.up, spinAngularRange.x);
        worldSpinStartRangeDirection = rotationSpinHelper.transform.right;
        worldSpinGizmoNormal = rotationTiltHelper.transform.forward;
        rotationSpinHelper.transform.rotation = temp;

        Quaternion originalAngularOffset = Quaternion.Inverse(rotationSpinHelper.transform.rotation) * asset.transform.parent.rotation * Quaternion.Euler(asset.Rotation);

        rotationSpinHelper.transform.Rotate(Vector3.up, CurrentRealSpinAngle);
        worldTiltStartRangeDirection = rotationTiltHelper.transform.up;

        rotationTiltHelper.transform.Rotate(Vector3.forward, -CurrentRealTiltAngle);

        float twistAngle = -CurrentRealSpinAngle;

        if (enableTwistRotation)
        {
            twistAngle += InitialTwistAngle;
        }
        rotationTwistHelper.transform.Rotate(Vector3.up, twistAngle);

        Quaternion delta = originalAngularOffset * Quaternion.Inverse(rotationSpinHelper.transform.parent.rotation) * rotationTwistHelper.transform.rotation;

        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, delta.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, delta.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, delta.eulerAngles.z));

        operations.Add(collection.AddRotationDelta(this, diffAngle, !IsUserManipulating));

        helper.transform.SetParent(((AbstractAsset)collection).transform.parent);
        helper.transform.localPosition = ((AbstractAsset)collection).Position;
        Vector3 v = helper.transform.position;

        helper.transform.LookAt(helper.transform.position + ((AbstractAsset)collection).transform.TransformDirection(rotationAxis));

        helper.transform.localPosition = helper.transform.localPosition
            + helper.transform.parent.InverseTransformDirection(helper.transform.right) * -rotationCenter.x
            + helper.transform.parent.InverseTransformDirection(helper.transform.up) * rotationCenter.y
            + helper.transform.parent.InverseTransformDirection(helper.transform.forward) * rotationCenter.z;

        sphericalJointTargetTransform.transform.position = v;

        helper.transform.Rotate(helper.transform.forward, CurrentRealSpinAngle, Space.World);

        Vector3 position = sphericalJointTargetTransform.transform.position;

        operations.Add(collection.AddPositionDelta(this, helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)collection).Position, !IsUserManipulating));

        helper.transform.SetParent(((AbstractAsset)collection).transform);

        if (tiltTopic != null)
            tiltTopic.Value = new JSONObject(CurrentRealTiltAngle);
        if (spinTopic != null)
            spinTopic.Value = new JSONObject(CurrentRealSpinAngle);

        return operations;
    }

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetAngleRange"></param>
    /// <returns></returns>
    public void RotateTo(UMI3DCollaborationUser user, float targetTiltAngle, float targetSpinAngle, float epsilon)
    {
        if (pickCoroutine != null)
            (collection as AbstractAsset).StopCoroutine(pickCoroutine);

        pickCoroutine = (collection as AbstractAsset).StartCoroutine(RotateToCoroutine(user, targetTiltAngle, targetSpinAngle, epsilon));
    }

    /// <summary>
    /// Coroutine for <see cref="RotateTo(UMI3DCollaborationUser, float, float, float)"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targetTiltAngle"></param>
    /// <param name="targetSpinAngle"></param>
    /// <param name="epsilon"></param>
    /// <param name="coroutine"></param>
    /// <returns></returns>
    public IEnumerator RotateToCoroutine(UMI3DCollaborationUser user, float targetTiltAngle, float targetSpinAngle, float epsilon)
    {
        if ((tiltAngularRange.x <= targetTiltAngle && targetTiltAngle <= tiltAngularRange.y) &&
            (spinAngularRange.x <= targetSpinAngle && targetSpinAngle <= spinAngularRange.y))
        {
            OnManipulationStart(user);

            var wait = new WaitForSeconds(sendDataFramerate);

            bool notDone = (Mathf.Abs(targetTiltAngle - CurrentRealTiltAngle) > epsilon) && (Mathf.Abs(targetSpinAngle - CurrentRealSpinAngle) > epsilon);

            while (notDone)
            {
                //Tilt
                float smoothRotation = Mathf.Lerp(currentTiltAngle, targetTiltAngle, rotationSpeed * Time.deltaTime);

                currentTiltAngle = Mathf.Clamp(smoothRotation, tiltAngularRange.x, tiltAngularRange.y);

                //Spin
                smoothRotation = Mathf.Lerp(currentSpinAngle, targetSpinAngle, rotationSpeed * Time.deltaTime);

                float newSpinAngle = (smoothRotation + ((int)(smoothRotation / 360) + 1) * 360) % 360;

                currentSpinAngle = Mathf.Clamp(newSpinAngle, spinAngularRange.x, spinAngularRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new (user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));
                notDone = (Mathf.Abs(targetTiltAngle - CurrentRealTiltAngle) > epsilon) && (Mathf.Abs(targetSpinAngle - CurrentRealSpinAngle) > epsilon);

                yield return null;
            }

            currentTiltAngle = targetTiltAngle;
            currentSpinAngle = targetSpinAngle;

            OnManipulationEnd();

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }

        pickCoroutine = null;
    }

    #endregion

    #region  AbstractComponent Methods


    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        helper = new GameObject("sphericalJoint");
        helper.transform.SetParent(((AbstractAsset)collection).transform);
        helper.transform.localPosition = Vector3.zero;

        sphericalJointTargetTransform = new GameObject("sphericalJointTargetTransform");
        sphericalJointTargetTransform.transform.SetParent(helper.transform);
        sphericalJointTargetTransform.transform.localPosition = Vector3.zero;
        sphericalJointTargetTransform.transform.localRotation = Quaternion.identity;


        rotationSpinHelper = new GameObject("rotationSpinHelper");
        rotationSpinHelper.transform.SetParent(((AbstractAsset)collection).transform.parent);

        rotationTiltHelper = new GameObject("rotationTiltHelper");
        rotationTiltHelper.transform.SetParent(rotationSpinHelper.transform);

        rotationTwistHelper = new GameObject("rotationTwistHelper");
        rotationTwistHelper.transform.SetParent(rotationTiltHelper.transform);

        base.Setup(collection);

        interactable.Display.name = "Spherical joint";

        grabEvent.Display.name = "Manipulate spherical joint";
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void OnValueChange()
    {
        //If users are manipulating, transactions do not need to be reliable (expect for the last frame of the interaction).

        Transaction transaction = TransactionHelper.Create(IsUserManipulating ? false : true);
        transaction.AddIfNotNull(GetOnValueChangedUMI3DOperations());
        if (Time.time > lastTimeUpdated + sendDataFramerate)
        {
            TransactionHelper.Dispatch(transaction);
            lastTimeUpdated = Time.time;
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        if (message is InformationManipulationSphericalJointMessage informationSphericalMsg)
        {
            SetRotationCenter(informationSphericalMsg.rotationCenter, false);
            SetAxe(informationSphericalMsg.rotationAxis, false);
            SetTiltAngularRange(informationSphericalMsg.tiltAngularRange, false);
            SetInitialTilt(informationSphericalMsg.initialTiltAngle, false);
            SetSpinAngularRange(informationSphericalMsg.spinAngularRange, false);
            SetInitialSpin(informationSphericalMsg.initialSpinAngle, false);
            SetInitialTwist(informationSphericalMsg.initialTwistAngle, false);
            SetEnableTwistRotation(informationSphericalMsg.enableTwistRotation, false);
            SetValueClampAndNotifyIfChanged(ref rotationSpeed, informationSphericalMsg.rotationSpeed, 0, Mathf.Infinity);
        }
        else if (message is SetManipulationCenterMessage setRotationCenterSphericalJoint)
        {
            SetRotationCenter(setRotationCenterSphericalJoint.center);
        }
        else if (message is SetManipulationCenterXMessage setRotationCenterXSphericalJoint)
        {
            SetRotationCenterX(setRotationCenterXSphericalJoint.centerX);
        }
        else if (message is SetManipulationCenterYMessage setRotationCenterYSphericalJoint)
        {
            SetRotationCenterY(setRotationCenterYSphericalJoint.centerY);
        }
        else if (message is SetManipulationCenterZMessage setRotationCenterZSphericalJoint)
        {
            SetRotationCenterZ(setRotationCenterZSphericalJoint.centerZ);
        }
        else if (message is SetManipulationRotationAxis1Message axeSphericalJointMsg)
        {
            SetAxe(axeSphericalJointMsg.axis);
        }
        else if (message is SetManipulationRotationAxis1XMessage axeXSphericalJointMsg)
        {
            SetAxeX(axeXSphericalJointMsg.axisX);
        }
        else if (message is SetManipulationRotationAxis1YMessage axeYSphericalJointMsg)
        {
            SetAxeY(axeYSphericalJointMsg.axisY);
        }
        else if (message is SetManipulationRotationAxis1ZMessage axeZSphericalJointMsg)
        {
            SetAxeZ(axeZSphericalJointMsg.axisZ);
        }
        else if (message is SetManipulationAngularRangeAxis1Message angularRangeMsg)
        {
            SetTiltAngularRange(angularRangeMsg.angularRange);
        }
        else if (message is SetManipulationAngularRangeAxis1MinMessage angularMinMsg)
        {
            SetTiltAngularRangeMin(angularMinMsg.min);
        }
        else if (message is SetManipulationAngularRangeAxis1MaxMessage angularMaxMsg)
        {
            SetTiltAngularRangeMax(angularMaxMsg.max);
        }
        else if (message is SetManipulationAngularRangeAxis2Message angularRangeSpinMsg)
        {
            SetSpinAngularRange(angularRangeSpinMsg.angularRange);
        }
        else if (message is SetManipulationAngularRangeAxis2MinMessage angularSpinMinMsg)
        {
            SetSpinAngularRangeMin(angularSpinMinMsg.min);
        }
        else if (message is SetManipulationAngularRangeAxis2MaxMessage angularSpinMaxMsg)
        {
            SetSpinAngularRangeMax(angularSpinMaxMsg.max);
        }
        else if (message is SetEnableTwistSphericalJointMessage enableTwistMsg)
        {
            SetEnableTwistRotation(enableTwistMsg.enable);
        }
        else if (message is SetManipulationInitialAngleAxis1Message initialTiltMsg)
        {
            SetInitialTilt(initialTiltMsg.initialAngle);
        }
        else if (message is SetManipulationInitialAngleAxis2Message initialSpinMsg)
        {
            SetInitialSpin(initialSpinMsg.initialAngle);
        }
        else if (message is SetManipulationInitialAngleAxis3Message initialTwistMsg)
        {
            SetInitialTwist(initialTwistMsg.initialAngle);
        }
        else if (message is SetRotationSpeedManipulationMessage setRotationSpeed)
        {
            SetValueClampAndNotifyIfChanged(ref rotationSpeed, setRotationSpeed.speed, 0, Mathf.Infinity);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationSphericalJoint();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationSphericalJoint component)
        {
            CloneCommonData(component);

            component.rotationAxis = rotationAxis;
            component.rotationCenter = rotationCenter;
            component.tiltAngularRange = tiltAngularRange;
            component.spinAngularRange = spinAngularRange;
            component.enableTwistRotation = enableTwistRotation;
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
        Object.Destroy(sphericalJointTargetTransform);
        Object.Destroy(rotationSpinHelper);
    }

    #endregion

    #region Setters 

    private void SetRotationCenter(Vector3 v, bool update = true)
    {
        if (rotationCenter != v)
        {
            rotationCenter = v;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterX(float x)
    {
        if (rotationCenter.x != x)
        {
            rotationCenter.x = x;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterY(float y)
    {
        if (rotationCenter.y != y)
        {
            rotationCenter.y = y;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterZ(float z)
    {
        if (rotationCenter.z != z)
        {
            rotationCenter.z = z;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != rotationAxis)
        {
            rotationAxis = v;

            ((AbstractAsset)collection).LockRotation(this, Vector3.one);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeX(float x)
    {
        if (rotationAxis.x != x)
        {
            rotationAxis.x = x;

            ((AbstractAsset)collection).LockRotation(this, Vector3.one);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (rotationAxis.y != y)
        {
            rotationAxis.y = y;

            ((AbstractAsset)collection).LockRotation(this, Vector3.one);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (rotationAxis.z != z)
        {
            rotationAxis.z = z;

            ((AbstractAsset)collection).LockRotation(this, Vector3.one);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTiltAngularRange(Vector2 range, bool update = true)
    {
        if (range != tiltAngularRange)
        {
            tiltAngularRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTiltAngularRangeMin(float min)
    {

        min = Mathf.Clamp(min, 0, 180);
        if (min != tiltAngularRange.x)
        {
            tiltAngularRange.x = min;

            OnValueChange();
        }
        PlayAPI.OnComponentModified(this);
    }

    private void SetTiltAngularRangeMax(float max)
    {
        max = Mathf.Clamp(max, 0, 180);
        if (max != tiltAngularRange.y && (max >= 0 && max <= 180))
        {
            tiltAngularRange.y = max;

            OnValueChange();
        }
        PlayAPI.OnComponentModified(this);
    }

    private void SetSpinAngularRange(Vector2 range, bool update = true)
    {
        if (range != spinAngularRange)
        {
            spinAngularRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpinAngularRangeMin(float min)
    {
        if (min != spinAngularRange.x)
        {
            spinAngularRange.x = min;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpinAngularRangeMax(float max)
    {
        if (max != spinAngularRange.y)
        {
            spinAngularRange.y = max;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetEnableTwistRotation(bool b, bool update = true)
    {
        if (b != enableTwistRotation)
        {
            enableTwistRotation = b;

            if (!b)
                InitialTwistAngle = 0;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialTilt(float a, bool update = true)
    {
        if (currentTiltAngle != a)
        {
            if (a <= tiltAngularRange.x)
                currentTiltAngle = tiltAngularRange.x;
            else if (a >= tiltAngularRange.y)
                currentTiltAngle = tiltAngularRange.y;
            else
                currentTiltAngle = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialSpin(float a, bool update = true)
    {
        if (currentSpinAngle != a)
        {
            if (a <= spinAngularRange.x)
                currentSpinAngle = spinAngularRange.x;
            else if (a >= spinAngularRange.y)
                currentSpinAngle = spinAngularRange.y;
            else
                currentSpinAngle = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialTwist(float a, bool update = true)
    {
        if (InitialTwistAngle != a)
        {
            InitialTwistAngle = a;

            OnValueChange();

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

            tiltTopic = new GenericTopic
            {
                Description = "Tilt angle",
                MetaData = null,
                Name = "Tilt angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(currentTiltAngle)
            };

            thing.LoadEntry(tiltTopic);


            spinTopic = new GenericTopic
            {
                Description = "Spin angle",
                MetaData = null,
                Name = "Spin angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(currentSpinAngle)
            };

            thing.LoadEntry(spinTopic);
        }
        else
        {
            Debug.Log("Impossible to set topics because thing is null");
        }
    }

    private Vector3 worldSpinStartRangeDirection;
    private Vector3 worldTiltStartRangeDirection;
    private Vector3 worldSpinGizmoNormal;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        Transform t = ((AbstractAsset)collection).transform;

        var msg = new InformationManipulationSphericalJointMessage
        {
            rotationCenter = rotationCenter,
            rotationAxis = rotationAxis,
            tiltAngularRange = tiltAngularRange,
            initialTiltAngle = CurrentRealTiltAngle,
            spinAngularRange = spinAngularRange,
            initialSpinAngle = CurrentRealSpinAngle,
            initialTwistAngle = InitialTwistAngle,
            worldSpinStartRangeDirection = worldSpinStartRangeDirection,
            worldTiltStartRangeDirection = worldTiltStartRangeDirection,
            worldSpinGizmoNormal = worldSpinGizmoNormal,
            worldRotationAxis = rotationSpinHelper.transform.up,
            rotationSpeed = rotationSpeed
        };
        SetInformationMessage(msg);

        return msg;
    }

    #endregion
}

#region Message

public class InformationManipulationSphericalJointMessage : InformationManipulationMessage
{
    public SerializableVector3 rotationCenter = Vector3.zero;

    public SerializableVector3 rotationAxis = Vector3.up;

    public SerializableVector2 tiltAngularRange = new Vector2(0, 90);

    public float initialTiltAngle = 0;

    public SerializableVector2 spinAngularRange = new Vector2(0, 90);

    public float initialSpinAngle = 0;

    public float initialTwistAngle = 0;

    public bool enableTwistRotation = true;

    public float rotationSpeed;

    public SerializableVector3 worldSpinStartRangeDirection = Vector3.zero;
    public SerializableVector3 worldTiltStartRangeDirection = Vector3.zero;
    public SerializableVector3 worldSpinGizmoNormal = Vector3.zero;
    public SerializableVector3 worldRotationAxis;
}

public class SetEnableTwistSphericalJointMessage : AbstractComponentMessage
{
    public bool enable;
}

#endregion