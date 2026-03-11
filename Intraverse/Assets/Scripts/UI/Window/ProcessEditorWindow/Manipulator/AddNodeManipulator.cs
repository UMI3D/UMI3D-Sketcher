using DigitalTwinMaker.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.process.view.manipulator
{
    public class AddNodeManipulator : MouseManipulator
    {
        protected bool active = false;

        private readonly string nodeType;

        private readonly VisualElement dragAndDropCursor;

        protected Vector2 startPosition;

        private readonly VisualElement cursorParent;
        private Vector2 cursorOffset = new Vector2(18, 18);

        public AddNodeManipulator(VisualElement dragAndDropCursor, string nodeType)
        {
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });

            this.nodeType = nodeType;

            this.dragAndDropCursor = dragAndDropCursor;
            dragAndDropCursor.Hide();
            cursorParent = dragAndDropCursor.parent;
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


        private void OnMouseDown(MouseDownEvent evt)
        {
            if (ProcessEditorWindow.Instance.CurrentGraphDisplayed == null)
                return;

            if (active)
            {
                evt.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(evt))
            {
                active = true;
                target.CaptureMouse();
                evt.StopPropagation();
                target.AddToClassList("default-label-button-active");
                dragAndDropCursor.Display();
                startPosition = evt.localMousePosition;
            }
            else
            {
                Debug.Log("NOPE");
            }
        }

        private void OnMouseMove(MouseMoveEvent evt)
        {
            if (active)
            {
                dragAndDropCursor.SetPosition(target.ChangeCoordinatesTo(cursorParent, evt.localMousePosition) - cursorOffset);
            }
        }

        protected virtual void OnMouseUp(MouseUpEvent e)
        {
            if (!active || !target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            active = false;
            target.ReleaseMouse();
            e.StopPropagation();
            target.RemoveFromClassList("default-label-button-active");

            dragAndDropCursor.Hide();

            SpawnNewNode(e);
        }

        protected virtual void SpawnNewNode(MouseUpEvent e)
        {
            bool valid = false;
            Vector2 spawnPosition = Vector2.zero;
            VisualElement window = ProcessEditorWindow.Instance.viewport;
            var goalGraph = ProcessEditorWindow.Instance.CurrentGraphDisplayed as GoalGraphView;
            VisualElement container = goalGraph.Container;

            if (target.ContainsPoint(e.localMousePosition) && Vector2.Distance(startPosition, e.localMousePosition) < 2)
            {
                valid = true;
                spawnPosition = window.ChangeCoordinatesTo(container, new Vector2(window.worldBound.width / 2, window.worldBound.height / 2) - new Vector2(100, 35));
            }
            else
            {
                Vector2 mousePositionWindowLocal = target.ChangeCoordinatesTo(window, e.localMousePosition);

                if (window.ContainsPoint(mousePositionWindowLocal))
                {
                    valid = true;
                    spawnPosition = window.ChangeCoordinatesTo(container, mousePositionWindowLocal);
                }
                else
                {
                    valid = false;
                }
            }

            if (valid)
            {
                CreateNewNode(nodeType, goalGraph, spawnPosition);
            }
        }

        protected virtual void CreateNewNode(string type, GoalGraphView goal, Vector2 spawnPosition)
        {
            SketchAPI.CreateNewNodeProcess(goal.Id, nodeType, spawnPosition);
        }
    }

    public class AddOperationNodeManipulator : AddNodeManipulator
    {

        public AddOperationNodeManipulator(VisualElement dragAndDropCursor) : base(dragAndDropCursor, null)
        {
        }

        protected override void CreateNewNode(string type, GoalGraphView goal, Vector2 spawnPosition)
        {
            SketchAPI.CreateNewOperationNodeProcess(goal.Id, (target.userData as ProcessEditorWindow.OperationData).id, spawnPosition);
        }
    }
}
