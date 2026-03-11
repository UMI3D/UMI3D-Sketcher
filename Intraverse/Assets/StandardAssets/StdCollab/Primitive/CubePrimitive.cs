using DigitalTwinMaker;
using DigitalTwinMaker.Scene;

[AssetPath("Primitives")]
[PrefabLabel("Cube")]
public class CubePrimitive : AbstractAssetPrefab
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
