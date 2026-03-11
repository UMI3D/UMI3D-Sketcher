using DigitalTwinMaker.UI;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class MultiViewportRenderer : AbstractViewportRenderer
    {
        private readonly List<AbstractViewportRenderer> renderers;

        public MultiViewportRenderer(List<Renderer> renderers, AssetGraphPanel panel)
        {
            this.renderers = new List<AbstractViewportRenderer>();

            foreach (Renderer rend in renderers)
            {
                if (rend.enabled)
                {
                    if (rend.materials.Length == 1 && rend.materials[0].shader.name == "Custom/Billboard")
                        this.renderers.Add(new Simple2DViewportRenderer(rend, panel));
                    else
                        this.renderers.Add(new SimpleViewportRenderer(rend, panel));
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override Bounds GetBounds()
        {
            var tempBounds = new Bounds();

            for (int i = 0; i < renderers.Count; i++)
            {
                if (i == 0)
                {
                    tempBounds = renderers[i].GetBounds();
                }
                else
                    tempBounds.Encapsulate(renderers[i].GetBounds());
            }
            return tempBounds;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Highlight()
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.Highlight();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UnHighlight()
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.UnHighlight();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Preview()
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.Preview();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UnPreview()
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.UnPreview();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="material"></param>
        /// <param name="notOverrideHighlight"></param>
        protected override void ApplyMaterial(Renderer r, Material material, bool notOverrideHighlight = false)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected override void ApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="material"></param>
        /// <param name="notOverrideHighlight"></param>
        protected override void UnApplyMaterial(Renderer r, Material material, bool notOverrideHighlight = false)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected override void UnApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isIsolated"></param>
        public override void Display(bool value, bool isIsolated = false)
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.Display(value, isIsolated);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="materials"></param>
        public override void SetMaterialsOverrider(List<MaterialOverrider> materials)
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.SetMaterialsOverrider(materials);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        public override void MakeObjectSelectable(bool value)
        {
            foreach (AbstractViewportRenderer rend in renderers)
                rend.MakeObjectSelectable(value);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Clear()
        {
        }
    }
}