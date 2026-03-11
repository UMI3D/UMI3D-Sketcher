using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

[AssetPath("Components/Misc.")]
[ComponentLabel("Rotate Single")]
public class ComponentRotateSingle : AbstractComponent, IMultiEditable
{
    private GameObject helper = null;
    private GameObject helper2 = null;
    private Vector3 axe = Vector3.forward;
    private Vector2 rotationCenter = Vector2.zero;
    private float offset = 0f;
    private DataSource dataSource = null;
    private DataEntry angle = null;
    private Vector3 pivotPosition;
    private static readonly float timeBetweenInterpolation = 0.2f;

    public ComponentRotateSingle()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentRotateSingle();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentRotateSingle component)
        {
            component.axe = axe;
            component.offset = offset;
            component.dataSource = dataSource;
            if (component.angle != null)
            {
                component.angle = angle;
                component.angle.Subscribe(component);
            }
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

    public List<Operation> OnChangeValue(bool forceNotNullOperation = false)
    {
        var operations = new List<Operation>();

        float angleInDegree = (((angle != null && angle.Value != null) ? angle.Value.f : 0f) + offset);
        operations.Add(collection.AddRotationDelta(this, axe.normalized * angleInDegree, forceNotNullOperation));

        helper.transform.SetParent(((AbstractAsset)collection).transform.parent);
        helper.transform.localPosition = ((AbstractAsset)collection).Position;
        Vector3 v = helper.transform.position;

        helper.transform.LookAt(helper.transform.position + ((AbstractAsset)collection).transform.TransformDirection(axe));

        helper.transform.localPosition = helper.transform.localPosition + helper.transform.parent.InverseTransformDirection(helper.transform.right) * -rotationCenter.x + helper.transform.parent.InverseTransformDirection(helper.transform.up) * rotationCenter.y;

        helper2.transform.position = v;

        helper.transform.Rotate(helper.transform.forward, angleInDegree, Space.World);

        Vector3 position = helper2.transform.position;

        pivotPosition = helper.transform.position;

        if (rotationCenter != Vector2.zero)
            operations.Add(collection.AddPositionDelta(this, helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)collection).Position, forceNotNullOperation));

        helper.transform.SetParent(((AbstractAsset)collection).transform);

        return operations;
    }

    public override void OnDataEntryChange(DataEntry entry)
    {
        if (!coroutineLaunched)
            (collection as AbstractAsset).StartCoroutine(ValueChangeCoroutine());

        OnChangeValue(); // Do not send these operations.
    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {
        OnDataSourceRemoved(this.dataSource, dataSource, angle, (DataSource dtsrc) => dataSource = dtsrc, () => angle = null);
    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {
        OnDataEntryRemoved(angle, entry, () => angle = null);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(helper);
        Object.Destroy(helper2);

        if (angle != null)
            angle.UnSubscribe(this);

        if (collection != null)
        {
            transaction.AddIfNotNull(new StopInterpolationProperty()
            {
                users = UMI3DServer.Instance.UserSet(),
                entityId = (collection as AbstractAsset).object3D.objectRotation.entityId,
                property = (collection as AbstractAsset).object3D.objectRotation.propertyId,
                stopValue = (collection as AbstractAsset).object3D.objectRotation.GetValue().Dto()
            });

            transaction.AddIfNotNull(new StopInterpolationProperty()
            {
                users = UMI3DServer.Instance.UserSet(),
                entityId = (collection as AbstractAsset).object3D.objectPosition.entityId,
                property = (collection as AbstractAsset).object3D.objectPosition.propertyId,
                stopValue = (collection as AbstractAsset).object3D.objectPosition.GetValue().Dto()
            });
        }

        coroutineLaunched = false;

        UMI3DCollaborationServer.Instance.OnUserActive.RemoveListener(OnUserJoin);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        UMI3DCollaborationServer.Instance.OnUserActive.AddListener(OnUserJoin);

        pivotPosition = ((AbstractAsset)collection).transform.position;

        ((AbstractAsset)collection).LockRotation(this, axe);
        if (rotationCenter != Vector2.zero) ((AbstractAsset)collection).LockPosition(this, Vector3.one);

        helper = new GameObject("pivotHelper");
        helper.transform.SetParent(((AbstractAsset)collection).transform);
        helper.transform.localPosition = Vector3.zero;

        helper2 = new GameObject("pivotHelper2");
        helper2.transform.SetParent(helper.transform);
        helper2.transform.localPosition = Vector3.zero;
        helper2.transform.localRotation = Quaternion.identity;

        OnValueChange();
    }

    #region Functions

    private bool coroutineLaunched = false;
    private IEnumerator ValueChangeCoroutine()
    {
        coroutineLaunched = true;

        Transaction transaction;

        while (coroutineLaunched)
        {
            transaction = TransactionHelper.Create(false);

            transaction.AddIfNotNull(OnChangeValue(true));

            TransactionHelper.Dispatch(transaction);

            yield return new WaitForSeconds(timeBetweenInterpolation);
        }

        coroutineLaunched = false;
    }

    private void OnUserJoin(UMI3DUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(new StartInterpolationProperty()
        {
            users = new HashSet<UMI3DUser> { user },
            entityId = (collection as AbstractAsset).object3D.objectRotation.entityId,
            property = (collection as AbstractAsset).object3D.objectRotation.propertyId,
            startValue = (collection as AbstractAsset).object3D.objectRotation.GetValue().Dto()
        });

        transaction.AddIfNotNull(new StartInterpolationProperty()
        {
            users = new HashSet<UMI3DUser> { user },
            entityId = (collection as AbstractAsset).object3D.objectPosition.entityId,
            property = (collection as AbstractAsset).object3D.objectPosition.propertyId,
            startValue = (collection as AbstractAsset).object3D.objectPosition.GetValue().Dto()
        });

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Setters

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

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationRotateSingleMessage)
        {
            axe = ((InformationRotateSingleMessage)message).axe;
            SetRotationCenter(((InformationRotateSingleMessage)message).rotationCenter, false);
            offset = ((InformationRotateSingleMessage)message).offset;
            ((AbstractAsset)collection).LockRotation(this, axe);

            if (((InformationRotateSingleMessage)message).dataSourceId != -1)
            {
                string dataEntryName = ((InformationRotateSingleMessage)message).dataEntryName;

                SetDataSourceOnSave(((InformationRotateSingleMessage)message).dataSourceId, angle,
                    (DataSource dtsrc) => dataSource = dtsrc,
                    () => angle = null,
                    () =>
                    {
                        SetDataEntryOnSave(dataSource, dataEntryName, angle, (DataEntry entry) => angle = entry);
                    });
            }

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeRotateSingleMessage)
        {
            axe = ((SetAxeRotateSingleMessage)message).axe;
            ((AbstractAsset)collection).LockRotation(this, axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeXRotateSingleMessage)
        {
            axe.x = ((SetAxeXRotateSingleMessage)message).axeX;
            ((AbstractAsset)collection).LockRotation(this, axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeYRotateSingleMessage)
        {
            axe.y = ((SetAxeYRotateSingleMessage)message).axeY;
            ((AbstractAsset)collection).LockRotation(this, axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeZRotateSingleMessage)
        {
            axe.z = ((SetAxeZRotateSingleMessage)message).axeZ;
            ((AbstractAsset)collection).LockRotation(this, axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetRotationCenterRotateSingleMessage)
        {
            Vector2 v = ((SetRotationCenterRotateSingleMessage)message).rotationCenter;

            SetRotationCenter(v);
        }
        else if (message is SetRotationCenterXRotateSingleMessage)
        {
            float x = ((SetRotationCenterXRotateSingleMessage)message).rotationCenterX;

            SetRotationCenterX(x);
        }
        else if (message is SetRotationCenterYRotateSingleMessage)
        {
            float y = ((SetRotationCenterYRotateSingleMessage)message).rotationCenterY;

            SetRotationCenterY(y);
        }
        else if (message is SetOffsetRotateSingleMessage)
        {
            offset = ((SetOffsetRotateSingleMessage)message).offset;
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetDataSourceAngleRotateSingleMessage)
        {
            SetDataSource(((SetDataSourceAngleRotateSingleMessage)message).dataSourceId, angle, (DataSource dtsrc) => dataSource = dtsrc, () => angle = null);
        }
        else if (message is SetDataEntryAngleRotateSingleMessage)
        {
            SetDataEntry(dataSource, ((SetDataEntryAngleRotateSingleMessage)message).dataEntryName, angle, (DataEntry entry) => angle = entry);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationRotateSingleMessage
        {
            axe = this.axe,
            rotationCenter = this.rotationCenter,
            offset = this.offset,
            dataSourceId = (this.dataSource != null) ? this.dataSource.id : -1,
            dataEntryName = (this.angle != null) ? this.angle.Name : "",

            axeWorldPosition = this.pivotPosition
        };
    }
}

public class SetAxeRotateSingleMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
}

public class SetAxeXRotateSingleMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetAxeYRotateSingleMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetAxeZRotateSingleMessage : AbstractComponentMessage
{
    public float axeZ;
}

public class SetRotationCenterRotateSingleMessage : AbstractComponentMessage
{
    public SerializableVector2 rotationCenter;
}

public class SetRotationCenterXRotateSingleMessage : AbstractComponentMessage
{
    public float rotationCenterX;
}

public class SetRotationCenterYRotateSingleMessage : AbstractComponentMessage
{
    public float rotationCenterY;
}

public class SetOffsetRotateSingleMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetDataSourceAngleRotateSingleMessage : AbstractComponentMessage
{
    public int dataSourceId;
}

public class SetDataEntryAngleRotateSingleMessage : AbstractComponentMessage
{
    public string dataEntryName;
}

public class InformationRotateSingleMessage : AbstractComponentMessage
{
    public SerializableVector3 axe;
    public SerializableVector2 rotationCenter = Vector2.zero;
    public float offset;

    public int dataSourceId;
    public string dataEntryName;

    public Vector3 axeWorldPosition = Vector3.zero;
}