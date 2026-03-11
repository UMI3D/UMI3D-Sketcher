using DigitalTwinMaker;
using DigitalTwinMaker.Scene;

[AssetPath("Primitives")]
[PrefabLabel("Icosphere")]
public class IcospherePrimitive : AbstractAssetPrefab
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