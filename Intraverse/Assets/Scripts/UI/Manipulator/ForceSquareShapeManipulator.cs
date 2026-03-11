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
            this.target.RegisterCallback<GeometryChangedEvent>(ForceSquareSize);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<GeometryChangedEvent>(ForceSquareSize);
        }

        private void ForceSquareSize(GeometryChangedEvent e)
        {
            if (this.target.layout.height != this.target.layout.width)
            {
                if (this.target.layout.height < this.target.layout.width)
                    this.target.style.width = this.target.layout.height;
                else
                    this.target.style.height = this.target.layout.width;
            }
        }
    }
}

