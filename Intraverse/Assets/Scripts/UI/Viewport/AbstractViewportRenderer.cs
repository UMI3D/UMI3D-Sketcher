using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    /// <summary>
    /// This class if responsible for the renderering of <see cref="UI.AssetGraphPanel"/>.
    /// </summary>
    public abstract class AbstractViewportRenderer
    {
        /// <summary>
        /// Has this renderer a highlight feedback ? Can be adde with <see cref="Highlight"/>;
        /// </summary>
        protected bool isHighlight = false;

        /// <summary>
        /// Has this renderer a hover feedback ? Can be adde with <see cref="Preview"/>;
        /// </summary>
        protected bool isHovered = false;

        public GameObject ObjectPreview { get; set; }

        public abstract Bounds GetBounds();

        /// <summary>
        /// Applies a highlight feedback.
        /// </summary>
        public abstract void Highlight();

        /// <summary>
        /// Removes a hightlight feedback.
        /// </summary>
        public abstract void UnHighlight();

        /// <summary>
        /// Applies a hover feedback.
        /// </summary>
        public abstract void Preview();

        /// <summary>
        /// Removes a hover feedback.
        /// </summary>
        public abstract void UnPreview();

        /// <summary>
        /// Applies a material.
        /// </summary>
        /// <param name="r"></param>
        /// <param name="material"></param>
        /// <param name="notOverrideHighlight"></param>
        protected abstract void ApplyMaterial(Renderer r, Material material, bool notOverrideHighlight = false);

        /// <summary>
        /// Applies multiple materials
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected abstract void ApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials);

        /// <summary>
        /// Unapplies a material.
        /// </summary>
        /// <param name="r"></param>
        /// <param name="material"></param>
        /// <param name="notOverrideHighlight"></param>
        protected abstract void UnApplyMaterial(Renderer r, Material material, bool notOverrideHighlight = false);

        /// <summary>
        /// Unapplies multiple materials.
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected abstract void UnApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials);

        /// <summary>
        /// Displays or hides <see cref="DigitalTwinMaker.UI.AssetGraphPanel"/> according to <paramref name="value"/>.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isIsolated"></param>
        public abstract void Display(bool value, bool isIsolated = false);

        /// <summary>
        /// Applies <see cref="MaterialOverrider"/> to an <see cref="DigitalTwinMaker.UI.AssetGraphPanel"/>.
        /// </summary>
        /// <param name="material"></param>
        public abstract void SetMaterialsOverrider(List<MaterialOverrider> material);

        /// <summary>
        /// Enable or disable the posssibility to selection in the viewport.
        /// </summary>
        /// <param name="value"></param>
        public abstract void MakeObjectSelectable(bool value);

        /// <summary>
        /// Clears the renderer when the <see cref="AssetGraphPanel"/> which has it is deleted.
        /// </summary>
        public virtual void Clear()
        {
            if (ObjectPreview != null)
            {
                GameObject.Destroy(ObjectPreview);
            }
        }

    }
}

