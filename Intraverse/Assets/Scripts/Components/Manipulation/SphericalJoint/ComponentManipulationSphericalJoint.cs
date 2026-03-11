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
    private Vector2 tiltAngularRange = new(0, 90);

    /// <summary>
    /// Defines a range [min; max], in degrees, of angles allowed for <see cref="currentRealSpinAngle"/>. 
    /// Conditions : 
    ///     - min >= 0,
    ///     - max <= 360 (if max = 360, it means it can loop).
    /// </summary>
    private Vector2 spinAngularRange = new(0, 90);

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
    public float CurrentRealTiltAngle => this.currentTiltAngle;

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
    public float CurrentRealSpinAngle => this.currentSpinAngle;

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
        AbstractManipulationOperation operation;
        if (message is InformationOperationSphericalJointMessage)
        {
            operation = new SphericalJointOperation(message, this);
            this.operations.Add(operation.Id, operation);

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
        this.onHoldCoroutine = ((AbstractAsset)this.collection).StartCoroutine(RotateCoroutine(user, interaction.boneType));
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
        this.lastTimeUpdated = Time.time;

        Transform t = ((AbstractAsset)this.collection).transform;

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
                Vector3 direction = bone.position - (t.transform.position + t.TransformDirection(this.rotationCenter));

                //1.Compute spin angle
                float deltaSpin = Vector3.SignedAngle(this.rotationSpinHelper.transform.right,
                    Vector3.ProjectOnPlane(direction, this.rotationSpinHelper.transform.up),
                    this.rotationSpinHelper.transform.up);

                float newSpinAngle = ((this.currentSpinAngle + deltaSpin) + ((int)((this.currentSpinAngle + deltaSpin) / 360)) * 360) % 360;

                this.currentSpinAngle = Mathf.Clamp(newSpinAngle, this.spinAngularRange.x, this.spinAngularRange.y);

                //2.Compute tilt angle
                float deltaTilt = -Vector3.SignedAngle(this.rotationTiltHelper.transform.up,
                    Vector3.ProjectOnPlane(direction, this.rotationTiltHelper.transform.forward),
                    this.rotationTiltHelper.transform.forward);

                this.currentTiltAngle = Mathf.Clamp(this.currentTiltAngle + deltaTilt, this.tiltAngularRange.x, this.tiltAngularRange.y);

                OnValueChange();
            }

            yield return new WaitForSeconds(this.holdCoroutineFramerate);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        OnManipulationEnd();

        if (this.onHoldCoroutine != null)
            ((AbstractAsset)this.collection).StopCoroutine(this.onHoldCoroutine);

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

        var asset = ((AbstractAsset)this.collection);

        //1.Compute main rotation axis.
        asset.AddRotationDelta(this, Vector3.zero);
        Vector3 worldRotationAxis = asset.transform.TransformDirection(this.rotationAxis);

        this.rotationSpinHelper.transform.position = asset.transform.position;
        this.rotationSpinHelper.transform.localRotation = Quaternion.identity;
        this.rotationSpinHelper.transform.rotation = Quaternion.LookRotation(worldRotationAxis);
        this.rotationSpinHelper.transform.Rotate(90, 0, 0);
        this.rotationSpinHelper.transform.Rotate(0, -this.rotationSpinHelper.transform.localEulerAngles.y, 0);
        this.rotationTiltHelper.transform.localRotation = Quaternion.identity;
        this.rotationTiltHelper.transform.localPosition = Vector3.zero;
        this.rotationTwistHelper.transform.localRotation = Quaternion.identity;

        Quaternion temp = this.rotationSpinHelper.transform.rotation;
        this.rotationSpinHelper.transform.Rotate(Vector3.up, this.spinAngularRange.x);
        this.worldSpinStartRangeDirection = this.rotationSpinHelper.transform.right;
        this.worldSpinGizmoNormal = this.rotationTiltHelper.transform.forward;
        this.rotationSpinHelper.transform.rotation = temp;

        Quaternion originalAngularOffset = Quaternion.Inverse(this.rotationSpinHelper.transform.rotation) * asset.transform.parent.rotation * Quaternion.Euler(asset.Rotation);

        this.rotationSpinHelper.transform.Rotate(Vector3.up, this.CurrentRealSpinAngle);
        this.worldTiltStartRangeDirection = this.rotationTiltHelper.transform.up;

        this.rotationTiltHelper.transform.Rotate(Vector3.forward, -this.CurrentRealTiltAngle);

        float twistAngle = -this.CurrentRealSpinAngle;

        if (this.enableTwistRotation)
        {
            twistAngle += this.InitialTwistAngle;
        }

        this.rotationTwistHelper.transform.Rotate(Vector3.up, twistAngle);

        Quaternion delta = originalAngularOffset * Quaternion.Inverse(this.rotationSpinHelper.transform.parent.rotation) * this.rotationTwistHelper.transform.rotation;

        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, delta.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, delta.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, delta.eulerAngles.z));

        operations.Add(this.collection.AddRotationDelta(this, diffAngle, !this.IsUserManipulating));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform.parent);
        this.helper.transform.localPosition = ((AbstractAsset)this.collection).Position;
        Vector3 v = this.helper.transform.position;

        this.helper.transform.LookAt(this.helper.transform.position + ((AbstractAsset)this.collection).transform.TransformDirection(this.rotationAxis));

        this.helper.transform.localPosition = this.helper.transform.localPosition
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.right) * -this.rotationCenter.x
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.up) * this.rotationCenter.y
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.forward) * this.rotationCenter.z;

        this.sphericalJointTargetTransform.transform.position = v;

        this.helper.transform.Rotate(this.helper.transform.forward, this.CurrentRealSpinAngle, Space.World);

        Vector3 position = this.sphericalJointTargetTransform.transform.position;

        operations.Add(this.collection.AddPositionDelta(this, this.helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)this.collection).Position, !this.IsUserManipulating));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform);

        if (this.tiltTopic != null)
            this.tiltTopic.Value = new JSONObject(this.CurrentRealTiltAngle);
        if (this.spinTopic != null)
            this.spinTopic.Value = new JSONObject(this.CurrentRealSpinAngle);

        return operations;
    }

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetAngleRange"></param>
    /// <returns></returns>
    public void RotateTo(UMI3DCollaborationUser user, float targetTiltAngle, float targetSpinAngle, float epsilon)
    {
        if (this.pickCoroutine != null)
            (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

        this.pickCoroutine = (this.collection as AbstractAsset).StartCoroutine(RotateToCoroutine(user, targetTiltAngle, targetSpinAngle, epsilon));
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
        if (this.tiltAngularRange.x <= targetTiltAngle && targetTiltAngle <= this.tiltAngularRange.y &&
            this.spinAngularRange.x <= targetSpinAngle && targetSpinAngle <= this.spinAngularRange.y)
        {
            OnManipulationStart(user);
            _ = new WaitForSeconds(this.sendDataFramerate);

            bool notDone = (Mathf.Abs(targetTiltAngle - this.CurrentRealTiltAngle) > epsilon) && (Mathf.Abs(targetSpinAngle - this.CurrentRealSpinAngle) > epsilon);

            while (notDone)
            {
                //Tilt
                float smoothRotation = Mathf.Lerp(this.currentTiltAngle, targetTiltAngle, this.rotationSpeed * Time.deltaTime);

                this.currentTiltAngle = Mathf.Clamp(smoothRotation, this.tiltAngularRange.x, this.tiltAngularRange.y);

                //Spin
                smoothRotation = Mathf.Lerp(this.currentSpinAngle, targetSpinAngle, this.rotationSpeed * Time.deltaTime);

                float newSpinAngle = (smoothRotation + ((int)(smoothRotation / 360) + 1) * 360) % 360;

                this.currentSpinAngle = Mathf.Clamp(newSpinAngle, this.spinAngularRange.x, this.spinAngularRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));
                notDone = (Mathf.Abs(targetTiltAngle - this.CurrentRealTiltAngle) > epsilon) && (Mathf.Abs(targetSpinAngle - this.CurrentRealSpinAngle) > epsilon);

                yield return null;
            }

            this.currentTiltAngle = targetTiltAngle;
            this.currentSpinAngle = targetSpinAngle;

            OnManipulationEnd();

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }

        this.pickCoroutine = null;
    }

    #endregion

    #region  AbstractComponent Methods

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        this.helper = new GameObject("sphericalJoint");
        this.helper.transform.SetParent(((AbstractAsset)collection).transform);
        this.helper.transform.localPosition = Vector3.zero;

        this.sphericalJointTargetTransform = new GameObject("sphericalJointTargetTransform");
        this.sphericalJointTargetTransform.transform.SetParent(this.helper.transform);
        this.sphericalJointTargetTransform.transform.localPosition = Vector3.zero;
        this.sphericalJointTargetTransform.transform.localRotation = Quaternion.identity;

        this.rotationSpinHelper = new GameObject("rotationSpinHelper");
        this.rotationSpinHelper.transform.SetParent(((AbstractAsset)collection).transform.parent);

        this.rotationTiltHelper = new GameObject("rotationTiltHelper");
        this.rotationTiltHelper.transform.SetParent(this.rotationSpinHelper.transform);

        this.rotationTwistHelper = new GameObject("rotationTwistHelper");
        this.rotationTwistHelper.transform.SetParent(this.rotationTiltHelper.transform);

        base.Setup(collection);

        this.interactable.Display.name = "Spherical joint";

        this.grabEvent.Display.name = "Manipulate spherical joint";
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
        if (Time.time > this.lastTimeUpdated + this.sendDataFramerate)
        {
            TransactionHelper.Dispatch(transaction);
            this.lastTimeUpdated = Time.time;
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
            SetValueClampAndNotifyIfChanged(ref this.rotationSpeed, informationSphericalMsg.rotationSpeed, 0, Mathf.Infinity);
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
            SetValueClampAndNotifyIfChanged(ref this.rotationSpeed, setRotationSpeed.speed, 0, Mathf.Infinity);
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

            component.rotationAxis = this.rotationAxis;
            component.rotationCenter = this.rotationCenter;
            component.tiltAngularRange = this.tiltAngularRange;
            component.spinAngularRange = this.spinAngularRange;
            component.enableTwistRotation = this.enableTwistRotation;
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
        Object.Destroy(this.sphericalJointTargetTransform);
        Object.Destroy(this.rotationSpinHelper);
    }

    #endregion

    #region Setters 

    private void SetRotationCenter(Vector3 v, bool update = true)
    {
        if (this.rotationCenter != v)
        {
            this.rotationCenter = v;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterX(float x)
    {
        if (this.rotationCenter.x != x)
        {
            this.rotationCenter.x = x;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterY(float y)
    {
        if (this.rotationCenter.y != y)
        {
            this.rotationCenter.y = y;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterZ(float z)
    {
        if (this.rotationCenter.z != z)
        {
            this.rotationCenter.z = z;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != this.rotationAxis)
        {
            this.rotationAxis = v;

            ((AbstractAsset)this.collection).LockRotation(this, Vector3.one);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeX(float x)
    {
        if (this.rotationAxis.x != x)
        {
            this.rotationAxis.x = x;

            ((AbstractAsset)this.collection).LockRotation(this, Vector3.one);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (this.rotationAxis.y != y)
        {
            this.rotationAxis.y = y;

            ((AbstractAsset)this.collection).LockRotation(this, Vector3.one);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (this.rotationAxis.z != z)
        {
            this.rotationAxis.z = z;

            ((AbstractAsset)this.collection).LockRotation(this, Vector3.one);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTiltAngularRange(Vector2 range, bool update = true)
    {
        if (range != this.tiltAngularRange)
        {
            this.tiltAngularRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetTiltAngularRangeMin(float min)
    {

        min = Mathf.Clamp(min, 0, 180);
        if (min != this.tiltAngularRange.x)
        {
            this.tiltAngularRange.x = min;

            OnValueChange();
        }

        PlayAPI.OnComponentModified(this);
    }

    private void SetTiltAngularRangeMax(float max)
    {
        max = Mathf.Clamp(max, 0, 180);
        if (max != this.tiltAngularRange.y && max >= 0 && max <= 180)
        {
            this.tiltAngularRange.y = max;

            OnValueChange();
        }

        PlayAPI.OnComponentModified(this);
    }

    private void SetSpinAngularRange(Vector2 range, bool update = true)
    {
        if (range != this.spinAngularRange)
        {
            this.spinAngularRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpinAngularRangeMin(float min)
    {
        if (min != this.spinAngularRange.x)
        {
            this.spinAngularRange.x = min;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpinAngularRangeMax(float max)
    {
        if (max != this.spinAngularRange.y)
        {
            this.spinAngularRange.y = max;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetEnableTwistRotation(bool b, bool update = true)
    {
        if (b != this.enableTwistRotation)
        {
            this.enableTwistRotation = b;

            if (!b)
                this.InitialTwistAngle = 0;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialTilt(float a, bool update = true)
    {
        if (this.currentTiltAngle != a)
        {
            if (a <= this.tiltAngularRange.x)
                this.currentTiltAngle = this.tiltAngularRange.x;
            else if (a >= this.tiltAngularRange.y)
                this.currentTiltAngle = this.tiltAngularRange.y;
            else
                this.currentTiltAngle = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialSpin(float a, bool update = true)
    {
        if (this.currentSpinAngle != a)
        {
            if (a <= this.spinAngularRange.x)
                this.currentSpinAngle = this.spinAngularRange.x;
            else if (a >= this.spinAngularRange.y)
                this.currentSpinAngle = this.spinAngularRange.y;
            else
                this.currentSpinAngle = a;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetInitialTwist(float a, bool update = true)
    {
        if (this.InitialTwistAngle != a)
        {
            this.InitialTwistAngle = a;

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
        if (this.thing != null)
        {

            this.tiltTopic = new GenericTopic
            {
                Description = "Tilt angle",
                MetaData = null,
                Name = "Tilt angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.currentTiltAngle)
            };

            this.thing.LoadEntry(this.tiltTopic);

            this.spinTopic = new GenericTopic
            {
                Description = "Spin angle",
                MetaData = null,
                Name = "Spin angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.currentSpinAngle)
            };

            this.thing.LoadEntry(this.spinTopic);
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
        _ = ((AbstractAsset)this.collection).transform;

        var msg = new InformationManipulationSphericalJointMessage
        {
            rotationCenter = this.rotationCenter,
            rotationAxis = this.rotationAxis,
            tiltAngularRange = this.tiltAngularRange,
            initialTiltAngle = this.CurrentRealTiltAngle,
            spinAngularRange = this.spinAngularRange,
            initialSpinAngle = this.CurrentRealSpinAngle,
            initialTwistAngle = this.InitialTwistAngle,
            worldSpinStartRangeDirection = this.worldSpinStartRangeDirection,
            worldTiltStartRangeDirection = this.worldTiltStartRangeDirection,
            worldSpinGizmoNormal = this.worldSpinGizmoNormal,
            worldRotationAxis = this.rotationSpinHelper.transform.up,
            rotationSpeed = this.rotationSpeed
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