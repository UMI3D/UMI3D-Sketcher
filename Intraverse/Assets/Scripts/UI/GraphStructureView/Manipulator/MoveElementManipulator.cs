using dtm.process.view;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.manipulator
{
    /// <summary>
    /// This class provides a base class for a manipulator which enables users to move a VisualElement
    /// </summary>
    public class MoveElementManipulator : MouseManipulator
    {
        #region Init

        protected Vector2 start;
        protected bool active;

        /// <summary>
        /// Constructor to create the manipulator.
        /// </summary>
        /// <param name="button">Button to use to move the VisualElement</param>
        public MoveElementManipulator(MouseButton button)
        {
            activators.Add(new ManipulatorActivationFilter { button = button });
            active = false;
        }

        #endregion

        #region Registrations

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
            target.UnregisterCallback<MouseUpEvent>(OnMouseUp);

        }

        #endregion

        #region OnMouseDown
        protected virtual void OnMouseDown(MouseDownEvent e)
        {
            if (active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                start = e.localMousePosition;

                active = true;
                target.CaptureMouse();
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
            if (!active || !target.HasMouseCapture())
                return;

            Vector2 diff = (e.localMousePosition - start) * ProcessEditorWindow.Instance.Zoom;

            target.style.top = Mathf.Clamp(target.layout.y + diff.y, -target.layout.height * 2, target.layout.height * 2);
            target.style.left = Mathf.Clamp(target.layout.x + diff.x, -target.layout.width * 2, target.layout.width * 2);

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
            if (!active || !target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            active = false;
            target.ReleaseMouse();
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
