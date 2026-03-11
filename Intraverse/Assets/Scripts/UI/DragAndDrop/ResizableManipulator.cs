using DigitalTwinMaker.UI;
using DigitalTwinMaker.Viewport;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.DragAndDrop
{
    public enum ResizeDirection { Horizontal, Vertical };

    /// <summary>
    /// Manipulator which can be used to make a VisualElement able to resize another VisualElement.
    /// </summary>
    public class ResizableManipulator : MouseManipulator
    {
        #region Fields 

        public static ResizeDirection currentDirection;

        /// <summary>
        /// VisualElement which will be resize
        /// </summary>
        private readonly VisualElement elementToResize;

        /// <summary>
        /// VisualElement which can be use to limit the resize (constraint's min height and min width will be used)
        /// </summary>
        private readonly VisualElement constraint;

        /// <summary>
        /// Resize direction
        /// </summary>
        private readonly ResizeDirection direction;

        /// <summary>
        /// Should the mouse input be inverted ?
        /// </summary>
        private readonly bool invertDirection;

        /// <summary>
        /// True if a user is resizing.
        /// </summary>
        private bool isRezisingCurrentlyPerformed = false;
        private Vector2 start;

        #endregion

        #region Methods

        public ResizableManipulator(VisualElement element, ResizeDirection dir, bool invertDirection = false, VisualElement constraint = null)
        {
            elementToResize = element;
            direction = dir;
            this.invertDirection = invertDirection;
            this.constraint = constraint;

            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
            target.RegisterCallback<MouseLeaveEvent>(OnMouseLeave);
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
            target.UnregisterCallback<MouseLeaveEvent>(OnMouseLeave);
            target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.UnregisterCallback<MouseUpEvent>(OnMouseUp);

        }

        protected void OnMouseEnter(MouseEnterEvent e)
        {
            currentDirection = direction;

            if (currentDirection == ResizeDirection.Horizontal)
            {
                Texture2D texture = UIManager.Instance.resizeHorizontalCursorTexture;
                UnityEngine.Cursor.SetCursor(texture,
                    new Vector2(texture.width / 2, texture.height / 2), CursorMode.ForceSoftware);
            }
            else
            {
                Texture2D texture = UIManager.Instance.resizeVerticalCursorTexture;
                UnityEngine.Cursor.SetCursor(texture,
                        new Vector2(texture.width / 2, texture.height / 2), CursorMode.ForceSoftware);
            }

        }

        protected void OnMouseLeave(MouseLeaveEvent e)
        {
            if (!isRezisingCurrentlyPerformed)
            {
                UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }

        protected void OnMouseDown(MouseDownEvent e)
        {
            if (CanStartManipulation(e))
            {
                start = e.localMousePosition;
                isRezisingCurrentlyPerformed = true;

                target.CaptureMouse();
                e.StopPropagation();
            }
        }

        protected void OnMouseMove(MouseMoveEvent e)
        {
            if (!target.HasMouseCapture())
                return;


            //Resize
            Vector2 diff = e.localMousePosition - start;
            diff *= ScreenScaler.WindowScale;

            switch (direction)
            {
                case ResizeDirection.Horizontal:
                    if (constraint != null)
                    {
                        if (invertDirection)
                        {
                            if ((constraint.layout.width <= constraint.resolvedStyle.minWidth.value + 20) && (diff.x < 0))
                                return;
                        }
                        else
                        {
                            if ((constraint.layout.width <= constraint.resolvedStyle.minWidth.value + 20) && (diff.x > 0))
                                return;
                        }
                    }

                    float newWidth = 0.0f;
                    if (invertDirection)
                    {
                        newWidth = elementToResize.worldBound.width - diff.x;
                    }
                    else
                    {
                        newWidth = elementToResize.worldBound.width + diff.x;
                    }
                    elementToResize.style.width = newWidth;


                    break;
                case ResizeDirection.Vertical:
                    if (constraint != null)
                    {
                        if (invertDirection)
                        {
                            if ((constraint.layout.height <= constraint.resolvedStyle.minHeight.value + 20) && (diff.x > 0))
                                return;
                        }
                        else
                        {
                            if ((constraint.layout.height <= constraint.resolvedStyle.minHeight.value + 20) && (diff.x < 0))
                                return;
                        }
                    }

                    float newHeight = 0;
                    if (invertDirection)
                        newHeight = elementToResize.layout.height + diff.y;
                    else
                        newHeight = elementToResize.layout.height - diff.y;

                    elementToResize.style.height = newHeight;
                    break;
                default:
                    break;
            }
            //Adjust the camera
            /*if (adjustCamera)
            {
                if ((elementToResize.layout.width > elementToResize.resolvedStyle.minWidth.value + 1) && (elementToResize.layout.height > elementToResize.resolvedStyle.minHeight.value + 1))
                {
                    VisualElement viewport = UIManager.Instance.viewport;
                    var centerOfTheViewport = new Vector2(viewport.worldBound.x + viewport.worldBound.width / 2, viewport.worldBound.y + viewport.worldBound.height / 2);
                    centerOfTheViewport /= UIManager.Instance.GetScale();
                    centerOfTheViewport.y = Screen.height - centerOfTheViewport.y;
                    CameraMovement.Instance.AdjustView(centerOfTheViewport);
                }
            }*/

            e.StopPropagation();
        }

        protected void OnMouseUp(MouseUpEvent e)
        {
            if (!target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

            isRezisingCurrentlyPerformed = false;

            if (direction == ResizeDirection.Horizontal)
                target.style.width = 2;
            else
                target.style.height = 2;

            CameraMovement.Instance.ResetAjustingView();
            target.ReleaseMouse();
            e.StopPropagation();
        }

        #endregion
    }
}
