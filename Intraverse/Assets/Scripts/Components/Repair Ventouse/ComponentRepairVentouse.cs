using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

[HiddenComponent(true, true)]
[AssetPath("Components/Misc.")]
[ComponentLabel("Repair Ventouse")]
public class ComponentRepairVentouse : AbstractComponent, IMultiEditable
{
    private RepairVentouse repairVentouse;
    private GameObject airLeakObject;
    private DataSource dataSource = null;
    private DataEntry alert = null;
    private AbstractAsset ventouse = null;
    private AbstractAsset vis = null;
    private Vector3 axeVentouse = Vector3.forward;
    private Vector3 axeVis = Vector3.forward;
    private UMI3DEvent umi3dEvent = null;

    public ComponentRepairVentouse()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentRepairVentouse();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentRepairVentouse component)
        {
            component.dataSource = this.dataSource;
            if (component.alert != null)
            {
                component.alert = this.alert;
                component.alert.Subscribe(component);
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

    private bool isVisible = true;
    public List<Operation> OnChangeValue()
    {
        var operations = new List<Operation>();

        bool b = this.alert != null && this.alert.Value.b;

        if (this.isVisible != b)
        {
            this.isVisible = b;

            operations.Add(this.airLeakObject.GetComponent<UMI3DNode>().objectActive.SetValue(b));
            this.airLeakObject.SetActive(b);

            if (this.isVisible)
                operations.Add(this.interactable.objectInteractions.Add(this.umi3dEvent));
            else
                operations.Add(this.interactable.objectInteractions.Remove(this.umi3dEvent));
        }

        return operations;
    }

    public override void OnDataEntryChange(DataEntry entry)
    {
        OnValueChange();
    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {
        OnDataSourceRemoved(this.dataSource, dataSource, this.alert, (DataSource dtsrc) => dataSource = dtsrc, () => this.alert = null);
    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {
        OnDataEntryRemoved(this.alert, entry, () => this.alert = null);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (this.repairVentouse != null) Object.Destroy(this.repairVentouse);

        if (this.airLeakObject != null)
        {
            foreach (UMI3DLoadableEntity node in this.airLeakObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                transaction.AddIfNotNull(node.GetDeleteEntity());

            Object.Destroy(this.airLeakObject);
        }

        this.alert?.UnSubscribe(this);

        if (this.umi3dEvent != null)
        {
            transaction.AddIfNotNull(this.interactable.objectInteractions.Remove(this.umi3dEvent));

            Object.Destroy(this.umi3dEvent);
        }

        if (this.ventouse != null)
        {
            RemoveVentouse rmv = this.ventouse.gameObject.GetComponent<RemoveVentouse>();
            PutVentouse ptv = this.ventouse.gameObject.GetComponent<PutVentouse>();
            if (rmv != null) Object.Destroy(rmv);
            if (ptv != null) Object.Destroy(ptv);

            this.ventouse = null;
        }

        if (this.vis != null)
        {
            LockVentouse lckv = this.vis.gameObject.GetComponent<LockVentouse>();
            UnlockVentouse ulckv = this.vis.gameObject.GetComponent<UnlockVentouse>();
            if (lckv != null) Object.Destroy(lckv);
            if (ulckv != null) Object.Destroy(ulckv);

            this.vis = null;
        }

        ((AbstractAsset)this.collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
    }

    private UMI3DInteractable interactable;
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        Transaction transaction = TransactionHelper.Create(true);

        this.interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        this.interactable.Display.name = "Interact";

        this.umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        this.umi3dEvent.Display.name = "Live Fix";
        this.umi3dEvent.onTrigger.AddListener(OnPick);

        this.airLeakObject = Object.Instantiate(Resources.Load("AirLeak"), (collection as Listable).transform) as GameObject;

        OnChangeValue();

        foreach (UMI3DLoadableEntity node in this.airLeakObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            transaction.AddIfNotNull(node.GetLoadEntity());

        this.repairVentouse = ((AbstractAsset)collection).gameObject.AddComponent<RepairVentouse>();

        TransactionHelper.Dispatch(transaction);
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        if (this.isVisible && this.ventouse != null && this.vis != null)
        {
            this.repairVentouse.OnPick(interaction.user);
        }
    }

    #region Setters

    private void SetVentouse(string str, bool update = true)
    {
        if (str != "")
        {
            ICollection<Listable> lst = ((AbstractAsset)this.collection).GetChildsRecursive();

            foreach (Listable listable in lst)
            {
                if (str.CompareTo(((AbstractAsset)listable).Name) == 0)
                {
                    if (this.ventouse != null)
                    {
                        RemoveVentouse rmv = this.ventouse.gameObject.GetComponent<RemoveVentouse>();
                        PutVentouse ptv = this.ventouse.gameObject.GetComponent<PutVentouse>();
                        if (rmv != null) Object.Destroy(rmv);
                        if (ptv != null) Object.Destroy(ptv);
                    }

                    this.ventouse = ((AbstractAsset)listable);

                    this.repairVentouse.removeVentouse = this.ventouse.gameObject.AddComponent<RemoveVentouse>();
                    this.repairVentouse.removeVentouse.axe = this.axeVentouse;
                    this.repairVentouse.putVentouse = this.ventouse.gameObject.AddComponent<PutVentouse>();
                    this.repairVentouse.putVentouse.axe = this.axeVentouse;

                    if (update)
                        PlayAPI.OnComponentModified(this);

                    break;
                }
            }
        }
        else
        {
            if (this.ventouse != null)
            {
                RemoveVentouse rmv = this.ventouse.gameObject.GetComponent<RemoveVentouse>();
                PutVentouse ptv = this.ventouse.gameObject.GetComponent<PutVentouse>();
                if (rmv != null) Object.Destroy(rmv);
                if (ptv != null) Object.Destroy(ptv);

                this.ventouse = null;

                if (update)
                    PlayAPI.OnComponentModified(this);
            }
        }
    }

    private void SetVis(string str, bool update = true)
    {
        if (str != "")
        {
            ICollection<Listable> lst = ((AbstractAsset)this.collection).GetChildsRecursive();

            foreach (Listable listable in lst)
            {
                if (str.CompareTo(((AbstractAsset)listable).Name) == 0)
                {
                    if (this.vis != null)
                    {
                        LockVentouse lckv = this.vis.gameObject.GetComponent<LockVentouse>();
                        UnlockVentouse ulckv = this.vis.gameObject.GetComponent<UnlockVentouse>();
                        if (lckv != null) Object.Destroy(lckv);
                        if (ulckv != null) Object.Destroy(ulckv);
                    }

                    this.vis = ((AbstractAsset)listable);

                    this.repairVentouse.lockVentouse = this.vis.gameObject.AddComponent<LockVentouse>();
                    this.repairVentouse.lockVentouse.axe = this.axeVis;
                    this.repairVentouse.unlockVentouse = this.vis.gameObject.AddComponent<UnlockVentouse>();
                    this.repairVentouse.unlockVentouse.axe = this.axeVis;

                    if (update)
                        PlayAPI.OnComponentModified(this);

                    break;
                }
            }
        }
        else
        {
            if (this.vis != null)
            {
                LockVentouse lckv = this.vis.gameObject.GetComponent<LockVentouse>();
                UnlockVentouse ulckv = this.vis.gameObject.GetComponent<UnlockVentouse>();
                if (lckv != null) Object.Destroy(lckv);
                if (ulckv != null) Object.Destroy(ulckv);

                this.vis = null;

                if (update)
                    PlayAPI.OnComponentModified(this);
            }
        }
    }

    private void SetAxeVentouse(Vector3 v, bool update = true)
    {
        if (this.axeVentouse != v)
        {
            this.axeVentouse = v;
            if (this.repairVentouse.removeVentouse != null) this.repairVentouse.removeVentouse.axe = this.axeVentouse;
            if (this.repairVentouse.putVentouse != null) this.repairVentouse.putVentouse.axe = this.axeVentouse;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeXVentouse(float x)
    {
        if (this.axeVentouse.x != x)
        {
            this.axeVentouse.x = x;
            if (this.repairVentouse.removeVentouse != null) this.repairVentouse.removeVentouse.axe = this.axeVentouse;
            if (this.repairVentouse.putVentouse != null) this.repairVentouse.putVentouse.axe = this.axeVentouse;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeYVentouse(float y)
    {
        if (this.axeVentouse.y != y)
        {
            this.axeVentouse.y = y;
            if (this.repairVentouse.removeVentouse != null) this.repairVentouse.removeVentouse.axe = this.axeVentouse;
            if (this.repairVentouse.putVentouse != null) this.repairVentouse.putVentouse.axe = this.axeVentouse;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZVentouse(float z)
    {
        if (this.axeVentouse.z != z)
        {
            this.axeVentouse.z = z;
            if (this.repairVentouse.removeVentouse != null) this.repairVentouse.removeVentouse.axe = this.axeVentouse;
            if (this.repairVentouse.putVentouse != null) this.repairVentouse.putVentouse.axe = this.axeVentouse;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeVis(Vector3 v, bool update = true)
    {
        if (this.axeVis != v)
        {
            this.axeVis = v;
            if (this.repairVentouse.lockVentouse != null) this.repairVentouse.lockVentouse.axe = this.axeVis;
            if (this.repairVentouse.unlockVentouse != null) this.repairVentouse.unlockVentouse.axe = this.axeVis;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeXVis(float x)
    {
        if (this.axeVis.x != x)
        {
            this.axeVis.x = x;
            if (this.repairVentouse.lockVentouse != null) this.repairVentouse.lockVentouse.axe = this.axeVis;
            if (this.repairVentouse.unlockVentouse != null) this.repairVentouse.unlockVentouse.axe = this.axeVis;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeYVis(float y)
    {
        if (this.axeVis.y != y)
        {
            this.axeVis.y = y;
            if (this.repairVentouse.lockVentouse != null) this.repairVentouse.lockVentouse.axe = this.axeVis;
            if (this.repairVentouse.unlockVentouse != null) this.repairVentouse.unlockVentouse.axe = this.axeVis;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZVis(float z)
    {
        if (this.axeVis.z != z)
        {
            this.axeVis.z = z;
            if (this.repairVentouse.lockVentouse != null) this.repairVentouse.lockVentouse.axe = this.axeVis;
            if (this.repairVentouse.unlockVentouse != null) this.repairVentouse.unlockVentouse.axe = this.axeVis;

            PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationRepairVentouseMessage)
        {
            var msg = message as InformationRepairVentouseMessage;

            if (msg.dataSourceId != -1)
            {
                string dataEntryName = msg.dataEntryName;

                SetDataSourceOnSave(msg.dataSourceId, this.alert,
                    (DataSource dtsrc) => this.dataSource = dtsrc,
                    () => this.alert = null,
                    () =>
                    {
                        SetDataEntryOnSave(this.dataSource, dataEntryName, this.alert, (DataEntry entry) => this.alert = entry);
                    });
            }

            SetVentouse(msg.ventouseName, false);

            SetVis(msg.visName, false);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetDataSourceAlertRepairVentouseMessage)
        {
            SetDataSource(((SetDataSourceAlertRepairVentouseMessage)message).dataSourceId, this.alert, (DataSource dtsrc) => this.dataSource = dtsrc, () => this.alert = null);
        }
        else if (message is SetDataEntryAlertRepairVentouseMessage)
        {
            SetDataEntry(this.dataSource, ((SetDataEntryAlertRepairVentouseMessage)message).dataEntryName, this.alert, (DataEntry entry) => this.alert = entry);
        }
        else if (message is SetVentouseRepairVentouseMessage)
        {
            string str = ((SetVentouseRepairVentouseMessage)message).ventouseName;

            SetVentouse(str);
        }
        else if (message is SetAxeVentouseRepairVentouseMessage)
        {
            Vector3 v = ((SetAxeVentouseRepairVentouseMessage)message).axeVentouse;

            SetAxeVentouse(v);
        }
        else if (message is SetAxeXVentouseRepairVentouseMessage)
        {
            float x = ((SetAxeXVentouseRepairVentouseMessage)message).axeVentouseX;

            SetAxeXVentouse(x);
        }
        else if (message is SetAxeYVentouseRepairVentouseMessage)
        {
            float y = ((SetAxeYVentouseRepairVentouseMessage)message).axeVentouseY;

            SetAxeYVentouse(y);
        }
        else if (message is SetAxeZVentouseRepairVentouseMessage)
        {
            float z = ((SetAxeZVentouseRepairVentouseMessage)message).axeVentouseZ;

            SetAxeZVentouse(z);
        }
        else if (message is SetVisRepairVentouseMessage)
        {
            string str = ((SetVisRepairVentouseMessage)message).visName;

            SetVis(str);
        }
        else if (message is SetAxeVisRepairVentouseMessage)
        {
            Vector3 v = ((SetAxeVisRepairVentouseMessage)message).axeVis;

            SetAxeVis(v);
        }
        else if (message is SetAxeXVisRepairVentouseMessage)
        {
            float x = ((SetAxeXVisRepairVentouseMessage)message).axeVisX;

            SetAxeXVis(x);
        }
        else if (message is SetAxeYVisRepairVentouseMessage)
        {
            float y = ((SetAxeYVisRepairVentouseMessage)message).axeVisY;

            SetAxeYVis(y);
        }
        else if (message is SetAxeZVisRepairVentouseMessage)
        {
            float z = ((SetAxeZVisRepairVentouseMessage)message).axeVisZ;

            SetAxeZVis(z);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationRepairVentouseMessage
        {
            dataSourceId = (this.dataSource != null) ? this.dataSource.id : -1,
            dataEntryName = (this.alert != null) ? this.alert.Name : "",

            ventouseName = (this.ventouse != null) ? this.ventouse.Name : "",
            axeVentouse = this.axeVentouse,
            visName = (this.vis != null) ? this.vis.Name : "",
            axeVis = this.axeVis
        };
    }
}

public class SetDataSourceAlertRepairVentouseMessage : AbstractComponentMessage
{
    public int dataSourceId;
}

public class SetDataEntryAlertRepairVentouseMessage : AbstractComponentMessage
{
    public string dataEntryName;
}

public class SetVentouseRepairVentouseMessage : AbstractComponentMessage
{
    public string ventouseName;
}

public class SetAxeVentouseRepairVentouseMessage : AbstractComponentMessage
{
    public SerializableVector3 axeVentouse;
}

public class SetAxeXVentouseRepairVentouseMessage : AbstractComponentMessage
{
    public float axeVentouseX;
}

public class SetAxeYVentouseRepairVentouseMessage : AbstractComponentMessage
{
    public float axeVentouseY;
}

public class SetAxeZVentouseRepairVentouseMessage : AbstractComponentMessage
{
    public float axeVentouseZ;
}

public class SetVisRepairVentouseMessage : AbstractComponentMessage
{
    public string visName;
}

public class SetAxeVisRepairVentouseMessage : AbstractComponentMessage
{
    public SerializableVector3 axeVis;
}

public class SetAxeXVisRepairVentouseMessage : AbstractComponentMessage
{
    public float axeVisX;
}

public class SetAxeYVisRepairVentouseMessage : AbstractComponentMessage
{
    public float axeVisY;
}

public class SetAxeZVisRepairVentouseMessage : AbstractComponentMessage
{
    public float axeVisZ;
}

public class InformationRepairVentouseMessage : AbstractComponentMessage
{
    public int dataSourceId;
    public string dataEntryName;

    public string ventouseName = "";
    public SerializableVector3 axeVentouse = Vector3.forward;
    public string visName = "";
    public SerializableVector3 axeVis = Vector3.forward;
}