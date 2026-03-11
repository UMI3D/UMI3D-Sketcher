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
/// This component enables users to add a pivot slider linkage to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Pivot Slider")]
public class ComponentManipulationPivotSlider : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    #region Pivot Slider parameters

    /// <summary>
    /// Translation and rotation center.
    /// </summary>
    private Vector3 movementCenter = Vector3.zero;

    /// <summary>
    /// Rotation and translation axis.
    /// </summary>
    private Vector3 movementAxis = Vector3.right;

    /// <summary>
    /// Defines a range [min; max], in degrees, of angles allowed for <see cref="currentAngle"/>. 
    /// </summary>
    private Vector2 angularRange = new(0, 90);

    /// <summary>
    /// Rotation direction.
    /// </summary>
    private bool isClockwise = true;

    /// <summary>
    /// Defines a rotationSpeed when this pivot is rotated by itselft.
    /// </summary>
    private float rotationSpeed = 200f;

    /// <summary>
    /// Rotation mode used in VR.
    /// </summary>
    private RotationMode rotationMode;

    /// <summary>
    /// Slider range, in meters (from <see cref="translationCenter"/>).
    /// </summary>
    private Vector2 distanceRange = new Vector3(0, 1);

    /// <summary>
    /// Defines a speed when this slider translates by itself.
    /// </summary>
    private float translationSpeed = .5f;

    /// <summary>
    /// A tolerance to define that <see cref="translationAxis"/> and user's wrist are aligned.
    /// </summary>
    private readonly float angularWristTolerance = 30;

    #endregion

    #region Pivot Slider data

    /// <summary>
    /// DataEntry for pivot angle. Not null once this object has a Thing not null.
    /// </summary>
    private GenericTopic angleTopic;

    /// <summary>
    /// Pivot angle without adding initialAngle.
    /// </summary>

    private float currentAngle;

    /// <summary>
    /// Real current Angle;
    /// </summary>
    public float CurrentRealAngle => this.currentAngle;

    /// <summary>
    /// Gameobject to help rotating the AbstractAsset which has this component with rotationCenter and rotationAxis.
    /// </summary>
    private GameObject helper;

    /// <summary>
    /// This object represents the target rotation and position of the AbstractAsset to avoid a lot of transform.SetParent.
    /// </summary>
    private GameObject pivotTargetTransform;

    /// <summary>
    /// Gameobject to help find the delta angle to add to the AbstractAsset to get the correct rotation.
    /// </summary>
    private GameObject rotationHelper;
    private readonly float sendDataFramerate = 1 / 25f;

    /// <summary>
    /// DataEntry for slider position. Not null once this object has a Thing not null. Stores <see cref="CurrentRealTranslation"/>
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

    #endregion

    #endregion

    #region Abstract Manipulation Component

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation;
        if (message is InformationOperationPivotSliderMessage)
        {
            operation = new PivotSliderOperation(message, this);
            this.operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationPivotSliderMessage are supported for " + GetType() + " component");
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

    private IEnumerator OnHold(UMI3DCollaborationUser user, uint boneType)
    {
        float time = Time.time;

        Vector3 worldRotationAxis = ((AbstractAsset)this.collection).transform.TransformDirection(this.movementAxis).normalized;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (this.rotationMode == RotationMode.WithWrist)
                RotateWithWrist(bone.rotation, worldRotationAxis);
            else if (this.rotationMode == RotationMode.WithHand)
                RotateWithHand(bone.position, bone.rotation);

            if (!this.areFirstValuesInitialzed)
            {
                this.lastPosition = bone.position;
                this.areFirstValuesInitialzed = true;
            }
            else
            {
                float deltaPos = Vector3.Dot((bone.position - this.lastPosition), ((AbstractAsset)this.collection).transform.TransformDirection(this.movementAxis));

                this.currentPosition = Mathf.Clamp(this.currentPosition + deltaPos, this.distanceRange.x, this.distanceRange.y);

                this.lastPosition = bone.position;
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
        }
        else
        {
            Quaternion deltaRot = boneWorldRotation * Quaternion.Inverse(this.lastRotation);

            deltaRot.ToAngleAxis(out float deltaAngle, out Vector3 rotationAxis);
            float deltaRotation = Vector3.Project(rotationAxis.normalized * deltaAngle, worldRotationAxis).magnitude;

            if (Vector3.Dot(rotationAxis.normalized * deltaAngle, worldRotationAxis) < 0)
                deltaRotation *= -1f;

            this.currentAngle = Mathf.Clamp(this.currentAngle + (((this.isClockwise) ? 1 : -1) * deltaRotation), this.angularRange.x, this.angularRange.y);

            this.lastRotation = boneWorldRotation;
        }
    }

    /// <summary>
    /// Rotates the Abstract Asset based on a hand movement around the axis.
    /// </summary>
    /// <param name="boneWorldPosition"></param>
    private void RotateWithHand(Vector3 boneWorldPosition, Quaternion boneWorldRotation)
    {
        Vector3 movementWorldDirection = ((AbstractAsset)this.collection).transform.TransformDirection(this.movementAxis).normalized;
        Vector3 movementWorldCenter = ((AbstractAsset)this.collection).transform.TransformPoint(this.movementCenter);

        var interactionPlane1 = new Plane(movementWorldDirection, movementWorldCenter + movementWorldDirection * this.distanceRange.x);
        var interactionPlane2 = new Plane(movementWorldDirection, movementWorldCenter + movementWorldDirection * this.distanceRange.y);

        var ray = new Ray(boneWorldPosition, boneWorldRotation * Vector3.forward);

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
        }
        else
        {
            float deltaAngle = Vector3.SignedAngle(this.lastHitPoint - this.helper.transform.position, hitPoint - this.helper.transform.position, movementWorldDirection);

            this.currentAngle = Mathf.Clamp(this.currentAngle + (((this.isClockwise) ? 1 : -1) * deltaAngle), this.angularRange.x, this.angularRange.y);

            this.lastHitPoint = hitPoint;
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

        this.areFirstValuesInitialzed = false;

        OnValueChange();

        PlayAPI.OnComponentModified(this);
    }

    private Vector3 startRangeDirection;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>();

        //Rotation operations
        var asset = ((AbstractAsset)this.collection);

        this.rotationHelper.transform.localPosition = asset.Position;
        this.rotationHelper.transform.localEulerAngles = asset.Rotation;

        this.rotationHelper.transform.Rotate(this.movementAxis, this.CurrentRealAngle * ((this.isClockwise) ? 1 : -1));
        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, this.rotationHelper.transform.localRotation.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, this.rotationHelper.transform.localRotation.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, this.rotationHelper.transform.localRotation.eulerAngles.z));

        operations.Add(this.collection.AddRotationDelta(this, diffAngle, !this.IsUserManipulating));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform.parent);
        this.helper.transform.localPosition = ((AbstractAsset)this.collection).Position;
        Vector3 v = this.helper.transform.position;

        this.helper.transform.LookAt(this.helper.transform.position + ((AbstractAsset)this.collection).transform.TransformDirection(this.movementAxis));
        this.startRangeDirection = this.helper.transform.up;

        this.helper.transform.localPosition = this.helper.transform.localPosition
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.right) * -this.movementCenter.x
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.up) * this.movementCenter.y
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.forward) * this.movementCenter.z;

        this.pivotTargetTransform.transform.position = v;

        this.helper.transform.Rotate(this.helper.transform.forward, this.CurrentRealAngle * ((this.isClockwise) ? 1 : -1), Space.World);

        Vector3 position = this.pivotTargetTransform.transform.position;
        Vector3 delta = this.helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)this.collection).Position;

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform);

        if (this.angleTopic != null)
            this.angleTopic.Value = new JSONObject(this.CurrentRealAngle);

        //Translation operation
        operations.Add(this.collection.AddPositionDelta(this, Quaternion.Euler(((AbstractAsset)this.collection).Rotation) * (this.movementAxis.normalized * this.CurrentRealPosition + delta), !this.IsUserManipulating));

        if (this.positionTopic != null)
            this.positionTopic.Value = new JSONObject(this.CurrentRealPosition);

        return operations;
    }

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetAngle"></param>
    /// <param name="epsilonAngle"></param>
    /// <param name="targetPosition"></param>
    /// <param name="epsilonPosition"></param>
    /// <returns></returns>
    public void RotateAndMoveTo(UMI3DCollaborationUser user, float targetAngle, float epsilonAngle, float targetPosition, float epsilonPosition)
    {
        if (this.pickCoroutine != null)
            (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

        this.pickCoroutine = (this.collection as AbstractAsset).StartCoroutine(RotateAndMoveToCoroutine(user, targetAngle, epsilonAngle, targetPosition, epsilonPosition));
    }

    /// <summary>
    /// Coroutine for <see cref="RotateAndMoveTo(UMI3DCollaborationUser, float, float, float, float)"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targetAngle"></param>
    /// <param name="epsilonAngle"></param>
    /// <param name="targetPosition"></param>
    /// <param name="epsilonPosition"></param>
    /// <param name="coroutine"></param>
    /// <returns></returns>
    private IEnumerator RotateAndMoveToCoroutine(UMI3DCollaborationUser user, float targetAngle, float epsilonAngle, float targetPosition, float epsilonPosition)
    {
        if (this.angularRange.x <= targetAngle && targetAngle <= this.angularRange.y && this.distanceRange.x <= targetPosition && targetPosition <= this.distanceRange.y)
        {
            OnManipulationStart(user);

            var wait = new WaitForSeconds(this.sendDataFramerate);

            float step = this.translationSpeed * this.sendDataFramerate;

            while (Mathf.Abs(targetAngle - this.CurrentRealAngle) > epsilonAngle || Mathf.Abs(targetPosition - this.currentPosition) > epsilonPosition)
            {
                float smoothRotation = Mathf.MoveTowards(this.currentAngle, targetAngle, this.rotationSpeed * this.sendDataFramerate);
                this.currentAngle = Mathf.Clamp(smoothRotation, this.angularRange.x, this.angularRange.y);

                float smoothPosition = Mathf.MoveTowards(this.currentPosition, targetPosition, step);
                this.currentPosition = Mathf.Clamp(smoothPosition, this.distanceRange.x, this.distanceRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));
                yield return wait;
            }

            OnManipulationEnd();

            this.currentPosition = targetAngle;
            this.currentPosition = targetPosition;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }

        this.pickCoroutine = null;
    }

    #endregion

    #region AbstractComponent Methods

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        this.helper = new GameObject("pivotSliderHelper");
        this.helper.transform.SetParent(((AbstractAsset)collection).transform);
        this.helper.transform.localPosition = Vector3.zero;

        this.pivotTargetTransform = new GameObject("pivotSliderTargetTransform");
        this.pivotTargetTransform.transform.SetParent(this.helper.transform);
        this.pivotTargetTransform.transform.localPosition = Vector3.zero;
        this.pivotTargetTransform.transform.localRotation = Quaternion.identity;

        this.rotationHelper = new GameObject("rotationHelper");
        this.rotationHelper.transform.SetParent(((AbstractAsset)collection).transform.parent);

        base.Setup(collection);

        this.interactable.Display.name = "PivotSlider";

        this.grabEvent.Display.name = "Manipulate pivot slider";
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

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        if (message is InformationManipulationPivotSliderMessage informationPivotSliderMsg)
        {
            SetMovementCenter(informationPivotSliderMsg.movementCenter, false);
            SetMovementAxe(informationPivotSliderMsg.movementAxis, false);
            SetAngularRange(informationPivotSliderMsg.angularRange, false);
            SetIsClockwise(informationPivotSliderMsg.isClockwise, false);
            SetRotationMode(informationPivotSliderMsg.rotationMode, false);
            SetDistanceRange(informationPivotSliderMsg.distanceRange, false);
            SetInitialPosition(informationPivotSliderMsg.initialPosition, false);
            SetCurrentAngle(informationPivotSliderMsg.currentAngle, false);
            SetValueClampAndNotifyIfChanged(ref this.translationSpeed, informationPivotSliderMsg.translationSpeed, 0, Mathf.Infinity);
            SetValueClampAndNotifyIfChanged(ref this.rotationSpeed, informationPivotSliderMsg.rotationSpeed, 0, Mathf.Infinity);
        }
        else if (message is SetMovementCenterPivotSliderMessage setMovementCenterPivotSlider)
        {
            SetMovementCenter(setMovementCenterPivotSlider.movementCenter);
        }
        else if (message is SetMovementCenterXPivotSliderMessage setMovementCenterXPivotSlider)
        {
            SetMovementCenterX(setMovementCenterXPivotSlider.movementCenterX);
        }
        else if (message is SetMovementCenterYPivotSliderMessage setMovementCenterYPivotSlider)
        {
            SetMovementCenterY(setMovementCenterYPivotSlider.movementCenterY);
        }
        else if (message is SetMovementCenterZPivotSliderMessage setMovementCenterZPivotSlider)
        {
            SetMovementCenterZ(setMovementCenterZPivotSlider.movementCenterZ);
        }
        else if (message is SetMovementAxisPivotSliderMessage axePivotSliderMsg)
        {
            SetMovementAxe(axePivotSliderMsg.axe);
        }
        else if (message is SetMovementAxisXPivotSliderMessage axeXPivotSliderMsg)
        {
            SetMovementAxeX(axeXPivotSliderMsg.axeX);
        }
        else if (message is SetMovementAxisYPivotSliderMessage axeYPivotSliderMsg)
        {
            SetMovementAxeY(axeYPivotSliderMsg.axeY);
        }
        else if (message is SetMovementAxisZPivotSliderMessage axeZPivotSliderMsg)
        {
            SetMovementAxeZ(axeZPivotSliderMsg.axeZ);
        }
        else if (message is SetAngularRangePivotMessage angularRangeMsg)
        {
            SetAngularRange(angularRangeMsg.angularRange);
        }
        else if (message is SetAngularRangeMinPivotMessage angularMinMsg)
        {
            SetAngularRangeMin(angularMinMsg.min);
        }
        else if (message is SetAngularRangeMaxPivotMessage angularMaxMsg)
        {
            SetAngularRangeMax(angularMaxMsg.max);
        }
        else if (message is SetClockwisePivotMessage clockwiseMsg)
        {
            SetIsClockwise(clockwiseMsg.isClockise);
        }
        else if (message is SetInitialAngleMessage initialAngleMsg)
        {
            SetCurrentAngle(initialAngleMsg.initialAngle);
        }
        else if (message is SetRotationModeMessage rotationModeMsg)
        {
            SetRotationMode(rotationModeMsg.rotationMode);
        }
        else if (message is SetDistanceRangeSliderMessage distanceRangeMsg)
        {
            SetDistanceRange(distanceRangeMsg.distanceRange);
        }
        else if (message is SetDistanceRangeMinSliderMessage distanceMinMsg)
        {
            SetDistanceRangeMin(distanceMinMsg.min);
        }
        else if (message is SetDistanceRangeMaxSliderMessage distanceMaxMsg)
        {
            SetDistanceRangeMax(distanceMaxMsg.max);
        }
        else if (message is SetInitialPositionSliderMessage initialPositionMsg)
        {
            SetInitialPosition(initialPositionMsg.initialPosition);
        }
        else if (message is SetTranslationSpeedManipulationMessage setTranslationSpeed)
        {
            SetValueClampAndNotifyIfChanged(ref this.translationSpeed, setTranslationSpeed.speed, 0, Mathf.Infinity);
        }
        else if (message is SetRotationSpeedManipulationMessage setRotationSpeed)
        {
            SetValueClampAndNotifyIfChanged(ref this.rotationSpeed, setRotationSpeed.speed, 0, Mathf.Infinity);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationPivotSlider();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationPivotSlider component)
        {
            CloneCommonData(component);

            component.movementAxis = this.movementAxis;
            component.movementCenter = this.movementCenter;
            component.isClockwise = this.isClockwise;
            component.angularRange = this.angularRange;
            component.distanceRange = this.distanceRange;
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
        Object.Destroy(this.pivotTargetTransform);
        Object.Destroy(this.rotationHelper);
    }

    #endregion

    #region Setters

    private void SetMovementCenter(Vector3 v, bool update = true)
    {
        if (this.movementCenter != v)
        {
            this.movementCenter = v;

            ((AbstractAsset)this.collection).LockPosition(this, (this.movementCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementCenterX(float x)
    {
        if (this.movementCenter.x != x)
        {
            this.movementCenter.x = x;

            ((AbstractAsset)this.collection).LockPosition(this, (this.movementCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementCenterY(float y)
    {
        if (this.movementCenter.y != y)
        {
            this.movementCenter.y = y;

            ((AbstractAsset)this.collection).LockPosition(this, (this.movementCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementCenterZ(float z)
    {
        if (this.movementCenter.z != z)
        {
            this.movementCenter.z = z;

            ((AbstractAsset)this.collection).LockPosition(this, (this.movementCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementAxe(Vector3 v, bool update = true)
    {
        if (v != this.movementAxis)
        {
            this.movementAxis = v;

            ((AbstractAsset)this.collection).LockRotation(this, this.movementAxis);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementAxeX(float x)
    {
        if (this.movementAxis.x != x)
        {
            this.movementAxis.x = x;

            ((AbstractAsset)this.collection).LockRotation(this, this.movementAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementAxeY(float y)
    {
        if (this.movementAxis.y != y)
        {
            this.movementAxis.y = y;

            ((AbstractAsset)this.collection).LockRotation(this, this.movementAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMovementAxeZ(float z)
    {
        if (this.movementAxis.z != z)
        {
            this.movementAxis.z = z;

            ((AbstractAsset)this.collection).LockRotation(this, this.movementAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRange(Vector2 range, bool update = true)
    {
        if (range != this.angularRange)
        {
            this.angularRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRangeMin(float min)
    {
        if (min != this.angularRange.x)
        {
            this.angularRange.x = min;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRangeMax(float max)
    {
        if (max != this.angularRange.y)
        {
            this.angularRange.y = max;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetIsClockwise(bool b, bool update = true)
    {
        if (this.isClockwise != b)
        {
            this.isClockwise = b;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetCurrentAngle(float a, bool update = true)
    {
        if (this.currentAngle != a)
        {
            if (a <= this.angularRange.x)
                this.currentAngle = this.angularRange.x;
            else if (a >= this.angularRange.y)
                this.currentAngle = this.angularRange.y;
            else
                this.currentAngle = a;

            OnValueChange();

            if (update)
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
            this.angleTopic = new GenericTopic
            {
                Description = "Angle",
                MetaData = null,
                Name = "Angle",
                TopicType = new TSingleFloat(),
                Units = "",
                Value = new JSONObject(this.currentAngle)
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
        var msg = new InformationManipulationPivotSliderMessage
        {
            movementCenter = this.movementCenter,
            movementAxis = this.movementAxis,
            angularRange = this.angularRange,
            currentAngle = this.currentAngle,
            isClockwise = this.isClockwise,
            axeWorldPosition = this.helper.transform.position,
            rotationMode = this.rotationMode,
            distanceRange = this.distanceRange,
            initialPosition = this.CurrentRealPosition,
            startRangeDirection = this.startRangeDirection,
            translationSpeed = this.translationSpeed,
            rotationSpeed = this.rotationSpeed
        };

        SetInformationMessage(msg);

        return msg;
    }

    private void SetRotationMode(RotationMode mode, bool update = true)
    {
        this.rotationMode = mode;

        if (update)
            PlayAPI.OnComponentModified(this);
    }

    #endregion
}

#region Message 

public class InformationManipulationPivotSliderMessage : InformationManipulationMessage
{
    public SerializableVector3 movementCenter = Vector3.zero;

    public SerializableVector3 movementAxis = Vector3.right;

    public SerializableVector3 axeWorldPosition = Vector3.one;

    public SerializableVector2 angularRange = new Vector2(0, 90);

    public SerializableVector3 startRangeDirection = Vector3.zero;

    public float currentAngle;

    public bool isClockwise = false;

    public RotationMode rotationMode;

    public SerializableVector2 distanceRange = new Vector2(0, 1);

    public float initialPosition;

    public float rotationSpeed;

    public float translationSpeed;
}

public class SetMovementCenterPivotSliderMessage : AbstractComponentMessage
{
    public SerializableVector3 movementCenter;
}

public class SetMovementCenterXPivotSliderMessage : AbstractComponentMessage
{
    public float movementCenterX;
}

public class SetMovementCenterYPivotSliderMessage : AbstractComponentMessage
{
    public float movementCenterY;
}
public class SetMovementCenterZPivotSliderMessage : AbstractComponentMessage
{
    public float movementCenterZ;
}

public class SetMovementAxisPivotSliderMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
}

public class SetMovementAxisXPivotSliderMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetMovementAxisYPivotSliderMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetMovementAxisZPivotSliderMessage : AbstractComponentMessage
{
    public float axeZ;
}

#endregion