using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;

[AssetPath("Components/Misc.")]
[ComponentLabel("Custom Layers")]
public class ComponentCustomLayers : AbstractComponent, IMultiEditable, IOverrideOnDuplicate
{
    private List<Layer> layers = new();

    public ComponentCustomLayers()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentCustomLayers();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentCustomLayers component)
        {
            component.layers = new List<Layer>(this.layers);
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

        foreach (Layer layer in this.layers)
            layer.Remove((AbstractAsset)this.collection);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        foreach (Layer layer in this.layers)
        {
            layer.Add((AbstractAsset)collection);
        }
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationCustomLayersMessage)
        {
            if (this.layers.Count > 0)
            {
                foreach (Layer layer in this.layers)
                    layer.Remove((AbstractAsset)this.collection);
            }

            this.layers.Clear();

            foreach (string layerName in ((InformationCustomLayersMessage)message).layers)
            {
                Layer layer = TwinPlayer.Instance.GetLayer(layerName);

                if (layer != null)
                {
                    this.layers.Add(layer);
                    layer.Add((AbstractAsset)this.collection);
                }
                else
                    Console.Log(new LayerNotFound(layerName), false);
            }

            PlayAPI.OnComponentModified(this);
        }
        else if (message is AddLayerCustomLayersMessage)
        {
            string layerName = ((AddLayerCustomLayersMessage)message).layerName;
            Layer layer = TwinPlayer.Instance.GetLayer(layerName);

            if (layer != null)
            {
                if (!this.layers.Contains(layer))
                {
                    this.layers.Add(layer);
                    layer.Add((AbstractAsset)this.collection);

                    PlayAPI.OnComponentModified(this);
                }
            }
            else
                Console.Log(new LayerNotFound(layerName), false);
        }
        else if (message is AddNewLayerCustomLayersMessage)
        {
            string layerName = ((AddNewLayerCustomLayersMessage)message).layerName;
            Layer layer = TwinPlayer.Instance.GetLayer(layerName);

            if (layer == null)
                layer = new Layer(layerName);

            if (!this.layers.Contains(layer))
            {
                this.layers.Add(layer);
                layer.Add((AbstractAsset)this.collection);

                PlayAPI.OnComponentModified(this);
            }
        }
        else if (message is RemoveLayerCustomLayersMessage)
        {
            string layerName = ((RemoveLayerCustomLayersMessage)message).layerName;
            Layer layer = TwinPlayer.Instance.GetLayer(layerName);

            if (layer != null)
            {
                if (this.layers.Contains(layer))
                {
                    this.layers.Remove(layer);
                    layer.Remove((AbstractAsset)this.collection);

                    PlayAPI.OnComponentModified(this);
                }
            }
            else
                Console.Log(new LayerNotFound(layerName), false);
        }
        else
        {
            Console.Log(new MessageUnknownForComponent(message, this), false);
        }
    }

    public override AbstractComponentMessage GetInformation()
    {
        var msg = new InformationCustomLayersMessage
        {
            layers = new List<string>()
        };
        foreach (Layer layer in this.layers)
            msg.layers.Add(layer.name);

        return msg;
    }
}

public class AddLayerCustomLayersMessage : AbstractComponentMessage
{
    public string layerName;
}

public class AddNewLayerCustomLayersMessage : AbstractComponentMessage
{
    public string layerName;
}

public class RemoveLayerCustomLayersMessage : AbstractComponentMessage
{
    public string layerName;
}

public class InformationCustomLayersMessage : AbstractComponentMessage
{
    public List<string> layers;
}