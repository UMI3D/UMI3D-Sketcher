using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

using JSONObject = Gfi.Utils.Json.JSONObject;


/// <summary>
/// This component enables users to add a switch button to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Switch Up/Down")]
public class ComponentManipulationSwitchButton : AbstractManipulationComponent
{
    #region Fields

    private Vector3 translationAxis = Vector3.right;
    private Vector3 offset = Vector3.zero;
    public Vector2 distanceRange = new Vector2(0, 1);

    public string upOperationName = "New operation";
    public string downOperationName = "New operation";
    private string upEventName = "New Event";
    private string downEventName = "New Event";

    private float delay = 0;
    private float speed = 1;

    public bool isHold = false;
    private bool isHoldTranslationCoroutineOver = false;

    public SwitchButtonMode switchMode = SwitchButtonMode.Press;
    public SwitchButtonState switchState = SwitchButtonState.Up;

    private readonly float sendDataFramerate = 1 / 25f;

    private float currentPosition;
    public float CurrentRealPosition => currentPosition;

    private GenericTopic positionTopic;
    private Coroutine activationDelay;
    public AbstractAsset asset => ((AbstractAsset)collection);

    private Vector3 startTransform;

    #endregion

    #region Methods

    // Method for press mode logic
    public void Click(UMI3DCollaborationUser user)
    {
        RefreshEvent();
        AnimateButtonPressMode();
        OnManipulationStart(user);
        OnManipulationUpdate(Time.deltaTime, false, false, new(user, Vector3.zero, Quaternion.identity, BoneType.Viewpoint));
        OnManipulationEnd();

        switchState = (switchState == SwitchButtonState.Up) ? SwitchButtonState.Down : SwitchButtonState.Up;
    }

    public void VRClick(AbstractInteraction.InteractionEventContent interaction)
    {
        var user1 = (interaction.user as UMI3DCollaborationUser);
        Click(user1);
    }

    // Temporary fix for update display operation when switch operation done and switch state
    private void RefreshEvent()
    {
        Transaction transaction = TransactionHelper.Create(true);

        foreach (AbstractManipulationOperation op in operations.Values)
        {
            foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in users.Where(e => !e.Value))
            {
                if (interactable.objectInteractions.GetValue(entry.Key).Contains(op.pickEvent))
                {
                    transaction.AddIfNotNull(interactable.objectInteractions.Remove(entry.Key, op.pickEvent));
                }
            }
        }

        TransactionHelper.Dispatch(transaction);
    }

    // Animation button coroutine for press mode
    private IEnumerator AnimationButtonCoroutinePressMode(float targetPosition, float epsilon)
    {
        if (distanceRange.x <= targetPosition && targetPosition <= distanceRange.y)
        {
            var wait = new WaitForSeconds(sendDataFramerate);
            float step = (speed * sendDataFramerate);

            while (Mathf.Abs(targetPosition - currentPosition) > epsilon)
            {
                float smoothPosition = Mathf.MoveTowards(currentPosition, targetPosition, step);
                currentPosition = Mathf.Clamp(smoothPosition, distanceRange.x, distanceRange.y);

                OnValueChange();
                yield return wait;
            }

            OnValueChange();
            PlayAPI.OnComponentModified(this);
        }

        pickCoroutine = null;
    }

    // Animation button coroutine for hold mode
    private IEnumerator AnimationButtonCoroutineHoldMode(float targetPosition, float epsilon, float initialPosition)
    {
        currentPosition = initialPosition;

        if (distanceRange.x <= targetPosition && targetPosition <= distanceRange.y)
        {
            float startTime = Time.time;
            float duration = delay;

            while (Time.time - startTime < duration)
            {
                float t = (Time.time - startTime) / duration;
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                float smoothPosition = Mathf.Lerp(initialPosition, targetPosition, smoothT);
                currentPosition = Mathf.Clamp(smoothPosition, distanceRange.x, distanceRange.y);

                OnValueChange();
                yield return null;
            }

            currentPosition = targetPosition;
            OnValueChange();
            PlayAPI.OnComponentModified(this);
        }

        pickCoroutine = null;
    }

    public void AnimateButtonPressMode()
    {
        float pos = CurrentRealPosition;
        float targetPosition = Mathf.Abs(pos - distanceRange.x) > Mathf.Abs(pos - distanceRange.y) ? distanceRange.x : distanceRange.y;
        float epsilonPosition = Mathf.Min(0f, Mathf.Abs(distanceRange.y - distanceRange.x));

        if (pickCoroutine != null)
            (collection as AbstractAsset).StopCoroutine(pickCoroutine);

        pickCoroutine = (collection as AbstractAsset).StartCoroutine(AnimationButtonCoroutinePressMode(targetPosition, epsilonPosition));
    }

    public void AnimateButtonHoldMode()
    {
        float pos = distanceRange.x;
        float targetPosition = distanceRange.y;
        float epsilonPosition = Mathf.Min(0f, Mathf.Abs(distanceRange.y - distanceRange.x));

        if (pickCoroutine != null)
            (collection as AbstractAsset).StopCoroutine(pickCoroutine);

        pickCoroutine = (collection as AbstractAsset).StartCoroutine(AnimationButtonCoroutineHoldMode(targetPosition, epsilonPosition, pos));
    }

    public override void OnHold(AbstractInteraction.InteractionEventContent interaction)
    {
        var user1 = (interaction.user as UMI3DCollaborationUser);

        if (switchState == SwitchButtonState.Up)
        {
            if (switchMode == SwitchButtonMode.Delay)
            {
                if (activationDelay != null)
                    (collection as AbstractAsset).StopCoroutine(activationDelay);

                activationDelay = (collection as AbstractAsset).StartCoroutine(ActivationDelayCoroutine(interaction));
            }
            else if (switchMode == SwitchButtonMode.Hold)
            {
                OnManipulationStart(user1);
                OnManipulationUpdate(Time.deltaTime, false, false, new(interaction));
                OnManipulationEnd();
            }

            AnimateButtonHoldMode();
        }
        else
        {
            RefreshEvent();
            OnManipulationStart(user1);
            OnManipulationUpdate(Time.deltaTime, false, false, new(interaction));
            OnManipulationEnd();

            switchState = SwitchButtonState.Up;
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(asset.object3D.objectPosition.SetValue(startTransform, true));
            TransactionHelper.Dispatch(transaction);
            OnManipulationEnd();

        }
    }

    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        OnManipulationEnd();

        if (switchMode == SwitchButtonMode.Hold)
        {
            switchState = SwitchButtonState.Down;

            OnManipulationStart(interaction.user as UMI3DCollaborationUser);
            OnManipulationUpdate(Time.deltaTime, false, false, new(interaction));
            OnManipulationEnd();

            switchState = SwitchButtonState.Up;
        }

        if (switchState == SwitchButtonState.Up)
        {
            if (activationDelay != null)
                (collection as AbstractAsset).StopCoroutine(activationDelay);

            if (pickCoroutine != null)
                (collection as AbstractAsset).StopCoroutine(pickCoroutine);

            if (!isHoldTranslationCoroutineOver)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(asset.object3D.objectPosition.SetValue(startTransform, true));
                TransactionHelper.Dispatch(transaction);
            }
            else
            {
                isHoldTranslationCoroutineOver = false;
            }
        }
        else
        {
            currentPosition = distanceRange.x;
        }
    }

    private IEnumerator ActivationDelayCoroutine(AbstractInteraction.InteractionEventContent interaction)
    {
        var user1 = (interaction.user as UMI3DCollaborationUser);

        yield return new WaitForSeconds(delay);

        OnManipulationStart(user1);
        OnManipulationUpdate(Time.deltaTime, false, false, new (interaction));
        OnManipulationEnd();

        if (switchState == SwitchButtonState.Up)
            switchState = SwitchButtonState.Down;
        isHoldTranslationCoroutineOver = true;
        activationDelay = null;
        pickCoroutine = null;
    }

    public void SetHoldMode()
    {
        switch (switchMode)
        {
            case SwitchButtonMode.Press:

                foreach (UMI3DEvent pick in pickEvents.Values)
                {
                    pick.Hold = false;
                }
                grabEvent.Hold = false;

                break;
            case SwitchButtonMode.Hold:
            case SwitchButtonMode.Delay:

                foreach (UMI3DEvent pick in pickEvents.Values)
                {
                    pick.Hold = true;
                }
                grabEvent.Hold = true;

                break;
            default:
                break;
        }
    }

    void SetSwitchDefaultPositionOnServerStart()
    {
        AbstractAsset asset = collection as AbstractAsset;
        startTransform = asset.object3D.transform.localPosition;

        if (switchState == SwitchButtonState.Down)
        {
            switch (switchMode)
            {
                case SwitchButtonMode.Press:
                    AnimateButtonPressMode();
                    break;
                case SwitchButtonMode.Delay:
                case SwitchButtonMode.Hold:
                    AnimateButtonHoldMode();
                    break;
                default:
                    break;
            }
        }
    }

    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationSwitchButtonMessage)
        {
            operation = new SwitchButtonOperation(message, this);
            operations.Add(operation.Id, operation);
            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationButtonMessage are supported for " + GetType() + " component");
        }
        return operation;
    }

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

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);
        SketchAPI.onUMI3DLaunched.AddListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DLaunched.AddListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DLaunched.AddListener(SetHoldMode);
        SketchAPI.onUMI3DStopped.AddListener(SetHoldMode);

        interactable.Display.name = "Switch Up/Down";
        grabEvent.Display.name = "Click on switch";
        grabEvent.onTrigger.AddListener(VRClick);
        grabEvent.onHold.AddListener(OnHold);
        grabEvent.onRelease.AddListener(OnRelease);

    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);
        SketchAPI.onUMI3DLaunched.RemoveListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DStopped.RemoveListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DLaunched.RemoveListener(SetHoldMode);
        SketchAPI.onUMI3DStopped.RemoveListener(SetHoldMode);
    }

    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(IsUserManipulating ? false : true);
        transaction.AddIfNotNull(GetOnValueChangedUMI3DOperations());
        TransactionHelper.Dispatch(transaction);
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationSwitchButton();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationSwitchButton component)
        {
            CloneCommonData(component);
        }
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);
        switch (message)
        {
            case InformationManipulationSwitchButtonMessage informationManipulationSwitchButtonMessage:
                SetAxe(informationManipulationSwitchButtonMessage.translationAxis, false);
                SetDistanceRange(informationManipulationSwitchButtonMessage.distanceRange, false);
                SetOperationUpName(informationManipulationSwitchButtonMessage.upOperationName);
                SetOperationDownName(informationManipulationSwitchButtonMessage.downOperationName);
                SetEventUpName(informationManipulationSwitchButtonMessage.upEventName);
                SetEventDownName(informationManipulationSwitchButtonMessage.downEventName);
                SetActivationTimeDelay(informationManipulationSwitchButtonMessage.delay);
                SetTranslationSpeed(informationManipulationSwitchButtonMessage.speed);
                SetSwitchButtonMode(informationManipulationSwitchButtonMessage.mode);
                SetSwitchButtonState(informationManipulationSwitchButtonMessage.state);

                break;
            case SetSwitchButtonMode switchButtonModeMessage:
                SetSwitchButtonMode(switchButtonModeMessage.mode);
                break;
            case SetSwitchButtonState switchButtonStateMessage:
                SetSwitchButtonState(switchButtonStateMessage.state);
                break;
            case SetSwitchTranslationOffsetSliderMessage translationOffsetSliderMessage:

                break;
            case SetSwitchTranslationOffsetXSliderMessage translationOffsetXSliderMessage:

                break;
            case SetSwitchTranslationOffsetYSliderMessage translationOffsetYSliderMessage:

                break;
            case SetSwitchTranslationOffsetZSliderMessage translationOffsetZSliderMessage:

                break;
            case SetSwitchAxisSliderMessage switchAxisSliderMessage:
                SetAxe(switchAxisSliderMessage.axe);
                break;
            case SetSwitchAxisXSliderMessage switchAxisXSliderMessage:
                SetAxeX(switchAxisXSliderMessage.axeX);
                break;
            case SetSwitchAxisYSliderMessage switchAxisYSliderMessage:
                SetAxeY(switchAxisYSliderMessage.axeY);
                break;
            case SetSwitchAxisZSliderMessage switchAxisZSliderMessage:
                SetAxeZ(switchAxisZSliderMessage.axeZ);
                break;
            case SetSwitchDistanceRangeSliderMessage switchDistanceRangeSliderMessage:
                SetDistanceRange(switchDistanceRangeSliderMessage.distanceRange);
                break;
            case SetSwitchDistanceRangeMinSliderMessage switchDistanceRangeMinSliderMessage:
                SetDistanceRangeMin(switchDistanceRangeMinSliderMessage.min);
                break;
            case SetSwitchDistanceRangeMaxSliderMessage switchDistanceRangeMaxSliderMessage:
                SetDistanceRangeMax(switchDistanceRangeMaxSliderMessage.max);
                break;
            case SetUpOperationNameMessage upOperationNameMessage:
                SetOperationUpName(upOperationNameMessage.upOperationName);
                break;
            case SetDownOperationNameMessage downOperationNameMessage:
                SetOperationDownName(downOperationNameMessage.downOperationName);
                break;
            case SetUpEventNameMessage upEventNameMessage:
                SetEventUpName(upEventNameMessage.upEventName);
                break;
            case SetDownEventNameMessage downEventNameMessage:
                SetEventDownName(downEventNameMessage.downEventName);
                break;
            case SetActivationDelayMessage activationDelayMessage:
                SetActivationTimeDelay(activationDelayMessage.delay);
                break;
            case SetTranslationSpeedMessage translationSpeedMessage:
                SetTranslationSpeed(translationSpeedMessage.speed);
                break;
        }
    }

    protected override void SetTopics()
    {
    }

    public override AbstractComponentMessage GetInformation()
    {
        var asset = collection as AbstractAsset;
        var msg = new InformationManipulationSwitchButtonMessage
        {
            mode = switchMode,
            state = switchState,
            translationAxis = translationAxis,
            distanceRange = distanceRange,
            delay = delay,
            upOperationName = upOperationName,
            downOperationName = downOperationName,
            upEventName = upEventName,
            downEventName = downEventName,
            speed = speed,
            worldPositionWithoutComponent = asset.transform.position - asset.transform.TransformDirection(translationAxis).normalized * CurrentRealPosition
        };

        SetInformationMessage(msg);
        return msg;
    }

    #region Setter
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

    public void SetSwitchButtonMode(SwitchButtonMode mode)
    {
        this.switchMode = mode;
    }

    public void SetSwitchButtonState(SwitchButtonState state)
    {
        this.switchState = state;
        SetHoldMode();
    }

    public void SetActivationTimeDelay(float delay)
    {
        this.delay = delay;
    }

    public void SetOperationUpName(string name)
    {
        this.upOperationName = name;
    }

    public void SetOperationDownName(string name)
    {
        this.downOperationName = name;
    }

    public void SetEventUpName(string name)
    {
        this.upEventName = name;
    }

    public void SetEventDownName(string name)
    {
        this.downEventName = name;
    }

    public void SetTranslationSpeed(float speed)
    {
        this.speed = speed;
    }

    #endregion

    #endregion
}

#region Message

public class InformationManipulationSwitchButtonMessage : InformationManipulationMessage
{
    public SerializableVector3 translationAxis = Vector3.right;
    public SerializableVector2 distanceRange = new Vector2(0, 1);
    public string upOperationName = "New operation";
    public string downOperationName = "New operation";
    public string upEventName = "New Event";
    public string downEventName = "New Event";
    public float delay = 0;
    public float speed = 1;
    public SwitchButtonMode mode = SwitchButtonMode.Press;
    public SwitchButtonState state = SwitchButtonState.Up;
    public SerializableVector3 worldPositionWithoutComponent = Vector3.zero;
}

public class SetSwitchTranslationOffsetSliderMessage : AbstractComponentMessage
{
    public SerializableVector3 translationOffset;
}

public class SetSwitchTranslationOffsetXSliderMessage : AbstractComponentMessage
{
    public float translationOffsetX;
}

public class SetSwitchTranslationOffsetYSliderMessage : AbstractComponentMessage
{
    public float translationOffsetY;
}

public class SetSwitchTranslationOffsetZSliderMessage : AbstractComponentMessage
{
    public float translationOffsetZ;
}

public class SetSwitchAxisSliderMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
}

public class SetSwitchAxisXSliderMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetSwitchAxisYSliderMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetSwitchAxisZSliderMessage : AbstractComponentMessage
{
    public float axeZ;
}

public class SetSwitchDistanceRangeSliderMessage : AbstractComponentMessage
{
    public SerializableVector2 distanceRange;
}

public class SetSwitchDistanceRangeMinSliderMessage : AbstractComponentMessage
{
    public float min;
}

public class SetSwitchDistanceRangeMaxSliderMessage : AbstractComponentMessage
{
    public float max;
}

public class SetUpOperationNameMessage : AbstractComponentMessage
{
    public string upOperationName;
}

public class SetDownOperationNameMessage : AbstractComponentMessage
{
    public string downOperationName;
}

public class SetUpEventNameMessage : AbstractComponentMessage
{
    public string upEventName;
}

public class SetDownEventNameMessage : AbstractComponentMessage
{
    public string downEventName;
}

public class SetActivationDelayMessage : AbstractComponentMessage
{
    public float delay;
}

public class SetTranslationSpeedMessage : AbstractComponentMessage
{
    public float speed;
}

public class SetSwitchButtonMode : AbstractComponentMessage
{
    public SwitchButtonMode mode = SwitchButtonMode.Press;
}

public class SetSwitchButtonState : AbstractComponentMessage
{
    public SwitchButtonState state = SwitchButtonState.Down;
}

public enum SwitchButtonMode
{
    /*
     * Press mode : user toggles button state with a simple click.
     */
    Press,
    /*
     * Delay mode : user needs to hold button activation time to press the button. Button goes back go default state with a simple click. 
     */
    Delay,
    /*
     * Hold mode : button is active once a user starts holding the button and not active once the users stop holding the interaction.
     */
    Hold
}
public enum SwitchButtonState
{
    Up, Down
}
#endregion