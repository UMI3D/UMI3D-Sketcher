using Intraverse.Common;
using Intraverse.Common.Logging;
using Intraverse.Common.Serialization;
using Intraverse.EventModule;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Event;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Intraverse.GraphEditor.Controller.Node.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Controller
{
    public class GraphController : IGraphController
    {
        #region Fields

        private object context = null;

        private FunctionCallingManager functionCallingManager;

        /// <summary>
        /// List of all controllers for each <see cref="GraphNode"/> of the graph.
        /// </summary>
        public EntityCollection<INodeController> NodeControllers { get; private set; } = new();

        public EntityCollection<GraphEntity> Entities { get; private set; } = new();

        public Graph Graph { get; private set; }

        public event Action<object> OnContextChanged;

        public INodeBuilder NodeBuilder { get; }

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
        /// Notifies local variable change (variableId, new value).
        /// </summary>
        public event Action<ulong, object> OnLocalVariableChanged;

        public event Action<GraphNode> OnNodeCreated, OnNodeDeleted;

        public event Action<GraphLink> OnLinkCreated, OnLinkDeleted;

        public event Action<GraphNode, GraphAnchor> OnNodeInputSet;

        public event Action<GraphVariable> OnVariableCreated, OnVariableDeleted, OnVariableModified;

        public event Action<GraphFunction> OnFunctionCreated, OnFunctionDeleted, OnFunctionModified;

        public event Action<GraphFunction, IEnumerable<object>> OnFunctionTriggered;

        public event Action OnStart, OnUpdate, OnDelete;

        public IGenericLogger Logger { get; private set; }

        public IInternalGraphEditorController Controller { get; private set; }

        #endregion

        #region Methods API

        public GraphController(string graphType, IInternalGraphEditorController controller, INodeBuilder nodeBuilder, IGenericLogger logger)
        {
            if (string.IsNullOrEmpty(graphType))
            {
                throw new ArgumentException("Graph type must not be null or empty");
            }

            this.Graph = new Graph(graphType)
            {
                Name = "Graph"
            };

            this.NodeBuilder = nodeBuilder;
            this.Logger = logger;
            this.Controller = controller;
            this.functionCallingManager = new(this, InternalOnFunctionTriggered);
        }

        public GraphController(Graph graph, IInternalGraphEditorController controller, INodeBuilder nodeBuilder, IGenericLogger logger)
        {
            this.Graph = graph;
            this.NodeBuilder = nodeBuilder;
            this.Logger = logger;
            this.Controller = controller;
            this.functionCallingManager = new(this, InternalOnFunctionTriggered);
        }

        private void InternalOnFunctionTriggered(GraphFunction function, IEnumerable<object> inputs)
         => this.OnFunctionTriggered?.Invoke(function, inputs);

        /// <summary>
        /// Loads variables, nodes and links, must be called after calling constructor.
        /// </summary>
        public async void Load()
        {
            List<GraphLink> linksToLoad = new(this.Graph.Links);
            List<Action> actionsAfterLoad = new();

            // 1. Load variables and functions
            foreach (GraphVariable variable in this.Graph.Variables)
                RegisterEntity(variable.Id, variable);

            foreach (GraphFunction function in this.Graph.Functions)
                RegisterEntity(function.Id, function);

            // 2. Recreate nodes
            List<GraphNode> nodesToLoad = new(this.Graph.Nodes);
            this.Graph.Nodes.Clear();

            string loadErrorMessage = string.Empty;
            Dictionary<ulong, (string anchorName, string nodeName)> impossibleToLoadAnchors = new();

            foreach (GraphNode node in nodesToLoad)
            {
                try
                {
                    if (!ShouldProcessNodeType(node, this, nodesToLoad, linksToLoad, actionsAfterLoad))
                        continue;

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
                    this.Logger.LogException(e);
                }
            }

            // 3. Recreates links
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

            foreach (Action action in actionsAfterLoad)
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception ex)
                {
                    this.Logger.LogException(ex);
                }
            }

            if (!string.IsNullOrEmpty(loadErrorMessage))
            {
                loadErrorMessage = "----------- GRAPH EDITOR " + this.Graph.Name + " LOADING ERRORS ----------- \n" + loadErrorMessage + "-------------------------";
                this.Logger.LogError(loadErrorMessage);
            }

            await Task.Yield();

            try { this.OnStart?.Invoke(); }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
            }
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
                this.Controller.NotifyViewDeleteEntity(this.Graph.Id, variable.Id);
            }

            foreach (GraphFunction variable in this.Graph.Functions.ToArray())
            {
                this.Entities.Unregister(variable.Id);
                this.Controller.NotifyViewDeleteEntity(this.Graph.Id, variable.Id);
            }

            this.Graph.Variables.Clear();

            this.Graph.Nodes = graph.Nodes;
            this.Graph.Links = graph.Links;
            this.Graph.Variables = graph.Variables;

            GraphEditorController.LocalizeGraph(graph, this.Graph);

            Load();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node">Node to process</param>
        /// <param name="allLinks">All graph links</param>
        /// <param name="actionsAfterLoad">If a node requires processing, certain actions can be defined to be performed at the end of the loading process</param>
        /// <returns></returns>
        public static bool ShouldProcessNodeType(GraphNode node, GraphController controller, List<GraphNode> allNodes, List<GraphLink> allLinks, List<Action> actionsAfterLoad)
        {
            return node.Type switch
            {
                "Intraverse.GraphEditor.Implementation.Controller.Node.Event.ProcessOperationNode, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"
                    => ProcessOperationNodeUpdater.UpdateFromNodeData(node, controller, actionsAfterLoad),
                _ => true,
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
                Type nodeType = GetNodeType(nodeTypeStr);
                node = this.NodeBuilder.InstantiateNode(nodeType, this);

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
                    if (nodeModel.Id != 0)
                        RegisterEntity(nodeModel.Id, node.Node);
                    else
                        baseNode.Id = nodeModel.Id = RegisterEntity(node.Node);
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogException(ex);
            }

            if ((node is null) || (nodeModel is null))
            {
                this.Logger.LogError($"Impossible to create a node from type {nodeTypeStr}.");
                return null;
            }

            //2. Register to this node
            try
            {
                this.NodeControllers.Register(nodeModel.Id, node);
                this.Graph.Nodes.Add(node.Node);

                if (baseNode is null)
                    node.RegisterAnchors(this);
                else
                    node.SetAnchorFromSave(this, baseNode);

                this.Controller.NotifyViewSetEntity(this.Graph.Id, nodeModel);
                OnNodeCreated?.Invoke(nodeModel);
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
            }

            return nodeModel;
        }

        private static Type GetNodeType(string nodeTypeStr)
        {
            var nodeType = Type.GetType(nodeTypeStr);
            if (nodeType is null)
            {
                foreach (System.Reflection.Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    nodeType = a.GetType(nodeTypeStr);
                    if (nodeType is not null)
                        break;
                }
            }

            if (nodeType is null)
                throw new Exception($"Type {nodeTypeStr} was not found in any assemblies of the current domain");

            return nodeType;
        }

        public GraphNode CreateNodeFromSave(GraphNode node) => CreateNode(node.Type, node.Position, node);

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
                this.Logger.LogError($"Impossible to delete node, no node found with id {nodeId}.");
                return (null, null);
            }

            node.OnDelete();

            foreach (GraphAnchor otherAnchor in node.Inputs)
            {
                foreach (GraphLink link in otherAnchor.Links.ToArray())
                {
                    deletedLinks.Add(link);
                    DeleteLink(link.Id);
                }

                this.Entities.Unregister(otherAnchor.Id);
                this.Controller.NotifyViewDeleteEntity(this.Graph.Id, otherAnchor.Id);
            }

            foreach (GraphAnchor otherAnchor in node.Outputs)
            {
                foreach (GraphLink link in otherAnchor.Links.ToArray())
                {
                    deletedLinks.Add(link);
                    DeleteLink(link.Id);
                }

                this.Entities.Unregister(otherAnchor.Id);
                this.Controller.NotifyViewDeleteEntity(this.Graph.Id, otherAnchor.Id);
            }

            this.NodeControllers.Unregister(nodeId);
            this.Entities.Unregister(nodeId);
            this.Graph.Nodes.Remove(node.Node);

            this.Controller.NotifyViewDeleteEntity(this.Graph.Id, nodeId);

            try
            {
                OnNodeDeleted?.Invoke(node.Node);
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
            }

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
                this.Logger.LogError($"Impossible to create a link between anchors {fromAnchorId} ({(from is null ? "null" : "not null")}) and {toAnchorId} ({(to is null ? "null" : "not null")}) in graph {this.Graph.Name}");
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
                        DeleteLink(link.Id);
                    }
                }

                if (!to.MultipleLink)
                {
                    foreach (GraphLink link in to.Links.ToArray())
                    {
                        DeleteLink(link.Id);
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
                    newLink.IsDisplayedAsLine = baseLink.IsDisplayedAsLine;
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

                try
                {
                    this.Controller.NotifyViewSetEntity(this.Graph.Id, newLink);
                    OnLinkCreated?.Invoke(newLink);
                }
                catch (Exception ex)
                {
                    this.Logger.LogException(ex);
                }

                if (from.AnchorType != AnchorType.TriggerOut)
                {
                    to.OnTrigger?.Invoke(to, from.Value);
                }

                return newLink;
            }
            else
            {
                this.Logger.LogWarning($"Impossible to create a link from anchor {from.Name}-{fromAnchorId} ({from.Type})  to {toAnchorId}-{to.Name} ({to.Type})");
                return null;
            }
        }

        public void CreateLinkFromSave(GraphLink originalLink) => CreateLink(originalLink.From, originalLink.To, originalLink);

        /// <summary>
        /// Deletes <see cref="GraphLink"/> associated to <paramref name="linkId"/>.
        /// </summary>
        /// <param name="linkId"></param>
        public GraphLink DeleteLink(ulong linkId)
        {
            GraphLink link = this.Entities.GetEntity<GraphLink>(linkId);

            if (link is null)
            {
                this.Logger.LogError($"Impossible to delete link, no link found with id {linkId}.");
                return null;
            }

            GraphAnchor from = this.Entities.GetEntity<GraphAnchor>(link.From), to = this.Entities.GetEntity<GraphAnchor>(link.To);
            from.Links.Remove(link);
            to.Links.Remove(link);
            from.Observers.Remove(to);

            this.Entities.Unregister(linkId);
            this.Graph.Links.Remove(link);

            from.NotifyLinkDeleted();
            to.NotifyLinkDeleted();

            try
            {
                this.Controller.NotifyViewDeleteEntity(this.Graph.Id, linkId);
                OnLinkDeleted?.Invoke(link);
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
            }

            //Links removed so we need to set to value to its stored data
            if (to.AnchorType is AnchorType.ValueIn or AnchorType.ValueOut)
                to.OnTrigger?.Invoke(to, ObjectSerializer.Deserialize(to.Type, to.Data));

            return link;
        }

        public GraphLink SetLink(GraphLink newLinkData)
        {
            if (newLinkData is null)
            {
                this.Logger.LogError($"Impossible to modify link, new data provided is null");
                return null;
            }

            GraphLink link = this.Entities.GetEntity<GraphLink>(newLinkData.Id);

            if (link is null)
            {
                this.Logger.LogError($"Impossible to modify link, no link found with id {newLinkData.Id}");
                return null;
            }

            link.SetContentFrom(newLinkData);

            this.Controller.NotifyViewSetEntity(this.Graph.Id, link);

            return link;
        }

        public void Delete()
        {
            try { this.OnDelete?.Invoke(); }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogException(ex);
#endif
            }

            ClearFunctionCalling(null);

            foreach (INodeController node in this.NodeControllers.GetEntities())
            {
                try
                {
                    node.OnDelete();
                }
                catch (Exception ex)
                {
#if UNITY_REFERENCES
                    UnityEngine.Debug.LogError($"{nameof(GraphController)}.{nameof(Delete)} :  Error while deleting node {node?.GetType()}");
                    UnityEngine.Debug.LogException(ex);
#endif
                }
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
                this.Logger.LogError($"No graph anchor found with id {anchorId}, node {this.Entities.GetEntity<GraphNode>(nodeId)?.Name}, graph {this.Graph.Name}.");
                return (string.Empty, string.Empty);
            }

            INodeController nodeController = this.NodeControllers.GetEntity(nodeId);

            if (nodeController is null)
            {
                this.Logger.LogError($"No node controller found with id {+nodeId}");
                return (string.Empty, string.Empty);
            }

            (string oldValue, string newValue) = (string.Empty, string.Empty);

            if (anchor.Data != value)
            {
                oldValue = anchor.Data;
                newValue = value;

                if (anchor.Links.Count == 0)
                {
                    object newValueObj = ObjectSerializer.Deserialize(anchor.Type, value);
                    anchor.Trigger(newValueObj);
                    newValue = anchor.SerializedValue;
                }

                anchor.Data = newValue;

                try
                {
                    OnNodeInputSet?.Invoke(nodeController.Node, anchor);
                }
                catch (Exception ex)
                {
#if UNITY_REFERENCES
                    UnityEngine.Debug.LogException(ex);
#endif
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

                if (node == null)
                {
                    this.Logger.LogError($"Impossible to move node : no node found with id {id}");
                    continue;
                }

                if (node.Position != pos)
                {
                    Vector2 oldPosition = node.Position;
                    node.Position = pos;
                    data.Add((node.Id, oldPosition, pos));

                    this.Controller.NotifyViewSetEntity(this.Graph.Id, node);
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
                INodeController controller = GetNodeController(id);

                if (!string.IsNullOrEmpty(arg) && controller is PinNode pin)
                {
                    List<(ulong, Vector2, Vector2, string)> res = pin.SetPositionWithArg(id, pos, arg);
                    data.AddRange(res);

                    this.Controller.NotifyViewSetEntity(this.Graph.Id, node);
                }
                else if (node.Position != pos)
                {
                    Vector2 oldPosition = node.Position;
                    node.Position = pos;
                    data.Add((node.Id, oldPosition, pos, arg));

                    this.Controller.NotifyViewSetEntity(this.Graph.Id, node);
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
            if (this.Controller.IsLoading && !force)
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
                this.Controller.GlobalVariableChanged(variableId, value);
            else
                this.OnLocalVariableChanged?.Invoke(variableId, value); // Only change the value for this instance of the graph
        }

        public void OtherGraphVariableChanged(ulong graphId, ulong variableId, object value)
        {
            (this.Controller.GetGraphController(graphId) as GraphController)?.OnLocalVariableChanged?.Invoke(variableId, value); // Only change the value for this instance of the graph
        }

        public IEnumerable<Graph> GetGraphDependencies()
        {
            HashSet<Graph> dependencies = new();

            foreach (SubGraphNode node in this.NodeControllers.GetEntities().Where(ctrl => ctrl is SubGraphNode))
            {
                if (node.InstanceGraphController == null || !node.InstanceGraphController.Graph.GraphTemplateId.HasValue)
                    continue;

                IGraphController controller = this.Controller.GetGraphController(node.InstanceGraphController.Graph.GraphTemplateId.Value);

                if (controller == null)
                    continue;

                dependencies.Add(controller.Graph);
                foreach (Graph g in controller.GetGraphDependencies())
                    dependencies.Add(g);
            }

            return dependencies;
        }

        public void GetGlobalVariablesAndEventsDependency(HashSet<GraphVariable> globalVariables, HashSet<IntraverseEvent> events)
        {
            foreach (INodeController node in this.NodeControllers.GetEntities())
            {
                if (node is SubGraphNode subGraph && subGraph.InstanceGraphController != null)
                {
                    subGraph.InstanceGraphController.GetGlobalVariablesAndEventsDependency(globalVariables, events);
                }

                switch (node)
                {
                    case GetVariableNode:

                        if (node.Inputs[0].Value is (ulong graphId1, ulong variableId1) && graphId1 == 0)
                        {
                            globalVariables.Add(this.Controller.GetVariable(0, variableId1));
                        }

                        break;
                    case SetVariableNode:

                        if (node.Inputs[1].Value is (ulong graphId2, ulong variableId2) && graphId2 == 0)
                        {
                            globalVariables.Add(this.Controller.GetVariable(0, variableId2));
                        }

                        break;
                    case SendEventNode:

                        if (node.Inputs[1].Value is IntraverseEvent sendEvent && sendEvent.Id >= IntraverseEventManager.RESERVED_EVENT_ID)
                        {
                            events.Add(sendEvent);
                        }

                        break;
                    case ReceivedEventNode:

                        if (node.Inputs[0].Value is IntraverseEvent receivedEvent && receivedEvent.Id >= IntraverseEventManager.RESERVED_EVENT_ID)
                        {
                            events.Add(receivedEvent);
                        }

                        break;
                }
            }
        }

        #endregion

        #region Event

        public void NotifyUpdateEvent() => this.OnUpdate?.Invoke();

        public void NotifyVariableCreated(GraphVariable variable) => this.OnVariableCreated?.Invoke(variable);

        public void NotifyVariableDeleted(GraphVariable variable) => this.OnVariableDeleted?.Invoke(variable);

        public void NotifyVariableModified(GraphVariable variable) => this.OnVariableModified?.Invoke(variable);

        public void NotifyFunctionCreated(GraphFunction function) => this.OnFunctionCreated?.Invoke(function);

        public void NotifyFunctionDeleted(GraphFunction function) => this.OnFunctionDeleted?.Invoke(function);

        public void NotifyFunctionModified(GraphFunction function) => this.OnFunctionModified?.Invoke(function);

        public Task<FunctionCallingManager.FunctionCallOutputs> TriggerFunction(ulong functionId, IEnumerable<object> inputs)
         => this.functionCallingManager.TriggerFunction(functionId, inputs);

        public void NotifyLocalFunctionEnd(ulong functionId, IEnumerable<object> outputs)
            => this.functionCallingManager.NotifyLocalFunctionEnd(functionId, outputs);

        public void ClearFunctionCalling(ulong? functionId)
            => this.functionCallingManager.ClearFunctionCalling(functionId);

        #endregion
    }
}