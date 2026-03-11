using inetum.unityUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.cdk;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

[CreateAssetMenu(fileName = "LoaderParameters", menuName = "DTM UMI3D/Loading Parameters")]
public class LoaderParameters : umi3d.cdk.AbstractUMI3DLoadingParameters
{
    [ConstEnum(typeof(UMI3DAssetFormat), typeof(string))]
    public string[] formats;

    public Material skyboxCubeMapMaterial;

    public Material skyboxEquirectangularMaterial;

    public List<IResourcesLoader> ResourcesLoaders { get; } = new List<IResourcesLoader>() { new ObjMeshDtoLoader(), new ImageDtoLoader(), new GlTFMeshDtoLoader(), new CustomBundleLoader(), new AudioLoader() };

    public List<AbstractUMI3DMaterialLoader> MaterialLoaders { get; } = new List<AbstractUMI3DMaterialLoader>() { new UMI3DExternalMaterialLoader(), new UMI3DPbrMaterialLoader() };

    /// <see cref="AbstractUMI3DLoadingParameters.ChooseVariant(AssetLibraryDto)"/>
    public override UMI3DLocalAssetFilesDto ChooseVariant(AssetLibraryDto assetLibrary)
    {
        UMI3DLocalAssetFilesDto res = null;
        foreach (var assetDir in assetLibrary.variants)
        {
            if ((res == null) || (assetDir.metrics.resolution > res.metrics.resolution))
            {
                res = assetDir;
            }
        }
        return res;
    }

    /// <see cref="AbstractUMI3DLoadingParameters.ChooseVariant(List{FileDto})"/>
    public override FileDto ChooseVariant(List<FileDto> files)
    {
        FileDto res = null;
        foreach (var file in files)
        {
            if ((res == null) || (!formats.Contains(res.format) && formats.Contains(file.format)))
            {
                res = file;
            }
        }
        return res;
    }

    /// <see cref="AbstractUMI3DLoadingParameters.SelectLoader(string)"/>
    public override IResourcesLoader SelectLoader(string extension)
    {
        foreach (IResourcesLoader loader in ResourcesLoaders)
        {
            if (loader.IsSuitableFor(extension))
                return loader;
            if (loader.IsToBeIgnored(extension))
                return null;
        }
        Debug.LogError("there is no compatible loader for this extention : " + extension);
        return null;
    }

    /// <see cref="AbstractUMI3DLoadingParameters.loadSkybox(ResourceDto)"/>
    public override void LoadSkybox(ResourceDto skybox, SkyboxType type, float skyboxRotatio, float skyboxExposure)
    {
    }

    public override bool SetSkyboxProperties(SkyboxType type, float skyboxRotatio, float skyboxExposure)
    {
        return true;
    }

    /// <see cref="AbstractUMI3DLoadingParameters.UnknownOperationHandler(AbstractOperationDto, Action)"/>
    public override Task UnknownOperationHandler(DtoContainer operation)
    {
        return Task.CompletedTask;
    } 

    public override AbstractUMI3DMaterialLoader SelectMaterialLoader(GlTFMaterialDto gltfMatDto)
    {
        foreach (AbstractUMI3DMaterialLoader loader in MaterialLoaders)
        {
            if (loader.IsSuitableFor(gltfMatDto))
                return loader;
        }
        Debug.LogError("there is no compatible material loader for this material.");
        return null;
    }

    public override Task UnknownOperationHandler(uint operationId, ByteContainer container)
    {
        return Task.CompletedTask;
    }

    public override async Task ReadUMI3DExtension(ReadUMI3DExtensionData data)
    {
        
    }

    public override Task<bool> SetUMI3DProperty(SetUMI3DPropertyData data)
    {
        return Task.FromResult(false);
    }

    public override Task<bool> SetUMI3DProperty(SetUMI3DPropertyContainerData data)
    {
        return Task.FromResult(false);
    }

    public override Task<bool> ReadUMI3DProperty(ReadUMI3DPropertyData data)
    {
        return Task.FromResult(false);
    }

    public Material defaultMat = null;

    public override Material GetDefaultMaterial() => defaultMat;
}
