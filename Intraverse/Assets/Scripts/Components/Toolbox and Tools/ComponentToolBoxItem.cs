using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;

public abstract class ComponentToolBoxItem : AbstractComponent, IMultiEditable
{
    private UMI3DInteractable interactable = null;

    public ComponentToolBoxItem()
    {

    }

    #region Before/At Initialisation

    public override void Init()
    {
        base.Init();
    }

    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return !(otherComponent.GetType() == GetType());
    }

    #endregion

    #region Value/DataEntry/DataSource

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

    #endregion

    #region On Component Deleted

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        transaction.AddIfNotNull(GetToolBoxSingleton()?.RemoveItem(this));

        (collection as AbstractAsset).DeclareInteraction(this, false, out Operation operation1);
        transaction.AddIfNotNull(operation1);
        (collection as AbstractAsset).DeclareTrackHoverPosition(this, false, out List<Operation> operations1);
        transaction.AddIfNotNull(operations1);
    }

    #endregion

    #region Setup

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        Transaction transaction = TransactionHelper.Create(true);

        interactable = (collection as AbstractAsset).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        (collection as AbstractAsset).DeclareTrackHoverPosition(this, true, out List<Operation> operations);
        transaction.AddIfNotNull(operations);

        transaction.AddIfNotNull(GetToolBoxSingleton()?.AddItem(this));

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Public Accessibility

    public abstract ComponentToolBox GetToolBoxSingleton();

    public List<Operation> OnToolBoxAdded(ComponentToolBox toolBox)
    {
        return (toolBox != null) ? toolBox.AddItem(this) : null;
    }

    public UMI3DInteractable GetInteractable()
    {
        return interactable;
    }

    public AbstractAsset GetAsset()
    {
        return collection as AbstractAsset;
    }

    #endregion

    #region Setters



    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        switch (message)
        {
            case InformationDesignReviewItemMessage _:

                PlayAPI.OnComponentModified(this);
                break;
            default:
                Console.Log(new MessageUnknownForComponent(message, this), false);
                break;
        }
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationDesignReviewItemMessage
        {

        };
    }
}

public class InformationDesignReviewItemMessage : AbstractComponentMessage
{

}