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
            this.elementToResize = element;
            this.direction = dir;
            this.invertDirection = invertDirection;
            this.constraint = constraint;

            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        }

        protected override void RegisterCallbacksOnTarget()
        {
            this.target.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
            this.target.RegisterCallback<MouseLeaveEvent>(OnMouseLeave);
            this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
            this.target.UnregisterCallback<MouseLeaveEvent>(OnMouseLeave);
            this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);

        }

        protected void OnMouseEnter(MouseEnterEvent e)
        {
            currentDirection = this.direction;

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
            if (!this.isRezisingCurrentlyPerformed)
            {
                UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }

        protected void OnMouseDown(MouseDownEvent e)
        {
            if (CanStartManipulation(e))
            {
                this.start = e.localMousePosition;
                this.isRezisingCurrentlyPerformed = true;

                this.target.CaptureMouse();
                e.StopPropagation();
            }
        }

        protected void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.target.HasMouseCapture())
                return;

            //Resize
            Vector2 diff = e.localMousePosition - this.start;
            diff *= ScreenScaler.WindowScale;

            switch (this.direction)
            {
                case ResizeDirection.Horizontal:
                    if (this.constraint != null)
                    {
                        if (this.invertDirection)
                        {
                            if ((this.constraint.layout.width <= this.constraint.resolvedStyle.minWidth.value + 20) && (diff.x < 0))
                                return;
                        }
                        else
                        {
                            if ((this.constraint.layout.width <= this.constraint.resolvedStyle.minWidth.value + 20) && (diff.x > 0))
                                return;
                        }
                    }

                    float newWidth;
                    if (this.invertDirection)
                    {
                        newWidth = this.elementToResize.worldBound.width - diff.x;
                    }
                    else
                    {
                        newWidth = this.elementToResize.worldBound.width + diff.x;
                    }

                    this.elementToResize.style.width = newWidth;

                    break;
                case ResizeDirection.Vertical:
                    if (this.constraint != null)
                    {
                        if (this.invertDirection)
                        {
                            if ((this.constraint.layout.height <= this.constraint.resolvedStyle.minHeight.value + 20) && (diff.x > 0))
                                return;
                        }
                        else
                        {
                            if ((this.constraint.layout.height <= this.constraint.resolvedStyle.minHeight.value + 20) && (diff.x < 0))
                                return;
                        }
                    }

                    float newHeight;
                    if (this.invertDirection)
                        newHeight = this.elementToResize.layout.height + diff.y;
                    else
                        newHeight = this.elementToResize.layout.height - diff.y;

                    this.elementToResize.style.height = newHeight;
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
            if (!this.target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

            this.isRezisingCurrentlyPerformed = false;

            if (this.direction == ResizeDirection.Horizontal)
                this.target.style.width = 2;
            else
                this.target.style.height = 2;

            CameraMovement.Instance.ResetAjustingView();
            this.target.ReleaseMouse();
            e.StopPropagation();
        }

        #endregion
    }
}
