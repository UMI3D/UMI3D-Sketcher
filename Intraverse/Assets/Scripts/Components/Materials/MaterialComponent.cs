using DigitalTwinMaker;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

//[HiddenComponent(true, true)]
[ComponentLabel("Material")]
[AssetPath("Components")]
public class MaterialComponent : AbstractMaterialComponent
{
    private List<Overrider> overriders = new List<Overrider>();

    public List<MaterialOverrider> materialOverriders => overriders.Select(m => m.GetOverrider()).ToList();
    public string[] Choices
    {
        get
        {
            if (choices == null || choices.Length == 0)
            {
                UMI3DModel model = (collection as AbstractAsset)?.model;
                if (model != null)
                {
                    choices = GetSubModelTransformOfUMI3DModel(model.transform).SelectMany(t => t.GetComponents<Renderer>()).SelectMany(r => r.materials).Select(m => RemoveInstanceInName(m.name)).GroupBy(m => m).Select(c => c.Key).ToArray();
                    return choices;
                }

                UMI3DSubModel sub = (collection as AbstractAsset)?.subModel;
                if (sub != null)
                {
                    choices = sub.GetComponents<Renderer>().SelectMany(r => r.materials).Select(m => RemoveInstanceInName(m.name)).GroupBy(m => m).Select(c => c.Key).ToArray();
                    return choices;
                }

                if (collection is GenericProduct product)
                {
                    choices = GetSubModelTransformOfUMI3DModel(product.GetComponentInChildren<UMI3DModel>()?.transform).SelectMany(t => t.GetComponents<Renderer>()).SelectMany(r => r.materials).Select(m => RemoveInstanceInName(m.name)).GroupBy(m => m).Select(c => c.Key).ToArray();
                    return choices;
                }
            }

            return this.choices;
        }
    }

    private string RemoveInstanceInName(string name)
    {
        if (name.EndsWith(" (Instance)"))
            name = name.Substring(0, name.Length - (" (Instance)").Length);
        return name;
    }


    public IEnumerable<Transform> GetSubModelTransformOfUMI3DModel(Transform transform, bool first = true)
    {
        if (transform == null)
            return new List<Transform>();
        if (!first)
        {
            UMI3DAbstractNode c = transform.GetComponent<UMI3DAbstractNode>();
            if (c != null && !((c is UMI3DSubModel) || (c is UMI3DNode && c.GetComponent<GenericPart>() != null)))
                return new List<Transform>();
        }

        IEnumerable<Transform> l = transform.transform.Cast<Transform>().SelectMany(t => GetSubModelTransformOfUMI3DModel(t, false));
        return l.Prepend(transform);
    }

    private string[] choices;

    private class Overrider
    {
        private string overriderID;
        public MaterialAsset materialAsset;
        private Subscription subscription;

        public MaterialComponent component;

        public Overrider(OverriderData overrider, MaterialComponent component)
        {

            this.component = component;
            Update(overrider);
        }

        public Overrider(Overrider overrider, MaterialComponent component)
        {
            this.component = component;
            Update(overrider.Data());
        }

        public void Update(OverriderData overrider)
        {
            MaterialAsset nAsset = MaterialAssetManager.Instance.GetMaterialAsset(overrider.materialId);
            if (materialAsset != nAsset)
            {

                if (materialAsset != null && overriderID != null)
                    materialAsset.UnregisterMaterial(overriderID);
                if (subscription != null)
                    subscription.Unsubscribe();

                overriderID = null;
                materialAsset = nAsset;

                if (materialAsset != null)
                {
                    subscription = new Subscription(materialAsset, () =>
                    {
                        materialAsset = null;
                        overriderID = null;
                        subscription = null;

                        PlayAPI.OnComponentModified(component);
                    }, () => { });
                    subscription.Subscribe();
                }
                else
                    subscription = null;
            }

            if (materialAsset != null)
            {
                if (overriderID != null)
                {
                    if (overrider.overrider != null)
                        materialAsset.UpdateMaterial(overriderID, overrider.overrider);
                    else
                    {
                        materialAsset.UnregisterMaterial(overriderID);
                        overriderID = null;
                    }
                }
                else if (overrider.overrider != null)
                {
                    (string id, MaterialOverrider overrider) c = materialAsset.GetMaterial(overrider.overrider);
                    overriderID = c.id;
                }
            }
        }

        public void Unregister()
        {
            if (materialAsset != null && overriderID != null)
                materialAsset.UnregisterMaterial(overriderID);
        }

        public MaterialOverrider GetOverrider()
        {
            return overriderID != null && materialAsset != null ? materialAsset.GetMaterial(overriderID) : null;
        }

        public OverriderData Data()
        {
            return new OverriderData(GetOverrider()?.overidedMaterials, materialAsset?.id);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new MaterialComponent();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is MaterialComponent materialComponent)
            materialComponent.overriders = overriders.Select(m => new Overrider(m, materialComponent)).ToList();
    }

    protected override List<MaterialOverrider> _GetMaterials()
    {
        return materialOverriders.Where(m => m != null).ToList();
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is AbstractMaterialComponentMessage abstractMessage)

            switch (abstractMessage)
            {
                case MaterialComponentMessage materialComponentMessage:
                    overriders.ForEach(m => m.Unregister());
                    overriders.Clear();
                    overriders.AddRange(materialComponentMessage.datas.Select(o => new Overrider(o, this)));
                    break;

                case MaterialComponentMessageAddOverrider add:
                    overriders.Add(new Overrider(add.data, this));
                    break;

                case MaterialComponentMessageRemoveOverriders rem:
                    if (rem.datas != null)
                        rem.datas.ForEach(
                            o =>
                            {
                                int index = overriders.FindIndex(i => i.GetOverrider()?.overidedMaterials == o.overrider && i.materialAsset?.id == o.materialId);
                                if (index >= 0)
                                {
                                    overriders[index].Unregister();
                                    overriders.RemoveAt(index);
                                }
                            });
                    break;

                case MaterialComponentMessageUpdateOverrider update:
                    if (overriders.Count > update.position && update.position >= 0)
                    {
                        overriders[update.position].Update(update.data);
                    }
                    break;

                case MaterialComponentMessageSwapOverriders swap:
                    if ((swap.positionA != swap.positionB)
                        && (overriders.Count > swap.positionB && swap.positionB <= 0)
                        && (overriders.Count > swap.positionA && swap.positionA <= 0))
                    {
                        Overrider a = overriders[swap.positionA];
                        overriders[swap.positionA] = overriders[swap.positionB];
                        overriders[swap.positionB] = a;
                    }
                    break;
                default:
                    DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(message, this), false);
                    break;
            }
        else
            base.ReceiveMessage(message);

        OnValueChange();

        PlayAPI.OnComponentModified(this);

    }

    public override AbstractComponentMessage GetInformation()
    {
        var information = new MaterialComponentMessage()
        {
            datas = overriders.Select(m => m.Data()).ToList(),
            choices = Choices
        };
        
        return information;
    }

    public override bool CanBeAddedTo(IComponentCollection collection)
    {
        return (collection is TwinAsset || collection is GenericPart || collection is GenericProduct)
            && base.CanBeAddedTo(collection);

    }

    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(SetMaterialOnAsset());
        
        TransactionHelper.Dispatch(transaction);
    }
}
