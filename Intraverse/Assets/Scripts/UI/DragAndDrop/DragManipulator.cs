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
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.RegisterCallback<MouseUpEvent>(OnMouseUp);
            target.RegisterCallback<MouseLeaveEvent>(OnMouseLeave);

            //If the hierarchy is refreshed during a drag and drop, this element has to release mouse capture
            target.RegisterCallback<DetachFromPanelEvent>(e =>
            {
                if (target == DragAndDropRuntime.currentObjectDragged)
                {
                    target.ReleaseMouse();
                    isActive = false;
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
                if (target.userData != null && DragAndDropRuntime.currentObjectDragged != null && target.userData == DragAndDropRuntime.currentObjectDragged)
                {
                    isActive = true;
                    target.CaptureMouse();
                }
            }
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
            target.UnregisterCallback<MouseLeaveEvent>(OnMouseLeave);

        }

        protected void OnMouseDown(MouseDownEvent e)
        {
            if (isActive)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                isActive = true;

                e.StopPropagation();
            }
        }

        protected void OnMouseLeave(MouseLeaveEvent e)
        {
            if (isActive && !target.HasMouseCapture())
            {
                target.CaptureMouse();
                DragAndDropRuntime.StartDrag(target, target.userData, types);
                DragAndDropRuntime.IsReallyDragging = true;
                Texture2D texture = UIManager.Instance.resizeHorizontalCursorTexture;
                UnityEngine.Cursor.SetCursor(texture,
                    new Vector2(texture.width / 2, texture.height / 2), CursorMode.ForceSoftware);
            }
        }

        protected void OnMouseMove(MouseMoveEvent e)
        {
            if (!isActive)
                return;

            if (!DragAndDropRuntime.IsReallyDragging)
            {
                if (e.mouseDelta.magnitude > .5)
                {
                    Texture2D texture = UIManager.Instance.resizeHorizontalCursorTexture;
                    UnityEngine.Cursor.SetCursor(texture,
                        new Vector2(texture.width / 2, texture.height / 2), CursorMode.ForceSoftware);

                    target.CaptureMouse();
                    DragAndDropRuntime.StartDrag(target, target.userData, types);
                    DragAndDropRuntime.IsReallyDragging = true;
                }
            }

            if (!target.HasMouseCapture())
                return;


            DragAndDropRuntime.UpdateDrag();

            e.StopPropagation();
        }

        protected void OnMouseUp(MouseUpEvent e)
        {
            isActive = false;

            if (!target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            DragAndDropRuntime.StopDrag();

            UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

            // If this event happens when the user is hovering the viewport, tries to add a component.
            if (types.Contains(DragType.AddComponent))
            {
                if (UIManager.Instance.IsMouseHoveringViewportDragAndDrop())
                {
                    Ray ray = UIManager.Instance.cam.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, SelectionController.SelectionMask))
                    {
                        ClickableObject clickable = hit.transform.GetComponent<ClickableObject>();
                        if (clickable != null)
                        {
                            UIManager.Instance.inspectorPanel.AddComponent((target.userData as ComponentItem), clickable.panel, false);
                        }
                    }
                }
            }

            target.ReleaseMouse();
            e.StopPropagation();
        }

    }

}