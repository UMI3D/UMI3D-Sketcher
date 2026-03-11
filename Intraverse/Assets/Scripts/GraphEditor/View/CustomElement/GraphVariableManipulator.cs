using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// A manipulator to enable users to drag and drop variable from inspector to a graph.
    /// </summary>
    public class GraphVariableManipulator : MouseManipulator
    {
        private readonly (ulong graphId, ulong variableId) variable;
        private readonly bool isSetter;
        private readonly DragAndDropCursor dragAndDropCursor;
        private bool isActive = false;

        public GraphVariableManipulator((ulong graphId, ulong variableId) variable, bool isSetter)
        {
            this.variable = variable;

            this.activators.Clear();
            this.activators.Add(new ManipulatorActivationFilter() { button = MouseButton.LeftMouse, clickCount = 1 });
            this.isSetter = isSetter;

            this.dragAndDropCursor = GraphWindow.Instance.DragAndDropCursor;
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

        private void OnMouseDown(MouseDownEvent ev)
        {
            if (CanStartManipulation(ev) && !this.isActive)
            {
                this.isActive = true;
                this.target.CaptureMouse();
                this.dragAndDropCursor.Display(true);
                this.dragAndDropCursor.SetPosition(ev.mousePosition);
            }
        }

        private void OnMouseMove(MouseMoveEvent ev)
        {
            if (this.target.HasMouseCapture() && this.isActive)
            {
                this.dragAndDropCursor.SetPosition(ev.mousePosition);
                this.dragAndDropCursor.Ok(CanCreate(ev.mousePosition));
            }
        }

        private void OnMouseUp(MouseUpEvent ev)
        {
            if (this.target.HasMouseCapture() && this.isActive)
            {

                if (CanCreate(ev.mousePosition))
                    CreateSetNode(ev.mousePosition);

                this.target.ReleaseMouse();
                this.dragAndDropCursor.Display(false);
                this.isActive = false;
            }
        }

        private void CreateSetNode(Vector2 mousePos)
        {
            GraphElement graph = GraphWindow.Instance.CurrentGraphDisplayed;

            if (graph is not null)
            {
                if (this.isSetter)
                {
                    Common.GraphEditor.controller.CreateSetVariableNode(graph.Id,
                        graph.WorldPositionToLocalFromCenter(mousePos), this.variable);
                }
                else
                {
                    Common.GraphEditor.controller.CreateGetVariableNode(graph.Id,
                        graph.WorldPositionToLocalFromCenter(mousePos), this.variable);
                }
            }
        }

        public bool CanCreate(Vector2 position)
        {
            VisualElement viewport = GraphWindow.Instance.Viewport;
            GraphElement graph = GraphWindow.Instance.CurrentGraphDisplayed;
            return viewport.ContainsPoint(viewport.WorldToLocal(position)) && graph is not null;
        }
    }
}