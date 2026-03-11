using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

[AssetPath("Components/Misc.")]
[ComponentLabel("Pivot")]
public class ComponentPivot : AbstractComponent, IMultiEditable
{
    private GameObject helper = null;
    private GameObject helper2 = null;
    private UMI3DEvent umi3dEvent = null;
    private UMI3DEvent umi3dPick = null;
    private Vector3 axe = Vector3.left;
    private float angleMagnitude = 90f;
    private float angleOffset = 0f;
    private bool isClockwise = true;
    private Vector2 rotationCenter = Vector2.zero;
    private float initialState = 0f;
    private float currentAngle = 0f;

    public ComponentPivot()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentPivot();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentPivot component)
        {
            component.axe = axe;
            component.angleMagnitude = angleMagnitude;
            component.angleOffset = angleOffset;
            component.isClockwise = isClockwise;
            component.rotationCenter = rotationCenter;
            component.initialState = initialState;
        }
    }

    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override void Init()
    {
        base.Init();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(OnChangeValue());

        TransactionHelper.Dispatch(transaction);
    }

    public List<Operation> OnChangeValue()
    {
        var operations = new List<Operation>
        {
            collection.AddRotationDelta(this, axe.normalized * ((isClockwise) ? 1 : -1) * (currentAngle + angleOffset))
        };

        // Calculate rotationCenter decal

        helper.transform.SetParent(((AbstractAsset)collection).transform.parent);
        helper.transform.localPosition = ((AbstractAsset)collection).Position;
        Vector3 v = helper.transform.position;

        helper.transform.LookAt(helper.transform.position + ((AbstractAsset)collection).transform.TransformDirection(axe));
        pivotDirection = helper.transform.forward;

        helper.transform.localPosition = helper.transform.localPosition + helper.transform.parent.InverseTransformDirection(helper.transform.right) * -rotationCenter.x + helper.transform.parent.InverseTransformDirection(helper.transform.up) * rotationCenter.y;

        helper2.transform.position = v;

        helper.transform.Rotate(helper.transform.forward, (currentAngle + angleOffset) * ((isClockwise) ? 1 : -1), Space.World);

        Vector3 position = helper2.transform.position;

        pivotPosition = helper.transform.position;

        operations.Add(collection.AddPositionDelta(this, helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)collection).Position));

        helper.transform.SetParent(((AbstractAsset)collection).transform);

        return operations;
    }

    public override void OnDataEntryChange(DataEntry entry)
    {

    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {

    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {

    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(helper);
        Object.Destroy(helper2);

        Object.Destroy(umi3dEvent);
        Object.Destroy(umi3dPick);

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        helper = new GameObject("pivotHelper");
        helper.transform.SetParent(((AbstractAsset)collection).transform);
        helper.transform.localPosition = Vector3.zero;

        helper2 = new GameObject("pivotHelper2");
        helper2.transform.SetParent(helper.transform);
        helper2.transform.localPosition = Vector3.zero;
        helper2.transform.localRotation = Quaternion.identity;

        pivotPosition = ((AbstractAsset)collection).transform.position;

        Transaction transaction = TransactionHelper.Create(true);

        ((AbstractAsset)collection).LockRotation(this, axe);
        if (rotationCenter != Vector2.zero) ((AbstractAsset)collection).LockPosition(this, Vector3.one);

        UMI3DInteractable interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable.Display.name = "Pivot";

        umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dEvent.Display.name = "Rotate";
        umi3dEvent.Hold = true;
        umi3dEvent.onHold.AddListener(OnHold);
        umi3dEvent.onRelease.AddListener(OnRelease);

        transaction.AddIfNotNull(umi3dEvent.GetLoadEntity());
        transaction.AddIfNotNull(interactable.objectInteractions.Add(umi3dEvent));

        umi3dPick = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dPick.Display.name = "Pick Rotate";
        umi3dPick.Hold = false;
        umi3dPick.onTrigger.AddListener(OnPick);

        transaction.AddIfNotNull(umi3dPick.GetLoadEntity());
        transaction.AddIfNotNull(interactable.objectInteractions.Add(umi3dPick));

        transaction.AddIfNotNull(OnChangeValue());

        TransactionHelper.Dispatch(transaction);
    }

    private bool opening = false;
    private bool coroutineLaunched = false;

    private IEnumerator OpenOrClose()
    {
        coroutineLaunched = true;
        do
        {
            yield return null;

            currentAngle = Mathf.Clamp(currentAngle + (((opening) ? 1 : -1) * angleMagnitude * Time.deltaTime), 0f, angleMagnitude);

            OnValueChange();
        } while (currentAngle > 0 && currentAngle < angleMagnitude);

        coroutineLaunched = false;
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        if (currentAngle < .02f)
            opening = true;
        else if (currentAngle > .98f)
            opening = false;

        if (!coroutineLaunched)
            ((AbstractAsset)collection).StartCoroutine(OpenOrClose());
    }

    private Vector3 pivotPosition;
    private Vector3 pivotDirection;
    private Vector3 lastHitPoint;
    private bool lastHitPointInitiated = false;
    public void OnHold(AbstractInteraction.InteractionEventContent interaction)
    {
        ((AbstractAsset)collection).StartCoroutine(OnHoldCoroutine(interaction.user as UMI3DCollaborationUser, interaction.boneType));
    }

    private IEnumerator OnHoldCoroutine(UMI3DCollaborationUser user, uint boneType)
    {
        (Vector3 position, Quaternion rotation) bone;
        do
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);
            var intersectPlane = new Plane(pivotDirection, pivotPosition);

            Vector3 rayOrigin = bone.position;
            Vector3 rayDirection = -pivotDirection;

            var ray = new Ray(rayOrigin, rayDirection);

            intersectPlane.Raycast(ray, out float enter);

            Vector3 hitPoint = ray.GetPoint(enter);

            if (!lastHitPointInitiated)
            {
                lastHitPoint = hitPoint;
                lastHitPointInitiated = true;
            }
            else
            {
                float angle = Vector3.SignedAngle(lastHitPoint - pivotPosition, hitPoint - pivotPosition, pivotDirection);

                currentAngle = Mathf.Clamp(currentAngle + (((isClockwise) ? 1 : -1) * angle), 0f, angleMagnitude);

                lastHitPoint = hitPoint;

                OnValueChange();
            }

            yield return null;
        } while (user != null && lastHitPointInitiated);
    }

    private void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        lastHitPointInitiated = false;
    }

    #region Setters

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != axe)
        {
            axe = v;

            ((AbstractAsset)collection).LockRotation(this, axe);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeX(float x)
    {
        if (axe.x != x)
        {
            axe.x = x;

            ((AbstractAsset)collection).LockRotation(this, axe);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (axe.y != y)
        {
            axe.y = y;

            ((AbstractAsset)collection).LockRotation(this, axe);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (axe.z != z)
        {
            axe.z = z;

            ((AbstractAsset)collection).LockRotation(this, axe);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMagnitude(float magnitude, bool update = true)
    {
        if (angleMagnitude != magnitude && magnitude != 0)
        {
            angleMagnitude = magnitude;

            opening = initialState > 0f;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetOffset(float offset, bool update = true)
    {
        if (angleOffset != offset)
        {
            angleOffset = offset;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetClockwise(bool b, bool update = true)
    {
        if (isClockwise != b)
        {
            isClockwise = b;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenter(Vector2 v, bool update = true)
    {
        if (rotationCenter != v)
        {
            rotationCenter = v;

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector2.zero) ? Vector3.one : Vector3.zero);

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

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector2.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterY(float y)
    {
        if (rotationCenter.y != y)
        {
            rotationCenter.y = y;

            ((AbstractAsset)collection).LockPosition(this, (rotationCenter != Vector2.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetInitialState(float f, bool update = true)
    {
        if (initialState != f)
        {
            initialState = f;

            currentAngle = f * angleMagnitude;
            opening = initialState > 0f;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationPivotMessage)
        {
            var msg = message as InformationPivotMessage;

            SetAxe(msg.axe, false);
            SetMagnitude(msg.angleMagnitude, false);
            SetOffset(msg.angleOffset, false);
            SetClockwise(msg.isClockwise, false);
            SetRotationCenter(msg.rotationCenter, false);
            SetInitialState(msg.initialState, false);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxePivotMessage)
        {
            Vector3 v = ((SetAxePivotMessage)message).axe;

            SetAxe(v);
        }
        else if (message is SetAxeXPivotMessage)
        {
            float x = ((SetAxeXPivotMessage)message).axeX;

            SetAxeX(x);
        }
        else if (message is SetAxeYPivotMessage)
        {
            float y = ((SetAxeYPivotMessage)message).axeY;

            SetAxeY(y);
        }
        else if (message is SetAxeZPivotMessage)
        {
            float z = ((SetAxeZPivotMessage)message).axeZ;

            SetAxeZ(z);
        }
        else if (message is SetAngleMagnitudePivotMessage)
        {
            float magnitude = ((SetAngleMagnitudePivotMessage)message).angleMagnitude;

            SetMagnitude(magnitude);
        }
        else if (message is SetAngleOffsetPivotMessage)
        {
            float offset = ((SetAngleOffsetPivotMessage)message).angleOffset;

            SetOffset(offset);
        }
        else if (message is SetIsClockwisePivotMessage)
        {
            bool b = ((SetIsClockwisePivotMessage)message).isClockwise;

            SetClockwise(b);
        }
        else if (message is SetRotationCenterPivotMessage)
        {
            Vector2 v = ((SetRotationCenterPivotMessage)message).rotationCenter;

            SetRotationCenter(v);
        }
        else if (message is SetRotationCenterXPivotMessage)
        {
            float x = ((SetRotationCenterXPivotMessage)message).rotationCenterX;

            SetRotationCenterX(x);
        }
        else if (message is SetRotationCenterYPivotMessage)
        {
            float y = ((SetRotationCenterYPivotMessage)message).rotationCenterY;

            SetRotationCenterY(y);
        }
        else if (message is SetInitialStatePivotMessage)
        {
            float f = ((SetInitialStatePivotMessage)message).initialState;

            SetInitialState(f);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationPivotMessage
        {
            axe = this.axe,
            angleMagnitude = this.angleMagnitude,
            angleOffset = this.angleOffset,
            isClockwise = this.isClockwise,
            rotationCenter = this.rotationCenter,
            initialState = this.initialState,

            axeWorldPosition = this.pivotPosition
        };
    }
}

public class SetAxePivotMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
}

public class SetAxeXPivotMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetAxeYPivotMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetAxeZPivotMessage : AbstractComponentMessage
{
    public float axeZ;
}

public class SetAngleMagnitudePivotMessage : AbstractComponentMessage
{
    public float angleMagnitude;
}

public class SetAngleOffsetPivotMessage : AbstractComponentMessage
{
    public float angleOffset;
}

public class SetIsClockwisePivotMessage : AbstractComponentMessage
{
    public bool isClockwise;
}

public class SetRotationCenterPivotMessage : AbstractComponentMessage
{
    public SerializableVector2 rotationCenter;
}

public class SetRotationCenterXPivotMessage : AbstractComponentMessage
{
    public float rotationCenterX;
}

public class SetRotationCenterYPivotMessage : AbstractComponentMessage
{
    public float rotationCenterY;
}

public class SetInitialStatePivotMessage : AbstractComponentMessage
{
    public float initialState;
}

public class InformationPivotMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
    public float angleMagnitude;
    public float angleOffset;
    public bool isClockwise;
    public SerializableVector2 rotationCenter;
    public float initialState;

    public Vector3 axeWorldPosition;
}