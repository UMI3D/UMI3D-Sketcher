using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;

public class MaterialItem : ComponentItem
{
    public MaterialItem(AssetComponentInformation info, bool canModify) : base(info, canModify)
    {
        this.Type = AssetType.Material;
    }
}
