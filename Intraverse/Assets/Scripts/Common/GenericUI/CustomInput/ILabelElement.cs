#if UNITY_REFERENCES
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public interface ILabelElement
    {
        VisualElement LabelElement { get; }

        string Label { get; set; }
    }
}
#endif