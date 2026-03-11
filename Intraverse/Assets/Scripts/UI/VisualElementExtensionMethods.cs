using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    /// <summary>
    /// This class provides some extension methods usefull for VisualElement.
    /// </summary>
    public static class VisualElementExtensionMethods
    {
        /// <summary>
        /// StretchToParentWidth does not work as intended.
        /// </summary>
        /// <param name="visualElement"></param>
        public static void StretchToParentWidth_Working(this VisualElement visualElement)
        {
            visualElement.style.width = visualElement.parent.layout.width - visualElement.parent.resolvedStyle.paddingLeft - visualElement.parent.resolvedStyle.paddingRight;
        }

        /// <summary>
        /// Adds an element within the header (a Toggle) of a foldout.
        /// </summary>
        /// <param name="foldout"></param>
        /// <param name="element"></param>
        public static void AddToHeader(this Foldout foldout, VisualElement element)
        {
            Toggle defaultToggle = foldout.Q<Toggle>();
            defaultToggle[0].Add(element);
        }

        /// <summary>
        /// Displays the element if it was hidden.
        /// </summary>
        /// <param name="element"></param>
        public static void Display(this VisualElement element)
        {
            if (element is null)
                return;

            element.style.display = DisplayStyle.Flex;
        }

        /// <summary>
        /// Hides the element if it was displayed.
        /// </summary>
        /// <param name="element"></param>
        public static void Hide(this VisualElement element)
        {
            if (element is null)
                return;

            element.style.display = DisplayStyle.None;
        }

        /// <summary>
        /// Sets the position of the element. Intented to work with element with absolute element.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="postion"></param>
        public static void SetPosition(this VisualElement element, Vector2 postion)
        {
            element.SetPosition(postion.x, postion.y);
        }

        /// <summary>
        /// Sets the position of the element. Intented to work with element with absolute element.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public static void SetPosition(this VisualElement element, float x, float y)
        {
            if (element.resolvedStyle.position == Position.Relative)
            {
                Debug.Log("VisualElement.SetPosition is an extension class made to work this absolute position : " + element.name + " (tag name)");
            }

            element.style.top = y;
            element.style.left = x;
        }
    }
}
