using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class Simple2DViewportRenderer : AbstractViewportRenderer
    {
        private readonly Renderer renderer;
        private readonly Collider collider;
        private Color highlightColor = new Color(1, 0.66f, 0.16f);
        private Color previewColor = new Color(0, 0.78f, 1);

        public Simple2DViewportRenderer(Renderer rend, AssetGraphPanel panel)
        {
            if (rend != null && rend.enabled) //The case when rend == null is used to handle a bug
            {
                renderer = rend;

                //Makes this object clickable
                ClickableObject clickable = renderer.gameObject.AddComponent<ClickableObject>();
                clickable.panel = panel;

                collider = renderer.gameObject.AddComponent<MeshCollider>();

                LayerMask.GetMask();
                renderer.gameObject.layer = SelectionController.DefaultObjectMask;
            }
            else
            {
                Debug.LogError("Renderer null");
            }

            if (Application.isBatchMode)
            {
                try
                {
                    if (renderer != null)
                        renderer.enabled = false;
                }
                catch (Exception e)
                {
                    Debug.LogError("Couldn't disable renderer.\n" + e.StackTrace);
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isIsolated"></param>
        public override void Display(bool value, bool isIsolated = false)
        {
            if (renderer != null && !Application.isBatchMode)
            {
                renderer.enabled = value;

                MakeObjectSelectable(value && !isIsolated);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override Bounds GetBounds()
        {
            return renderer.bounds;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Highlight()
        {
            renderer.material.SetColor("_Color", highlightColor);
            renderer.material.SetFloat("_OutlineWidth", 0.02f);
            renderer.material.SetFloat("_Threshold", 0.4f);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UnHighlight()
        {
            renderer.material.SetFloat("_OutlineWidth", 0.0f);
            renderer.material.SetFloat("_Threshold", 1);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        public override void MakeObjectSelectable(bool value)
        {
            collider.enabled = value;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Preview()
        {
            renderer.material.SetColor("_Color", previewColor);
            renderer.material.SetFloat("_OutlineWidth", 0.02f);
            renderer.material.SetFloat("_Threshold", 0.4f);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UnPreview()
        {
            renderer.material.SetFloat("_OutlineWidth", 0.0f);
            renderer.material.SetFloat("_Threshold", 1);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="material"></param>
        public override void SetMaterialsOverrider(List<MaterialOverrider> material)
        {
            // Nothing 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="material"></param>
        /// <param name="notOverrideHighlight"></param>
        protected override void ApplyMaterial(Renderer r, Material material, bool notOverrideHighlight = false)
        {
            // Nothing 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected override void ApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials)
        {
            // Nothing 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="material"></param>
        /// <param name="notOverrideHighlight"></param>
        protected override void UnApplyMaterial(Renderer r, Material material, bool notOverrideHighlight = false)
        {
            // Nothing 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected override void UnApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials)
        {
            // Nothing 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Clear()
        {
            // Nothing
        }
    }
}
