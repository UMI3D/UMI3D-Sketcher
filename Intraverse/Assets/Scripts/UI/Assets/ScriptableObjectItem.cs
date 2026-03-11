using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;

public class ScriptableObjectItem : ComponentItem
{
    public ScriptableObjectItem(AssetComponentInformation info, bool canModify) : base(info, canModify)
    {
        this.Type = AssetType.ScriptableObject;
    }
}
