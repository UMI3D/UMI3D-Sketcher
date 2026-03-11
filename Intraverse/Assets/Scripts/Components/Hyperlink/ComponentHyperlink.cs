using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

[AssetPath("Components/Misc.")]
[ComponentLabel("Hyperlink")]
public class ComponentHyperlink : AbstractComponent, IMultiEditable
{
    private string name = "";   
    private string url = "";
    private UMI3DInteractable interactable = null;
    private UMI3DLink hyperlink = null;

    public ComponentHyperlink()
    {
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentHyperlink();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentHyperlink component)
        {
            component.name = name;
            component.url = url;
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

        if (hyperlink != null) Object.Destroy(hyperlink);

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);
        transaction.AddIfNotNull(operation);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        Transaction transaction = TransactionHelper.Create(true);

        interactable = (collection as AbstractAsset).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable.Display.name = "Hyperlink";

        hyperlink = (collection as AbstractAsset).gameObject.AddComponent<UMI3DLink>();
        hyperlink.Display.name = name;
        hyperlink.url = url;

        transaction.AddIfNotNull(interactable.objectInteractions.Add(hyperlink));

        TransactionHelper.Dispatch(transaction);
    }

    #region Setters

    public void SetName(string str, bool update = true)
    {
        if (str != name)
        {
            name = str;

            hyperlink.Display.name = name;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetURL(string str, bool update = true)
    {
        if (str != url)
        {
            url = str;

            hyperlink.url = url;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationHyperlinkMessage)
        {
            var msg = message as InformationHyperlinkMessage;

            SetName(msg.name, false);
            SetURL(msg.url, false);

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetNameHyperlinkMessage)
        {
            string str = ((SetNameHyperlinkMessage)message).name;

            SetName(str);
        }
        else if (message is SetURLHyperlinkMessage)
        {
            string str = ((SetURLHyperlinkMessage)message).url;

            SetURL(str);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationHyperlinkMessage
        {
            name = name,
            url = url
        };
    }
}

public class SetNameHyperlinkMessage : AbstractComponentMessage
{
    public string name;
}

public class SetURLHyperlinkMessage : AbstractComponentMessage
{
    public string url;
}

public class InformationHyperlinkMessage : AbstractComponentMessage
{
    public string name = "";
    public string url = "";
}