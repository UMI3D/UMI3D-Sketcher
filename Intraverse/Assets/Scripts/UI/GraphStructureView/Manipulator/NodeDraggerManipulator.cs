
using DigitalTwinMaker.UI;
using dtm.process.view;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.manipulator
{
    /// <summary>
    /// Manipulator to move an <see cref="AbstractGraphNodeView"/>.
    /// </summary>
    public class NodeDraggerManipulator : MoveElementManipulator
    {
        #region Init

        private readonly AbstractGraphNodeView node;
        private readonly Dictionary<AbstractGraphNodeView, Vector2> startPositions = new Dictionary<AbstractGraphNodeView, Vector2>();

        /// <summary>
        /// Window where node is displayed.
        /// </summary>
        private readonly GraphEditorWindow graphWindow;

        public NodeDraggerManipulator(AbstractGraphNodeView node, MouseButton button, GraphEditorWindow graphWindow) : base(button)
        {
            this.node = node;
            this.graphWindow = graphWindow;

            activators.Add(new ManipulatorActivationFilter { button = button, modifiers = EventModifiers.Shift });
            activators.Add(new ManipulatorActivationFilter { button = button, modifiers = EventModifiers.Control });
            activators.Add(new ManipulatorActivationFilter { button = button, modifiers = EventModifiers.Command });
        }

        #endregion

        #region OnMouseDown
        protected override void OnMouseDownDone(MouseDownEvent e)
        {
            if (SketchAPI.isUMI3DServerLaunched)
                return;

            if (!node.IsSelected)
            {
                if (e.modifiers == EventModifiers.Command || e.modifiers == EventModifiers.Control || e.modifiers == EventModifiers.Shift)
                {
                    if (!node.IsSelected)
                        node.Select(false);
                    else
                        node.Unselect();
                }
                else
                {
                    node.Select();
                }
            }


            target.BringToFront();

            startPositions.Clear();
            foreach (AbstractGraphNodeView n in graphWindow.selectedNodes)
                startPositions.Add(n, n.position);
        }

        #endregion

        #region OnMouseMove

        private readonly float snapX, snapY;
        private readonly float gridIncrement = 20;

        protected override void OnMouseMove(MouseMoveEvent e)
        {
            if (!active || !target.HasMouseCapture() || SketchAPI.isUMI3DServerLaunched)
                return;

            Vector2 diff = e.localMousePosition - start;

            foreach (AbstractGraphNodeView n in graphWindow.selectedNodes)
            {
                if (ProcessEditorWindow.Instance.IsSnapModeEnabled)
                {
                    float snapX = ((int)((n.position.x + diff.x) / gridIncrement)) * gridIncrement;
                    float snapY = ((int)((n.position.y + diff.y) / gridIncrement)) * gridIncrement;
                    n.SetPosition(new Vector2(snapX, snapY));
                }
                else
                    n.SetPosition(n.position + diff);
            }

            e.StopPropagation();

        }

        #endregion

        #region OnMouseUp
        protected override void OnMouseUpDone()
        {
            if (SketchAPI.isUMI3DServerLaunched)
                return;

            if (!startPositions.ContainsKey(node))
            {
                Debug.LogError("Unexpected situation");
                return;
            }

            if ((node.position - startPositions[node]).magnitude > 2)
            {
                var positions = new List<(ulong, Vector2)>();
                foreach (AbstractGraphNodeView n in graphWindow.selectedNodes)
                {
                    positions.Add((n.Id, n.position));
                }
                SketchAPI.SetProcessNodePosition(node.Graph.Id, positions);
            }

        }
        #endregion
    }
}
