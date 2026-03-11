using Intraverse.GraphEditor.View.CustomElement;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.Manipulator
{
    /// <summary>
    /// Manipulator to enable users to create link between to <see cref="GraphAnchor"/>.
    /// </summary>
    public class AnchorManipulator : MouseManipulator
    {
        /// <summary>
        /// List of all anchors
        /// </summary>
        private static readonly Dictionary<ulong, HashSet<GraphAnchorElement>> anchors = new();

        private static readonly ProfilerMarker autoSnapMarker = new("GraphEditor.CreateLink.AutoSnap");

        #region Init

        /// <summary>
        /// Link visual element preview.
        /// </summary>
        private LinkElement linkPreview;

        /// <summary>
        /// Tolerance to aim anchor to linked to.
        /// </summary>
        private readonly float distanceTolerance = 10;

        protected bool active;

        /// <summary>
        /// Associated graph.
        /// </summary>
        private GraphElement graph;

        /// <summary>
        /// Associated anchor
        /// </summary>
        private GraphAnchorElement anchor;

        /// <summary>
        /// Event called when user stop manipulating, before send request to the backend.
        /// </summary>
        public event System.Action OnStopManipulating;

        public bool IsManipulating => this.active;

        private HashSet<GraphAnchorElement> graphAnchors;

        private readonly IGraphWindow window;

        public AnchorManipulator(GraphAnchorElement anchor, MouseButton button, IGraphWindow window)
        {
            this.anchor = anchor;

            this.activators.Add(new ManipulatorActivationFilter { button = button });
            this.active = false;
            this.window = window;
        }

        #endregion

        #region Registrations

        protected override void RegisterCallbacksOnTarget()
        {
            this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);

            if (anchors.ContainsKey(this.anchor.GraphId))
                anchors[this.anchor.GraphId].Add(this.anchor);
            else
                anchors[this.anchor.GraphId] = new HashSet<GraphAnchorElement>() { this.anchor };

            this.graphAnchors = anchors[this.anchor.GraphId];
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
            this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
            this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);

            if (anchors.TryGetValue(this.anchor.GraphId, out HashSet<GraphAnchorElement> items))
            {
                items.Remove(this.anchor);

                if (items.Count == 0)
                    anchors.Remove(this.anchor.GraphId);
            }
        }

        private void Draw(Vector3 worldMousePosition)
        {
            this.graph ??= this.window.CurrentGraphDisplayed;
            if (this.graph is not null)
            {
                this.linkPreview.StartPoint = this.graph.WorldToLocal(this.anchor.GetWorldAnchorCenter());
                this.linkPreview.EndPoint = this.graph.WorldToLocal(worldMousePosition);
            }
            else
            {
                Debug.LogWarning("Unexpected situation");
            }
        }

        #endregion

        #region OnMouseDown

        protected virtual void OnMouseDown(MouseDownEvent e)
        {
            if (this.active)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (CanStartManipulation(e))
            {
                this.active = true;
                this.target.CaptureMouse();
                e.StopPropagation();

                this.linkPreview = new LinkElement(20, true);
                this.linkPreview.style.color = this.anchor.Color.bckColor;
                this.window.CurrentGraphDisplayed.Insert(0, this.linkPreview);

                Draw(e.mousePosition);
            }
        }

        #endregion

        #region OnMouseMove

        protected virtual void OnMouseMove(MouseMoveEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture())
                return;

            e.StopPropagation();

            Vector2 pos = e.mousePosition;

            autoSnapMarker.Begin();

            foreach (GraphAnchorElement a in this.graphAnchors)
            {
                if (a != this.anchor)
                {
                    if (Vector2.Distance(a.GetWorldAnchorCenter(), pos) <= this.distanceTolerance)
                    {
                        pos = a.GetWorldAnchorCenter();
                        break;
                    }
                }
            }

            autoSnapMarker.End();

            Draw(pos);
        }

        #endregion

        #region OnMouseUp

        protected virtual void OnMouseUp(MouseUpEvent e)
        {
            if (!this.active || !this.target.HasMouseCapture() || !CanStopManipulation(e))
                return;

            this.active = false;
            this.target.ReleaseMouse();
            e.StopPropagation();

            this.OnStopManipulating?.Invoke();

            foreach (GraphAnchorElement a in this.graphAnchors)
            {
                if (a != this.anchor)
                {
                    if (Vector3.Distance(a.GetWorldAnchorCenter(), e.mousePosition) <= this.distanceTolerance)
                    {
                        Common.GraphEditor.controller.CreateLink(this.graph.Graph.Id, this.anchor.Id, a.Id);
                        break;
                    }
                }
            }

            this.linkPreview.RemoveFromHierarchy();
        }

        #endregion
    }
}
