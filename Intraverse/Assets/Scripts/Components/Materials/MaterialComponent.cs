using DigitalTwinMaker;
using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.MaterialAsset;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

[HiddenComponent(true, true)]
[ComponentLabel("Material")]
[AssetPath("Components")]
public class MaterialComponent : AbstractMaterialComponent
{
    private List<Overrider> overriders = new();

    public List<MaterialOverrider> materialOverriders => this.overriders.Select(m => m.GetOverrider()).ToList();
    public string[] Choices
    {
        get
        {
            if (this.choices == null || this.choices.Length == 0)
            {
                UMI3DModel model = (this.collection as AbstractAsset)?.model;
                if (model != null)
                {
                    this.choices = GetSubModelTransformOfUMI3DModel(model.transform).SelectMany(t => t.GetComponents<Renderer>()).SelectMany(r => r.materials).Select(m => RemoveInstanceInName(m.name)).GroupBy(m => m).Select(c => c.Key).ToArray();
                    return this.choices;
                }

                UMI3DSubModel sub = (this.collection as AbstractAsset)?.subModel;
                if (sub != null)
                {
                    this.choices = sub.GetComponents<Renderer>().SelectMany(r => r.materials).Select(m => RemoveInstanceInName(m.name)).GroupBy(m => m).Select(c => c.Key).ToArray();
                    return this.choices;
                }

                if (this.collection is GenericProduct product)
                {
                    this.choices = GetSubModelTransformOfUMI3DModel(product.GetComponentInChildren<UMI3DModel>()?.transform).SelectMany(t => t.GetComponents<Renderer>()).SelectMany(r => r.materials).Select(m => RemoveInstanceInName(m.name)).GroupBy(m => m).Select(c => c.Key).ToArray();
                    return this.choices;
                }
            }

            return this.choices;
        }
    }

    private string RemoveInstanceInName(string name)
    {
        if (name.EndsWith(" (Instance)"))
            name = name[..^(" (Instance)").Length];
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
            if (this.materialAsset != nAsset)
            {

                if (this.materialAsset != null && this.overriderID != null)
                    this.materialAsset.UnregisterMaterial(this.overriderID);
                this.subscription?.Unsubscribe();

                this.overriderID = null;
                this.materialAsset = nAsset;

                if (this.materialAsset != null)
                {
                    this.subscription = new Subscription(this.materialAsset, () =>
                    {
                        this.materialAsset = null;
                        this.overriderID = null;
                        this.subscription = null;

                        PlayAPI.OnComponentModified(this.component);
                    }, () => { });
                    this.subscription.Subscribe();
                }
                else
                    this.subscription = null;
            }

            if (this.materialAsset != null)
            {
                if (this.overriderID != null)
                {
                    if (overrider.overrider != null)
                        this.materialAsset.UpdateMaterial(this.overriderID, overrider.overrider);
                    else
                    {
                        this.materialAsset.UnregisterMaterial(this.overriderID);
                        this.overriderID = null;
                    }
                }
                else if (overrider.overrider != null)
                {
                    (string id, MaterialOverrider overrider) c = this.materialAsset.GetMaterial(overrider.overrider);
                    this.overriderID = c.id;
                }
            }
        }

        public void Unregister()
        {
            if (this.materialAsset != null && this.overriderID != null)
                this.materialAsset.UnregisterMaterial(this.overriderID);
        }

        public MaterialOverrider GetOverrider()
        {
            return this.overriderID != null && this.materialAsset != null ? this.materialAsset.GetMaterial(this.overriderID) : null;
        }

        public OverriderData Data()
        {
            return new OverriderData(GetOverrider()?.overidedMaterials, this.materialAsset?.id);
        }
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new MaterialComponent();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is MaterialComponent materialComponent)
            materialComponent.overriders = this.overriders.Select(m => new Overrider(m, materialComponent)).ToList();
    }

    protected override List<MaterialOverrider> _GetMaterials()
    {
        return this.materialOverriders.Where(m => m != null).ToList();
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is AbstractMaterialComponentMessage abstractMessage)

            switch (abstractMessage)
            {
                case MaterialComponentMessage materialComponentMessage:
                    this.overriders.ForEach(m => m.Unregister());
                    this.overriders.Clear();
                    this.overriders.AddRange(materialComponentMessage.datas.Select(o => new Overrider(o, this)));
                    break;

                case MaterialComponentMessageAddOverrider add:
                    this.overriders.Add(new Overrider(add.data, this));
                    break;

                case MaterialComponentMessageRemoveOverriders rem:
                    rem.datas?.ForEach(
                            o =>
                            {
                                int index = this.overriders.FindIndex(i => i.GetOverrider()?.overidedMaterials == o.overrider && i.materialAsset?.id == o.materialId);
                                if (index >= 0)
                                {
                                    this.overriders[index].Unregister();
                                    this.overriders.RemoveAt(index);
                                }
                            });
                    break;

                case MaterialComponentMessageUpdateOverrider update:
                    if (this.overriders.Count > update.position && update.position >= 0)
                    {
                        this.overriders[update.position].Update(update.data);
                    }

                    break;

                case MaterialComponentMessageSwapOverriders swap:
                    if ((swap.positionA != swap.positionB)
                        && this.overriders.Count > swap.positionB && swap.positionB <= 0
                        && this.overriders.Count > swap.positionA && swap.positionA <= 0)
                    {
                        (this.overriders[swap.positionB], this.overriders[swap.positionA]) = (this.overriders[swap.positionA], this.overriders[swap.positionB]);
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
            datas = this.overriders.Select(m => m.Data()).ToList(),
            choices = this.Choices
        };

        return information;
    }

    public override bool CanBeAddedTo(IComponentCollection collection)
    {
        return (collection is TwinAsset || collection is GenericPart || collection is GenericProduct)
            && base.CanBeAddedTo(collection);

    }

    [System.Obsolete]
    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(SetMaterialOnAsset());

        TransactionHelper.Dispatch(transaction);
    }
}
