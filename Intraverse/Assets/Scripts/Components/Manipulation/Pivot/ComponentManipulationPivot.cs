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
/// This component enables users to add a pivot linkage to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Pivot")]
public class ComponentManipulationPivot : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    #region Pivot parameters

    /// <summary>
    /// Rotation center.
    /// </summary>
    private Vector3 rotationCenter = Vector3.zero;

    /// <summary>
    /// Rotation axis.
    /// </summary>
    private Vector3 rotationAxis = Vector3.right;

    /// <summary>
    /// Defines a range [min; max], in degrees, of angles allowed for <see cref="currentAngle"/>. 
    /// </summary>
    private Vector2 angularRange = new(0, 90);

    /// <summary>
    /// Initial angle; 
    /// </summary>
    private float initialAngle;

    /// <summary>
    /// Rotation direction.
    /// </summary>
    private bool isClockwise = true;
    private readonly float sendDataFramerate = 1 / 25f;

    /// <summary>
    /// Defines a rotationSpeed when this pivot is rotated by itself.
    /// </summary>
    private float rotationSpeed = 200f;

    /// <summary>
    /// Rotation mode used in VR.
    /// </summary>
    private RotationMode rotationMode;

    /// <summary>
    /// A tolerance to define that <see cref="translationAxis"/> and user's wrist are aligned.
    /// </summary>
    private readonly float angularWristTolerance = 30;

    #endregion

    #region Pivot data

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
    public float CurrentRealAngle => this.currentAngle + this.initialAngle;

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

    #endregion

    #endregion

    #region Abstract Manipulation Component

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation;
        if (message is InformationOperationPivotMessage)
        {
            operation = new PivotOperation(message, this);
            this.operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationPivotMessage are supported for " + GetType() + " component");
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
        if (this.rotationMode == RotationMode.WithHand)
            this.onHoldCoroutine = ((AbstractAsset)this.collection).StartCoroutine(RotateWithHand(user, interaction.boneType));
        else if (this.rotationMode == RotationMode.WithWrist)
            this.onHoldCoroutine = ((AbstractAsset)this.collection).StartCoroutine(RotateWithWrist(user, interaction.boneType));
    }

    /// <summary>
    /// Runs while user manipulates the pivot if rotationMode is wrist mode.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    private IEnumerator RotateWithWrist(UMI3DCollaborationUser user, uint boneType)
    {
        float time = Time.time;

        bool isLastRotationInitialized = false;
        Quaternion lastRotation = Quaternion.identity;

        Vector3 worldRotationAxis = ((AbstractAsset)this.collection).transform.TransformDirection(this.rotationAxis).normalized;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (!isLastRotationInitialized)
            {
                isLastRotationInitialized = true;
                lastRotation = bone.rotation;
            }
            else
            {
                Quaternion deltaRot = bone.rotation * Quaternion.Inverse(lastRotation);

                deltaRot.ToAngleAxis(out float deltaAngle, out Vector3 rotationAxis);
                float deltaRotation = Vector3.Project(rotationAxis.normalized * deltaAngle, worldRotationAxis).magnitude;

                if (Vector3.Dot(rotationAxis.normalized * deltaAngle, worldRotationAxis) < 0)
                    deltaRotation *= -1f;

                this.currentAngle = Mathf.Clamp(this.currentAngle + (((this.isClockwise) ? 1 : -1) * deltaRotation), this.angularRange.x, this.angularRange.y);

                if (Time.time > time + this.sendDataFramerate)
                {
                    time = Time.time;

                    OnValueChange();
                }

                lastRotation = bone.rotation;
            }

            yield return null;
        }
    }

    /// <summary>
    /// Runs while user manipulates the pivot if rotationMode is hand mode.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    private IEnumerator RotateWithHand(UMI3DCollaborationUser user, uint boneType)
    {
        float time = Time.time;

        bool isLastHitPointInitialized = false;
        Vector3 lastHitPoint = Vector3.zero;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            Transform pivotTransform = this.helper.transform;
            Vector3 pivotWorldDirection = this.helper.transform.forward;

            Vector3 hitPoint = Vector3.ProjectOnPlane(bone.position, pivotWorldDirection) + pivotWorldDirection.normalized * Vector3.Dot(pivotWorldDirection, pivotTransform.position);

            if (!isLastHitPointInitialized)
            {
                isLastHitPointInitialized = true;
                lastHitPoint = hitPoint;
            }
            else
            {
                float deltaAngle = Vector3.SignedAngle(lastHitPoint - pivotTransform.position, hitPoint - pivotTransform.position, pivotWorldDirection);

                this.currentAngle = Mathf.Clamp(this.currentAngle + (((this.isClockwise) ? 1 : -1) * deltaAngle), this.angularRange.x, this.angularRange.y);

                lastHitPoint = hitPoint;

                if (Time.time > time + this.sendDataFramerate)
                {
                    time = Time.time;

                    OnValueChange();
                }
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

        if (this.onHoldCoroutine != null)
            ((AbstractAsset)this.collection).StopCoroutine(this.onHoldCoroutine);

        OnValueChange();
    }

    private Vector3 startRangeDirection;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>();

        var asset = ((AbstractAsset)this.collection);

        this.rotationHelper.transform.localPosition = asset.Position;
        this.rotationHelper.transform.localEulerAngles = asset.Rotation;

        this.rotationHelper.transform.Rotate(this.rotationAxis, this.CurrentRealAngle * ((this.isClockwise) ? 1 : -1));
        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, this.rotationHelper.transform.localRotation.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, this.rotationHelper.transform.localRotation.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, this.rotationHelper.transform.localRotation.eulerAngles.z));

        operations.Add(this.collection.AddRotationDelta(this, diffAngle, !this.IsUserManipulating));

        this.helper.transform.SetParent(asset.transform.parent);
        this.helper.transform.localPosition = asset.Position;

        Vector3 v = this.helper.transform.position;

        this.helper.transform.LookAt(this.helper.transform.position + asset.transform.TransformDirection(this.rotationAxis));
        this.startRangeDirection = this.helper.transform.up;

        this.helper.transform.localPosition = this.helper.transform.localPosition
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.right) * -this.rotationCenter.x
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.up) * this.rotationCenter.y
            + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.forward) * this.rotationCenter.z;

        this.pivotTargetTransform.transform.position = v;

        this.helper.transform.Rotate(this.helper.transform.forward, this.CurrentRealAngle * ((this.isClockwise) ? 1 : -1), Space.World);

        Vector3 position = this.pivotTargetTransform.transform.position;

        operations.Add(this.collection.AddPositionDelta(this, this.helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)this.collection).Position, !this.IsUserManipulating));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform);

        if (this.angleTopic != null)
            this.angleTopic.Value = new JSONObject(this.CurrentRealAngle);

        return operations;
    }

    public string guid;

    /// <summary>
    /// Simulates a "grab rotation" for devices which do not have hands tracked.
    /// </summary>
    /// <param name="targetAngleRange"></param>
    /// <returns></returns>
    public void RotateTo(UMI3DCollaborationUser user, float targetAngle, float epsilon)
    {
        if (this.pickCoroutine != null)
            (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

        this.pickCoroutine = (this.collection as AbstractAsset).StartCoroutine(RotateToCoroutine(user, targetAngle, epsilon));
    }

    bool isRotatingTo = false;

    /// <summary>
    /// Coroutine for <see cref="RotateTo(UMI3DCollaborationUser, float, float)"/>.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="targetAngle"></param>
    /// <param name="epsilon"></param>
    /// <returns></returns>
    private IEnumerator RotateToCoroutine(UMI3DCollaborationUser user, float targetAngle, float epsilon)
    {
        _ = System.Guid.NewGuid().ToString();

        if (this.angularRange.x <= targetAngle && targetAngle <= this.angularRange.y)
        {
            OnManipulationStart(user);
            this.isRotatingTo = true;

            var wait = new WaitForSeconds(this.sendDataFramerate);

            while (Mathf.Abs(targetAngle - this.CurrentRealAngle) > epsilon)
            {
                float smoothRotation = Mathf.MoveTowards(this.currentAngle, targetAngle, this.rotationSpeed * this.sendDataFramerate);

                this.currentAngle = Mathf.Clamp(smoothRotation, this.angularRange.x, this.angularRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new ManipulationInteractionData(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));

                yield return wait;
            }

            this.currentAngle = targetAngle;

            OnManipulationEnd();

            OnValueChange();

            this.isRotatingTo = false;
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
        this.helper = new GameObject("pivotHelper");
        this.helper.transform.SetParent(((AbstractAsset)collection).transform);
        this.helper.transform.localPosition = Vector3.zero;

        this.pivotTargetTransform = new GameObject("pivotTargetTransform");
        this.pivotTargetTransform.transform.SetParent(this.helper.transform);
        this.pivotTargetTransform.transform.localPosition = Vector3.zero;
        this.pivotTargetTransform.transform.localRotation = Quaternion.identity;

        this.rotationHelper = new GameObject("rotationHelper");
        this.rotationHelper.transform.SetParent(((AbstractAsset)collection).transform.parent);

        base.Setup(collection);

        this.interactable.Display.name = "Pivot";

        this.grabEvent.Display.name = "Manipulate pivot";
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

        if (message is InformationManipulationPivotMessage informationPivotMsg)
        {
            SetRotationCenter(informationPivotMsg.rotationCenter, false);
            SetAxe(informationPivotMsg.rotationAxis, false);
            SetAngularRange(informationPivotMsg.angularRange, false);
            SetIsClockwise(informationPivotMsg.isClockwise, false);
            SetRotationMode(informationPivotMsg.rotationMode, false);
            SetCurrentAngle(informationPivotMsg.currentAngle, false);
            SetValueClampAndNotifyIfChanged(ref this.rotationSpeed, informationPivotMsg.rotationSpeed, 0, Mathf.Infinity);
        }
        else if (message is SetRotationCenterPivotManipulationMessage setRotationCenterPivot)
        {
            SetRotationCenter(setRotationCenterPivot.rotationCenter);
        }
        else if (message is SetRotationCenterXPivotMessage setRotationCenterXPivot)
        {
            SetRotationCenterX(setRotationCenterXPivot.rotationCenterX);
        }
        else if (message is SetRotationCenterYPivotMessage setRotationCenterYPivot)
        {
            SetRotationCenterY(setRotationCenterYPivot.rotationCenterY);
        }
        else if (message is SetRotationCenterZPivotMessage setRotationCenterZPivot)
        {
            SetRotationCenterZ(setRotationCenterZPivot.rotationCenterZ);
        }
        else if (message is SetAxisPivotMessage axePivotMsg)
        {
            SetAxe(axePivotMsg.axe);
        }
        else if (message is SetAxisXPivotMessage axeXPivotMsg)
        {
            SetAxeX(axeXPivotMsg.axeX);
        }
        else if (message is SetAxisYPivotMessage axeYPivotMsg)
        {
            SetAxeY(axeYPivotMsg.axeY);
        }
        else if (message is SetAxisZPivotMessage axeZPivotMsg)
        {
            SetAxeZ(axeZPivotMsg.axeZ);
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
        else if (message is SetRotationSpeedManipulationMessage rotationSpeedModeMsg)
        {
            SetValueClampAndNotifyIfChanged(ref this.rotationSpeed, rotationSpeedModeMsg.speed, 0, Mathf.Infinity);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationPivot();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationPivot component)
        {
            CloneCommonData(component);

            component.rotationAxis = this.rotationAxis;
            component.rotationCenter = this.rotationCenter;
            component.initialAngle = this.initialAngle;
            component.isClockwise = this.isClockwise;
            component.angularRange = this.angularRange;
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

    private void SetRotationCenter(Vector3 v, bool update = true)
    {
        if (this.rotationCenter != v)
        {
            this.rotationCenter = v;

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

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

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterY(float y)
    {
        if (this.rotationCenter.y != y)
        {
            this.rotationCenter.y = y;

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterZ(float z)
    {
        if (this.rotationCenter.z != z)
        {
            this.rotationCenter.z = z;

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != this.rotationAxis)
        {
            this.rotationAxis = v;

            ((AbstractAsset)this.collection).LockRotation(this, this.rotationAxis);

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

            ((AbstractAsset)this.collection).LockRotation(this, this.rotationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (this.rotationAxis.y != y)
        {
            this.rotationAxis.y = y;

            ((AbstractAsset)this.collection).LockRotation(this, this.rotationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (this.rotationAxis.z != z)
        {
            this.rotationAxis.z = z;

            ((AbstractAsset)this.collection).LockRotation(this, this.rotationAxis);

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
            this.currentAngle = ComputeCurrentAngle(a);

            if (!this.isRotatingTo)
                OnValueChange();
            else
                (this.collection as AbstractAsset).StartCoroutine(SetCurrentAngleCoroutine(a, update));

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private IEnumerator SetCurrentAngleCoroutine(float a, bool update = true)
    {
        while (this.isRotatingTo)
            yield return null;

        this.currentAngle = ComputeCurrentAngle(a);
        OnValueChange();
    }

    private float ComputeCurrentAngle(float a)
    {
        if (a <= this.angularRange.x)
            return this.angularRange.x;
        else if (a >= this.angularRange.y)
            return this.angularRange.y;
        else
            return a;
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
        _ = ((AbstractAsset)this.collection).transform;

        var msg = new InformationManipulationPivotMessage
        {
            rotationCenter = this.rotationCenter,
            rotationAxis = this.rotationAxis,
            angularRange = this.angularRange,
            currentAngle = this.currentAngle,
            isClockwise = this.isClockwise,
            axeWorldPosition = this.helper.transform.position,
            rotationMode = this.rotationMode,
            startRangeDirection = this.startRangeDirection,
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

public class InformationManipulationPivotMessage : InformationManipulationMessage
{
    public SerializableVector3 rotationCenter = Vector3.zero;

    public SerializableVector3 rotationAxis = Vector3.right;

    public SerializableVector3 axeWorldPosition = Vector3.one;

    public SerializableVector2 angularRange = new Vector2(0, 90);

    public SerializableVector3 startRangeDirection;

    public float currentAngle;

    public bool isClockwise = false;

    public RotationMode rotationMode;

    public float rotationSpeed = 0f;
}

public class SetRotationCenterZPivotMessage : AbstractComponentMessage
{
    public float rotationCenterZ;
}

public class SetAxisPivotMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
}

public class SetAxisXPivotMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetAxisYPivotMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetAxisZPivotMessage : AbstractComponentMessage
{
    public float axeZ;
}

public class SetAngularRangePivotMessage : AbstractComponentMessage
{
    public SerializableVector2 angularRange;
}

public class SetAngularRangeMinPivotMessage : AbstractComponentMessage
{
    public float min;
}

public class SetAngularRangeMaxPivotMessage : AbstractComponentMessage
{
    public float max;
}

public class SetClockwisePivotMessage : AbstractComponentMessage
{
    public bool isClockise;
}

public class SetInitialAngleMessage : AbstractComponentMessage
{
    public float initialAngle;
}

public class SetRotationModeMessage : AbstractComponentMessage
{
    public RotationMode rotationMode;
}

public class SetRotationCenterPivotManipulationMessage : AbstractComponentMessage
{
    public SerializableVector3 rotationCenter;
}

#endregion
