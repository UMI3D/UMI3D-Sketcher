using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

public class ResourcesUpdater : MonoBehaviour
{
    public static List<umi3d.edk.UMI3DResourceFile> ResourceFilesUpdated = new List<umi3d.edk.UMI3DResourceFile>();
    public static HashSet<umi3d.edk.AssetLibrary> AssetLibrariesUpdated = new HashSet<umi3d.edk.AssetLibrary>();
    public static HashSet<UMI3DLocalAssetDirectory> LocalAssetLibrariesUpdated = new HashSet<UMI3DLocalAssetDirectory>();

    /// <summary>
    /// Update Resources Path.
    /// </summary>
    /// <param name="baseLocalDataPath"></param>
    public virtual void UpdateResources(string baseLocalDataPath)
    {
        //UMI3DRenderNode MaterialOverrider
        foreach (umi3d.edk.MaterialSO materialSO in GetComponentsInChildren<umi3d.edk.AbstractRenderedNode>().SelectMany(m => m.objectMaterialOverriders.GetValue()).Select(mo => mo.newMaterial).Distinct())
            UpdateMaterialSo(materialSO, baseLocalDataPath);

        //UMI3DModel
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.UMI3DModel>().SelectMany(m => m.objectModel.GetValue().variants))
            UpdateVariant(variant, baseLocalDataPath);

        //UIImage
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.UIImage>().SelectMany(m => m.Sprite.GetValue().variants))
            UpdateVariant(variant, baseLocalDataPath);

        //UMI3DNode
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.UMI3DNode>().Where(m => m.objectCustomMeshCollider.GetValue() != null).SelectMany(m => m.objectCustomMeshCollider.GetValue().variants))
            UpdateVariant(variant, baseLocalDataPath);

        //UMI3DAudioPlayer
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.UMI3DAudioPlayer>().SelectMany(m => m.ObjectAudioResource.GetValue().variants))
            UpdateVariant(variant, baseLocalDataPath);

        //UMI3DAudioPlayer
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.UMI3DVideoPlayer>().SelectMany(m => m.ObjectVideoResource.GetValue().variants))
            UpdateVariant(variant, baseLocalDataPath);

        //AbstractInteraction
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.interaction.AbstractInteraction>().SelectMany(m => { List<umi3d.edk.UMI3DResourceFile> l = m.Display.icon2D.variants; l.AddRange(m.Display.icon3D.variants); return l; }))
            UpdateVariant(variant, baseLocalDataPath);

        //AbstractTool
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.interaction.AbstractTool>().SelectMany(m => { List<umi3d.edk.UMI3DResourceFile> l = m.Display.icon2D.variants; l.AddRange(m.Display.icon3D.variants); return l; }))
            UpdateVariant(variant, baseLocalDataPath);

        //UMI3DToolbox
        foreach (umi3d.edk.UMI3DResourceFile variant in GetComponentsInChildren<umi3d.edk.interaction.Toolbox>().SelectMany(m => { List<umi3d.edk.UMI3DResourceFile> l = m.Display.icon2D.variants; l.AddRange(m.Display.icon3D.variants); return l; }))
            UpdateVariant(variant, baseLocalDataPath);
    }

    protected virtual void UpdateVariant(umi3d.edk.UMI3DResourceFile variant, string baseLocalDataPath)
    {
        if (!ResourceFilesUpdated.Contains(variant))
        {
            if (variant.isLocalFile)
                variant.path = inetum.unityUtils.Path.Combine(baseLocalDataPath, variant.path);

            ResourceFilesUpdated.Add(variant);
        }

        if (variant.isInLibrary && variant.libraryKey != null && !AssetLibrariesUpdated.Contains(variant.libraryKey))
        {
            foreach (UMI3DLocalAssetDirectory localAssetLibrary in variant.libraryKey.variants)
            {
                if (!LocalAssetLibrariesUpdated.Contains(localAssetLibrary))
                {
                    localAssetLibrary.path = inetum.unityUtils.Path.Combine(baseLocalDataPath, localAssetLibrary.path);

                    LocalAssetLibrariesUpdated.Add(localAssetLibrary);
                }
            }

            AssetLibrariesUpdated.Add(variant.libraryKey);
        }
    }

    /// <summary>
    /// Update variant in a MaterialSo.
    /// </summary>
    /// <param name="material"></param>
    /// <param name="baseLocalDataPath"></param>
    protected virtual void UpdateMaterialSo(umi3d.edk.MaterialSO material, string baseLocalDataPath)
    {
        switch (material)
        {
            case umi3d.edk.ExternalResourceMaterial m:
                foreach (umi3d.edk.UMI3DResourceFile variant in m.resource.variants)
                    UpdateVariant(variant, baseLocalDataPath);

                break;
            case umi3d.edk.OriginalMaterial m:
                break;
            case umi3d.edk.PBRMaterial m:
                UpdateCustomTextures(m.textures, baseLocalDataPath);

                break;
        }
    }

    /// <summary>
    /// Update variant in a CustomTexture.
    /// </summary>
    /// <param name="customTextures"></param>
    /// <param name="baseLocalDataPath"></param>
    protected virtual void UpdateCustomTextures(umi3d.edk.CustomTextures customTextures, string baseLocalDataPath)
    {
        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.baseColorTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.channelTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.metallicRoughnessTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.normalTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.emissiveTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.occlusionTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.metallicTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.roughnessTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);

        foreach (umi3d.edk.UMI3DResourceFile variant in customTextures.heightTexture.variants)
            UpdateVariant(variant, baseLocalDataPath);
    }
}