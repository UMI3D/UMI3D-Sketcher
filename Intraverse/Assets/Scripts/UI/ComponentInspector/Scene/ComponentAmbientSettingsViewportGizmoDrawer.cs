using DigitalTwinMaker.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Gizmo for <see cref="ComponentAmbientSettingsInspector"/>.
    /// </summary>
    public class ComponentAmbientSettingsViewportGizmoDrawer : ComponentViewportGizmoDrawer
    {
        private Color baseSkyColor, baseHorizonColor, baseGroundColor;
        private float intensity;
        private AmbientMode defaultMode;

        public ComponentAmbientSettingsViewportGizmoDrawer()
        {
            baseGroundColor = RenderSettings.ambientGroundColor;
            baseHorizonColor = RenderSettings.ambientEquatorColor;
            baseSkyColor = RenderSettings.ambientSkyColor;
            intensity = RenderSettings.ambientIntensity;
            defaultMode = RenderSettings.ambientMode;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Clear()
        {
            RenderSettings.ambientGroundColor = baseGroundColor;
            RenderSettings.ambientEquatorColor = baseHorizonColor;
            RenderSettings.ambientSkyColor = baseSkyColor;
            RenderSettings.ambientIntensity = intensity;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void DrawSceneGizmo()
        {
        }

        /// <summary>
        /// Applies ambient light.
        /// </summary>
        /// <param name="message"></param>
        public override void UpdateData(AssetGraphPanel panel, AbstractComponentMessage message)
        {
            if (message is InformationAmbientSettingsMessage info)
            {
                RenderSettings.ambientGroundColor = info.groundColor;
                RenderSettings.ambientEquatorColor = info.horizonColor;
                RenderSettings.ambientSkyColor = info.skyColor;
                RenderSettings.ambientIntensity = info.intensity;
                RenderSettings.ambientMode = umi3d.common.AmbientTypeConverter.Convert(info.ambientType);

                if (RenderSettings.skybox.HasProperty("_Exposure"))
                {
                    if (info.ambientType == umi3d.common.AmbientType.Skybox)
                        RenderSettings.skybox.SetFloat("_Exposure", info.intensity);
                    else
                        RenderSettings.skybox.SetFloat("_Exposure", 1);
                };
            }
        }
    }
}