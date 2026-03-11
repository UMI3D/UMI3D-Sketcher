using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

[HiddenComponent(true, true)]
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
            component.axe = this.axe;
            component.angleMagnitude = this.angleMagnitude;
            component.angleOffset = this.angleOffset;
            component.isClockwise = this.isClockwise;
            component.rotationCenter = this.rotationCenter;
            component.initialState = this.initialState;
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

    [System.Obsolete]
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
            this.collection.AddRotationDelta(this, this.axe.normalized * ((this.isClockwise) ? 1 : -1) * (this.currentAngle + this.angleOffset))
        };

        // Calculate rotationCenter decal

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform.parent);
        this.helper.transform.localPosition = ((AbstractAsset)this.collection).Position;
        Vector3 v = this.helper.transform.position;

        this.helper.transform.LookAt(this.helper.transform.position + ((AbstractAsset)this.collection).transform.TransformDirection(this.axe));
        this.pivotDirection = this.helper.transform.forward;

        this.helper.transform.localPosition = this.helper.transform.localPosition + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.right) * -this.rotationCenter.x + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.up) * this.rotationCenter.y;

        this.helper2.transform.position = v;

        this.helper.transform.Rotate(this.helper.transform.forward, (this.currentAngle + this.angleOffset) * ((this.isClockwise) ? 1 : -1), Space.World);

        Vector3 position = this.helper2.transform.position;

        this.pivotPosition = this.helper.transform.position;

        operations.Add(this.collection.AddPositionDelta(this, this.helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)this.collection).Position));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform);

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

        Object.Destroy(this.helper);
        Object.Destroy(this.helper2);

        Object.Destroy(this.umi3dEvent);
        Object.Destroy(this.umi3dPick);

        ((AbstractAsset)this.collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        this.helper = new GameObject("pivotHelper");
        this.helper.transform.SetParent(((AbstractAsset)collection).transform);
        this.helper.transform.localPosition = Vector3.zero;

        this.helper2 = new GameObject("pivotHelper2");
        this.helper2.transform.SetParent(this.helper.transform);
        this.helper2.transform.localPosition = Vector3.zero;
        this.helper2.transform.localRotation = Quaternion.identity;

        this.pivotPosition = ((AbstractAsset)collection).transform.position;

        Transaction transaction = TransactionHelper.Create(true);

        ((AbstractAsset)collection).LockRotation(this, this.axe);
        if (this.rotationCenter != Vector2.zero) ((AbstractAsset)collection).LockPosition(this, Vector3.one);

        UMI3DInteractable interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable.Display.name = "Pivot";

        this.umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        this.umi3dEvent.Display.name = "Rotate";
        this.umi3dEvent.Hold = true;
        this.umi3dEvent.onHold.AddListener(OnHold);
        this.umi3dEvent.onRelease.AddListener(OnRelease);

        transaction.AddIfNotNull(this.umi3dEvent.GetLoadEntity());
        transaction.AddIfNotNull(interactable.objectInteractions.Add(this.umi3dEvent));

        this.umi3dPick = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        this.umi3dPick.Display.name = "Pick Rotate";
        this.umi3dPick.Hold = false;
        this.umi3dPick.onTrigger.AddListener(OnPick);

        transaction.AddIfNotNull(this.umi3dPick.GetLoadEntity());
        transaction.AddIfNotNull(interactable.objectInteractions.Add(this.umi3dPick));

        transaction.AddIfNotNull(OnChangeValue());

        TransactionHelper.Dispatch(transaction);
    }

    private bool opening = false;
    private bool coroutineLaunched = false;

    private IEnumerator OpenOrClose()
    {
        this.coroutineLaunched = true;
        do
        {
            yield return null;

            this.currentAngle = Mathf.Clamp(this.currentAngle + (((this.opening) ? 1 : -1) * this.angleMagnitude * Time.deltaTime), 0f, this.angleMagnitude);

            OnValueChange();
        } while (this.currentAngle > 0 && this.currentAngle < this.angleMagnitude);

        this.coroutineLaunched = false;
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        if (this.currentAngle < .02f)
            this.opening = true;
        else if (this.currentAngle > .98f)
            this.opening = false;

        if (!this.coroutineLaunched)
            ((AbstractAsset)this.collection).StartCoroutine(OpenOrClose());
    }

    private Vector3 pivotPosition;
    private Vector3 pivotDirection;
    private Vector3 lastHitPoint;
    private bool lastHitPointInitiated = false;
    public void OnHold(AbstractInteraction.InteractionEventContent interaction)
    {
        ((AbstractAsset)this.collection).StartCoroutine(OnHoldCoroutine(interaction.user as UMI3DCollaborationUser, interaction.boneType));
    }

    private IEnumerator OnHoldCoroutine(UMI3DCollaborationUser user, uint boneType)
    {
        (Vector3 position, Quaternion rotation) bone;
        do
        {
            bone = TwinPlayer.Instance.GetControllerTransform(user, boneType);
            var intersectPlane = new Plane(this.pivotDirection, this.pivotPosition);

            Vector3 rayOrigin = bone.position;
            Vector3 rayDirection = -this.pivotDirection;

            var ray = new Ray(rayOrigin, rayDirection);

            intersectPlane.Raycast(ray, out float enter);

            Vector3 hitPoint = ray.GetPoint(enter);

            if (!this.lastHitPointInitiated)
            {
                this.lastHitPoint = hitPoint;
                this.lastHitPointInitiated = true;
            }
            else
            {
                float angle = Vector3.SignedAngle(this.lastHitPoint - this.pivotPosition, hitPoint - this.pivotPosition, this.pivotDirection);

                this.currentAngle = Mathf.Clamp(this.currentAngle + (((this.isClockwise) ? 1 : -1) * angle), 0f, this.angleMagnitude);

                this.lastHitPoint = hitPoint;

                OnValueChange();
            }

            yield return null;
        } while (user != null && this.lastHitPointInitiated);
    }

    private void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {
        this.lastHitPointInitiated = false;
    }

    #region Setters

    private void SetAxe(Vector3 v, bool update = true)
    {
        if (v != this.axe)
        {
            this.axe = v;

            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeX(float x)
    {
        if (this.axe.x != x)
        {
            this.axe.x = x;

            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeY(float y)
    {
        if (this.axe.y != y)
        {
            this.axe.y = y;

            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZ(float z)
    {
        if (this.axe.z != z)
        {
            this.axe.z = z;

            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetMagnitude(float magnitude, bool update = true)
    {
        if (this.angleMagnitude != magnitude && magnitude != 0)
        {
            this.angleMagnitude = magnitude;

            this.opening = this.initialState > 0f;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetOffset(float offset, bool update = true)
    {
        if (this.angleOffset != offset)
        {
            this.angleOffset = offset;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetClockwise(bool b, bool update = true)
    {
        if (this.isClockwise != b)
        {
            this.isClockwise = b;

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenter(Vector2 v, bool update = true)
    {
        if (this.rotationCenter != v)
        {
            this.rotationCenter = v;

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector2.zero) ? Vector3.one : Vector3.zero);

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

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector2.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetRotationCenterY(float y)
    {
        if (this.rotationCenter.y != y)
        {
            this.rotationCenter.y = y;

            ((AbstractAsset)this.collection).LockPosition(this, (this.rotationCenter != Vector2.zero) ? Vector3.one : Vector3.zero);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetInitialState(float f, bool update = true)
    {
        if (this.initialState != f)
        {
            this.initialState = f;

            this.currentAngle = f * this.angleMagnitude;
            this.opening = this.initialState > 0f;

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