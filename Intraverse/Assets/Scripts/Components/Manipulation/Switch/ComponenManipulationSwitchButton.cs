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
    public Vector2 distanceRange = new(0, 1);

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
    public float CurrentRealPosition => this.currentPosition;

    private GenericTopic positionTopic;
    private Coroutine activationDelay;
    public AbstractAsset asset => ((AbstractAsset)this.collection);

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

        this.switchState = (this.switchState == SwitchButtonState.Up) ? SwitchButtonState.Down : SwitchButtonState.Up;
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

        foreach (AbstractManipulationOperation op in this.operations.Values)
        {
            foreach (KeyValuePair<UMI3DCollaborationUser, bool> entry in this.users.Where(e => !e.Value))
            {
                if (this.interactable.objectInteractions.GetValue(entry.Key).Contains(op.pickEvent))
                {
                    transaction.AddIfNotNull(this.interactable.objectInteractions.Remove(entry.Key, op.pickEvent));
                }
            }
        }

        TransactionHelper.Dispatch(transaction);
    }

    // Animation button coroutine for press mode
    private IEnumerator AnimationButtonCoroutinePressMode(float targetPosition, float epsilon)
    {
        if (this.distanceRange.x <= targetPosition && targetPosition <= this.distanceRange.y)
        {
            var wait = new WaitForSeconds(this.sendDataFramerate);
            float step = (this.speed * this.sendDataFramerate);

            while (Mathf.Abs(targetPosition - this.currentPosition) > epsilon)
            {
                float smoothPosition = Mathf.MoveTowards(this.currentPosition, targetPosition, step);
                this.currentPosition = Mathf.Clamp(smoothPosition, this.distanceRange.x, this.distanceRange.y);

                OnValueChange();
                yield return wait;
            }

            OnValueChange();
            PlayAPI.OnComponentModified(this);
        }

        this.pickCoroutine = null;
    }

    // Animation button coroutine for hold mode
    private IEnumerator AnimationButtonCoroutineHoldMode(float targetPosition, float epsilon, float initialPosition)
    {
        this.currentPosition = initialPosition;

        if (this.distanceRange.x <= targetPosition && targetPosition <= this.distanceRange.y)
        {
            float startTime = Time.time;
            float duration = this.delay;

            while (Time.time - startTime < duration)
            {
                float t = (Time.time - startTime) / duration;
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                float smoothPosition = Mathf.Lerp(initialPosition, targetPosition, smoothT);
                this.currentPosition = Mathf.Clamp(smoothPosition, this.distanceRange.x, this.distanceRange.y);

                OnValueChange();
                yield return null;
            }

            this.currentPosition = targetPosition;
            OnValueChange();
            PlayAPI.OnComponentModified(this);
        }

        this.pickCoroutine = null;
    }

    public void AnimateButtonPressMode()
    {
        float pos = this.CurrentRealPosition;
        float targetPosition = Mathf.Abs(pos - this.distanceRange.x) > Mathf.Abs(pos - this.distanceRange.y) ? this.distanceRange.x : this.distanceRange.y;
        float epsilonPosition = Mathf.Min(0f, Mathf.Abs(this.distanceRange.y - this.distanceRange.x));

        if (this.pickCoroutine != null)
            (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

        this.pickCoroutine = (this.collection as AbstractAsset).StartCoroutine(AnimationButtonCoroutinePressMode(targetPosition, epsilonPosition));
    }

    public void AnimateButtonHoldMode()
    {
        float pos = this.distanceRange.x;
        float targetPosition = this.distanceRange.y;
        float epsilonPosition = Mathf.Min(0f, Mathf.Abs(this.distanceRange.y - this.distanceRange.x));

        if (this.pickCoroutine != null)
            (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

        this.pickCoroutine = (this.collection as AbstractAsset).StartCoroutine(AnimationButtonCoroutineHoldMode(targetPosition, epsilonPosition, pos));
    }

    public override void OnHold(AbstractInteraction.InteractionEventContent interaction)
    {
        var user1 = (interaction.user as UMI3DCollaborationUser);

        if (this.switchState == SwitchButtonState.Up)
        {
            if (this.switchMode == SwitchButtonMode.Delay)
            {
                if (this.activationDelay != null)
                    (this.collection as AbstractAsset).StopCoroutine(this.activationDelay);

                this.activationDelay = (this.collection as AbstractAsset).StartCoroutine(ActivationDelayCoroutine(interaction));
            }
            else if (this.switchMode == SwitchButtonMode.Hold)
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

            this.switchState = SwitchButtonState.Up;
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(this.asset.object3D.objectPosition.SetValue(this.startTransform, true));
            TransactionHelper.Dispatch(transaction);
            OnManipulationEnd();

        }
    }

    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        OnManipulationEnd();

        if (this.switchMode == SwitchButtonMode.Hold)
        {
            this.switchState = SwitchButtonState.Down;

            OnManipulationStart(interaction.user as UMI3DCollaborationUser);
            OnManipulationUpdate(Time.deltaTime, false, false, new(interaction));
            OnManipulationEnd();

            this.switchState = SwitchButtonState.Up;
        }

        if (this.switchState == SwitchButtonState.Up)
        {
            if (this.activationDelay != null)
                (this.collection as AbstractAsset).StopCoroutine(this.activationDelay);

            if (this.pickCoroutine != null)
                (this.collection as AbstractAsset).StopCoroutine(this.pickCoroutine);

            if (!this.isHoldTranslationCoroutineOver)
            {
                Transaction transaction = TransactionHelper.Create(true);
                transaction.AddIfNotNull(this.asset.object3D.objectPosition.SetValue(this.startTransform, true));
                TransactionHelper.Dispatch(transaction);
            }
            else
            {
                this.isHoldTranslationCoroutineOver = false;
            }
        }
        else
        {
            this.currentPosition = this.distanceRange.x;
        }
    }

    private IEnumerator ActivationDelayCoroutine(AbstractInteraction.InteractionEventContent interaction)
    {
        var user1 = (interaction.user as UMI3DCollaborationUser);

        yield return new WaitForSeconds(this.delay);

        OnManipulationStart(user1);
        OnManipulationUpdate(Time.deltaTime, false, false, new(interaction));
        OnManipulationEnd();

        if (this.switchState == SwitchButtonState.Up)
            this.switchState = SwitchButtonState.Down;
        this.isHoldTranslationCoroutineOver = true;
        this.activationDelay = null;
        this.pickCoroutine = null;
    }

    public void SetHoldMode()
    {
        switch (this.switchMode)
        {
            case SwitchButtonMode.Press:

                foreach (UMI3DEvent pick in this.pickEvents.Values)
                {
                    pick.Hold = false;
                }

                this.grabEvent.Hold = false;

                break;
            case SwitchButtonMode.Hold:
            case SwitchButtonMode.Delay:

                foreach (UMI3DEvent pick in this.pickEvents.Values)
                {
                    pick.Hold = true;
                }

                this.grabEvent.Hold = true;

                break;
            default:
                break;
        }
    }

    void SetSwitchDefaultPositionOnServerStart()
    {
        AbstractAsset asset = this.collection as AbstractAsset;
        this.startTransform = asset.object3D.transform.localPosition;

        if (this.switchState == SwitchButtonState.Down)
        {
            switch (this.switchMode)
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
        AbstractManipulationOperation operation;
        if (message is InformationOperationSwitchButtonMessage)
        {
            operation = new SwitchButtonOperation(message, this);
            this.operations.Add(operation.Id, operation);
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
            this.collection.AddPositionDelta(this, Quaternion.Euler(((AbstractAsset)this.collection).Rotation) * this.translationAxis.normalized * this.CurrentRealPosition, !this.IsUserManipulating)
        };

        if (this.positionTopic != null)
            this.positionTopic.Value = new JSONObject(this.CurrentRealPosition);

        return operations;
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);
        SketchAPI.onUMI3DLaunched.AddListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DLaunched.AddListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DLaunched.AddListener(SetHoldMode);
        SketchAPI.onUMI3DStopped.AddListener(SetHoldMode);

        this.interactable.Display.name = "Switch Up/Down";
        this.grabEvent.Display.name = "Click on switch";
        this.grabEvent.onTrigger.AddListener(VRClick);
        this.grabEvent.onHold.AddListener(OnHold);
        this.grabEvent.onRelease.AddListener(OnRelease);

    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);
        SketchAPI.onUMI3DLaunched.RemoveListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DStopped.RemoveListener(SetSwitchDefaultPositionOnServerStart);
        SketchAPI.onUMI3DLaunched.RemoveListener(SetHoldMode);
        SketchAPI.onUMI3DStopped.RemoveListener(SetHoldMode);
    }

    [System.Obsolete]
    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(!this.IsUserManipulating);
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
            case SetSwitchTranslationOffsetSliderMessage:
                break;
            case SetSwitchTranslationOffsetXSliderMessage:
                break;
            case SetSwitchTranslationOffsetYSliderMessage:
                break;
            case SetSwitchTranslationOffsetZSliderMessage:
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
        var asset = this.collection as AbstractAsset;
        var msg = new InformationManipulationSwitchButtonMessage
        {
            mode = this.switchMode,
            state = this.switchState,
            translationAxis = this.translationAxis,
            distanceRange = this.distanceRange,
            delay = this.delay,
            upOperationName = this.upOperationName,
            downOperationName = this.downOperationName,
            upEventName = this.upEventName,
            downEventName = this.downEventName,
            speed = this.speed,
            worldPositionWithoutComponent = asset.transform.position - asset.transform.TransformDirection(this.translationAxis).normalized * this.CurrentRealPosition
        };

        SetInformationMessage(msg);
        return msg;
    }

    #region Setter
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