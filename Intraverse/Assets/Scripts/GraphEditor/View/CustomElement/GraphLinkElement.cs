using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// A <see cref="LinkElement"/> which represents a <see cref="GraphLink"/>
    /// </summary>
    public class GraphLinkElement : LinkElement, IGraphEntityView
    {
        #region Fields

        /// <summary>
        /// Associated graph VisualElement.
        /// </summary>
        private GraphElement graph;

        /// <summary>
        /// Associated model.
        /// </summary>
        private GraphLink link;

        /// <summary>
        /// Associated anchors.
        /// </summary>
        public GraphAnchorElement From { get; protected set; }
        public GraphAnchorElement To { get; protected set; }

        /// <inheritdoc/>
        public ulong Id => this.link.Id;

        #endregion

        public GraphLinkElement(GraphElement graph, GraphLink link) : base(20, false)
        {
            this.graph = graph;
            this.focusable = true;

            SetData(link);

            Draw();

            RegisterCallback<MouseDownEvent>(OnMouseDown);
            RegisterCallback<KeyDownEvent>(OnKeyDown);
        }

        /// <inheritdoc/>
        public void Delete()
        {
            UnregisterCallback<MouseDownEvent>(OnMouseDown);
            UnregisterCallback<KeyDownEvent>(OnKeyDown);

            this.To?.RemoveLink(this);
            this.From?.RemoveLink(this);

            this.To = this.From = null;

            RemoveFromHierarchy();
        }

        /// <inheritdoc/>
        public async void SetData(GraphEntity entity)
        {
            if (entity is not GraphLink graphLink)
                return;

            this.link = graphLink;

            this.DisplayStraight = graphLink.IsDisplayedAsLine;

            if (graphLink.To != this.To?.Id)
            {
                this.To?.RemoveLink(this);
                this.To = this.graph.entities.GetEntity(graphLink.To).element as GraphAnchorElement;
                this.To?.AddLink(this);
            }

            if (graphLink.From != this.From?.Id)
            {
                this.From?.RemoveLink(this);
                this.From = this.graph.entities.GetEntity(graphLink.From).element as GraphAnchorElement;
                this.From?.AddLink(this);
            }

            await Task.Yield();

            Draw();
        }

        /// <summary>
        /// Updates link.
        /// </summary>
        public void Draw()
        {
            this.StartPoint = this.graph.WorldToLocal(this.From?.GetWorldAnchorCenter() ?? Vector3.zero);
            this.EndPoint = this.graph.WorldToLocal(this.To?.GetWorldAnchorCenter() ?? Vector3.zero);
        }

        private void OnMouseDown(MouseDownEvent e)
        {
            if (e.button == (int)MouseButton.RightMouse)
            {
                Common.GraphEditor.controller.DeleteLink(this.graph.Id, this.Id);

                e.StopPropagation();
                e.StopImmediatePropagation();
            }
            else if (e.button == (int)MouseButton.LeftMouse)
            {
                if (e.clickCount == 1)
                {
                    WaitBeforeSingleClick(this.graph.WorldPositionToLocalFromCenter(e.mousePosition));
                }
                else if (e.clickCount == 2)
                {
                    this.canPerformeSingleClick = false;
                    GraphLink newLink = new(this.link);
                    newLink.IsDisplayedAsLine = !newLink.IsDisplayedAsLine;
                    Common.GraphEditor.controller.SetLink(this.graph.Id, newLink);

                    e.StopPropagation();
                    e.StopImmediatePropagation();
                }
            }
        }

        private bool canPerformeSingleClick = false;

        private async void WaitBeforeSingleClick(Vector2 mousePosition)
        {
            this.canPerformeSingleClick = true;
            float time = Time.time + 0.25f;

            while (this.canPerformeSingleClick && time > Time.time)
                await Task.Yield();

            if (this.canPerformeSingleClick)
            {
#if UNITY_REFERENCES
                IEnumerable<GraphNode> nodes = Common.GraphEditor.controller.CreateNodes(this.graph.Id, new List<string>() { CustomNode.PinNodeElement.nodeType }, new List<Vector2>() { mousePosition });

                //Relink to pin. This link is deleted when the new links are created. 
                if (nodes is not null && nodes.Count() > 0 && nodes.FirstOrDefault() is GraphNode pin)
                {
                    ulong graphId = this.graph.Id;
                    ulong from = this.link.From;
                    ulong to = this.link.To;
                    await Task.Yield();
                    Common.GraphEditor.controller.CreateLink(graphId, from, pin.Inputs.First().Id);
                    Common.GraphEditor.controller.CreateLink(graphId, pin.Outputs.First().Id, to);
                }
#endif
            }
        }

        private void OnKeyDown(KeyDownEvent e)
        {
            if (e.keyCode == KeyCode.Delete)
                Common.GraphEditor.controller.DeleteLink(this.graph.Id, this.Id);
        }

        /// <inheritdoc/>
        protected override (Color start, Color end) GetColor()
        {
            return (this.From.Color.bckColor, this.To.Color.bckColor);
        }
    }
}

