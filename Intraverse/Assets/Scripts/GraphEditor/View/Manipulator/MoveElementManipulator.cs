using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.Manipulator
{
    /// <summary>
    /// This class provides a base class for a manipulator which enables users to move a VisualElement
    /// </summary>
    public class MoveElementManipulator : MouseManipulator
    {
        #region Init

        protected Vector2 start;

        protected bool active;

        protected readonly IGraphWindow window;

        /// <summary>
        /// Constructor to create the manipulator.
        /// </summary>
        /// <param name="button">Button to use to move the VisualElement</param>
        public MoveElementManipulator(IGraphWindow window, MouseButton button)
        {
            this.activators.Add(new ManipulatorActivationFilter { button = button });
            this.active = false;
            this.window = window;
        }

        #endregion

        #region Registrations

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void RegisterCallbacksOnTarget()
        {
            this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
        }

        #endregion

        #region OnMouseDown
        protected virtual void OnMouseDown(MouseDownEvent e)
        {
            if (e.target is TextElement and not Label)
                return;

            if (this.active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                this.start = e.localMousePosition;

                this.active = true;
                this.target.CaptureMouse();
                e.StopPropagation();

                OnMouseDownDone(e);
            }
        }

        /// <summary>
        /// Overrides it to performs action when a valid OnMouseDone is done by a user.
        /// </summary>
        protected virtual void OnMouseDownDone(MouseDownEvent e)
        {

        }

        #endregion

        #region OnMouseMove

        /// <summary>
        /// Makes the VisualElement follow user's mouse position.
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture())
                return;

            Vector2 diff = (e.localMousePosition - this.start) * this.window.Zoom;

            this.target.style.top = Mathf.Clamp(this.target.layout.y + diff.y, -this.target.layout.height * 2, this.target.layout.height * 2);
            this.target.style.left = Mathf.Clamp(this.target.layout.x + diff.x, -this.target.layout.width * 2, this.target.layout.width * 2);

            e.StopPropagation();

        }

        #endregion

        #region OnMouseUp

        /// <summary>
        /// Releases the VisualElement currently dragged.
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnMouseUp(MouseUpEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            this.active = false;
            this.target.ReleaseMouse();
            e.StopPropagation();
            OnMouseUpDone();
        }

        /// <summary>
        /// Overrides it to performs action when a valid OnMouseUp is done by a user.
        /// </summary>
        protected virtual void OnMouseUpDone()
        {
        }

        #endregion
    }
}
