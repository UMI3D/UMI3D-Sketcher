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
    private Vector2 angularRange = new Vector2(0, 90);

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
    public float CurrentRealAngle => currentAngle + initialAngle;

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
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationPivotMessage)
        {
            operation = new PivotOperation(message, this);
            operations.Add(operation.Id, operation);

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
        if (rotationMode == RotationMode.WithHand)
            onHoldCoroutine = ((AbstractAsset)collection).StartCoroutine(RotateWithHand(user, interaction.boneType));
        else if (rotationMode == RotationMode.WithWrist)
            onHoldCoroutine = ((AbstractAsset)collection).StartCoroutine(RotateWithWrist(user, interaction.boneType));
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

        Vector3 worldRotationAxis = ((AbstractAsset)collection).transform.TransformDirection(rotationAxis).normalized;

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

                currentAngle = Mathf.Clamp(currentAngle + (((isClockwise) ? 1 : -1) * deltaRotation), angularRange.x, angularRange.y);

                if (Time.time > time + sendDataFramerate)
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

            Transform pivotTransform = helper.transform;
            Vector3 pivotWorldDirection = helper.transform.forward;

            Vector3 hitPoint = Vector3.ProjectOnPlane(bone.position, pivotWorldDirection) + pivotWorldDirection.normalized * Vector3.Dot(pivotWorldDirection, pivotTransform.position);

            if (!isLastHitPointInitialized)
            {
                isLastHitPointInitialized = true;
                lastHitPoint = hitPoint;
            }
            else
            {
                float deltaAngle = Vector3.SignedAngle(lastHitPoint - pivotTransform.position, hitPoint - pivotTransform.position, pivotWorldDirection);

                currentAngle = Mathf.Clamp(currentAngle + (((isClockwise) ? 1 : -1) * deltaAngle), angularRange.x, angularRange.y);

                lastHitPoint = hitPoint;

                if (Time.time > time + sendDataFramerate)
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

        if (onHoldCoroutine != null)
            ((AbstractAsset)collection).StopCoroutine(onHoldCoroutine);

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

        var asset = ((AbstractAsset)collection);

        rotationHelper.transform.localPosition = asset.Position;
        rotationHelper.transform.localEulerAngles = asset.Rotation;

        rotationHelper.transform.Rotate(rotationAxis, CurrentRealAngle * ((isClockwise) ? 1 : -1));
        var diffAngle = new Vector3(
                Mathf.DeltaAngle(asset.Rotation.x, rotationHelper.transform.localRotation.eulerAngles.x),
                Mathf.DeltaAngle(asset.Rotation.y, rotationHelper.transform.localRotation.eulerAngles.y),
                Mathf.DeltaAngle(asset.Rotation.z, rotationHelper.transform.localRotation.eulerAngles.z));

        operations.Add(collection.AddRotationDelta(this, diffAngle, !IsUserManipulating));

        helper.transform.SetParent(asset.transform.parent);
        helper.transform.localPosition = asset.Position;

        Vector3 v = helper.transform.position;

        helper.transform.LookAt(helper.transform.position + asset.transform.TransformDirection(rotationAxis));
        startRangeDirection = helper.transform.up;

        helper.transform.localPosition = helper.transform.localPosition
            + helper.transform.parent.InverseTransformDirection(helper.transform.right) * -rotationCenter.x
            + helper.transform.parent.InverseTransformDirection(helper.transform.up) * rotationCenter.y
            + helper.transform.parent.InverseTransformDirection(helper.transform.forward) * rotationCenter.z;

        pivotTargetTransform.transform.position = v;

        helper.transform.Rotate(helper.transform.forward, CurrentRealAngle * ((isClockwise) ? 1 : -1), Space.World);

        Vector3 position = pivotTargetTransform.transform.position;

        operations.Add(collection.AddPositionDelta(this, helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)collection).Position, !IsUserManipulating));

        helper.transform.SetParent(((AbstractAsset)collection).transform);

        if (angleTopic != null)
            angleTopic.Value = new JSONObject(CurrentRealAngle);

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
        if (pickCoroutine != null)
            (collection as AbstractAsset).StopCoroutine(pickCoroutine);

        pickCoroutine = (collection as AbstractAsset).StartCoroutine(RotateToCoroutine(user, targetAngle, epsilon));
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
        string guid = System.Guid.NewGuid().ToString();

        if (angularRange.x <= targetAngle && targetAngle <= angularRange.y)
        {
            OnManipulationStart(user);
            isRotatingTo = true;

            var wait = new WaitForSeconds(sendDataFramerate);

            while (Mathf.Abs(targetAngle - CurrentRealAngle) > epsilon)
            {
                float smoothRotation = Mathf.MoveTowards(currentAngle, targetAngle, rotationSpeed * sendDataFramerate);

                currentAngle = Mathf.Clamp(smoothRotation, angularRange.x, angularRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new ManipulationInteractionData(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));

                yield return wait;
            }

            currentAngle = targetAngle;

            OnManipulationEnd();

            OnValueChange();

            isRotatingTo = false;
        }

        pickCoroutine = null;
    }

    #endregion

    #region AbstractComponent Methods

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        helper = new GameObject("pivotHelper");
        helper.transform.SetParent(((AbstractAsset)collection).transform);
        helper.transform.localPosition = Vector3.zero;

        pivotTargetTransform = new GameObject("pivotTargetTransform");
        pivotTargetTransform.transform.SetParent(helper.transform);
        pivotTargetTransform.transform.localPosition = Vector3.zero;
        pivotTargetTransform.transform.localRotation = Quaternion.identity;

        rotationHelper = new GameObject("rotationHelper");
        rotationHelper.transform.SetParent(((AbstractAsset)collection).transform.parent);

        base.Setup(collection);

        interactable.Display.name = "Pivot";

        grabEvent.Display.name = "Manipulate pivot";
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

        if (message is InformationManipulationPivotMessage informationPivotMsg)
        {
            SetRotationCenter(informationPivotMsg.rotationCenter, false);
            SetAxe(informationPivotMsg.rotationAxis, false);
            SetAngularRange(informationPivotMsg.angularRange, false);
            SetIsClockwise(informationPivotMsg.isClockwise, false);
            SetRotationMode(informationPivotMsg.rotationMode, false);
            SetCurrentAngle(informationPivotMsg.currentAngle, false);
            SetValueClampAndNotifyIfChanged(ref rotationSpeed, informationPivotMsg.rotationSpeed, 0, Mathf.Infinity);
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
            SetValueClampAndNotifyIfChanged(ref rotationSpeed, rotationSpeedModeMsg.speed, 0, Mathf.Infinity);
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

            component.rotationAxis = rotationAxis;
            component.rotationCenter = rotationCenter;
            component.initialAngle = initialAngle;
            component.isClockwise = isClockwise;
            component.angularRange = angularRange;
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
        Object.Destroy(pivotTargetTransform);
        Object.Destroy(rotationHelper);
    }

    #endregion

    #region Setters

    private void SetRotationCenter(Vector3 v, bool update = true)
    {
        if (rotationCenter != v)
        {
            rotationCenter = v;

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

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

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterY(float y)
    {
        if (rotationCenter.y != y)
        {
            rotationCenter.y = y;

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterZ(float z)
    {
        if (rotationCenter.z != z)
        {
            rotationCenter.z = z;

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector3.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != rotationAxis)
        {
            rotationAxis = v;

            ((AbstractAsset)collection).LockRotation(this, rotationAxis);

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

            ((AbstractAsset)collection).LockRotation(this, rotationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (rotationAxis.y != y)
        {
            rotationAxis.y = y;

            ((AbstractAsset)collection).LockRotation(this, rotationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (rotationAxis.z != z)
        {
            rotationAxis.z = z;

            ((AbstractAsset)collection).LockRotation(this, rotationAxis);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRange(Vector2 range, bool update = true)
    {
        if (range != angularRange)
        {
            angularRange = range;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRangeMin(float min)
    {
        if (min != angularRange.x)
        {
            angularRange.x = min;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAngularRangeMax(float max)
    {
        if (max != angularRange.y)
        {
            angularRange.y = max;

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetIsClockwise(bool b, bool update = true)
    {
        if (isClockwise != b)
        {
            isClockwise = b;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetCurrentAngle(float a, bool update = true)
    {
        if (currentAngle != a)
        {
           currentAngle = ComputeCurrentAngle(a);

            if (!isRotatingTo)
                OnValueChange();
            else
                (collection as AbstractAsset).StartCoroutine(SetCurrentAngleCoroutine(a, update));

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private IEnumerator SetCurrentAngleCoroutine(float a, bool update = true)
    {
        while (isRotatingTo)
            yield return null;

        currentAngle = ComputeCurrentAngle(a);
        OnValueChange();
    }

    private float ComputeCurrentAngle(float a)
    {
        if (a <= angularRange.x)
            return angularRange.x;
        else if (a >= angularRange.y)
            return angularRange.y;
        else
            return a;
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
        Transform t = ((AbstractAsset)collection).transform;

        var msg = new InformationManipulationPivotMessage
        {
            rotationCenter = rotationCenter,
            rotationAxis = rotationAxis,
            angularRange = angularRange,
            currentAngle = currentAngle,
            isClockwise = isClockwise,
            axeWorldPosition = helper.transform.position,
            rotationMode = rotationMode,
            startRangeDirection = startRangeDirection,
            rotationSpeed = rotationSpeed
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
