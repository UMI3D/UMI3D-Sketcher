using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

public abstract class ComponentLight : AbstractComponent, IMultiEditable
{
    protected UMI3DKHRLight UMI3DLight;
    protected Light light;

    public Light Light => light;

    public ComponentLight(UMI3DKHRLight UMI3DLight, Light light)
    {
        this.UMI3DLight = UMI3DLight;
        this.light = light;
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
        return (!(otherComponent is ComponentLight || otherComponent is AbstractMaterialComponent));
    }

    public override void OnCollectionHide()
    {
        base.OnCollectionHide();

        if (light != null) light.enabled = false;
    }

    public override void OnCollectionShow()
    {
        base.OnCollectionShow();

        if (light != null) light.enabled = true;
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
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        ((AbstractAsset)collection).LockScale(this, true);
    }
}