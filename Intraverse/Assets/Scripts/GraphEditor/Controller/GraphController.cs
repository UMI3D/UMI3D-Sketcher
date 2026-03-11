using Intraverse.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller
{
    public class GraphController : IGraphController
    {
        #region Fields

        /// <summary>
        /// List of all controllers for each <see cref="GraphNode"/> of the graph.
        /// </summary>
        public EntityCollection<INodeController> NodeControllers { get; private set; } = new();

        public EntityCollection<GraphEntity> Entities { get; private set; } = new();

        public Graph Graph { get; private set; }

        public event Action<object> OnContextChanged;

        private object context = null;

        /// <summary>
        /// Context of the graph, use for instance by "this" node.
        /// </summary>
        public object Context
        {
            get => this.context;
            set
            {
                if (value != this.context)
                {
                    this.context = value;
                    this.OnContextChanged?.Invoke(this.context);
                }

                this.Graph.IsInstance = this.context != null;
            }
        }

        /// <summary>
        /// Notifies local variable change (graphId, variableId, new value).
        /// </summary>
        public event Action<ulong, object> OnLocalVariableChanged;

        public event Action OnStart, OnUpdate, OnDelete;

        #endregion

        #region Methods API

        public GraphController()
        {
            this.Graph = new Graph(this.GetType())
            {
                Name = "Graph"
            };
        }

        public GraphController(Graph graph)
        {
            this.Graph = graph;
        }

        /// <summary>
        /// Loads variables, nodes and links, must be called after calling constructor.
        /// </summary>
        public async void Load()
        {
            // 1. Load variables
            foreach (GraphVariable variable in this.Graph.Variables)
            {
                RegisterEntity(variable.Id, variable);
            }

            // 2. Recreate nodes
            List<GraphNode> nodesToLoad = new(this.Graph.Nodes);
            this.Graph.Nodes.Clear();

            string loadErrorMessage = string.Empty;
            Dictionary<ulong, (string anchorName, string nodeName)> impossibleToLoadAnchors = new();

            foreach (GraphNode node in nodesToLoad)
            {
                try
                {
                    node.Type = ConvertOldNodeType(node.Type);

                    if (CreateNodeFromSave(node) is null)
                    {
                        loadErrorMessage += $"Impossible to load node {node.Name}, its class may no longer exist.\n";
                        foreach (GraphAnchor input in node.Inputs)
                            impossibleToLoadAnchors.Add(input.Id, (input.Name, node.Name));
                        foreach (GraphAnchor output in node.Outputs)
                            impossibleToLoadAnchors.Add(output.Id, (output.Name, node.Name));
                    }
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            // 3. Recreates links
            List<GraphLink> linksToLoad = new(this.Graph.Links);
            this.Graph.Links.Clear();

            foreach (GraphLink link in linksToLoad)
            {
                if (impossibleToLoadAnchors.ContainsKey(link.From))
                {
                    loadErrorMessage += $"Link {link.Id} lost because it was impossible to load node {impossibleToLoadAnchors[link.From].nodeName}. From anchor {impossibleToLoadAnchors[link.From].anchorName}.\n";
                }
                else if (impossibleToLoadAnchors.ContainsKey(link.To))
                {
                    loadErrorMessage += $"Link {link.Id} lost because it was impossible to load node {impossibleToLoadAnchors[link.To].nodeName}. From anchor {impossibleToLoadAnchors[link.To].anchorName}.\n";
                }
                else
                {
                    CreateLinkFromSave(link);
                }
            }

            if (!string.IsNullOrEmpty(loadErrorMessage))
            {
                loadErrorMessage = "----------- GRAPH EDITOR " + this.Graph.Name + " LOADING ERRORS ----------- \n" + loadErrorMessage + "-------------------------";
                Debug.LogError(loadErrorMessage);
            }

            await Task.Yield();

            try { this.OnStart?.Invoke(); }
            catch (Exception ex) { Debug.LogException(ex); }
        }

        public void ReplaceGraph(Graph graph)
        {
            foreach (GraphLink link in this.Graph.Links.ToArray())
            {
                DeleteLink(link.Id);
            }

            foreach (GraphNode node in this.Graph.Nodes.ToArray())
            {
                DeleteNode(node.Id);
            }

            foreach (GraphVariable variable in this.Graph.Variables.ToArray())
            {
                this.Entities.Unregister(variable.Id);
                Common.GraphEditor.NotifyViewDeleteEntity(this.Graph.Id, variable.Id);
            }

            this.Graph.Variables.Clear();

            this.Graph.Nodes = graph.Nodes;
            this.Graph.Links = graph.Links;
            this.Graph.Variables = graph.Variables;

            Load();
        }

        public static string ConvertOldNodeType(string nodeType)
        {
            return nodeType switch
            {
                "Intraverse.GraphEditor.Controller.Node.Umi3d.Transform.SetRotationNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"
                    => "Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode.SetRotationNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Umi3d.Transform.SetPositionNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"
                    => "Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode.SetPositionNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Umi3d.Transform.SetScaleNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"
                    => "Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode.SetScaleNode, Intraverse.GraphEditor.Controller.Umi3d, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                "Intraverse.GraphEditor.Controller.Node.Debug.PinNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"
                    => "Intraverse.GraphEditor.Controller.Node.PinNode, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null",
                _ => nodeType,
            };
        }

        /// <summary>
        /// Checks if inputs or outputs are not registered (because of an old save)
        /// </summary>
        public void CheckAfterLoad()
        {
            // If save was made from an old Sketcher, register new inputs/outputs added created

            foreach (INodeController node in this.NodeControllers.GetEntities())
            {
                foreach (GraphAnchor input in node.Inputs)
                {
                    if (input.Id == 0)
                    {
                        input.NodeId = node.Node.Id;
                        input.Id = RegisterEntity(input, true);
                    }
                }

                foreach (GraphAnchor output in node.Outputs)
                {
                    if (output.Id == 0)
                    {
                        output.NodeId = node.Node.Id;
                        output.Id = RegisterEntity(output, true);
                    }
                }
            }
        }

        /// <summary>
        /// Create a new node from a type. <paramref name="nodeType"/> must inherit from <see cref="AbstractNodeController"/>.
        /// </summary>
        /// <param name="nodeType"></param>
        public GraphNode CreateNode(string nodeTypeStr, Vector2 position, GraphNode baseNode = null)
        {
            //1. Create node from type
            INodeController node = null;
            GraphNode nodeModel = null;

            try
            {
                var nodeType = Type.GetType(nodeTypeStr);
                if (nodeType is null)
                {
                    foreach (System.Reflection.Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        nodeType = a.GetType(nodeTypeStr);
                        if (nodeType is not null)
                            break;
                    };
                }

                if (nodeType is null)
                    throw new System.Exception($"Type {nodeTypeStr} was not found in any assemblies of the current domain");

                node = Activator.CreateInstance(nodeType, new object[] { this }) as INodeController;

                string nodeName = NodeLabelAttribute.TryGetLabel(nodeType).FirstOrDefault();

                nodeName = string.IsNullOrEmpty(nodeName) ? nodeTypeStr.Split('.').Last() : nodeName.Split("/").Last();

                nodeModel = node.Node;

                nodeModel.Name = nodeName;
                nodeModel.Position = position;

                if (baseNode is null)
                {
                    nodeModel.Id = RegisterEntity(node.Node);
                }
                else
                {
                    nodeModel.Id = baseNode.Id;
                    node.SetData(baseNode.Data);
                    RegisterEntity(nodeModel.Id, node.Node);
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            if ((node is null) || (nodeModel is null))
            {
                Debug.LogError("Impossible to create a node from type " + nodeTypeStr);
                return null;
            }

            //2. Register to this node

            try
            {
                this.NodeControllers.Register(nodeModel.Id, node);
                this.Graph.Nodes.Add(node.Node);

                if (baseNode is null)
                    node.RegisterAchors(this);
                else
                    node.SetAnchorFromSave(this, baseNode);

                Common.GraphEditor.NotifyViewSetEntity(this.Graph.Id, nodeModel);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            return nodeModel;
        }

        public GraphNode CreateNodeFromSave(GraphNode node) => this.CreateNode(node.Type, node.Position, node);

        /// <summary>
        /// Deletes a <see cref="GraphNode"/> associated to <paramref name="nodeId"/>.
        /// </summary>
        /// <param name="nodeId"></param>
        public (GraphNode[], GraphLink[]) DeleteNode(ulong nodeId)
        {
            INodeController node = this.NodeControllers.GetEntity(nodeId);

            List<GraphLink> deletedLinks = new();

            if (node is null)
            {
                Debug.LogError("Impossible to delete node, no node found with id " + nodeId);
                return (null, null);
            }

            node.OnDelete();

            foreach (GraphAnchor otherAnchor in node.Inputs)
            {
                foreach (GraphLink link in otherAnchor.Links.ToArray())
                {
                    deletedLinks.Add(link);
                    this.DeleteLink(link.Id);
                }

                this.Entities.Unregister(otherAnchor.Id);
                Common.GraphEditor.NotifyViewDeleteEntity(this.Graph.Id, otherAnchor.Id);
            }

            foreach (GraphAnchor otherAnchor in node.Outputs)
            {
                foreach (GraphLink link in otherAnchor.Links.ToArray())
                {
                    deletedLinks.Add(link);
                    this.DeleteLink(link.Id);
                }

                this.Entities.Unregister(otherAnchor.Id);
                Common.GraphEditor.NotifyViewDeleteEntity(this.Graph.Id, otherAnchor.Id);
            }

            this.NodeControllers.Unregister(nodeId);
            this.Entities.Unregister(nodeId);
            this.Graph.Nodes.Remove(node.Node);

            Common.GraphEditor.NotifyViewDeleteEntity(this.Graph.Id, nodeId);

            return (new GraphNode[] { node.Node }, deletedLinks.ToArray());
        }

        /// <summary>
        /// Creates a <see cref="GraphLink"/> between two <see cref="GraphAnchor"/> associated to <paramref name="fromAnchorId"/> and <paramref name="toAnchorId"/>.
        /// </summary>
        /// <param name="fromAnchorId"></param>
        /// <param name="toAnchorId"></param>
        public GraphLink CreateLink(ulong fromAnchorId, ulong toAnchorId, GraphLink baseLink = null)
        {
            GraphAnchor from = this.Entities.GetEntity<GraphAnchor>(fromAnchorId), to = this.Entities.GetEntity<GraphAnchor>(toAnchorId);

            if (from is null || to is null)
            {
                Debug.LogError($"Impossible to create a link between anchors {fromAnchorId} ({(from is null ? "null" : "not null")}) and {toAnchorId} ({(to is null ? "null" : "not null")})");
                return null;
            }

            if (from.AnchorType == AnchorType.ValueIn && to.AnchorType == AnchorType.ValueOut)
                (from, to) = (to, from);
            else if (from.AnchorType == AnchorType.TriggerIn && to.AnchorType == AnchorType.TriggerOut)
                (from, to) = (to, from);

            if (GraphObjectConverter.CanCreateLink(from, to))
            {
                if (!from.MultipleLink)
                {
                    foreach (GraphLink link in from.Links.ToArray())
                    {
                        this.DeleteLink(link.Id);
                    }
                }

                if (!to.MultipleLink)
                {
                    foreach (GraphLink link in to.Links.ToArray())
                    {
                        this.DeleteLink(link.Id);
                    }
                }

                var newLink = new GraphLink();

                if (baseLink is null)
                {
                    newLink.Id = RegisterEntity(newLink);
                }
                else
                {
                    newLink.Id = baseLink.Id;
                    RegisterEntity(newLink.Id, newLink);
                }

                newLink.From = from.Id;
                newLink.To = to.Id;

                from.Links.Add(newLink);
                to.Links.Add(newLink);
                from.Observers.Add(to);

                this.Graph.Links.Add(newLink);
                from.NotifyLinkCreated(newLink);
                to.NotifyLinkCreated(newLink);

                Common.GraphEditor.NotifyViewSetEntity(this.Graph.Id, newLink);

                if (from.AnchorType != AnchorType.TriggerOut)
                {
                    to.OnTrigger?.Invoke(to, from.Value);
                }

                return newLink;
            }
            else
            {
                Debug.LogWarning("Impossible to create a link between anchor " + fromAnchorId + " and " + toAnchorId);

                return null;
            }
        }

        public void CreateLinkFromSave(GraphLink originalLink) => this.CreateLink(originalLink.From, originalLink.To, originalLink);

        /// <summary>
        /// Deletes <see cref="GraphLink"/> associated to <paramref name="linkId"/>.
        /// </summary>
        /// <param name="linkId"></param>
        public GraphLink DeleteLink(ulong linkId)
        {
            GraphLink link = this.Entities.GetEntity<GraphLink>(linkId);

            if (link is null)
            {
                Debug.LogError("Impossible to delete link, no link found with id " + linkId);
            }

            GraphAnchor from = this.Entities.GetEntity<GraphAnchor>(link.From), to = this.Entities.GetEntity<GraphAnchor>(link.To);
            from.Links.Remove(link);
            to.Links.Remove(link);
            from.Observers.Remove(to);

            this.Entities.Unregister(linkId);
            this.Graph.Links.Remove(link);

            from.NotifyLinkDeleted();
            to.NotifyLinkDeleted();

            Common.GraphEditor.NotifyViewDeleteEntity(this.Graph.Id, linkId);

            //Links removed so we need to set to value to its stored data
            if (to.AnchorType is AnchorType.ValueIn or AnchorType.ValueOut)
                to.OnTrigger?.Invoke(to, GraphObjectSerializer.TryDeserialize(to.Type, to.Data));

            return link;
        }

        public void Delete()
        {
            try { this.OnDelete?.Invoke(); }
            catch (Exception ex) { Debug.LogException(ex); }

            foreach (INodeController node in this.NodeControllers.GetEntities())
            {
                node.OnDelete();
            }

            this.NodeControllers = null;
            this.Entities = null;
        }

        public INodeController GetNodeController(ulong id) => this.NodeControllers.GetEntity(id);

        /// <summary>
        /// Sets a node anchor value.
        /// </summary>
        /// <param name="nodeId"></param>
        /// <param name="anchorId"></param>
        /// <param name="value"></param>
        /// <returns>(old value, new value)</returns>
        public (string, string) SetNodeInputValue(ulong nodeId, ulong anchorId, string value)
        {
            GraphAnchor anchor = this.Entities.GetEntity<GraphAnchor>(anchorId);

            if (anchor is null)
            {
                Debug.LogError("No graph anchor found with id " + anchorId);
                return (string.Empty, string.Empty);
            }

            INodeController nodeController = this.NodeControllers.GetEntity(nodeId);

            if (nodeController is null)
            {
                Debug.LogError("No node controller found with id " + nodeId);
                return (string.Empty, string.Empty);
            }

            (string oldValue, string newValue) = (string.Empty, string.Empty);

            if (anchor.Data != value)
            {
                oldValue = anchor.Data;
                newValue = value;

                anchor.Data = value;

                if (anchor.Links.Count == 0)
                {
                    object newValueObj = GraphObjectSerializer.TryDeserialize(anchor.Type, value);
                    anchor.OnTrigger?.Invoke(anchor, newValueObj);
                }
            }

            return (oldValue, newValue);
        }

        /// <summary>
        /// Moves a list of nodes.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="positions"></param>
        public List<(ulong, Vector2, Vector2)> MoveNodes(List<(ulong, Vector2)> positions)
        {
            List<(ulong, Vector2, Vector2)> data = new();

            foreach ((ulong id, Vector2 pos) in positions)
            {
                GraphNode node = this.Entities.GetEntity<GraphNode>(id);

                if (node.Position != pos)
                {
                    Vector2 oldPosition = node.Position;
                    node.Position = pos;
                    data.Add((node.Id, oldPosition, pos));

                    Common.GraphEditor.NotifyViewSetEntity(this.Graph.Id, node);
                }
            }

            return data;
        }

        class MoveNodesWithArgData
        {
            public ulong id;
            public Vector2 pos;
            public Vector2 oldPos;
            public string arg;
        }

        /// <summary>
        /// Moves a list of nodes.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="positions"></param>
        public List<(ulong, Vector2, Vector2, string)> MoveNodesWithArg(List<(ulong, Vector2, string)> positions)
        {
            List<(ulong, Vector2, Vector2, string)> data = new();

            foreach ((ulong id, Vector2 pos, string arg) in positions)
            {
                GraphNode node = this.Entities.GetEntity<GraphNode>(id);
                INodeController controller = this.GetNodeController(id);

                if (arg != null && arg != "" && controller is PinNode pin)
                {
                    List<(ulong, Vector2, Vector2, string)> res = pin.SetPositionWithArg(id, pos, arg);
                    data.AddRange(res);

                    Common.GraphEditor.NotifyViewSetEntity(this.Graph.Id, node);
                }
                else if (node.Position != pos)
                {
                    Vector2 oldPosition = node.Position;
                    node.Position = pos;
                    data.Add((node.Id, oldPosition, pos, arg));

                    Common.GraphEditor.NotifyViewSetEntity(this.Graph.Id, node);
                }
            }

            return data;
        }

        /// <summary>
        /// Registers graph entity with a given id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        public void RegisterEntity(ulong id, GraphEntity entity) => this.Entities.Register(id, entity);

        /// <summary>
        /// Registers graph entity.
        /// Won't register and returns 0 if graph editor module is loading.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public ulong RegisterEntity(GraphEntity entity, bool force = false)
        {
            if (Common.GraphEditor.isLoading && !force)
            {
                /* A entity should not register when loading, only entities which does that are GraphAnchors added automatically by NodeController at loading,
                their id will be set by loading save. Other cases are errors.
                */
                return 0;
            }

            return this.Entities.Register(entity);
        }

        /// <summary>
        /// Unregisters a graph entity.
        /// </summary>
        /// <param name="id"></param>
        public void Unregister(ulong id) => this.Entities.Unregister(id);

        /// <summary>
        /// Change variable runtime value, not its stored data.
        /// </summary>
        /// <param name="isGlobalVariable">True if it's a global variable</param>
        /// <param name="variableId">Variable id</param>
        /// <param name="value">New value</param>
        public void VariableChanged(bool isGlobalVariable, ulong variableId, object value)
        {
            if (isGlobalVariable)
                Common.GraphEditor.controller.GlobalVariableChanged(variableId, value);
            else
                this.OnLocalVariableChanged?.Invoke(variableId, value); // Only change the value for this instance of the graph
        }

        public void OtherGraphVariableChanged(ulong graphId, ulong variableId, object value)
        {
            if (Common.GraphEditor.controller is GraphEditorController controller)
                controller.GetGraphController(graphId)?.OnLocalVariableChanged?.Invoke(variableId, value); // Only change the value for this instance of the graph
        }

        #endregion

        #region Event

        public void RaiseUpdateEvent() => this.OnUpdate?.Invoke();

        #endregion
    }
}