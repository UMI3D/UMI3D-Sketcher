using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI.Manipulators
{
    /// <summary>
    /// When an element is resized, this manipulator modifies its width or height to keep a square shape.
    /// </summary>
    public class ForceSquareShapeManipulator : Manipulator
    {
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<GeometryChangedEvent>(ForceSquareSize);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<GeometryChangedEvent>(ForceSquareSize);
        }

        private void ForceSquareSize(GeometryChangedEvent e)
        {
            if (target.layout.height != target.layout.width)
            {
                if (target.layout.height < target.layout.width)
                    target.style.width = target.layout.height;
                else
                    target.style.height = target.layout.width;
            }
        }
    }
}

