/*
 * using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

[AssetPath("Components/Immersive Learning")]
[ComponentLabel("Hot Steam")]
public class ComponentHotSteam : AbstractComponent, IMultiEditable
{
    private ScenarioConnector connector = null;
    private string name = "";
    private float steamStatus = 0f;

    public DataEntry glovesEquipped = null;
    private DataEntry button = null;
    private Vector3 steamPosition = Vector3.zero;
    private Vector3 steamDirection = Vector3.back;
    private GameObject steamObject = null;
    private bool hidden = false;

    public ComponentHotSteam()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentHotSteam();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentHotSteam component)
        {
            component.connector = connector;

            component.steamPosition = steamPosition;
            component.steamDirection = steamDirection;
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

    public override void OnCollectionHide()
    {
        base.OnCollectionHide();

        hidden = true;

        OnValueChange();
    }

    public override void OnCollectionShow()
    {
        base.OnCollectionShow();

        hidden = false;

        OnValueChange();
    }

    public override void OnValueChange()
    {
        steamStatus = (button != null && button.Value != null) ? button.Value.f : 0f;

        if (steamObject != null) steamObject.SetActive(steamStatus != 1f && !hidden);

        if (name != "")
            connector.AddOrModifyTopic(name, new JSONObject(steamStatus), new TSingleFloat());
    }

    public override void OnDataEntryChange(DataEntry entry)
    {
        OnValueChange();
    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {

    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {
        OnDataEntryRemoved(glovesEquipped, entry, () => glovesEquipped = null);
        OnDataEntryRemoved(button, entry, () => button = null);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        glovesEquipped?.UnSubscribe(this);
        button?.UnSubscribe(this);

        if (steamObject != null)
        {
            foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                transaction.AddIfNotNull(node.GetDeleteEntity());

            Object.Destroy(steamObject);
        }

        if (name != "")
            connector?.RemoveTopic(name);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        if (connector == null)
        {
            connector = ConnectorManager.Instance.GetConnector("_ValveScenario_") as ScenarioConnector;

            if (connector == null)
            {
                PlayAPI.CreateConnector("ScenarioConnector", "_ValveScenario_", "", new ScenarioConnectorInfo("Valve Scenario"));
                connector = ConnectorManager.Instance.GetConnector("_ValveScenario_") as ScenarioConnector;
            }
        }

        Transaction transaction = TransactionHelper.Create(true);

        steamObject = (GameObject)Object.Instantiate(Resources.Load("HotSteam"), (collection as Listable).transform);
        steamObject.GetComponent<HotSteam>().component = this;
        UpdateSteam();

        foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            transaction.AddIfNotNull(node.GetLoadEntity());

        TransactionHelper.Dispatch(transaction);

        OnValueChange();
    }

    private void UpdateSteam()
    {
        if (steamObject != null)
        {
            steamObject.transform.localPosition = steamPosition;
            steamObject.transform.LookAt(steamObject.transform.position + ((AbstractAsset)collection).transform.TransformDirection(steamDirection.normalized));
        }
    }

    private void SetName(string str, bool update = true)
    {
        if (str != "" && name != str && !connector.ContainsTopic(str))
        {
            string ancientName = name;

            name = str;

            if (ancientName == "")
                connector.AddOrModifyTopic(name, new JSONObject(steamStatus), new TSingleFloat());
            else
                connector.RenameTopic(ancientName, name);

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else if (str == "" && name != "")
        {
            connector.RemoveTopic(name);

            name = "";

            OnValueChange();

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationHotSteamMessage)
        {
            var msg = message as InformationHotSteamMessage;

            SetName(msg.name);

            if (msg.glovesEquippedName != "")
                SetDataEntryOnSave(connector.GetScenario(), msg.glovesEquippedName, glovesEquipped, (DataEntry entry) => glovesEquipped = entry);

            if (msg.buttonName != "")
                SetDataEntryOnSave(connector.GetScenario(), msg.buttonName, button, (DataEntry entry) => button = entry);

            steamPosition = msg.steamPosition;
            steamDirection = msg.steamDirection;

            UpdateSteam();

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetNameHotSteamMessage)
        {
            string str = ((SetNameHotSteamMessage)message).name;

            SetName(str);
        }
        else if (message is SetGlovesEquippedHotSteamMessage)
        {
            string str = ((SetGlovesEquippedHotSteamMessage)message).glovesEquippedName;

            SetDataEntry(connector.GetScenario(), str, glovesEquipped, (DataEntry entry) => glovesEquipped = entry);
        }
        else if (message is SetButtonHotSteamMessage)
        {
            string str = ((SetButtonHotSteamMessage)message).buttonName;

            SetDataEntry(connector.GetScenario(), str, button, (DataEntry entry) => button = entry);
        }
        else if (message is SetSteamPositionHotSteamMessage)
        {
            Vector3 v = ((SetSteamPositionHotSteamMessage)message).steamPosition;

            steamPosition = v;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionXHotSteamMessage)
        {
            float x = ((SetSteamPositionXHotSteamMessage)message).steamPositionX;

            steamPosition.x = x;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionYHotSteamMessage)
        {
            float y = ((SetSteamPositionYHotSteamMessage)message).steamPositionY;

            steamPosition.y = y;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionZHotSteamMessage)
        {
            float z = ((SetSteamPositionZHotSteamMessage)message).steamPositionZ;

            steamPosition.z = z;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionHotSteamMessage)
        {
            Vector3 v = ((SetSteamDirectionHotSteamMessage)message).steamDirection;

            steamDirection = v;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionXHotSteamMessage)
        {
            float x = ((SetSteamDirectionXHotSteamMessage)message).steamDirectionX;

            steamDirection.x = x;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionYHotSteamMessage)
        {
            float y = ((SetSteamDirectionYHotSteamMessage)message).steamDirectionY;

            steamDirection.y = y;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionZHotSteamMessage)
        {
            float z = ((SetSteamDirectionZHotSteamMessage)message).steamDirectionZ;

            steamDirection.z = z;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationHotSteamMessage
        {
            name = this.name,
            glovesEquippedName = (glovesEquipped != null) ? glovesEquipped.Name : "",
            buttonName = (button != null) ? button.Name : "",
            scenarioId = connector.GetScenario().id,
            steamPosition = steamPosition,
            steamDirection = steamDirection
        };
    }
}

public class SetNameHotSteamMessage : AbstractComponentMessage
{
    public string name;
}

public class SetGlovesEquippedHotSteamMessage : AbstractComponentMessage
{
    public string glovesEquippedName;
}

public class SetButtonHotSteamMessage : AbstractComponentMessage
{
    public string buttonName;
}

public class SetValve1ColorHotSteamMessage : AbstractComponentMessage
{
    public SerializableColor valve1Color;
}

public class SetValve2ColorHotSteamMessage : AbstractComponentMessage
{
    public SerializableColor valve2Color;
}

public class SetSteamPositionHotSteamMessage : AbstractComponentMessage
{
    public SerializableVector3 steamPosition;
}

public class SetSteamPositionXHotSteamMessage : AbstractComponentMessage
{
    public float steamPositionX;
}

public class SetSteamPositionYHotSteamMessage : AbstractComponentMessage
{
    public float steamPositionY;
}

public class SetSteamPositionZHotSteamMessage : AbstractComponentMessage
{
    public float steamPositionZ;
}

public class SetSteamDirectionHotSteamMessage : AbstractComponentMessage
{
    public SerializableVector3 steamDirection;
}

public class SetSteamDirectionXHotSteamMessage : AbstractComponentMessage
{
    public float steamDirectionX;
}

public class SetSteamDirectionYHotSteamMessage : AbstractComponentMessage
{
    public float steamDirectionY;
}

public class SetSteamDirectionZHotSteamMessage : AbstractComponentMessage
{
    public float steamDirectionZ;
}

public class InformationHotSteamMessage : AbstractComponentMessage
{
    public string name;

    public string glovesEquippedName;
    public string buttonName;

    public int scenarioId;

    public SerializableVector3 steamPosition;
    public SerializableVector3 steamDirection;
}
*/