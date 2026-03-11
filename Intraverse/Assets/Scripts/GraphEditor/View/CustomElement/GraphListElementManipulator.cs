using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// A manipulator to enable users to drag and drop graph from inspector to a graph.
    /// </summary>
    public class GraphListElementManipulator : MouseManipulator
    {
        private ulong templateId;
        private readonly DragAndDropCursor dragAndDropCursor;
        private readonly IGraphWindow window;
        private bool isActive = false;
        private bool isInstance = false;

        public GraphListElementManipulator(IGraphWindow window)
        {
            this.activators.Clear();

            this.activators.Add(new ManipulatorActivationFilter() { button = MouseButton.LeftMouse, clickCount = 1 });

            this.window = window;
            this.dragAndDropCursor = window.DragAndDropCursor;
        }

        public void SetGraph(ulong templateId, bool isInstance)
        {
            this.templateId = templateId;
            this.isInstance = isInstance;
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
                if (ev.clickCount == 1)
                {
                    this.isActive = true;
                    this.target.CaptureMouse();
                    this.dragAndDropCursor.Display(true);
                    this.dragAndDropCursor.SetPosition(ev.mousePosition);
                }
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
                if (!this.isInstance && CanCreate(ev.mousePosition))
                    CreateSetNode(ev.mousePosition);

                this.target.ReleaseMouse();
                this.dragAndDropCursor.Display(false);
                this.isActive = false;
            }
        }

        private void CreateSetNode(Vector2 mousePos)
        {
            GraphElement graph = this.window.CurrentGraphDisplayed;

            if (graph is not null && graph.Id != this.templateId)
            {
#if UNITY_REFERENCES
                Common.GraphEditor.controller.CreateSubGraphNode(graph.Id,
                    graph.WorldPositionToLocalFromCenter(mousePos), this.templateId);
#endif
            }
        }

        GraphElement graph;
        bool canBeSetInThisGraph;
        public bool CanCreate(Vector2 position)
        {
            VisualElement viewport = this.window.ViewportElement;
            GraphElement graph = this.window.CurrentGraphDisplayed;

            if (this.graph != graph)
            {
                this.canBeSetInThisGraph = Common.GraphEditor.controller.GetAllSubGraphsAvailableFor(graph.Id).Any(g => g.Id == this.templateId);
                this.graph = graph;
            }

            return viewport.ContainsPoint(viewport.WorldToLocal(position)) && graph is not null && this.canBeSetInThisGraph;
        }
    }
}