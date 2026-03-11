using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.CustomElement.CustomNode;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.Manipulator
{
    /// <summary>
    /// Manipulator for <see cref="GraphNodeElement"/> to select and move them.
    /// </summary>
    internal class NodeManipulator : MoveElementManipulator
    {
        #region Fields

        protected GraphElement graph;

        protected GraphNodeElement node;

        /// <summary>
        /// Start positions of all selected nodes.
        /// </summary>
        private Dictionary<GraphNodeElement, Vector2> startPositions = new();

        private HashSet<GraphNodeElement> otherNodesToMove = new();

        #endregion

        #region Methods

        internal NodeManipulator(GraphElement graph, GraphNodeElement node, IGraphWindow window) : base(window, MouseButton.LeftMouse)
        {
            this.graph = graph;
            this.node = node;

            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse, modifiers = EventModifiers.Shift });
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse, modifiers = EventModifiers.Control });
            this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse, modifiers = EventModifiers.Command });
        }

        protected override void RegisterCallbacksOnTarget()
        {
            base.RegisterCallbacksOnTarget();
            this.target.RegisterCallback<MouseDownEvent>(OnOtherMouseDown);
        }

        protected virtual void OnOtherMouseDown(MouseDownEvent e)
        {
            if (e.button != (int)MouseButton.RightMouse)
                return;

            Common.GraphEditor.controller.DeleteNodes(this.graph.Id, this.node.Model.Id);
            e.StopPropagation();
            e.StopImmediatePropagation();
        }

        protected override void OnMouseDownDone(MouseDownEvent e)
        {
            if (e.modifiers is EventModifiers.Command or EventModifiers.Control or EventModifiers.Shift)
            {
                if (!this.node.IsSelected)
                    this.node.Select(false);
                else
                    this.node.UnSelect();
            }
            else
            {
                this.node.Select();
            }

            this.startPositions.Clear();

            this.otherNodesToMove.Clear();

            if (this.node.MoveNodesInside)
            {
                AddNodeInside(this.otherNodesToMove);
            }

            foreach (GraphNodeElement n in this.window.SelectedNodes)
            {
                this.otherNodesToMove.Add(n);
            }

            foreach (GraphNodeElement node in this.otherNodesToMove)
            {
                this.startPositions.Add(node, node.SelectedPosition);
            }
        }

        private void AddNodeInside(HashSet<GraphNodeElement> nodesInside)
        {
            foreach (GraphNodeElement node in this.graph.NodeElements)
            {
                if (node is PinNodeElement pin)
                {
                    bool rightIn = ContainsElementInPosition(this.target, pin.Right);
                    bool leftIn = ContainsElementInPosition(this.target, pin.Left);

                    if (rightIn && leftIn)
                        pin.Select(false);
                    else if (rightIn)
                        pin.SelectOnSide(false, false);
                    else if (leftIn)
                        pin.SelectOnSide(true, false);

                    continue;
                }

                if (node == this.target || this.otherNodesToMove.Contains(node))
                    continue;

                if (!ContainsElementInPosition(this.target, node))
                    continue;

                nodesInside.Add(node);
            }
        }

        private static bool ContainsElementInPosition(VisualElement parent, VisualElement elementToCheck)
        {
            if (parent.worldBound.x > elementToCheck.worldBound.x)
                return false;
            if (parent.worldBound.x + parent.worldBound.width < elementToCheck.worldBound.x + elementToCheck.worldBound.width)
                return false;
            if (parent.worldBound.y > elementToCheck.worldBound.y)
                return false;
            if (parent.worldBound.y + parent.worldBound.height < elementToCheck.worldBound.y + elementToCheck.worldBound.height)
                return false;

            return true;
        }

        protected override void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture())
                return;

            Vector2 diff = e.localMousePosition - this.start;
            float snapX, snapY;

            foreach (GraphNodeElement n in this.otherNodesToMove)
            {
                if (this.window.IsSnapModeEnabled)
                {
                    snapX = ((int)((n.SelectedPosition.x + diff.x) / GraphWindow.SNAP_GRID_INCREMENT)) * GraphWindow.SNAP_GRID_INCREMENT;
                    snapY = ((int)((n.SelectedPosition.y + diff.y) / GraphWindow.SNAP_GRID_INCREMENT)) * GraphWindow.SNAP_GRID_INCREMENT;

                    n.SelectedPosition = new Vector3(snapX, snapY, 0);
                }
                else
                {
                    n.SelectedPosition += new Vector3(diff.x, diff.y, 0);
                }

                n.DrawLinks();
            }

            e.StopPropagation();
        }

        protected override void OnMouseUpDone()
        {
            if (!this.startPositions.ContainsKey(this.node))
            {
                Debug.LogError("Unexpected situation");
                return;
            }

            if ((this.node.SelectedPosition - (Vector3)this.startPositions[this.node]).magnitude > 2)
            {
                var positions = new List<(ulong, Vector2, string)>();

                foreach (GraphNodeElement node in this.otherNodesToMove)
                {
                    if (node is PinNodeElement pinNode && pinNode.Split && (pinNode.LeftSlectedOnly || pinNode.RightSlectedOnly))
                        positions.Add((node.Id, node.SelectedPosition, pinNode.LeftSlectedOnly ? "Left" : "Right"));
                    else
                        positions.Add((node.Id, this.graph.LocalPositionFromCenter(node.SelectedPosition), ""));
                }
#if UNITY_REFERENCES
                Common.GraphEditor.controller.MoveNodesWithArg(this.graph.Id, positions);
#endif
            }
        }

        #endregion
    }
}

