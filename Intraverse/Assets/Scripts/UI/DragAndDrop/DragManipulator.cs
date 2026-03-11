using DigitalTwinMaker.Assets;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Viewport;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.DragAndDrop
{
    /// <summary>
    /// Manipulator for VisualElement which needs to be draggable
    /// </summary>
    public class DragManipulator : MouseManipulator
    {
        private readonly List<DragType> types;

        private bool isActive = false;

        public DragManipulator(params DragType[] types)
        {
            Debug.Assert(types.Length > 0);

            this.types = types.ToList();
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        }

        protected override void RegisterCallbacksOnTarget()
        {
            this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
            this.target.RegisterCallback<MouseLeaveEvent>(OnMouseLeave);

            //If the hierarchy is refreshed during a drag and drop, this element has to release mouse capture
            this.target.RegisterCallback<DetachFromPanelEvent>(e =>
            {
                if (this.target == DragAndDropRuntime.currentObjectDragged)
                {
                    this.target.ReleaseMouse();
                    this.isActive = false;
                }
            });

            if (DragAndDropRuntime.IsReallyDragging)
                UIManager.StartCoroutine(CheckIfUserDataIsDragAndDropped());
        }

        private IEnumerator CheckIfUserDataIsDragAndDropped()
        {
            yield return null; //To let the time to the user data to be set.

            if (DragAndDropRuntime.IsReallyDragging)
            {
                if (this.target.userData != null && DragAndDropRuntime.currentObjectDragged != null && this.target.userData == DragAndDropRuntime.currentObjectDragged)
                {
                    this.isActive = true;
                    this.target.CaptureMouse();
                }
            }
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
            this.target.UnregisterCallback<MouseLeaveEvent>(OnMouseLeave);

        }

        protected void OnMouseDown(MouseDownEvent e)
        {
            if (this.isActive)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                this.isActive = true;

                e.StopPropagation();
            }
        }

        protected void OnMouseLeave(MouseLeaveEvent e)
        {
            if (this.isActive && !this.target.HasMouseCapture())
            {
                this.target.CaptureMouse();
                DragAndDropRuntime.StartDrag(this.target, this.target.userData, this.types);
                DragAndDropRuntime.IsReallyDragging = true;
                Texture2D texture = UIManager.Instance.resizeHorizontalCursorTexture;
                UnityEngine.Cursor.SetCursor(texture,
                    new Vector2(texture.width / 2, texture.height / 2), CursorMode.ForceSoftware);
            }
        }

        protected void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.isActive)
                return;

            if (!DragAndDropRuntime.IsReallyDragging)
            {
                if (e.mouseDelta.magnitude > .5)
                {
                    Texture2D texture = UIManager.Instance.resizeHorizontalCursorTexture;
                    UnityEngine.Cursor.SetCursor(texture,
                        new Vector2(texture.width / 2, texture.height / 2), CursorMode.ForceSoftware);

                    this.target.CaptureMouse();
                    DragAndDropRuntime.StartDrag(this.target, this.target.userData, this.types);
                    DragAndDropRuntime.IsReallyDragging = true;
                }
            }

            if (!this.target.HasMouseCapture())
                return;

            DragAndDropRuntime.UpdateDrag();

            e.StopPropagation();
        }

        protected void OnMouseUp(MouseUpEvent e)
        {
            this.isActive = false;

            if (!this.target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            DragAndDropRuntime.StopDrag();

            UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

            // If this event happens when the user is hovering the viewport, tries to add a component.
            if (this.types.Contains(DragType.AddComponent))
            {
                if (UIManager.Instance.IsMouseHoveringViewportDragAndDrop())
                {
                    Ray ray = UIManager.Instance.cam.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, SelectionController.SelectionMask))
                    {
                        ClickableObject clickable = hit.transform.GetComponent<ClickableObject>();
                        if (clickable != null)
                        {
                            UIManager.Instance.inspectorPanel.AddComponent((this.target.userData as ComponentItem), clickable.panel, false);
                        }
                    }
                }
            }

            this.target.ReleaseMouse();
            e.StopPropagation();
        }
    }
}