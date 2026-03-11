using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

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
            component.dataSource = dataSource;
            if (component.alert != null)
            {
                component.alert = alert;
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

        bool b = (alert == null) ? false : alert.Value.b;

        if (isVisible != b)
        {
            isVisible = b;

            operations.Add(airLeakObject.GetComponent<UMI3DNode>().objectActive.SetValue(b));
            airLeakObject.SetActive(b);

            if (isVisible)
                operations.Add(interactable.objectInteractions.Add(umi3dEvent));
            else
                operations.Add(interactable.objectInteractions.Remove(umi3dEvent));
        }

        return operations;
    }

    public override void OnDataEntryChange(DataEntry entry)
    {
        OnValueChange();
    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {
        OnDataSourceRemoved(this.dataSource, dataSource, alert, (DataSource dtsrc) => dataSource = dtsrc, () => alert = null);
    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {
        OnDataEntryRemoved(alert, entry, () => alert = null);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (repairVentouse != null) Object.Destroy(repairVentouse);

        if (airLeakObject != null)
        {
            foreach (UMI3DLoadableEntity node in airLeakObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                transaction.AddIfNotNull(node.GetDeleteEntity());

            Object.Destroy(airLeakObject);
        }

        if (alert != null)
            alert.UnSubscribe(this);

        if (umi3dEvent != null)
        {
            transaction.AddIfNotNull(interactable.objectInteractions.Remove(umi3dEvent));

            Object.Destroy(umi3dEvent);
        }

        if (ventouse != null)
        {
            RemoveVentouse rmv = ventouse.gameObject.GetComponent<RemoveVentouse>();
            PutVentouse ptv = ventouse.gameObject.GetComponent<PutVentouse>();
            if (rmv != null) Object.Destroy(rmv);
            if (ptv != null) Object.Destroy(ptv);

            ventouse = null;
        }

        if (vis != null)
        {
            LockVentouse lckv = vis.gameObject.GetComponent<LockVentouse>();
            UnlockVentouse ulckv = vis.gameObject.GetComponent<UnlockVentouse>();
            if (lckv != null) Object.Destroy(lckv);
            if (ulckv != null) Object.Destroy(ulckv);

            vis = null;
        }

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
    }

    private UMI3DInteractable interactable;
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        Transaction transaction = TransactionHelper.Create(true);

        interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable.Display.name = "Interact";

        umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dEvent.Display.name = "Live Fix";
        umi3dEvent.onTrigger.AddListener(OnPick);

        airLeakObject = Object.Instantiate(Resources.Load("AirLeak"), (collection as Listable).transform) as GameObject;

        OnChangeValue();

        foreach (UMI3DLoadableEntity node in airLeakObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            transaction.AddIfNotNull(node.GetLoadEntity());

        repairVentouse = ((AbstractAsset)collection).gameObject.AddComponent<RepairVentouse>();

        TransactionHelper.Dispatch(transaction);
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        if (isVisible && ventouse != null && vis != null)
        {
            repairVentouse.OnPick(interaction.user);
        }
    }

    #region Setters

    private void SetVentouse(string str, bool update = true)
    {
        if (str != "")
        {
            ICollection<Listable> lst = ((AbstractAsset)collection).GetChildsRecursive();

            foreach (Listable listable in lst)
            {
                if (str.CompareTo(((AbstractAsset)listable).Name) == 0)
                {
                    if (ventouse != null)
                    {
                        RemoveVentouse rmv = ventouse.gameObject.GetComponent<RemoveVentouse>();
                        PutVentouse ptv = ventouse.gameObject.GetComponent<PutVentouse>();
                        if (rmv != null) Object.Destroy(rmv);
                        if (ptv != null) Object.Destroy(ptv);
                    }

                    ventouse = ((AbstractAsset)listable);

                    repairVentouse.removeVentouse = ventouse.gameObject.AddComponent<RemoveVentouse>();
                    repairVentouse.removeVentouse.axe = axeVentouse;
                    repairVentouse.putVentouse = ventouse.gameObject.AddComponent<PutVentouse>();
                    repairVentouse.putVentouse.axe = axeVentouse;

                    if (update)
                        PlayAPI.OnComponentModified(this);

                    break;
                }
            }
        }
        else
        {
            if (ventouse != null)
            {
                RemoveVentouse rmv = ventouse.gameObject.GetComponent<RemoveVentouse>();
                PutVentouse ptv = ventouse.gameObject.GetComponent<PutVentouse>();
                if (rmv != null) Object.Destroy(rmv);
                if (ptv != null) Object.Destroy(ptv);

                ventouse = null;

                if (update)
                    PlayAPI.OnComponentModified(this);
            }
        }
    }

    private void SetVis(string str, bool update = true)
    {
        if (str != "")
        {
            ICollection<Listable> lst = ((AbstractAsset)collection).GetChildsRecursive();

            foreach (Listable listable in lst)
            {
                if (str.CompareTo(((AbstractAsset)listable).Name) == 0)
                {
                    if (vis != null)
                    {
                        LockVentouse lckv = vis.gameObject.GetComponent<LockVentouse>();
                        UnlockVentouse ulckv = vis.gameObject.GetComponent<UnlockVentouse>();
                        if (lckv != null) Object.Destroy(lckv);
                        if (ulckv != null) Object.Destroy(ulckv);
                    }

                    vis = ((AbstractAsset)listable);

                    repairVentouse.lockVentouse = vis.gameObject.AddComponent<LockVentouse>();
                    repairVentouse.lockVentouse.axe = axeVis;
                    repairVentouse.unlockVentouse = vis.gameObject.AddComponent<UnlockVentouse>();
                    repairVentouse.unlockVentouse.axe = axeVis;

                    if (update)
                        PlayAPI.OnComponentModified(this);

                    break;
                }
            }
        }
        else
        {
            if (vis != null)
            {
                LockVentouse lckv = vis.gameObject.GetComponent<LockVentouse>();
                UnlockVentouse ulckv = vis.gameObject.GetComponent<UnlockVentouse>();
                if (lckv != null) Object.Destroy(lckv);
                if (ulckv != null) Object.Destroy(ulckv);

                vis = null;

                if (update)
                    PlayAPI.OnComponentModified(this);
            }
        }
    }

    private void SetAxeVentouse(Vector3 v, bool update = true)
    {
        if (axeVentouse != v)
        {
            axeVentouse = v;
            if (repairVentouse.removeVentouse != null) repairVentouse.removeVentouse.axe = axeVentouse;
            if (repairVentouse.putVentouse != null) repairVentouse.putVentouse.axe = axeVentouse;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeXVentouse(float x)
    {
        if (axeVentouse.x != x)
        {
            axeVentouse.x = x;
            if (repairVentouse.removeVentouse != null) repairVentouse.removeVentouse.axe = axeVentouse;
            if (repairVentouse.putVentouse != null) repairVentouse.putVentouse.axe = axeVentouse;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeYVentouse(float y)
    {
        if (axeVentouse.y != y)
        {
            axeVentouse.y = y;
            if (repairVentouse.removeVentouse != null) repairVentouse.removeVentouse.axe = axeVentouse;
            if (repairVentouse.putVentouse != null) repairVentouse.putVentouse.axe = axeVentouse;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZVentouse(float z)
    {
        if (axeVentouse.z != z)
        {
            axeVentouse.z = z;
            if (repairVentouse.removeVentouse != null) repairVentouse.removeVentouse.axe = axeVentouse;
            if (repairVentouse.putVentouse != null) repairVentouse.putVentouse.axe = axeVentouse;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeVis(Vector3 v, bool update = true)
    {
        if (axeVis != v)
        {
            axeVis = v;
            if (repairVentouse.lockVentouse != null) repairVentouse.lockVentouse.axe = axeVis;
            if (repairVentouse.unlockVentouse != null) repairVentouse.unlockVentouse.axe = axeVis;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeXVis(float x)
    {
        if (axeVis.x != x)
        {
            axeVis.x = x;
            if (repairVentouse.lockVentouse != null) repairVentouse.lockVentouse.axe = axeVis;
            if (repairVentouse.unlockVentouse != null) repairVentouse.unlockVentouse.axe = axeVis;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeYVis(float y)
    {
        if (axeVis.y != y)
        {
            axeVis.y = y;
            if (repairVentouse.lockVentouse != null) repairVentouse.lockVentouse.axe = axeVis;
            if (repairVentouse.unlockVentouse != null) repairVentouse.unlockVentouse.axe = axeVis;

            PlayAPI.OnComponentModified(this);
        }
    }

    private void SetAxeZVis(float z)
    {
        if (axeVis.z != z)
        {
            axeVis.z = z;
            if (repairVentouse.lockVentouse != null) repairVentouse.lockVentouse.axe = axeVis;
            if (repairVentouse.unlockVentouse != null) repairVentouse.unlockVentouse.axe = axeVis;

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

                SetDataSourceOnSave(msg.dataSourceId, alert,
                    (DataSource dtsrc) => dataSource = dtsrc,
                    () => alert = null,
                    () =>
                    {
                        SetDataEntryOnSave(dataSource, dataEntryName, alert, (DataEntry entry) => alert = entry);
                    });
            }

            SetVentouse(msg.ventouseName, false);

            SetVis(msg.visName, false);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetDataSourceAlertRepairVentouseMessage)
        {
            SetDataSource(((SetDataSourceAlertRepairVentouseMessage)message).dataSourceId, alert, (DataSource dtsrc) => dataSource = dtsrc, () => alert = null);
        }
        else if (message is SetDataEntryAlertRepairVentouseMessage)
        {
            SetDataEntry(dataSource, ((SetDataEntryAlertRepairVentouseMessage)message).dataEntryName, alert, (DataEntry entry) => alert = entry);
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
            dataSourceId = (dataSource != null) ? dataSource.id : -1,
            dataEntryName = (alert != null) ? alert.Name : "",

            ventouseName = (ventouse != null) ? ventouse.Name : "",
            axeVentouse = axeVentouse,
            visName = (vis != null) ? vis.Name : "",
            axeVis = axeVis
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