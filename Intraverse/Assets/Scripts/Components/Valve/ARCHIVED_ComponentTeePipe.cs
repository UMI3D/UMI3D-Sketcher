/*
using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

[AssetPath("Components/Immersive Learning")]
[ComponentLabel("Tee Pipe")]
public class ComponentTeePipe : AbstractComponent, IMultiEditable
{
    private ScenarioConnector connector = null;
    private string name = "";
    private float teePipeStatus = 0f;
    private DataEntry valve1 = null;
    private DataEntry valve2 = null;
    private Color valve1Color = Color.white;
    private Color valve2Color = Color.white;
    private Vector3 steamPosition = Vector3.zero;
    private Vector3 steamDirection = Vector3.back;
    private GameObject steamObject = null;
    private int steamNumber = -1;
    private bool hidden = false;

    public ComponentTeePipe()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentTeePipe();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentTeePipe component)
        {
            component.connector = connector;

            component.valve1Color = valve1Color;
            component.valve2Color = valve2Color;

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
        float valve1Value = (valve1 != null && valve1.Value != null) ? valve1.Value.f : 0f;
        float valve2Value = (valve2 != null && valve2.Value != null) ? valve2.Value.f : 0f;

        Transaction transaction = TransactionHelper.Create(true);

        if (!hidden && valve1Value > .1f && valve2Value > .1f)
        {
            if (steamNumber != 1)
            {
                if (steamObject != null)
                {
                    foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                        transaction.AddIfNotNull(node.GetDeleteEntity());

                    Object.Destroy(steamObject);
                }

                steamObject = (GameObject)Object.Instantiate(Resources.Load("GreenSteam"), (collection as Listable).transform);
                UpdateSteam();
                steamNumber = 1;

                foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                    transaction.AddIfNotNull(node.GetLoadEntity());
            }
        }
        else if (!hidden && valve1Value > .1f)
        {
            if (steamNumber != 2)
            {
                if (steamObject != null)
                {
                    foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                        transaction.AddIfNotNull(node.GetDeleteEntity());

                    Object.Destroy(steamObject);
                }

                steamObject = (GameObject)Object.Instantiate(Resources.Load("YellowSteam"), (collection as Listable).transform);
                UpdateSteam();
                steamNumber = 2;

                foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                    transaction.AddIfNotNull(node.GetLoadEntity());
            }
        }
        else if (!hidden && valve2Value > .1f)
        {
            if (steamNumber != 3)
            {
                if (steamObject != null)
                {
                    foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                        transaction.AddIfNotNull(node.GetDeleteEntity());

                    Object.Destroy(steamObject);
                }

                steamObject = (GameObject)Object.Instantiate(Resources.Load("BlueSteam"), (collection as Listable).transform);
                UpdateSteam();
                steamNumber = 3;

                foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                    transaction.AddIfNotNull(node.GetLoadEntity());
            }
        }
        else if (steamObject != null)
        {
            foreach (UMI3DLoadableEntity node in steamObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                transaction.AddIfNotNull(node.GetDeleteEntity());

            Object.Destroy(steamObject);
            steamNumber = -1;
        }

        TransactionHelper.Dispatch(transaction);

        teePipeStatus = (valve1Value > .1f && valve2Value > .1f) ? 1f : 0f;

        if (name != "")
            connector.AddOrModifyTopic(name, new JSONObject(teePipeStatus), new TSingleFloat());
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
        OnDataEntryRemoved(valve1, entry, () => valve1 = null);
        OnDataEntryRemoved(valve2, entry, () => valve2 = null);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        valve1?.UnSubscribe(this);
        valve2?.UnSubscribe(this);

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
                connector.AddOrModifyTopic(name, new JSONObject(teePipeStatus), new TSingleFloat());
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
        if (message is InformationTeePipeMessage)
        {
            var msg = message as InformationTeePipeMessage;

            SetName(msg.name);

            if (msg.valve1Name != "")
                SetDataEntryOnSave(connector.GetScenario(), msg.valve1Name, valve1, (DataEntry entry) => valve1 = entry);

            if (msg.valve2Name != "")
                SetDataEntryOnSave(connector.GetScenario(), msg.valve2Name, valve2, (DataEntry entry) => valve2 = entry);

            valve1Color = msg.valve1Color;
            valve2Color = msg.valve2Color;

            steamPosition = msg.steamPosition;
            steamDirection = msg.steamDirection;

            UpdateSteam();

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetNameTeePipeMessage)
        {
            string str = ((SetNameTeePipeMessage)message).name;

            SetName(str);
        }
        else if (message is SetValve1TeePipeMessage)
        {
            string str = ((SetValve1TeePipeMessage)message).valve1Name;

            SetDataEntry(connector.GetScenario(), str, valve1, (DataEntry entry) => valve1 = entry);
        }
        else if (message is SetValve2TeePipeMessage)
        {
            string str = ((SetValve2TeePipeMessage)message).valve2Name;

            SetDataEntry(connector.GetScenario(), str, valve2, (DataEntry entry) => valve2 = entry);
        }
        else if (message is SetValve1ColorTeePipeMessage)
        {
            valve1Color = TwinPlayer.VerifyColor(((SetValve1ColorTeePipeMessage)message).valve1Color, valve1Color);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetValve2ColorTeePipeMessage)
        {
            valve2Color = TwinPlayer.VerifyColor(((SetValve2ColorTeePipeMessage)message).valve2Color, valve2Color);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionTeePipeMessage)
        {
            Vector3 v = ((SetSteamPositionTeePipeMessage)message).steamPosition;

            steamPosition = v;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionXTeePipeMessage)
        {
            float x = ((SetSteamPositionXTeePipeMessage)message).steamPositionX;

            steamPosition.x = x;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionYTeePipeMessage)
        {
            float y = ((SetSteamPositionYTeePipeMessage)message).steamPositionY;

            steamPosition.y = y;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamPositionZTeePipeMessage)
        {
            float z = ((SetSteamPositionZTeePipeMessage)message).steamPositionZ;

            steamPosition.z = z;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionTeePipeMessage)
        {
            Vector3 v = ((SetSteamDirectionTeePipeMessage)message).steamDirection;

            steamDirection = v;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionXTeePipeMessage)
        {
            float x = ((SetSteamDirectionXTeePipeMessage)message).steamDirectionX;

            steamDirection.x = x;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionYTeePipeMessage)
        {
            float y = ((SetSteamDirectionYTeePipeMessage)message).steamDirectionY;

            steamDirection.y = y;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetSteamDirectionZTeePipeMessage)
        {
            float z = ((SetSteamDirectionZTeePipeMessage)message).steamDirectionZ;

            steamDirection.z = z;

            UpdateSteam();

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationTeePipeMessage
        {
            name = this.name,
            valve1Name = (valve1 != null) ? valve1.Name : "",
            valve2Name = (valve2 != null) ? valve2.Name : "",
            valve1Color = valve1Color,
            valve2Color = valve2Color,
            scenarioId = connector.GetScenario().id,
            steamPosition = steamPosition,
            steamDirection = steamDirection
        };
    }
}

public class SetNameTeePipeMessage : AbstractComponentMessage
{
    public string name;
}

public class SetValve1TeePipeMessage : AbstractComponentMessage
{
    public string valve1Name;
}

public class SetValve2TeePipeMessage : AbstractComponentMessage
{
    public string valve2Name;
}

public class SetValve1ColorTeePipeMessage : AbstractComponentMessage
{
    public SerializableColor valve1Color;
}

public class SetValve2ColorTeePipeMessage : AbstractComponentMessage
{
    public SerializableColor valve2Color;
}

public class SetSteamPositionTeePipeMessage : AbstractComponentMessage
{
    public SerializableVector3 steamPosition;
}

public class SetSteamPositionXTeePipeMessage : AbstractComponentMessage
{
    public float steamPositionX;
}

public class SetSteamPositionYTeePipeMessage : AbstractComponentMessage
{
    public float steamPositionY;
}

public class SetSteamPositionZTeePipeMessage : AbstractComponentMessage
{
    public float steamPositionZ;
}

public class SetSteamDirectionTeePipeMessage : AbstractComponentMessage
{
    public SerializableVector3 steamDirection;
}

public class SetSteamDirectionXTeePipeMessage : AbstractComponentMessage
{
    public float steamDirectionX;
}

public class SetSteamDirectionYTeePipeMessage : AbstractComponentMessage
{
    public float steamDirectionY;
}

public class SetSteamDirectionZTeePipeMessage : AbstractComponentMessage
{
    public float steamDirectionZ;
}

public class InformationTeePipeMessage : AbstractComponentMessage
{
    public string name;

    public string valve1Name;
    public string valve2Name;

    public SerializableColor valve1Color;
    public SerializableColor valve2Color;

    public int scenarioId;

    public SerializableVector3 steamPosition;
    public SerializableVector3 steamDirection;
}
*/