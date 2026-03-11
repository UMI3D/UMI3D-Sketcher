using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

[HiddenComponent(true, true)]
[ComponentLabel("Isolated Material")]
public class MaterialIsolated : AbstractMaterialComponent
{
    private static MaterialOverrider material = null;

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new MaterialIsolated();
    }

    public override void _Clone(AbstractComponent cloned)
    {

    }

    public override void Setup(IComponentCollection collection)
    {
        SetupWithoutRemove(collection);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        foreach (AbstractComponent component in ((AbstractAsset)this.collection).Components)
            if (component is AbstractMaterialComponent)
                transaction.AddIfNotNull(((AbstractMaterialComponent)component).SetMaterialOnAsset());
    }

    protected override List<MaterialOverrider> _GetMaterials()
    {
        if (material == null)
        {
            material = new MaterialOverrider();
            PBRMaterial pbr = ScriptableObject.CreateInstance<PBRMaterial>();
            Color color = Color.white;
            color.a = .075f;
            pbr.objectBaseColorFactor.SetValue(color);

            material.newMaterial = pbr;
            material.overidedMaterials = new System.Collections.Generic.List<string>() { "ANY_mat" };
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(pbr.GetLoadEntity());
            TransactionHelper.Dispatch(transaction);
            UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>().PreloadedMaterials.Add(pbr);
        }

        return new List<MaterialOverrider>() { material };
    }
}
