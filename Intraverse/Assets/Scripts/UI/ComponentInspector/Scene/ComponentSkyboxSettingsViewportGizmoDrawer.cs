using DigitalTwinMaker.UI;
using Intraverse.Front.Component;
using System;
using System.Collections;

using umi3d.cdk;
using umi3d.common;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Networking;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Gizmo for <see cref="ComponentSkyboxSettingsInspector"/>.
    /// </summary>
    public class ComponentSkyboxSettingsViewportGizmoDrawer : AbstractComponentGizmo
    {
        #region Fields

        /// <summary>
        /// Skybox material.
        /// </summary>
        private Material baseSkyboxMaterial, cubemapMat, equirectangularMat;

        private string urlSkybox = string.Empty;

        private SkyboxType currentType;

        private Color baseColor;

        #endregion

        #region Methods

        public ComponentSkyboxSettingsViewportGizmoDrawer(AssetGraphPanel panel, int componentId)
            : base(panel, componentId)
        {
            this.baseSkyboxMaterial = new Material(RenderSettings.skybox);
            var param = (UMI3DEnvironmentLoader.AbstractParameters as LoaderParameters);
            this.cubemapMat = new Material(param.skyboxCubeMapMaterial);
            this.equirectangularMat = new Material(param.skyboxEquirectangularMaterial);

            this.baseColor = UIManager.Instance.cam.backgroundColor;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected internal override void Clear()
        {
            RenderSettings.skybox = this.baseSkyboxMaterial;

            UIManager.Instance.cam.clearFlags = CameraClearFlags.SolidColor;
            UIManager.Instance.cam.backgroundColor = this.baseColor;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        protected internal override void OnComponentDataChanged(AbstractComponentMessage message)
        {
            if (message is InformationComponentSkyboxSettings info)
            {
                UIManager.StartCoroutine(LoadSkybox(info.textureUrl, info.skyboxType));

                SetSkyboxProperties(info.rotation);
            }
        }

        /// <summary>
        /// Loads skybox texture
        /// </summary>
        /// <param name="url"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private IEnumerator LoadSkybox(string url, SkyboxType type)
        {
            if (string.IsNullOrEmpty(url))
            {
                this.urlSkybox = string.Empty;
                Clear();
            }
            else if (url != this.urlSkybox || this.currentType != type)
            {
                using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
                {
                    yield return www.SendWebRequest();

                    if (www.result != UnityWebRequest.Result.Success)
                    {
                        SketchAPI.Log("Impossible to load skybox " + www.error, LOG_SEVERITY.High);
                    }
                    else
                    {
                        Texture2D skyboxTexture = ((DownloadHandlerTexture)www.downloadHandler).texture;

                        if (skyboxTexture == null)
                        {
                            SketchAPI.Log("Impossible to load skybox " + url, LOG_SEVERITY.Medium);
                            yield break;
                        }

                        this.urlSkybox = url;
                        this.currentType = type;

                        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;

                        switch (type)
                        {
                            case SkyboxType.Equirectangular:

                                if (skyboxTexture.mipmapCount > 1)
                                {
                                    Texture2D result = new(skyboxTexture.width, skyboxTexture.height, skyboxTexture.format, false);
                                    Graphics.CopyTexture(skyboxTexture, 0, 0, result, 0, 0);
                                    result.Apply();

                                    skyboxTexture = result;
                                }

                                this.equirectangularMat.SetTexture("_Tex", skyboxTexture);
                                RenderSettings.skybox = this.equirectangularMat;
                                break;
                            case SkyboxType.Cubemap:
                                try
                                {
                                    Cubemap cube;
                                    Color[] imageColors;

                                    //prerequises: 
                                    // 1) image is in format
                                    //     +y
                                    //  -x +z +x -z
                                    //     -Y
                                    // 2) faces are cubes

                                    int size = skyboxTexture.width / 4;
                                    cube = new Cubemap(size, TextureFormat.RGB24, false);

                                    //Need to invert y ? Oo
                                    NativeArray<Color32> original = skyboxTexture.GetPixelData<Color32>(0);
                                    NativeArray<Color32> inverted = new(original.Length, Allocator.TempJob);

                                    try
                                    {
                                        int width = skyboxTexture.width;
                                        int height = skyboxTexture.height;

                                        // Compute shader may be faster ?
                                        InvertTextureJob job = new() { width = width, height = height, original = original, result = inverted };
                                        job.Schedule().Complete();

                                        skyboxTexture.SetPixelData(inverted, 0);
                                        skyboxTexture.Apply();
                                    }
                                    catch (Exception e)
                                    {
                                        Debug.LogException(e);
                                    }

                                    original.Dispose();
                                    inverted.Dispose();

                                    imageColors = skyboxTexture.GetPixels(size, 0, size, size);
                                    cube.SetPixels(imageColors, CubemapFace.PositiveY);

                                    imageColors = skyboxTexture.GetPixels(0, size, size, size);
                                    cube.SetPixels(imageColors, CubemapFace.NegativeX);

                                    imageColors = skyboxTexture.GetPixels(size, size, size, size);
                                    cube.SetPixels(imageColors, CubemapFace.PositiveZ);

                                    imageColors = skyboxTexture.GetPixels(size * 2, size, size, size);
                                    cube.SetPixels(imageColors, CubemapFace.PositiveX);

                                    imageColors = skyboxTexture.GetPixels(size * 3, size, size, size);
                                    cube.SetPixels(imageColors, CubemapFace.NegativeZ);

                                    imageColors = skyboxTexture.GetPixels(size, size * 2, size, size);
                                    cube.SetPixels(imageColors, CubemapFace.NegativeY);

                                    cube.Apply();
                                    this.cubemapMat.SetTexture("_Tex", cube);
                                    RenderSettings.skybox = this.cubemapMat;
                                }
                                catch (Exception e)
                                {
                                    Debug.LogException(e);
                                    Clear();
                                    SketchAPI.Log("Impossible to create skybox from " + url, LOG_SEVERITY.High);
                                }

                                break;
                            default:
                                break;
                        }

                        UIManager.Instance.cam.backgroundColor = this.baseColor;
                        UIManager.Instance.cam.clearFlags = CameraClearFlags.Skybox;
                    }
                }
            }
        }

        /// <summary>
        /// Set skybox properties
        /// </summary>
        /// <param name="skyboxRotation"></param>
        /// <param name="skyboxExposure"></param>
        public void SetSkyboxProperties(float skyboxRotation)
        {
            if (this.equirectangularMat.HasProperty("_Rotation"))
            {
                this.equirectangularMat.SetFloat("_Rotation", skyboxRotation);
            }

            if (this.equirectangularMat.HasProperty("_Exposure"))
            {
                if (RenderSettings.ambientMode == UnityEngine.Rendering.AmbientMode.Skybox)
                    this.equirectangularMat.SetFloat("_Exposure", RenderSettings.ambientIntensity);
                else
                    this.equirectangularMat.SetFloat("_Exposure", 1);
            }
        }

        #endregion
    }
}