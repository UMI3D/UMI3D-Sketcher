using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

[HiddenComponent(true, true)]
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
            component.axe = this.axe;
            component.offset = this.offset;
            component.dataSource = this.dataSource;
            if (component.angle != null)
            {
                component.angle = this.angle;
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

    [System.Obsolete]
    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(OnChangeValue());

        TransactionHelper.Dispatch(transaction);
    }

    public List<Operation> OnChangeValue(bool forceNotNullOperation = false)
    {
        var operations = new List<Operation>();

        float angleInDegree = (((this.angle != null && this.angle.Value != null) ? this.angle.Value.f : 0f) + this.offset);
        operations.Add(this.collection.AddRotationDelta(this, this.axe.normalized * angleInDegree, forceNotNullOperation));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform.parent);
        this.helper.transform.localPosition = ((AbstractAsset)this.collection).Position;
        Vector3 v = this.helper.transform.position;

        this.helper.transform.LookAt(this.helper.transform.position + ((AbstractAsset)this.collection).transform.TransformDirection(this.axe));

        this.helper.transform.localPosition = this.helper.transform.localPosition + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.right) * -this.rotationCenter.x + this.helper.transform.parent.InverseTransformDirection(this.helper.transform.up) * this.rotationCenter.y;

        this.helper2.transform.position = v;

        this.helper.transform.Rotate(this.helper.transform.forward, angleInDegree, Space.World);

        Vector3 position = this.helper2.transform.position;

        this.pivotPosition = this.helper.transform.position;

        if (this.rotationCenter != Vector2.zero)
            operations.Add(this.collection.AddPositionDelta(this, this.helper.transform.parent.InverseTransformPoint(position) - ((AbstractAsset)this.collection).Position, forceNotNullOperation));

        this.helper.transform.SetParent(((AbstractAsset)this.collection).transform);

        return operations;
    }

    public override void OnDataEntryChange(DataEntry entry)
    {
        if (!this.coroutineLaunched)
            (this.collection as AbstractAsset).StartCoroutine(ValueChangeCoroutine());

        OnChangeValue(); // Do not send these operations.
    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {
        OnDataSourceRemoved(this.dataSource, dataSource, this.angle, (DataSource dtsrc) => dataSource = dtsrc, () => this.angle = null);
    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {
        OnDataEntryRemoved(this.angle, entry, () => this.angle = null);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(this.helper);
        Object.Destroy(this.helper2);

        this.angle?.UnSubscribe(this);

        if (this.collection != null)
        {
            transaction.AddIfNotNull(new StopInterpolationProperty()
            {
                users = UMI3DServer.Instance.UserSet(),
                entityId = (this.collection as AbstractAsset).object3D.objectRotation.entityId,
                property = (this.collection as AbstractAsset).object3D.objectRotation.propertyId,
                stopValue = (this.collection as AbstractAsset).object3D.objectRotation.GetValue().Dto()
            });

            transaction.AddIfNotNull(new StopInterpolationProperty()
            {
                users = UMI3DServer.Instance.UserSet(),
                entityId = (this.collection as AbstractAsset).object3D.objectPosition.entityId,
                property = (this.collection as AbstractAsset).object3D.objectPosition.propertyId,
                stopValue = (this.collection as AbstractAsset).object3D.objectPosition.GetValue().Dto()
            });
        }

        this.coroutineLaunched = false;

        UMI3DCollaborationServer.Instance.OnUserActive.RemoveListener(OnUserJoin);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        UMI3DCollaborationServer.Instance.OnUserActive.AddListener(OnUserJoin);

        this.pivotPosition = ((AbstractAsset)collection).transform.position;

        ((AbstractAsset)collection).LockRotation(this, this.axe);
        if (this.rotationCenter != Vector2.zero) ((AbstractAsset)collection).LockPosition(this, Vector3.one);

        this.helper = new GameObject("pivotHelper");
        this.helper.transform.SetParent(((AbstractAsset)collection).transform);
        this.helper.transform.localPosition = Vector3.zero;

        this.helper2 = new GameObject("pivotHelper2");
        this.helper2.transform.SetParent(this.helper.transform);
        this.helper2.transform.localPosition = Vector3.zero;
        this.helper2.transform.localRotation = Quaternion.identity;

        OnValueChange();
    }

    #region Functions

    private bool coroutineLaunched = false;
    private IEnumerator ValueChangeCoroutine()
    {
        this.coroutineLaunched = true;

        Transaction transaction;

        while (this.coroutineLaunched)
        {
            transaction = TransactionHelper.Create(false);

            transaction.AddIfNotNull(OnChangeValue(true));

            TransactionHelper.Dispatch(transaction);

            yield return new WaitForSeconds(timeBetweenInterpolation);
        }

        this.coroutineLaunched = false;
    }

    private void OnUserJoin(UMI3DUser user)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(new StartInterpolationProperty()
        {
            users = new HashSet<UMI3DUser> { user },
            entityId = (this.collection as AbstractAsset).object3D.objectRotation.entityId,
            property = (this.collection as AbstractAsset).object3D.objectRotation.propertyId,
            startValue = (this.collection as AbstractAsset).object3D.objectRotation.GetValue().Dto()
        });

        transaction.AddIfNotNull(new StartInterpolationProperty()
        {
            users = new HashSet<UMI3DUser> { user },
            entityId = (this.collection as AbstractAsset).object3D.objectPosition.entityId,
            property = (this.collection as AbstractAsset).object3D.objectPosition.propertyId,
            startValue = (this.collection as AbstractAsset).object3D.objectPosition.GetValue().Dto()
        });

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Setters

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

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationRotateSingleMessage)
        {
            this.axe = ((InformationRotateSingleMessage)message).axe;
            SetRotationCenter(((InformationRotateSingleMessage)message).rotationCenter, false);
            this.offset = ((InformationRotateSingleMessage)message).offset;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            if (((InformationRotateSingleMessage)message).dataSourceId != -1)
            {
                string dataEntryName = ((InformationRotateSingleMessage)message).dataEntryName;

                SetDataSourceOnSave(((InformationRotateSingleMessage)message).dataSourceId, this.angle,
                    (DataSource dtsrc) => this.dataSource = dtsrc,
                    () => this.angle = null,
                    () =>
                    {
                        SetDataEntryOnSave(this.dataSource, dataEntryName, this.angle, (DataEntry entry) => this.angle = entry);
                    });
            }

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeRotateSingleMessage)
        {
            this.axe = ((SetAxeRotateSingleMessage)message).axe;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeXRotateSingleMessage)
        {
            this.axe.x = ((SetAxeXRotateSingleMessage)message).axeX;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeYRotateSingleMessage)
        {
            this.axe.y = ((SetAxeYRotateSingleMessage)message).axeY;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetAxeZRotateSingleMessage)
        {
            this.axe.z = ((SetAxeZRotateSingleMessage)message).axeZ;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);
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
            this.offset = ((SetOffsetRotateSingleMessage)message).offset;
            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetDataSourceAngleRotateSingleMessage)
        {
            SetDataSource(((SetDataSourceAngleRotateSingleMessage)message).dataSourceId, this.angle, (DataSource dtsrc) => this.dataSource = dtsrc, () => this.angle = null);
        }
        else if (message is SetDataEntryAngleRotateSingleMessage)
        {
            SetDataEntry(this.dataSource, ((SetDataEntryAngleRotateSingleMessage)message).dataEntryName, this.angle, (DataEntry entry) => this.angle = entry);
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