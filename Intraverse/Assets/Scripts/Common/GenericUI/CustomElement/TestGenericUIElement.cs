#if UNITY_REFERENCES
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class TestGenericUIElement : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<TestGenericUIElement, UxmlTraits> { }

        public TestGenericUIElement()
        {
            this.Add(new GenericToggleField() { Label = "Toggle" });
            this.Add(new GenericFloatField() { Label = "Float" });
            this.Add(new GenericTextField() { Label = "String" });
            this.Add(new GenericVector2Field() { Label = "Vector2" });
            this.Add(new GenericVector3Field() { Label = "Vector3" });
            this.Add(new GenericVector4Field() { Label = "Vector4" });
            this.Add(new GenericObjectDropdownField() { Label = "Dropdown" });
            this.Add(new GenericEnumField(UnityEngine.ShadowQuality.All) { Label = "Enum" });
        }
    }
}
#endif