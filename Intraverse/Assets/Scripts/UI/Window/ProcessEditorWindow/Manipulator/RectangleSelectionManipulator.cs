using DigitalTwinMaker.UI;
using dtm.graphview;
using dtm.graphview.visualelement;
using dtm.process.view.nodes;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.process.view.manipulator
{
    public class RectangleSelectionManipulator : MouseManipulator
    {

        protected bool active;
        private Vector2 start;
        private readonly RectangleSelectionElement rectangle;
        private readonly GoalGraphView goalGraph;
        private bool unselectOthers = false;

        public RectangleSelectionManipulator(GoalGraphView goalGraph)
        {
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse, modifiers = EventModifiers.Shift });

            active = false;

            rectangle = new RectangleSelectionElement();

            this.goalGraph = goalGraph;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            target.RegisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
            target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
        }

        protected virtual void OnMouseDown(MouseDownEvent e)
        {
            if (active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                if (e.modifiers != EventModifiers.Shift)
                    unselectOthers = true;
                else
                    unselectOthers = false;

                start = (e.mousePosition - target.worldBound.position) / ProcessEditorWindow.Instance.Zoom;
                rectangle.style.width = 0;
                rectangle.style.height = 0;

                target.Add(rectangle);
                active = true;
                target.CaptureMouse();
                e.StopPropagation();
            }
        }

        protected virtual void OnMouseMove(MouseMoveEvent e)
        {
            if (!active || !target.HasMouseCapture())
                return;

            Vector2 pos = (e.mousePosition - target.worldBound.position) / ProcessEditorWindow.Instance.Zoom;

            var realStart = new Vector2(Math.Min(start.x, pos.x), Math.Min(start.y, pos.y));
            var realEnd = new Vector2(Math.Max(start.x, pos.x), Math.Max(start.y, pos.y));
            float width = Mathf.Abs(realEnd.x - realStart.x);
            float height = Mathf.Abs(realEnd.y - realStart.y);

            rectangle.SetPosition(realStart);
            rectangle.style.width = width;
            rectangle.style.height = height;

            e.StopPropagation();

        }

        protected virtual void OnMouseUp(MouseUpEvent e)
        {
            if (!active || !target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            active = false;
            target.ReleaseMouse();
            e.StopPropagation();

            SelectNodes();

            rectangle.RemoveFromHierarchy();
        }

        private void SelectNodes()
        {
            if (unselectOthers)
                ProcessEditorWindow.Instance.UnselectAll();

            foreach (AbstractProcessNodeView node in goalGraph.GetNodes().ConvertAll(n => n as AbstractProcessNodeView))
            {
                if (IsNodeInRectangle(node))
                    node.Select(false);
            }
        }

        private bool IsNodeInRectangle(AbstractGraphNodeView node)
        {
            var l1 = new Vector2(rectangle.resolvedStyle.left, rectangle.resolvedStyle.top);
            var r1 = new Vector2(rectangle.resolvedStyle.left + rectangle.layout.width, rectangle.resolvedStyle.top + rectangle.layout.height);


            VisualElement elt = node.GetVisualElement();
            var l2 = new Vector2(elt.resolvedStyle.left, elt.resolvedStyle.top);
            var r2 = new Vector2(elt.resolvedStyle.left + elt.layout.width, elt.resolvedStyle.top + elt.layout.height);

            // If one rectangle is on left side of other
            if (l1.x >= r2.x || l2.x >= r1.x)
            {
                return false;
            }

            // If one rectangle is above other
            if (r1.y <= l2.y || r2.y <= l1.y)
            {
                return false;
            }
            return true;
        }
    }

}
