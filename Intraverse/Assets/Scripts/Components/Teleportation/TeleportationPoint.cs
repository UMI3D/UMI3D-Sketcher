using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using umi3d.edk;
using UnityEngine;

[AssetPath("Objects")]
[PrefabLabel("Teleportation Point")]
public class TeleportationPoint : AbstractAssetPrefab
{
    public UIText uiText;
    public Transform spawnPoint;
    public UMI3DNode nameTag;
    private AbstractComponent component = null;

    public override AbstractComponent GetAbstractComponent(string componentName)
    {
        return this.component;
    }

    public override bool HasComponent(string componentName)
    {
        return (this.component != null && this.component.GetType().ToString() == componentName);
    }

    public override void OnGenerateComponents(AbstractAsset asset)
    {
        this.component = new ComponentTeleportation(this.uiText, this.spawnPoint, this.nameTag);
        asset.AddComponent(this.component);
    }
}
