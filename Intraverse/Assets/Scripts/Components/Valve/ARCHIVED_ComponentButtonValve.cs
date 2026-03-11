/*
using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

[AssetPath("Components/Immersive Learning")]
[ComponentLabel("Button")]
public class ComponentButtonValve : AbstractComponent, IMultiEditable, IScenario
{
    private ScenarioConnector connector = null;
    private UMI3DEvent umi3dEvent = null;
    private DataEntry glovesEquipped = null;
    private string name = "";
    private bool switchOn = false;

    public ComponentButtonValve()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentButtonValve();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        (cloned as ComponentButtonValve).connector = connector;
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
        if (name != "")
            connector.AddOrModifyTopic(name, new JSONObject(switchOn ? 1f : 0f), new TSingleFloat());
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
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(umi3dEvent);

        glovesEquipped?.UnSubscribe(this);

        if (name != "")
            connector?.RemoveTopic(name);

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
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

        UMI3DInteractable interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable.Display.name = "Button Valve";

        umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dEvent.Display.name = "Switch On/Off";
        umi3dEvent.onTrigger.AddListener(OnPick);

        transaction.AddIfNotNull(interactable.objectInteractions.Add(umi3dEvent));

        TransactionHelper.Dispatch(transaction);

        OnValueChange();
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        var user = interaction.user as UMI3DCollaborationUser;
        HandsHandler handsHandler = user.Avatar.gameObject.GetComponent<HandsHandler>();
        if (glovesEquipped == null || (handsHandler != null && glovesEquipped.Name == handsHandler.GlovesEquipped()))
        {
            switchOn = !switchOn;

            OnValueChange();
        }
    }

    private void SetName(string str, bool update = true)
    {
        if (str != "" && name != str && !connector.ContainsTopic(str))
        {
            string ancientName = name;

            name = str;

            if (ancientName == "")
                connector.AddOrModifyTopic(name, new JSONObject(switchOn ? 1f : 0f), new TSingleFloat());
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
        if (message is InformationButtonValveMessage)
        {
            var msg = message as InformationButtonValveMessage;

            SetName(msg.name, false);

            if (msg.glovesEquippedName != "")
                SetDataEntryOnSave(connector.GetScenario(), msg.glovesEquippedName, glovesEquipped, (DataEntry entry) => glovesEquipped = entry);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetNameButtonValveMessage)
        {
            string str = ((SetNameButtonValveMessage)message).name;

            SetName(str);
        }
        else if (message is SetGlovesEquippedButtonValveMessage)
        {
            string str = ((SetGlovesEquippedButtonValveMessage)message).glovesEquippedName;

            SetDataEntry(connector.GetScenario(), str, glovesEquipped, (DataEntry entry) => glovesEquipped = entry);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationButtonValveMessage
        {
            name = name,
            glovesEquippedName = (glovesEquipped != null) ? glovesEquipped.Name : "",
            scenarioId = connector.GetScenario().id
        };
    }

    public List<Operation> Reset()
    {
        switchOn = false;

        if (name != "")
            connector.AddOrModifyTopic(name, new JSONObject(switchOn ? 1f : 0f), new TSingleFloat());

        OnValueChange();

        return new List<Operation>();
    }
}

public class SetNameButtonValveMessage : AbstractComponentMessage
{
    public string name;
}

public class SetGlovesEquippedButtonValveMessage : AbstractComponentMessage
{
    public string glovesEquippedName;
}

public class InformationButtonValveMessage : AbstractComponentMessage
{
    public string name;

    public string glovesEquippedName;

    public int scenarioId;
}
*/