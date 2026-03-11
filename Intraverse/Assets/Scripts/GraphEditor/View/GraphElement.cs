using Intraverse.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class GraphElement : GridElement, IGraphEntityView
    {
        #region Fields

        /// <summary>
        /// List of all graph entities (node, anchor, link) associated to their <see cref="VisualElement"/>.
        /// </summary>
        internal EntityCollection<(GraphEntity entity, VisualElement element)> entities = new();

        /// <summary>
        /// Graph model associated to the view.
        /// </summary>
        public Graph Graph { get; private set; }

        internal Vector2 GraphSize { get; private set; }

        /// <summary>
        /// Direct list of all <see cref="GraphNodeElement"/> of the graph.
        /// </summary>
        internal IEnumerable<GraphNodeElement> NodeElements => this.entities.GetEntities().Where(e => e.element is GraphNodeElement).Select(e => e.element as GraphNodeElement).ToList();

        /// <summary>
        /// Getter to <see cref="Graph"/> id.
        /// </summary>
        public ulong Id => this.Graph.Id;

        public string Name => this.Graph.Name;

        private readonly GraphWindowInspector inspector;

        private readonly IGraphWindow window;

        #endregion

        #region Methods

        public GraphElement(Graph graph, GraphWindowInspector inspector, IGraphWindow window)
            : base(50, 5, Color.blue, Color.red)
        {
            this.Graph = graph;
            this.inspector = inspector;
            this.window = window;

            InitUI(new Vector2(100000, 100000));

            foreach (GraphNode entity in graph.Nodes)
                SetEntity(entity);

            foreach (GraphLink entity in graph.Links)
                SetEntity(entity);

            RefreshLinkDraw();
        }

        private async void RefreshLinkDraw()
        {
            await Task.Yield();
            await Task.Yield();

            foreach ((_, VisualElement elt) in this.entities.GetEntities())
            {
                (elt as GraphLinkElement)?.Draw();
            }
        }

        /// <summary>
        /// Creates the UI of the graph.
        /// <pare
        /// <param name="graphSize">Size of <see cref="Container"/></param>
        private void InitUI(Vector2 graphSize)
        {
            this.style.width = graphSize.x;
            this.style.height = graphSize.y;
            this.style.position = Position.Absolute;
            this.usageHints = UsageHints.GroupTransform;

            this.AddManipulator(new MoveElementManipulator(this.window, MouseButton.MiddleMouse));
            this.AddManipulator(new RectSelectionManipulator(this.window));

            RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.button == (int)MouseButton.LeftMouse)
                {
                    this.window.ClearSelection();
                    e.StopPropagation();
                }
            });
            this.GraphSize = graphSize;
        }

        internal void SetEntity(GraphEntity entity)
        {
            (GraphEntity localEntity, VisualElement element) = this.entities.GetEntity(entity.Id);

            if (localEntity is null)
            {
                VisualElement created = null;

                switch (entity)
                {
                    case GraphNode graphNode:

                        GraphNodeElement nodeElement;

                        Type customType = FindCustomNodeElementType(graphNode);

                        if (customType is not null)
                        {
                            try
                            {
                                nodeElement = Activator.CreateInstance(customType, new object[] { this, graphNode, this.window }) as GraphNodeElement;
                            }
                            catch (Exception ex)
                            {
                                Debug.LogException(ex);
                                return;
                            }
                        }
                        else
                        {
                            nodeElement = new(this, graphNode, this.window);
                        }

                        Add(nodeElement);
                        created = nodeElement;
                        break;
                    case GraphLink graphLink:
                        GraphLinkElement link = new(this, graphLink);

                        created = link;
                        Insert(0, link);
                        break;
                    case GraphVariable:
                    case GraphFunction:
                        this.inspector.SetGraphEntity(this.Graph.Id, entity);
                        break;
                    default:
                        break;
                }

                if (created is not null)
                    RegisterEntity(entity, created);
            }
            else
            {
                if (entity is GraphVariable || entity is GraphFunction)
                {
                    this.inspector.SetGraphEntity(this.Graph.Id, entity);
                    return;
                }

                if (element is IGraphEntityView view)
                {
                    view.SetData(entity);
                }
                else
                {
                    Debug.LogError("TODO");
                }
            }
        }

        /// <summary>
        /// Checks if a custom <see cref="VisualElement"/> exists for <paramref name="node"/>.
        /// </summary>
        /// <returns></returns>
        private Type FindCustomNodeElementType(GraphNode node)
        {
            if (node is null || string.IsNullOrEmpty(node.CustomViewType))
                return null;

            var type = Type.GetType(node.CustomViewType);

            return type is not null && type.IsSubclassOf(typeof(GraphNodeElement)) ? type : null;
        }

        internal void DeleteEntity(ulong entityId)
        {
            (GraphEntity localEntity, VisualElement element) = this.entities.GetEntity(entityId);

            if (localEntity is not null)
            {
                if (element is IGraphEntityView view)
                {
                    view.Delete();

                    UnregisterEntity(entityId);
                }
                else
                {
                    element?.RemoveFromHierarchy();
                    Debug.LogError("TODO");
                }
            }
            else if (this.inspector.DeleteGraphEntity(entityId))
            {

            }
            else
            {
                Debug.LogError("Impossible to delete entity, no entity found with id " + entityId);
            }
        }

        /// <summary>
        /// Displays a flow feedback showing a value is being passed by the anchor.
        /// </summary>
        internal void DisplayFlow(ulong anchorId)
        {
            if (this.entities.GetEntity(anchorId).element is GraphAnchorElement anchor)
            {
                anchor.DisplayFlow();
            }
        }

        /// <summary>
        /// Transforms a world position to a local position, but given from the center of the graph.
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public Vector2 WorldPositionToLocalFromCenter(Vector2 position) => LocalPositionFromCenter(this.WorldToLocal(position));

        /// <summary>
        /// Transforms a local position to a local position from the center of this element.
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public Vector2 LocalPositionFromCenter(Vector2 position) => position - (this.GraphSize / 2f);

        /// <summary>
        /// Transforms a local position given from the center of this element to a local position.
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public Vector2 LocalPositionFromCenterToLocal(Vector2 position) => position + (this.GraphSize / 2f);

        internal void RegisterEntity(GraphEntity entity, VisualElement associatedElement) => this.entities.Register(entity.Id, (entity, associatedElement));

        internal void UnregisterEntity(ulong id) => this.entities.Unregister(id);

        /// <summary>
        /// Returns <see cref="GraphNodeElement"/> associated to <paramref name="id"/>.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public GraphNodeElement GetNode(ulong id) => this.entities.GetEntity(id).element as GraphNodeElement;

        #endregion

        #region IGraphEntityView

        /// <inheritdoc/>
        public void SetData(GraphEntity entity)
        {
        }

        /// <inheritdoc/>
        public void Delete()
        {
            foreach ((GraphEntity entity, VisualElement element) in this.entities.GetEntities().OrderBy(entry => entry.entity is not GraphLink))
            {
                (element as IGraphEntityView)?.Delete();
                this.entities.Unregister(entity.Id);
            }

            this.entities = null;

            RemoveFromHierarchy();
        }

        #endregion
    }
}
