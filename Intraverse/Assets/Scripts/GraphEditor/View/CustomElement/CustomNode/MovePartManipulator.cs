using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.CustomNode
{
    internal class MovePartManipulator : MouseManipulator
    {
        private bool canPerform = false;
        private bool isActive = false;

        private Vector2 start, other;

        private Action<bool> onMoved;
        Func<bool> canManipulate;

        private VisualElement graph, node, otherNode;
        private GraphAnchorElement element;

        public MovePartManipulator(VisualElement graph, VisualElement node, VisualElement other, GraphAnchorElement element, Action<bool> onMoved, Func<bool> canManipulate)
        {
            this.graph = graph;
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
            this.node = node;
            this.otherNode = other;
            this.onMoved = onMoved;
            this.element = element;
            this.canManipulate = canManipulate;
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

        private void OnMouseDown(MouseDownEvent e)
        {
            if (this.isActive)
                return;

            if (this.canPerform && CanStartManipulation(e) && (this.canManipulate?.Invoke() ?? true))
            {
                this.target.CaptureMouse();

                e.StopPropagation();

                this.isActive = true;

                Vector2 mousePos = this.graph.WorldToLocal(e.mousePosition);
                this.start = mousePos - (Vector2)this.node.transform.position;
                this.other = this.otherNode.transform.position;
            }
        }

        private void OnMouseMove(MouseMoveEvent e)
        {
            if (this.isActive && this.target.HasMouseCapture())
            {
                e.StopPropagation();

                Vector2 mousePos = this.graph.WorldToLocal(e.mousePosition);
                Vector2 newPos = mousePos - this.start;

                if (Vector2.Distance(newPos, this.other) < 10f)
                    newPos = this.other;

                this.node.transform.position = newPos;
                this.element.DrawLinks();

                this.onMoved?.Invoke(false);
            }
        }

        private void OnMouseUp(MouseUpEvent e)
        {
            if (!this.isActive)
                return;

            this.onMoved?.Invoke(true);

            this.isActive = false;

            this.target.ReleaseMouse();

            e.StopPropagation();
        }

        public void Cancel()
        {
            if (this.isActive)
            {
                this.isActive = false;
                this.target.ReleaseMouse();
            }
        }

        public void SetCanPerform(bool canPerform)
        {
            if (this.canPerform == canPerform)
                return;

            this.canPerform = canPerform;

            if (!this.canPerform)
                Cancel();
        }
    }
}