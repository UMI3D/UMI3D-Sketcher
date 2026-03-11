using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.CustomElement.CustomNode;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.Manipulator
{
    /// <summary>
    /// Manipulator to select several <see cref="GraphNodeElement"/> with a rectangle selection.
    /// </summary>
    public class RectSelectionManipulator : MouseManipulator
    {
        #region Fields

        protected bool active;

        private Vector2 start;

        private readonly RectSelectionElement rectangle;

        private bool unselectOthers = false;

        private readonly IGraphWindow window;

        #endregion

        #region Fields

        public RectSelectionManipulator(IGraphWindow window)
        {
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse, modifiers = EventModifiers.Shift });

            this.active = false;
            this.window = window;

            this.rectangle = new RectSelectionElement();
        }

        protected override void RegisterCallbacksOnTarget()
        {
            this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected virtual void OnMouseDown(MouseDownEvent e)
        {
            if (e.target is TextElement)
                return;

            if (this.active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                this.unselectOthers = e.modifiers != EventModifiers.Shift;

                this.start = (e.mousePosition - this.target.worldBound.position) / this.window.Zoom;
                this.rectangle.style.width = 0;
                this.rectangle.style.height = 0;

                this.target.Add(this.rectangle);
                this.active = true;
                this.target.CaptureMouse();
                e.StopPropagation();
            }
        }

        protected virtual void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture())
                return;

            Vector2 pos = (e.mousePosition - this.target.worldBound.position) / this.window.Zoom;

            var realStart = new Vector2(Math.Min(this.start.x, pos.x), Math.Min(this.start.y, pos.y));
            var realEnd = new Vector2(Math.Max(this.start.x, pos.x), Math.Max(this.start.y, pos.y));
            float width = Mathf.Abs(realEnd.x - realStart.x);
            float height = Mathf.Abs(realEnd.y - realStart.y);

            this.rectangle.transform.position = realStart;
            this.rectangle.style.width = width;
            this.rectangle.style.height = height;

            e.StopPropagation();

        }

        protected virtual void OnMouseUp(MouseUpEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            this.active = false;
            this.target.ReleaseMouse();
            e.StopPropagation();

            SelectNodes();

            this.rectangle.RemoveFromHierarchy();
        }

        private void SelectNodes()
        {
            if (this.unselectOthers)
                this.window.ClearSelection();

            foreach (GraphNodeElement node in this.window.CurrentGraphDisplayed.NodeElements)
            {
                if (node is PinNodeElement pin && pin.Split)
                {
                    bool r = IsNodeInRectangle(pin.Right);
                    bool l = IsNodeInRectangle(pin.Left);

                    if (r && l)
                    {
                        node.Select(false);
                    }
                    else if (r)
                    {
                        pin.SelectOnSide(false, false);
                    }
                    else if (l)
                    {
                        pin.SelectOnSide(true, false);
                    }
                }
                else if (IsNodeInRectangle(node))
                {
                    node.Select(false);
                }
            }
        }

        private bool IsNodeInRectangle(VisualElement elt)
        {
            var l1 = new Vector2(this.rectangle.worldBound.position.x, this.rectangle.worldBound.position.y);
            Vector2 r1 = l1 + new Vector2(this.rectangle.worldBound.width, this.rectangle.worldBound.height);

            var l2 = new Vector2(elt.worldBound.position.x, elt.worldBound.position.y);
            Vector2 r2 = l2 + new Vector2(elt.worldBound.width, elt.worldBound.height);

            // If one rectangle is on left side of other
            if (l1.x >= r2.x || l2.x >= r1.x)
            {
                return false;
            }

            // If one rectangle is above other
            return r1.y > l2.y && r2.y > l1.y;
        }

        #endregion
    }
}

