/*
using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using MainThreadDispatcher;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

[AssetPath("Components/Immersive Learning")]
[ComponentLabel("Protective Gloves")]
public class ComponentProtectiveGloves : AbstractComponent, IMultiEditable, IScenario
{
    private static int instances = 0;
    private ScenarioConnector connector = null;
    private UMI3DEvent umi3dEvent = null;
    private MaterialOverrider material = null;
    private UMI3DCollaborationUser equippedOn = null;
    private string name = "";
    private bool glovesOn = false;

    public ComponentProtectiveGloves()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentProtectiveGloves();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentProtectiveGloves component)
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
        if (name != "")
            connector.AddOrModifyTopic(name, new JSONObject(glovesOn), new TBoolean());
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

        if (glovesOn) transaction.AddIfNotNull(RemoveMaterial());
        if (equippedOn != null)
        {
            UMI3DCollaborationServer.Instance.OnUserLeave.RemoveListener(OnUserDisconnection);

            UnequipGlovesOnAvatar(equippedOn);
        }

        if (umi3dEvent != null) Object.Destroy(umi3dEvent);

        UMI3DCollaborationServer.Instance.OnUserCreated.RemoveListener(OnUserCreate);

        instances--;

        if (instances == 0)
        {
            foreach (UMI3DCollaborationUser user in UMI3DServer.Instance.Users())
            {
                HandsHandler handler = user.Avatar.gameObject.GetComponent<HandsHandler>();

                handler.GetDestroyed();

                Object.Destroy(handler);
            }
        }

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
        interactable.Display.name = "Protective Gloves";

        umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dEvent.Display.name = "Equip Gloves";
        umi3dEvent.onTrigger.AddListener(OnPick);

        transaction.AddIfNotNull(interactable.objectInteractions.Add(umi3dEvent));

        UMI3DCollaborationServer.Instance.OnUserCreated.AddListener(OnUserCreate);

        instances++;

        TransactionHelper.Dispatch(transaction);

        OnValueChange();
    }

    private void OnUserCreate(UMI3DUser _user)
    {
        var user = _user as UMI3DCollaborationUser;
        UnityMainThreadDispatcher.Instance().Enqueue(InitHandWhenAvatarIsReady(user));
    }

    private IEnumerator InitHandWhenAvatarIsReady(UMI3DCollaborationUser user)
    {
        var wait = new WaitForFixedUpdate();
        while (user?.Avatar?.gameObject == null)
        {
            yield return wait;
        }
        if (user.Avatar.gameObject.GetComponent<HandsHandler>() == null)
        {
            HandsHandler handsHandler = user.Avatar.gameObject.AddComponent<HandsHandler>();

            handsHandler.Setup(user.Avatar);
        }
    }

    public void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(OnPick(interaction.user as UMI3DCollaborationUser));

        TransactionHelper.Dispatch(transaction);
    }

    public List<Operation> OnPick(UMI3DCollaborationUser user)
    {
        List<Operation> operations = null;

        if (!glovesOn && EquipGlovesOnAvatar(user))
        {
            glovesOn = true;

            operations = SetMaterial();
            equippedOn = user;
            UMI3DCollaborationServer.Instance.OnUserLeave.AddListener(OnUserDisconnection);

            umi3dEvent.Display.name = "Unequip Gloves";

            OnValueChange();
        }
        else
        {
            if (user == equippedOn)
            {
                glovesOn = false;

                UnequipGlovesOnAvatar(user);

                operations = RemoveMaterial();
                equippedOn = null;
                UMI3DCollaborationServer.Instance.OnUserLeave.RemoveListener(OnUserDisconnection);

                umi3dEvent.Display.name = "Equip Gloves";

                OnValueChange();
            }
        }

        return operations;
    }

    private bool EquipGlovesOnAvatar(UMI3DUser _user)
    {
        var user = _user as UMI3DCollaborationUser;
        HandsHandler handsHandler = user.Avatar.GetComponent<HandsHandler>();
        return (handsHandler == null) ? false : handsHandler.EquipGloves(name);
    }

    private void UnequipGlovesOnAvatar(UMI3DUser _user)
    {
        var user = _user as UMI3DCollaborationUser;
        user.Avatar.GetComponent<HandsHandler>()?.SetDefaultHands();
    }

    private void OnUserDisconnection(UMI3DUser user)
    {
        if (user == equippedOn)
        {
            glovesOn = false;

            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(RemoveMaterial());

            TransactionHelper.Dispatch(transaction);

            umi3dEvent.Display.name = "Equip Gloves";

            equippedOn = null;

            OnValueChange();
        }
    }

    private List<Operation> SetMaterial()
    {
        var operations = new List<Operation>();
        if (material == null)
        {
            material = new MaterialOverrider();
            PBRMaterial pbr = ScriptableObject.CreateInstance<PBRMaterial>();
            Color color = Color.white;
            color.a = 0.25f;
            pbr.objectBaseColorFactor.SetValue(color);
            material.newMaterial = pbr;
            material.overidedMaterials = new System.Collections.Generic.List<string>() { "ANY_mat" };
            operations.Add(pbr.GetLoadEntity());
        }

        operations.AddRange(((AbstractAsset)collection).SetMaterial(material) ?? new List<Operation>());

        return operations;
    }

    private List<Operation> RemoveMaterial()
    {
        var operations = new List<Operation>();

        if (material != null)
        {
            operations.AddRange(((AbstractAsset)collection).RemoveMaterial(material) ?? new List<Operation>());

            foreach (AbstractComponent component in ((AbstractAsset)collection).Components)
                if (component is AbstractMaterialComponent)
                    operations.AddRange(((AbstractMaterialComponent)component).SetMaterialOnAsset());
        }

        return operations;
    }

    private void SetName(string str, bool update = true)
    {
        if (str != "" && name != str && !connector.ContainsTopic(str))
        {
            string ancientName = name;

            name = str;

            if (ancientName == "")
                connector.AddOrModifyTopic(name, new JSONObject(glovesOn), new TBoolean());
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

    public bool AreGlovesOn()
    {
        return glovesOn;
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationProtectiveGlovesMessage)
        {
            var msg = message as InformationProtectiveGlovesMessage;

            SetName(msg.name, false);

            OnValueChange();

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetNameProtectiveGlovesMessage)
        {
            string str = ((SetNameProtectiveGlovesMessage)message).name;

            SetName(str);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationProtectiveGlovesMessage
        {
            name = name
        };
    }

    public List<Operation> Reset()
    {
        List<Operation> operations = null;

        if (equippedOn != null)
            operations = OnPick(equippedOn);

        foreach (UMI3DCollaborationUser user in UMI3DServer.Instance.Users())
        {
            HandsHandler handsHandler = user.Avatar.GetComponent<HandsHandler>();
            handsHandler?.SetDefaultHands();
        }

        return operations;
    }
}

public class SetNameProtectiveGlovesMessage : AbstractComponentMessage
{
    public string name;
}

public class InformationProtectiveGlovesMessage : AbstractComponentMessage
{
    public string name;
}
*/