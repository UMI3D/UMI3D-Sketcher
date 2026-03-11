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

        #endregion

        #region Methods

        internal NodeManipulator(GraphElement graph, GraphNodeElement node) : base(MouseButton.LeftMouse)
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
            if (e.clickCount == 1 && e.button == 1)
            {
                Common.GraphEditor.controller.DeleteNodes(this.graph.Id, this.node.Model.Id);
                e.StopPropagation();
                e.StopImmediatePropagation();
            };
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

            this.target.BringToFront();

            this.startPositions.Clear();

            foreach (GraphNodeElement n in GraphWindow.Instance.SelectedNodes)
                this.startPositions.Add(n, n.SelectedPosition);
        }

        protected override void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture())
                return;

            Vector2 diff = e.localMousePosition - this.start;
            float snapX, snapY;

            foreach (GraphNodeElement n in GraphWindow.Instance.SelectedNodes)
            {
                if (GraphWindow.Instance.IsSnapModeEnabled)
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

                foreach (GraphNodeElement node in GraphWindow.Instance.SelectedNodes)
                {
                    if (node is PinNodeElement pinNode && pinNode.Split && (pinNode.LeftSlectedOnly || pinNode.RightSlectedOnly))
                        positions.Add((node.Id, node.SelectedPosition, pinNode.LeftSlectedOnly ? "Left" : "Right"));
                    else
                        positions.Add((node.Id, this.graph.LocalPositionFromCenter(node.SelectedPosition), ""));
                }

                Common.GraphEditor.controller.MoveNodesWithArg(this.graph.Id, positions);
            }
        }

        #endregion
    }
}

