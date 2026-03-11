using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.edk;
using umi3d.edk.collaboration;

[AssetPath("Objects")]
[PrefabLabel("Text")]
public class TextPrefab : AbstractAssetPrefab
{
    public UIText text;
    public UIImage image;
    private AbstractComponent component = null;

    public override AbstractComponent GetAbstractComponent(string componentName)
    {
        return component;
    }

    public override bool HasComponent(string componentName)
    {
        return (component != null && component.GetType().ToString() == componentName);
    }

    public override void OnGenerateComponents(AbstractAsset asset)
    {
        component = new ComponentText(text, image, UMI3DCollaborationServer.Instance, TwinPlayer.Instance.Logger);
        asset.AddComponent(component);
    }
}
