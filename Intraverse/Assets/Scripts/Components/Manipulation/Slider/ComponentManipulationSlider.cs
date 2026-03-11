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
/// This component enables users to add a slider linkage to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Slider")]
public class ComponentManipulationSlider : AbstractManipulationComponent, IMultiEditable
{
    #region Fields

    #region Slider parameters

    /// <summary>
    /// Translation axis.
    /// </summary>
    private Vector3 translationAxis = Vector3.right;

    /// <summary>
    /// Slider range, in meters (from <see cref="translationCenter"/>).
    /// </summary>
    private Vector2 distanceRange = new Vector2(0, 1);

    /// <summary>
    /// Minimum delay between 2 updates sent to the server.
    /// </summary>
    private readonly float sendDataFramerate = 1 / 25f;

    /// <summary>
    /// Defines a speed when this slider translates by itself.
    /// </summary>
    private float translationSpeed = .5f;

    #endregion

    #region Slider data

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
    public float CurrentRealPosition => currentPosition;

    #endregion

    #endregion

    #region Abstract Manipulation Component

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationSliderMessage)
        {
            operation = new SliderOperation(message, this);
            operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationSliderMessage are supported for " + GetType() + " component");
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
    /// Moves the slider while users are holding the interaction.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="boneType"></param>
    /// <returns></returns>
    private IEnumerator OnHold(UMI3DCollaborationUser user, uint boneType)
    {
        float time = Time.time;

        bool isLastPositionInitialized = false;
        Vector3 lastPosition = Vector3.zero;

        (Vector3 position, Quaternion rotation) bone;

        ManipulationInteractionData data = new(user, Vector3.zero, Quaternion.identity, boneType);

        while (user != null)
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);

            data.bonePosition = bone.position;
            data.boneRotation = bone.rotation;

            OnManipulationUpdate(Time.deltaTime, true, true, data);

            if (!isLastPositionInitialized)
            {
                isLastPositionInitialized = true;
                lastPosition = bone.position;
            }
            else
            {
                float deltaPos = Vector3.Dot((bone.position - lastPosition), ((AbstractAsset)collection).transform.TransformDirection(translationAxis.normalized));

                currentPosition = Mathf.Clamp(currentPosition + deltaPos, distanceRange.x, distanceRange.y);

                if (Time.time > time + sendDataFramerate)
                {
                    time = Time.time;

                    OnValueChange();
                }

                lastPosition = bone.position;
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

        PlayAPI.OnComponentModified(this);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        var operations = new List<Operation>
        {
            collection.AddPositionDelta(this, Quaternion.Euler(((AbstractAsset)collection).Rotation) * translationAxis.normalized * CurrentRealPosition, !IsUserManipulating)
        };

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

            var wait = new WaitForSeconds(sendDataFramerate);

            float step = translationSpeed * sendDataFramerate;

            while (Mathf.Abs(targetPosition - currentPosition) > epsilon)
            {
                float smoothPosition = Mathf.MoveTowards(currentPosition, targetPosition, step);

                currentPosition = Mathf.Clamp(smoothPosition, distanceRange.x, distanceRange.y);

                OnValueChange();

                OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));

                yield return wait;
            }

            OnManipulationEnd();

            OnValueChange();

            PlayAPI.OnComponentModified(this);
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
        base.Setup(collection);

        interactable.Display.name = "Slider";

        grabEvent.Display.name = "Manipulate slider";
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
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        if (message is InformationManipulationSliderMessage informationSliderMsg)
        {
            SetAxe(informationSliderMsg.translationAxis, false);
            SetDistanceRange(informationSliderMsg.distanceRange, false);
            SetInitialPosition(informationSliderMsg.initialPosition, false);
            SetValueClampAndNotifyIfChanged(ref translationSpeed, informationSliderMsg.translationSpeed, 0, Mathf.Infinity);
        }
        else if (message is SetAxisSliderMessage axeSliderMsg)
        {
            SetAxe(axeSliderMsg.axe);
        }
        else if (message is SetAxisXSliderMessage axeXSliderMsg)
        {
            SetAxeX(axeXSliderMsg.axeX);
        }
        else if (message is SetAxisYSliderMessage axeYSliderMsg)
        {
            SetAxeY(axeYSliderMsg.axeY);
        }
        else if (message is SetAxisZSliderMessage axeZSliderMsg)
        {
            SetAxeZ(axeZSliderMsg.axeZ);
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
            SetValueClampAndNotifyIfChanged(ref translationSpeed, setTranslationSpeed.speed, 0, Mathf.Infinity);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationSlider();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationSlider component)
        {

            CloneCommonData(component);

            component.translationAxis = translationAxis;
            component.distanceRange = distanceRange;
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
    }

    #endregion

    #region Setters

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != translationAxis)
        {
            translationAxis = v;

            ((AbstractAsset)collection).LockPosition(this, translationAxis);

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
        var asset = collection as AbstractAsset;
        var msg = new InformationManipulationSliderMessage
        {
            translationAxis = translationAxis,
            distanceRange = distanceRange,
            initialPosition = currentPosition,
            worldPositionWithoutComponent = asset.transform.position - asset.transform.TransformDirection(translationAxis).normalized * CurrentRealPosition,
            translationSpeed = translationSpeed
        };

        SetInformationMessage(msg);

        return msg;
    }

    #endregion
}

#region Message

public class InformationManipulationSliderMessage : InformationManipulationMessage
{
    public SerializableVector3 translationAxis = Vector3.right;

    public SerializableVector2 distanceRange = new Vector2(0, 1);

    public float initialPosition;

    public SerializableVector3 worldPositionWithoutComponent = Vector3.zero;

    public float translationSpeed;
}

public class SetTranslationCenterSliderMessage : AbstractComponentMessage
{
    public SerializableVector3 translationCenter;
}

public class SetTranslationCenterXSliderMessage : AbstractComponentMessage
{
    public float translationCenterX;
}

public class SetTranslationCenterYSliderMessage : AbstractComponentMessage
{
    public float translationCenterY;
}
public class SetTranslationCenterZSliderMessage : AbstractComponentMessage
{
    public float translationCenterZ;
}

public class SetAxisSliderMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
}

public class SetAxisXSliderMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetAxisYSliderMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetAxisZSliderMessage : AbstractComponentMessage
{
    public float axeZ;
}

public class SetDistanceRangeSliderMessage : AbstractComponentMessage
{
    public SerializableVector2 distanceRange;
}

public class SetDistanceRangeMinSliderMessage : AbstractComponentMessage
{
    public float min;
}

public class SetDistanceRangeMaxSliderMessage : AbstractComponentMessage
{
    public float max;
}


public class SetInitialPositionSliderMessage : AbstractComponentMessage
{
    public float initialPosition;
}


#endregion