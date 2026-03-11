/*
 * using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

[AssetPath("Components/Immersive Learning")]
[ComponentLabel("First Aid")]
public class ComponentFirstAid : AbstractComponent, IMultiEditable
{
    private ScenarioConnector connector = null;
    private UMI3DEvent umi3dEvent = null;

    public ComponentFirstAid()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentFirstAid();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentFirstAid component)
        {
            component.connector = connector;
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

    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        Object.Destroy(umi3dEvent);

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
        interactable.Display.name = "First Aid";

        umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dEvent.Display.name = "Heal yourself";
        umi3dEvent.onTrigger.AddListener(OnPick);

        transaction.AddIfNotNull(interactable.objectInteractions.Add(umi3dEvent));

        TransactionHelper.Dispatch(transaction);
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        var user = interaction.user as UMI3DCollaborationUser;

        user.Avatar.gameObject.GetComponent<HandsHandler>()?.HealBurns();
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationFirstAidMessage)
        {
            var msg = message as InformationFirstAidMessage;

            //PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationFirstAidMessage
        {

        };
    }
}

public class InformationFirstAidMessage : AbstractComponentMessage
{

}
*/