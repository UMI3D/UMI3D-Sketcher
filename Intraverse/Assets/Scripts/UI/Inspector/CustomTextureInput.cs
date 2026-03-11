using System;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// This class represents a custom VisualElement which can be used as an input to set 2D or 3D asset.
    /// </summary>
    public class CustomTextureInput : CustomAssetInput
    {
        // UxmlFactory and UxmlTraits allow UIBuilder to use CardElement as a building block
        public new class UxmlFactory : UxmlFactory<CustomTextureInput, UxmlTraits> { }
        public new class UxmlTraits : VisualElement.UxmlTraits { }

        public CustomVector2Field Tilling;
        public CustomVector2Field Offset;

        /// <summary>
        /// Inits the different fields of this custom element.
        /// 
        /// Precondition : the visual element <CustomAssetInput></CustomAssetInput> must contain certain tags and elements.
        /// </summary>
        /// <param name="label"></param>
        /// <param name="checkIfAllowedPredicate">Predicates which will be used to check if an <see cref="IDragForAssetInput"/> is valid for tis input</param>
        /// <param name="placeholder">If different from "", it will be displayed will <see cref="Value"/> is null</param>
        public new void SetUp(string label, Predicate<IDragForAssetInput> checkIfAllowedPredicate, string placeholder = "")
        {
            base.SetUp(label, checkIfAllowedPredicate, placeholder);
            this.Tilling = new CustomVector2Field("Tilling", this.Q<VisualElement>("tilling"));
            this.Tilling.SetDOF(UnityEngine.Vector2.one);
            this.Offset = new CustomVector2Field("Offset", this.Q<VisualElement>("offset"));
            this.Offset.SetDOF(UnityEngine.Vector2.one);
        }
    }
}