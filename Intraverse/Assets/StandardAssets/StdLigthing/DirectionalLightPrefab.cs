using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.edk;
using UnityEngine;
[AssetPath("Lights")]
[PrefabLabel("Directional Light")]
public class DirectionalLightPrefab : AbstractAssetPrefab
{
    public UMI3DNode lighting;
    public Light lightComponent;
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
        lighting.Id();
        component = new ComponentDirectionalLight(lighting.objectLight.GetValue(), lightComponent);
        asset.AddComponent(component);
    }
}
