using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;


public abstract class AbstractMaterialComponent : AbstractComponent, IMultiEditable
{
    private List<MaterialOverrider> oldMaterialOverriders = new List<MaterialOverrider>();

    public AbstractMaterialComponent()
    {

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
        return (!(otherComponent is ComponentLight));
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

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        var components = new List<AbstractComponent>(((AbstractAsset)collection).Components);
        foreach (AbstractComponent component in components)
            if (component != this && component is AbstractMaterialComponent)
                ((AbstractAsset)collection).RemoveComponent(component);

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(SetMaterialOnAsset());

        TransactionHelper.Dispatch(transaction);
    }

    protected void SetupWithoutRemove(IComponentCollection collection)
    {
        base.Setup(collection);

        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(SetMaterialOnAsset());

        TransactionHelper.Dispatch(transaction);
    }

    public List<Operation> SetMaterialOnAsset()
    {
        List<MaterialOverrider> nMat = _GetMaterials();

        var ops = new List<Operation>();
        foreach (MaterialOverrider mat in oldMaterialOverriders)
            ops.AddRange(((AbstractAsset)collection).RemoveMaterial(mat) ?? new List<Operation>());
        foreach (MaterialOverrider mat in nMat)
            ops.AddRange(((AbstractAsset)collection).SetMaterial(mat) ?? new List<Operation>());

        oldMaterialOverriders = nMat;

        return ops;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {

    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        return null;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        foreach (MaterialOverrider mat in oldMaterialOverriders)
            transaction.AddIfNotNull(((AbstractAsset)collection).RemoveMaterial(mat));

        base.OnClear(transaction, notifyPlayAPI);
    }

    protected abstract List<MaterialOverrider> _GetMaterials();

    public List<MaterialOverrider> GetMaterials()
    {
        var mats = new List<MaterialOverrider>();
        var asset = (AbstractAsset)collection;
        if (asset.subModel != null && asset.subModel.parentModel != null)
        {
            var current = (AbstractAsset)collection;
            while (current != null && (current.model == null || current.model != asset.subModel.parentModel))
            {
                current = current.GetParent() as AbstractAsset;
            }
            if (current != null)
                foreach (AbstractComponent com in current.Components)
                {
                    if (com is AbstractMaterialComponent matCom)
                        mats.AddRange(matCom._GetMaterials());
                }
        }


        foreach (AbstractComponent com in asset.Components)
        {
            if (com is AbstractMaterialComponent matCom)
                mats.AddRange(matCom._GetMaterials());
        }

        return mats;
    }
}
