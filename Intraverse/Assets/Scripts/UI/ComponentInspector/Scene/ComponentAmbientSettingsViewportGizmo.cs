using DigitalTwinMaker.UI;
using Intraverse.Front.Component;
using UnityEngine;
using UnityEngine.Rendering;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Gizmo for <see cref="ComponentAmbientSettings"/>.
    /// </summary>
    public class ComponentAmbientSettingsViewportGizmo : AbstractComponentGizmo
    {
        private Color baseSkyColor, baseHorizonColor, baseGroundColor;
        private readonly float intensity;
        private readonly AmbientMode defaultMode;

        public ComponentAmbientSettingsViewportGizmo(AssetGraphPanel asset, int componentId)
            : base(asset, componentId)
        {
            this.baseGroundColor = RenderSettings.ambientGroundColor;
            this.baseHorizonColor = RenderSettings.ambientEquatorColor;
            this.baseSkyColor = RenderSettings.ambientSkyColor;
            this.intensity = RenderSettings.ambientIntensity;
            this.defaultMode = RenderSettings.ambientMode;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected internal override void Clear()
        {
            RenderSettings.ambientGroundColor = this.baseGroundColor;
            RenderSettings.ambientEquatorColor = this.baseHorizonColor;
            RenderSettings.ambientSkyColor = this.baseSkyColor;
            RenderSettings.ambientIntensity = this.intensity;
            RenderSettings.ambientMode = this.defaultMode;
        }

        /// <summary>
        /// Applies ambient light.
        /// </summary>
        /// <param name="message"></param>
        protected internal override void OnComponentDataChanged(AbstractComponentMessage message)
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
                }

                ;
            }
        }
    }
}