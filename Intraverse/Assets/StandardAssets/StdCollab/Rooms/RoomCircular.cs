using DigitalTwinMaker;
using DigitalTwinMaker.Scene;

[AssetPath("Objects")]
[PrefabLabel("Room Circular")]
public class RoomCircular : AbstractAssetPrefab
{
    public override AbstractComponent GetAbstractComponent(string componentName)
    {
        return null;
    }

    public override bool HasComponent(string componentName)
    {
        return false;
    }

    public override void OnGenerateComponents(AbstractAsset asset)
    {

    }
}
