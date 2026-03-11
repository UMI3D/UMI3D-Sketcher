using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.edk;
using UnityEngine;

[AssetPath("Lights")]
[PrefabLabel("Point Light")]
public class PointLightPrefab : AbstractAssetPrefab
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
        component = new ComponentPointLight(lighting.objectLight.GetValue(), lightComponent);
        asset.AddComponent(component);
    }
}
