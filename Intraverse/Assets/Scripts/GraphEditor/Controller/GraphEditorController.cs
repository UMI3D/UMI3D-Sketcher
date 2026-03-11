using Intraverse.Common;
using Intraverse.Common.Logging;
using Intraverse.Common.Serialization;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Converter;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node.Event;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Intraverse.GraphEditor.Controller.Node.Function;
using Intraverse.Common.Services;

#if !UNITY_EDITOR
using System.Reflection;
#endif

#if UNITY_REFERENCES
using Unity.Profiling;
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif
using Intraverse.GraphEditor.Common.Interface;

namespace Intraverse.GraphEditor.Controller
{
    public class GraphEditorController : IInternalGraphEditorController, INodeBuilder, IDisposable
    {
#if UNITY_REFERENCES
        /// <summary>
        /// Profiler marker to monitor saving time.
        /// </summary>
        private static readonly ProfilerMarker saveEditorMarker = new("GraphEditor.SaveEditor");

        /// <summary>
        /// Profiler marker to monitor loading time.
        /// </summary>
        private static readonly ProfilerMarker loadEditorMarker = new("GraphEditor.LoadEditor");

        /// <summary>
        /// Profiler marker to monitor reset time.
        /// </summary>
        private static readonly ProfilerMarker resetEditorMarker = new("GraphEditor.ResetEditor");
#endif

        protected readonly IGraphEditorController.GraphType defaultGraphType = new()
        {
            Label = "Scripting",
            Type = Graph.DEFAULT_GRAPH_TYPE,
            InitGraph = null,
        };

        #region Fields

        protected EntityCollection<IGraphController> graphControllers = new();

        protected EntityCollection<GraphEntity> variables = new();

        protected readonly IGenericLogger logger;

        /// <inheritdoc/>
        private HashSet<Action<ulong, object>> onGlobalVariableChangedSubscribers = new();

        /// <inheritdoc/>
        private HashSet<Action<ulong, ulong, string>> onVariableTypeChangedSubscribers = new();

        /// <inheritdoc/>
        private HashSet<Action<ulong, ulong>> onVariableDeletedSubscribers = new();

        /// <inheritdoc/>
        private HashSet<Action<ulong, ulong, GraphFunction>> onGraphFunctionChangedSubscribers = new();

        /// <inheritdoc/>
        private HashSet<Action<ulong, ulong>> onGraphFunctionDeletedSubscribers = new();

        private Dictionary<ulong, object> globalVariableValues = new();

        private Dictionary<string, IGraphEditorController.GraphType> availableGraphTypes = new();

        /// <summary>
        /// Raised when a <see cref="Graph"/> is created.
        /// </summary>
        public event Action<Graph> OnGraphCreated;

        /// <summary>
        /// Raised when <see cref="Graph"/> properties (data, name) are modified.
        /// </summary>
        public event Action<Graph> OnGraphModified;

        /// <summary>
        /// Raised when a <see cref="Graph"/> is deleted.
        /// </summary>
        public event Action<Graph> OnGraphDeleted;

        /// <summary>
        /// Raised when a <see cref="Graph.Variables"/> is modified.
        /// </summary>
        public event Action<Graph> OnGraphVariableModified;

        /// <summary>
        /// Raised when a <see cref="Graph.Functions"/> is modified.
        /// </summary>
        public event Action<Graph> OnGraphFunctionModified;

        public IServiceProvider ServiceProvider { get; }

        public IGraphUpdater GraphUpdater { get; }

        #endregion

        #region Init

        public GraphEditorController(IGenericLogger logger, IServiceProvider services)
        {
            this.logger = logger;

            this.availableGraphTypes[this.defaultGraphType.Type] = this.defaultGraphType;

            this.ServiceProvider = services;
            this.GraphUpdater = new GraphUpdater(logger);

            LoadModules();
        }

        protected virtual void LoadModules()
        {
            ObjectSerializer.AddModule(new BaseObjectSerializerModule());
            ObjectSerializer.AddModule(new EnumSerializerModule());
            ObjectSerializer.AddModule(new GraphEntitySerializerModule(this.logger,
                this.ServiceProvider.GetService(typeof(IEventController)) as IEventController,
                this.ServiceProvider.GetService(typeof(IFilesService)) as IFilesService));

            GraphObjectConverter.AddModule(new IntConverterModule());
            GraphObjectConverter.AddModule(new FloatConverterModule());
            GraphObjectConverter.AddModule(new Vector2ConverterModule());
            GraphObjectConverter.AddModule(new Vector3ConverterModule());
            GraphObjectConverter.AddModule(new Vector4ConverterModule());
            GraphObjectConverter.AddModule(new QuaternionConverterModule());
            GraphObjectConverter.AddModule(new ColorConverterModule());
            GraphObjectConverter.AddModule(new BoolConverterModule());
            GraphObjectConverter.AddModule(new FileConverterModule(this.ServiceProvider.GetService(typeof(IFilesService)) as IFilesService));
        }

        #endregion

        #region Graph

        public ulong GenerateGraphInstanceId() => this.graphControllers.GenerateUniqueKey();

        /// <inheritdoc/>
        public List<Graph> GetAllGraphs()
        {
            return this.graphControllers.GetEntities<GraphController>().Select(x => x.Graph).ToList();
        }

        /// <inheritdoc/>
        public List<Graph> GetAllSubGraphsAvailableFor(ulong id)
        {
            Graph graph = GetGraph(id);
            if (graph == null)
            {
                this.logger.LogError($"Impossible to get sub graphs available for graph, no graph found with id {id}.");
                return new List<Graph>();
            }

            HashSet<ulong> list = new() { id };
            return this.graphControllers.GetEntities<GraphController>()
                .Where(g => g.Graph.GraphTemplateId == null && !ChecksForSubGraphReference(g, ref list) && AreGraphTypesCompatible(graph.Type, g.Graph.Type))
                .Select(x => x.Graph)
                .OrderBy(g => g.Name)
                .ToList();
        }

        /// <summary>
        /// Returns if the parent graph have access to at least all the nodes the subType graph.
        /// </summary>
        /// <param name="parentType"></param>
        /// <param name="subType"></param>
        private bool AreGraphTypesCompatible(string parentType, string subType)
        {
            if (!this.availableGraphTypes.ContainsKey(parentType) ||
                !this.availableGraphTypes.ContainsKey(subType))
            {
                this.logger.LogError($"AreGraphTypesCompatible error : either {parentType} or {subType} graph type is unknown.");
                return false;
            }

            IReadOnlyList<string> parentFilters = this.availableGraphTypes[parentType].NodeFilters;
            IReadOnlyList<string> subFilters = this.availableGraphTypes[subType].NodeFilters;

            if (parentFilters == null || parentFilters.Count == 0) // parent graph type have access to all types
                return true;

            if (subFilters == null || subFilters.Count == 0) // sub graph type have access to all types
                return false;

            return subFilters.ToHashSet().IsSubsetOf(parentFilters);
        }

        /// <summary>
        /// Checks if a graph controller or one of its sub graph controller contain a reference to another graph
        /// </summary>
        /// <param name="g">controller to check</param>
        /// <param name="graphId">collection of ids that contains a reference to the graph or the graph itself</param>
        /// <returns></returns>
        private bool ChecksForSubGraphReference(IGraphController g, ref HashSet<ulong> graphId)
        {
            if (g == null)
                return false;

            if (graphId.Contains(g.Graph.Id))
                return true;

            foreach (INodeController Inode in g.NodeControllers.GetEntities())
                if (Inode is SubGraphNode sub)
                {
                    ulong subid = GraphObjectConverter.TryConvert<ulong>(sub.Inputs[0].Value);
                    IGraphController subController = GetGraphController(subid);
                    if (ChecksForSubGraphReference(subController, ref graphId))
                    {
                        graphId.Add(g.Graph.Id);
                        return true;
                    }
                }

            return false;
        }

        /// <inheritdoc/>
        public virtual Graph CreateGraph(string graphType)
        {
            GraphController controller = new(graphType, this, this, this.logger);
            controller.Graph.Id = this.graphControllers.Register(controller);

            NotifyViewAddGraph(controller.Graph);

            OnGraphCreated?.Invoke(controller.Graph);

            if (this.availableGraphTypes.TryGetValue(graphType, out IGraphEditorController.GraphType type))
            {
                type.InitGraph?.Invoke(controller.Graph);
            }

            return controller.Graph;
        }

        public virtual void CreateGraphFromSave(Graph graph)
        {
            GraphController controller = new(graph, this, this, this.logger);
            this.graphControllers.Register(graph.Id, controller);
            controller.Load();

            NotifyViewAddGraph(graph);

            OnGraphCreated?.Invoke(graph);
        }

        /// <inheritdoc/>
        public Graph GetGraph(ulong id) => this.graphControllers.GetEntity(id)?.Graph;

        public IGraphController GetGraphController(ulong id) => this.graphControllers.GetEntity(id);

        /// <inheritdoc/>
        public virtual Graph DeleteGraph(ulong graphId)
        {
            IGraphController controller = this.graphControllers.GetEntity(graphId);

            controller?.Delete();

            this.graphControllers.Unregister(graphId);

            NotifyViewDeleteGraph(controller?.Graph);

            OnGraphDeleted?.Invoke(controller?.Graph);

            return controller?.Graph;
        }

        public Graph CreateFromTemplate(Graph template)
        {
            Graph copy = new(template)
            {
                Id = GenerateGraphInstanceId(),
                GraphTemplateId = template.Id
            };
            return copy;
        }

        public Graph CreateFromTemplate(ulong templateId)
        {
            Graph graph = GetGraph(templateId);
            return graph != null ? CreateFromTemplate(graph) : null;
        }

        public virtual Graph DuplicateGraph(ulong templateId)
        {
            Graph template = GetGraph(templateId);

            if (template is not null)
                return DuplicateGraph(template, true);
            else
            {
                this.logger.LogError($"Impossible to duplicate graph, no graph found with id {templateId}.");
                return null;
            }
        }

        protected internal Graph DuplicateGraph(Graph template, bool addCopySuffix)
        {
            this.IsLoading = true;

            Graph copy = null;
            try
            {
                copy = CreateFromTemplate(template);
                copy.GraphTemplateId = null; // when we duplicate, we want to lost the link from original
                if (addCopySuffix)
                    copy.Name += " (Copy)";

                LocalizeGraph(template, copy);

                CreateGraphFromSave(copy);
            }
            catch (Exception ex)
            {
                this.logger.LogError("Impossible to duplicate graph.");
                this.logger.LogException(ex);
            }

            this.IsLoading = false;

            return copy;
        }

        /// <summary>
        /// Use this method after duplicating a graph, converts all node data which was relative to itself has the graph id has changed.
        /// </summary>
        /// <param name="template"></param>
        /// <param name="graph"></param>
        internal static void LocalizeGraph(Graph template, Graph graph)
        {
            foreach (GraphNode node in graph.Nodes)
            {
                if (node.Type == typeof(GetVariableNode).AssemblyQualifiedName)
                {
                    (ulong graphId, ulong variableId) = ObjectSerializer.Deserialize<(ulong, ulong)>(node.Inputs[0].Data);

                    if (graphId == template.Id)
                    {
                        node.Inputs[0].Data = ObjectSerializer.Serialize((graph.Id, variableId));
                    }
                }
                else if (node.Type == typeof(SetVariableNode).AssemblyQualifiedName)
                {
                    (ulong graphId, ulong variableId) = ObjectSerializer.Deserialize<(ulong, ulong)>(node.Inputs[1].Data);

                    if (graphId == template.Id)
                    {
                        node.Inputs[1].Data = ObjectSerializer.Serialize((graph.Id, variableId));
                    }
                }
                else if (node.Type == typeof(EndFunctionNode).AssemblyQualifiedName || node.Type == typeof(StartFunctionNode).AssemblyQualifiedName)
                {
                    (ulong graphId, ulong functionId) = ObjectSerializer.Deserialize<(ulong, ulong)>(node.Inputs[0].Data);
                    if (graphId == template.Id)
                    {
                        node.Inputs[0].Data = ObjectSerializer.Serialize((graph.Id, functionId));
                    }
                }
            }
        }

        /// <inheritdoc/>
        public IReadOnlyList<(string, string, GraphNode)> GetAllAvailableNodes(string graphType)
        {
            List<Type> types = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x =>
            {
                try
                {
                    return x.GetTypes();
                }
                catch (Exception ex)
                {
                    this.logger.LogError($"Impossible to get types from assembly {ex.Message}");
                    return new Type[0];
                }
            })
            .Where(x => typeof(INodeController).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract).ToList();

#if !UNITY_EDITOR
            types = types.Where(t => t.GetCustomAttribute<DebugNodeAttribute>() is null).ToList();
#endif

            IReadOnlyList<string> filters = null;
            if (this.availableGraphTypes.TryGetValue(graphType, out IGraphEditorController.GraphType res))
            {
                filters = res.NodeFilters;
            }

            List<(string, string, GraphNode)> nodes = new();

            foreach (Type type in types)
            {
                if (filters != null && filters.Count() > 0)
                {
                    IEnumerable<string> nodeFilters = NodeFiltersAttribute.GetFilters(type);

                    if (filters.Intersect(nodeFilters).Count() == 0)
                        continue;
                }

                foreach (string label in NodeLabelAttribute.TryGetLabel(type))
                {
                    nodes.Add((label, type.AssemblyQualifiedName, null));
                }
            }

            return nodes;
        }

        /// <inheritdoc/>
        public virtual (Graph oldGraph, Graph newGraph) SetGraphProperties(Graph graph)
        {
            IGraphController graphController = this.graphControllers.GetEntity(graph.Id);

            if (graphController is null)
            {
                this.logger.LogError("Impossible to set graph property, no graph found with id " + graph.Id, false);
                return (null, null);
            }
            else
            {
                if (!graphController.Graph.ContentEquals(graph))
                {
                    Graph old = new(graphController.Graph);

                    graphController.Graph.Name = graph.Name;
                    graphController.Graph.Data = graph.Data;

                    NotifyViewSetGraphProperties(graphController.Graph);

                    OnGraphModified?.Invoke(GetGraph(graph.Id));

                    return (old, new Graph(graphController.Graph));
                }
                else
                {
                    return (null, null);
                }
            }
        }

        public void CreateGraphInstance(IGraphController controller)
        {
            controller.Graph.Id = this.graphControllers.Register(controller);

            NotifyViewAddGraph(controller.Graph);
        }

        public void DeleteGraphInstance(IGraphController controller)
        {
            this.graphControllers.Unregister(controller.Graph.Id);

            NotifyViewDeleteGraph(controller.Graph);
        }

        public void AddGraphType(IGraphEditorController.GraphType graphType)
        {
            if (graphType == null)
                throw new ArgumentNullException(nameof(graphType));

            if (string.IsNullOrEmpty(graphType.Type))
                throw new ArgumentException("Graph type must have a valid Type property.", nameof(graphType));

            if (!this.availableGraphTypes.ContainsKey(graphType.Type))
            {
                this.availableGraphTypes[graphType.Type] = graphType;
            }
            else
            {
                this.logger.LogError($"Impossible to add graph type {graphType.Type} because it already exists.");
            }
        }

        public void RemoveGraphType(string type)
        {
            if (this.availableGraphTypes.ContainsKey(type))
            {
                this.availableGraphTypes.Remove(type);
            }
            else
            {
                this.logger.LogError($"Impossible to remove graph type {type} because it doesn't exist.");
            }
        }

        public IReadOnlyList<(string label, string type)> GetAllAvailableGraphTypes()
        {
            return this.availableGraphTypes.Values.Select(v => (v.Label, v.Type)).ToList();
        }

        private HashSet<IGraphEditorView> views = new();

        #endregion

        #region Node

        /// <inheritdoc/>
        public virtual IEnumerable<GraphNode> CreateNodes(ulong graphId, IEnumerable<string> nodeTypes, IEnumerable<Vector2> positions, IEnumerable<GraphNode> nodeTemplates)
        {
            if (nodeTypes.Count() != positions.Count())
            {
                this.logger.LogError($"Impossible to create nodes : nodeTypes.Count {nodeTypes.Count()}!= positions.Count {positions.Count()}.");
                return new List<GraphNode>();
            }

            IGraphController controller = this.graphControllers.GetEntity(graphId);

            HashSet<GraphNode> res = new();

            if (controller is null)
            {
                this.logger.LogError($"Impossible to add node, no graph found with id {graphId}.");
            }
            else
            {
                for (int i = 0; i < nodeTypes.Count(); i++)
                {
                    res.Add(controller.CreateNode(nodeTypes.ElementAt(i), positions.ElementAt(i), nodeTemplates.ElementAt(i)));
                }
            }

            return res.ToArray();
        }

        /// <inheritdoc/>
        public IEnumerable<GraphNode> CreateNodes(ulong graphId, IEnumerable<string> nodeTypes, IEnumerable<Vector2> positions)
            => CreateNodes(graphId, nodeTypes, positions, positions?.Select(p => (GraphNode)null).ToList());

        /// <inheritdoc/>
        public virtual GraphNode CreateSubGraphNode(ulong graphId, Vector2 position, ulong templateId)
        {
            GraphNode node = CreateNodes(graphId, new List<string>() { typeof(SubGraphNode).AssemblyQualifiedName }, new List<Vector2>() { position }, new List<GraphNode> { null }).FirstOrDefault();
            string value = ObjectSerializer.Serialize(templateId);
            GetGraphController(graphId).SetNodeInputValue(node.Id, node.Inputs.First().Id, value);

            return node;
        }

        public virtual GraphNode CreateGetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable) { return null; }

        public virtual GraphNode CreateSetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable) { return null; }

        public virtual GraphNode CreateGetEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id) { return null; }

        public virtual GraphNode CreateSetEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id) { return null; }

        public virtual GraphNode CreateStartFunctionNode(ulong graphId, Vector2 position, ulong function) { return null; }

        public virtual GraphNode CreateEndFunctionNode(ulong graphId, Vector2 position, ulong function) { return null; }

        /// <inheritdoc/>
        public virtual void CreateNodeFromSave(ulong graphId, GraphNode node) => this.graphControllers.GetEntity(graphId)?.CreateNodeFromSave(node);

        /// <inheritdoc/>
        public virtual (GraphNode[], GraphLink[]) DeleteNodes(ulong graphId, params ulong[] nodeIds)
        {
            IGraphController controller = this.graphControllers.GetEntity(graphId);

            (HashSet<GraphNode> deletedNodes, HashSet<GraphLink> deletesLinks) = (new(), new());

            if (controller is null)
            {
                this.logger.LogError("Impossible to delete nodes, no graph found with id " + graphId);
            }
            else
            {
                foreach (ulong nodeId in nodeIds)
                {
                    (GraphNode[] n, GraphLink[] l) = controller.DeleteNode(nodeId);

                    if (n is not null)
                        deletedNodes.UnionWith(n);
                    if (l is not null)
                        deletesLinks.UnionWith(l);
                }
            }

            return (deletedNodes.ToArray(), deletesLinks.ToArray());
        }

        /// <inheritdoc/>
        public virtual List<(ulong, Vector2, Vector2)> MoveNodes(ulong graphId, List<(ulong, Vector2)> positions) => this.graphControllers.GetEntity(graphId)?.MoveNodes(positions);

        /// <inheritdoc/>
        public virtual List<(ulong, Vector2, Vector2, string)> MoveNodesWithArg(ulong graphId, List<(ulong, Vector2, string)> positions) => this.graphControllers.GetEntity(graphId)?.MoveNodesWithArg(positions);

        #endregion

        #region Link

        /// <inheritdoc/>
        public virtual GraphLink CreateLink(ulong graphId, ulong fromAnchorId, ulong toAnchorId) => this.graphControllers.GetEntity(graphId)?.CreateLink(fromAnchorId, toAnchorId);

        /// <inheritdoc/>
        public virtual void CreateLinkFromSave(ulong graphId, GraphLink link) => this.graphControllers.GetEntity(graphId)?.CreateLinkFromSave(link);

        /// <inheritdoc/>
        public virtual GraphLink DeleteLink(ulong graphId, ulong linkId) => this.graphControllers.GetEntity(graphId)?.DeleteLink(linkId);

        // <inheritdoc/>
        public virtual GraphLink SetLink(ulong graphId, GraphLink link) => this.graphControllers.GetEntity(graphId)?.SetLink(link);

        #endregion

        #region Anchor

        /// <inheritdoc/>
        public virtual (string, string) SetNodeInputValue(ulong graphId, ulong nodeId, ulong anchorId, string value) => this.graphControllers.GetEntity(graphId)?.SetNodeInputValue(nodeId, anchorId, value) ?? (string.Empty, string.Empty);

        #endregion

        #region Variables

        protected internal void NotifyGraphVariableModified(Graph graph) => this.OnGraphVariableModified?.Invoke(graph);

        private List<(ulong, GraphVariable)> tmpGetAllVariables = new();

        /// <inheritdoc/>
        public IReadOnlyList<(ulong graphid, GraphVariable variable)> GetAllVariables(ulong graphId)
        {
            this.tmpGetAllVariables.Clear();

            foreach (GraphVariable variable in this.variables.GetEntities())
            {
                this.tmpGetAllVariables.Add((0, variable));
            }

            IGraphController controller = this.graphControllers.GetEntity(graphId);

            if (controller is not null)
            {
                foreach (GraphVariable variable in controller.Graph.Variables)
                {
                    this.tmpGetAllVariables.Add((controller.Graph.Id, variable));
                }
            }

            return this.tmpGetAllVariables;
        }

        /// <inheritdoc/>
        public GraphVariable GetVariable(ulong graphId, ulong variableId)
        {
            if (graphId == 0)
            {
                return this.variables.GetEntity<GraphVariable>(variableId);
            }
            else
            {
                IGraphController controller = this.graphControllers.GetEntity(graphId);

                if (controller is not null)
                {
                    return controller.Graph.Variables.Find(v => v.Id == variableId);
                }
                else
                {
                    this.logger.LogError($"Impossible to get variable, no controller found with id {graphId}.");
                }

                return null;
            }
        }

        /// <inheritdoc/>
        public virtual GraphVariable CreateVariable(ulong graphId, GraphVariable template, string defaultValue)
        {
            EntityCollection<GraphEntity> entities = null;
            IGraphController controller = null;

            if (graphId == 0)
            {
                entities = this.variables;
            }
            else
            {
                controller = this.graphControllers.GetEntity(graphId);

                if (controller?.Graph.IsInstance ?? false)
                {
                    this.logger.LogError("Impossible to add variable to graph instances", true);
                    return null;
                }

                if (controller is not null)
                    entities = controller.Entities;
            }

            if (entities is not null)
            {
                GraphVariable variable = new(template);

                variable.Id = entities.Register(variable);
                variable.Data = defaultValue;

                controller?.Graph.Variables.Add(variable);

                NotifyViewSetEntity(graphId, variable);
                OnGraphVariableModified?.Invoke(GetGraph(graphId));
                controller?.NotifyVariableCreated(variable);

                return variable;
            }
            else
            {
                this.logger.LogError("Impossible to create variable");
                return null;
            }
        }

        /// <inheritdoc/>
        public virtual GraphVariable DeleteVariable(ulong graphId, ulong variableId)
        {
            EntityCollection<GraphEntity> entities = null;
            IGraphController controller = null;

            if (graphId == 0)
            {
                entities = this.variables;
            }
            else
            {
                controller = this.graphControllers.GetEntity(graphId);

                if (controller?.Graph.IsInstance ?? false)
                {
                    this.logger.LogError("Impossible to delete variable from graph instances", true);
                    return null;
                }

                if (controller is not null)
                    entities = controller.Entities;
            }

            if (entities is not null)
            {
                GraphVariable variable = entities.GetEntity<GraphVariable>(variableId);

                if (variable is null)
                {
                    this.logger.LogError("Impossible to delete variable, no variable found with id " + variableId);
                    return null;
                }

                entities.Unregister(variableId);

                controller?.Graph.Variables.Remove(variable);
                foreach (Action<ulong, ulong> observer in this.onVariableDeletedSubscribers)
                {
                    observer?.Invoke(graphId, variableId);
                }

                NotifyViewDeleteEntity(graphId, variableId);

                controller?.NotifyVariableDeleted(variable);
                OnGraphVariableModified?.Invoke(GetGraph(graphId));

                return variable;
            }
            else
            {
                this.logger.LogError("Impossible to delete variable");
                return null;
            }
        }

        /// <inheritdoc/>
        public virtual (GraphVariable, GraphVariable) SetVariable(ulong graphId, GraphVariable copy)
        {
            IGraphController controller = null;

            GraphVariable variable;
            if (graphId == 0)
            {
                variable = this.variables.GetEntity<GraphVariable>(copy.Id);
            }
            else
            {
                controller = this.graphControllers.GetEntity(graphId);

                if (controller?.Graph.IsInstance ?? false)
                {
                    this.logger.LogError("Impossible to modify variable from graph instances", true);
                    return (null, null);
                }

                if (controller is null)
                {
                    this.logger.LogError($"Impossible to set variable, no graph found with id {graphId}");
                    return (null, null);
                }
                else
                    variable = controller.Entities.GetEntity<GraphVariable>(copy.Id);
            }

            if (variable is null)
            {
                this.logger.LogError($"Impossible to set variable, no variable found with id {copy.Id}");
                return (null, null);
            }
            else
            {
                if (!variable.ContentEquals(copy))
                {
                    GraphVariable old = new(variable);

                    variable.SetFrom(copy);

                    if (old.Type != variable.Type)
                    {
                        foreach (Action<ulong, ulong, string> observer in this.onVariableTypeChangedSubscribers)
                        {
                            observer?.Invoke(graphId, variable.Id, variable.Type);
                        }
                    }

                    if (graphId == 0)
                        GlobalVariableChanged(variable.Id, ObjectSerializer.Deserialize(variable.Type, variable.Data));
                    else
                        controller.VariableChanged(false, variable.Id, ObjectSerializer.Deserialize(variable.Type, variable.Data));

                    NotifyViewSetEntity(graphId, variable);
                    OnGraphVariableModified?.Invoke(GetGraph(graphId));
                    controller?.NotifyVariableModified(variable);

                    return (old, new GraphVariable(variable));
                }
                else
                {
                    return (null, null);
                }
            }
        }

        /// <inheritdoc/>
        public void GlobalVariableChanged(ulong variableId, object value)
        {
            this.globalVariableValues[variableId] = value;

            foreach (Action<ulong, object> observer in this.onGlobalVariableChangedSubscribers)
            {
                observer?.Invoke(variableId, value);
            }
        }

        /// <inheritdoc/>
        public object GetGlobalVariableValue(ulong variableId)
        {
            if (this.globalVariableValues.TryGetValue(variableId, out object value))
            {
                return value;
            }
            else
            {
                return null;
            }
        }

        /// <inheritdoc/>
        public void ResetGlobalVariableValues()
        {
            foreach (GraphVariable variable in this.variables.GetEntities())
            {
                GlobalVariableChanged(variable.Id, ObjectSerializer.Deserialize(variable.Type, variable.Data));
            }
        }

#if UNITY_REFERENCES
        /// <summary>
        /// List of all assets created by all <see cref="SpawnObjectNode"/>.
        /// </summary>
        public static List<GameObject> globalAssetsCreated = new();
#endif
        public void ResetGameObjectCreatedByTheGraph()
        {
#if UNITY_REFERENCES
            foreach (GameObject gameObject in globalAssetsCreated)
            {
                if (gameObject)
                    GameObject.Destroy(gameObject);
            }

            globalAssetsCreated.Clear();
#endif
        }

        public void SubscribeOnGlobalVariableChanged(Action<ulong, object> onGlobalVariableChanged)
            => this.onGlobalVariableChangedSubscribers.Add(onGlobalVariableChanged);

        public void UnSubscribeOnGlobalVariableChanged(Action<ulong, object> onGlobalVariableChanged)
            => this.onGlobalVariableChangedSubscribers.Remove(onGlobalVariableChanged);

        public void SubscribeOnVariableTypeChanged(Action<ulong, ulong, string> onVariableTypeChanged)
            => this.onVariableTypeChangedSubscribers.Add(onVariableTypeChanged);

        public void UnSubscribeOnVariableTypeChanged(Action<ulong, ulong, string> onVariableTypeChanged)
            => this.onVariableTypeChangedSubscribers.Remove(onVariableTypeChanged);

        public void SubscribeOnVariableDeleted(Action<ulong, ulong> onVariableDeleted)
            => this.onVariableDeletedSubscribers.Add(onVariableDeleted);

        public void UnSubscribeOnVariableDeleted(Action<ulong, ulong> onVariableDeleted)
            => this.onVariableDeletedSubscribers.Remove(onVariableDeleted);

        #endregion

        #region Functions

        private List<(ulong, GraphFunction)> tmpGetAllFunctions = new();
        public virtual IReadOnlyList<(ulong graphid, GraphFunction function)> GetAllFunctions(ulong graphId)
        {
            this.tmpGetAllFunctions.Clear();
            IGraphController controller = this.graphControllers.GetEntity(graphId);

            if (controller is not null)
            {
                foreach (GraphFunction function in controller.Graph.Functions)
                {
                    this.tmpGetAllFunctions.Add((controller.Graph.Id, function));
                }
            }

            return this.tmpGetAllFunctions;
        }

        public void SubscribeOnGraphFunctionChanged(Action<ulong, ulong, GraphFunction> onFunctionChanged)
            => this.onGraphFunctionChangedSubscribers.Add(onFunctionChanged);

        public void UnSubscribeOnGraphFunctionChanged(Action<ulong, ulong, GraphFunction> onFunctionChanged)
            => this.onGraphFunctionChangedSubscribers.Remove(onFunctionChanged);

        public void SubscribeOnGraphFunctionDeleted(Action<ulong, ulong> onFunctionDeleted)
            => this.onGraphFunctionDeletedSubscribers.Add(onFunctionDeleted);

        public void UnSubscribeOnGraphFunctionDeleted(Action<ulong, ulong> onFunctionDeleted)
            => this.onGraphFunctionDeletedSubscribers.Remove(onFunctionDeleted);

        /// <inheritdoc/>
        public virtual GraphFunction CreateGraphFunction(ulong graphId, GraphFunction template, string defaultValue)
        {
            EntityCollection<GraphEntity> entities = null;
            GraphController controller;

            if (graphId == 0)
            {
                throw new InvalidOperationException("Cannot create function in global scope");
            }
            else
            {
                controller = (GraphController)this.graphControllers.GetEntity(graphId);

                if (controller?.Graph.IsInstance ?? false)
                {
                    this.logger.LogError("Impossible to add function to graph instances", true);
                    return null;
                }

                if (controller is not null)
                    entities = controller.Entities;
            }

            if (entities is not null)
            {
                GraphFunction function = new(template);

                function.Id = entities.Register(function);
                function.Data = defaultValue;

                controller?.Graph.Functions.Add(function);

                NotifyViewSetEntity(graphId, function);
                OnGraphFunctionModified?.Invoke(GetGraph(graphId));
                controller?.NotifyFunctionCreated(function);

                return function;
            }
            else
            {
                this.logger.LogError("Impossible to create function");
                return null;
            }
        }

        /// <inheritdoc/>
        public virtual GraphFunction DeleteGraphFunction(ulong graphId, ulong functionId)
        {
            EntityCollection<GraphEntity> entities = null;
            GraphController controller;

            if (graphId == 0)
            {
                throw new InvalidOperationException("Cannot delete function in global scope");
            }
            else
            {
                controller = (GraphController)this.graphControllers.GetEntity(graphId);

                if (controller?.Graph.IsInstance ?? false)
                {
                    this.logger.LogError("Impossible to delete function from graph instances", true);
                    return null;
                }

                if (controller is not null)
                    entities = controller.Entities;
            }

            if (entities is not null)
            {
                GraphFunction function = entities.GetEntity<GraphFunction>(functionId);

                if (function is null)
                {
                    this.logger.LogError("Impossible to delete function, no function found with id " + functionId);
                    return null;
                }

                controller.ClearFunctionCalling(functionId);

                entities.Unregister(functionId);

                controller?.Graph.Functions.Remove(function);
                foreach (Action<ulong, ulong> observer in this.onGraphFunctionDeletedSubscribers)
                {
                    observer?.Invoke(graphId, functionId);
                }

                NotifyViewDeleteEntity(graphId, functionId);

                controller?.NotifyFunctionDeleted(function);
                OnGraphFunctionModified?.Invoke(GetGraph(graphId));

                return function;
            }
            else
            {
                this.logger.LogError("Impossible to delete function");
                return null;
            }
        }

        public virtual (GraphFunction, GraphFunction) SetGraphFunction(ulong graphId, GraphFunction copy)
        {
            GraphController controller;

            GraphFunction function;
            if (graphId == 0)
            {
                return (null, null);
            }
            else
            {
                controller = (GraphController)this.graphControllers.GetEntity(graphId);

                if (controller?.Graph.IsInstance ?? false)
                {
                    this.logger.LogError("Impossible to modify function from graph instances", true);
                    return (null, null);
                }

                if (controller is null)
                {
                    this.logger.LogError($"Impossible to set function, no graph found with id {graphId}");
                    return (null, null);
                }
                else
                    function = controller.Entities.GetEntity<GraphFunction>(copy.Id);
            }

            if (function is null)
            {
                this.logger.LogError($"Impossible to set variable, no variable found with id {copy.Id}");
                return (null, null);
            }
            else
            {
                if (!function.ContentEquals(copy))
                {
                    GraphFunction old = new(function);

                    function.SetFrom(copy);

                    foreach (Action<ulong, ulong, GraphFunction> observer in this.onGraphFunctionChangedSubscribers)
                    {
                        observer?.Invoke(graphId, function.Id, function);
                    }

                    NotifyViewSetEntity(graphId, function);
                    OnGraphFunctionModified?.Invoke(GetGraph(graphId));
                    controller?.NotifyFunctionModified(function);

                    return (old, new GraphFunction(function));
                }
                else
                {
                    return (null, null);
                }
            }
        }

        /// <inheritdoc/>
        public GraphFunction GetGraphFunction(ulong graphId, ulong functionId)
        {
            if (graphId == 0)
            {
                return null;
            }
            else
            {
                GraphController controller = (GraphController)this.graphControllers.GetEntity(graphId);

                if (controller is not null)
                {
                    return controller.Graph.Functions.Find(v => v.Id == functionId);
                }
                else
                {
                    this.logger.LogError($"Impossible to get variable, no controller found with id {graphId}.");
                }

                return null;
            }
        }

        #endregion

        #region Save and Load

        private bool isLoading = false;

        public bool IsLoading
        {
            get => this.isLoading;
            set
            {
                if (this.isLoading == value) return;

                this.isLoading = value;

                if (!this.isLoading && CanNotifyView())
                    OnLoadingFinished?.Invoke();
            }
        }

        public event Action OnLoadingFinished;

        /// <inheritdoc/>
        public virtual string SaveEditor(bool indent = true)
        {
#if UNITY_REFERENCES
            saveEditorMarker.Begin();
#endif
            string save = string.Empty;

            GraphEditorData data = new()
            {
                Version = GraphEditorVersion.Version
            };

            foreach (GraphController graphController in this.graphControllers.GetEntities())
            {
                if (graphController.Graph.IsInstance)
                    continue;

                data.Graphs[graphController.Graph.Id] = graphController.Graph;
            }

            foreach (GraphVariable variable in this.variables.GetEntities())
            {
                data.Variables[variable.Id] = variable;
            }

            try
            {
                JsonSerializerSettings settings = new()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                };

#if UNITY_REFERENCES
                settings.Converters.Add(new ColorConverter());
#endif
                save = JsonConvert.SerializeObject(data, indent ? Formatting.Indented : Formatting.None, settings);
            }
            catch (Exception ex)
            {
                this.logger.LogException(ex);
            }
#if UNITY_REFERENCES
            saveEditorMarker.End();
#endif
            return save;
        }

        /// <inheritdoc/>
        public virtual void LoadEditor(string save)
        {
#if UNITY_REFERENCES
            loadEditorMarker.Begin();
#endif
            Reset(false);

            this.IsLoading = true;

            try
            {
                JsonSerializerSettings settings = new();

#if UNITY_REFERENCES
                settings.Converters.Add(new ColorConverter());
#endif
                GraphEditorData data = JsonConvert.DeserializeObject<GraphEditorData>(save, settings);

                foreach (Graph graph in data.Graphs.Values)
                {
                    this.GraphUpdater.UpdateGraph(graph);
                }

                CheckSaveValidity(data);

                foreach ((ulong id, GraphVariable variable) in data.Variables)
                {
                    this.variables.Register(id, variable);
                    NotifyViewSetEntity(0, variable);
                    GlobalVariableChanged(variable.Id, ObjectSerializer.Deserialize(variable.Type, variable.Data));
                }

                foreach (Graph graph in data.Graphs.Values)
                {
                    if (graph.Type == typeof(GraphController).AssemblyQualifiedName) // It was the default type when graph were not typed.
                        graph.Type = Graph.DEFAULT_GRAPH_TYPE;
                }

                foreach ((GraphController controller, Graph graph) in data.Graphs.Select(c =>
                {
                    GraphController controller = new(c.Value, this, this, this.logger);
                    this.graphControllers.Register(c.Key, controller);
                    return (controller, c.Value);
                }).ToList())
                {
                    controller.Load();

                    NotifyViewAddGraph(graph);
                }

                foreach (GraphController controller in this.graphControllers.GetEntities())
                {
                    controller.CheckAfterLoad();
                }
            }
            catch (Exception ex)
            {
                this.logger.LogException(ex);
            }
#if UNITY_REFERENCES
            loadEditorMarker.End();
#endif
            this.IsLoading = false;

            foreach (GraphController graph in this.graphControllers.GetEntities().ToList())
            {
                OnGraphCreated?.Invoke(graph.Graph);
            }
        }

        /// <summary>
        /// Checks if graph entity types are valid.
        /// </summary>
        /// <param name="data"></param>
        private void CheckSaveValidity(GraphEditorData data)
        {
            HashSet<string> typeErrors = new();
            foreach ((ulong _, GraphVariable variable) in data.Variables)
            {
                Type type = Type.GetType(variable.Type);
                if (type == null)
                {
                    typeErrors.Add(variable.Type);
                }
            }

            foreach (Graph graph in data.Graphs.Values)
            {
                foreach (GraphVariable variable in graph.Variables)
                {
                    Type type = Type.GetType(variable.Type);
                    if (type == null)
                    {
                        typeErrors.Add(variable.Type);
                    }
                }

                foreach (GraphNode node in graph.Nodes)
                {
                    Type type = Type.GetType(node.Type);
                    if (type == null)
                    {
                        typeErrors.Add(node.Type);
                    }

                    foreach (GraphAnchor anchor in node.Inputs)
                    {
                        type = Type.GetType(anchor.Type);
                        if (type == null)
                        {
                            typeErrors.Add(anchor.Type);
                        }
                    }

                    foreach (GraphAnchor anchor in node.Outputs)
                    {
                        type = Type.GetType(anchor.Type);
                        if (type == null)
                        {
                            typeErrors.Add(anchor.Type);
                        }
                    }
                }
            }

            if (typeErrors.Count > 0)
                this.logger.LogError("Some types used in the graph editor are missing. Missing types : " + string.Join(", ", typeErrors), true);
        }

        public virtual void Reset(bool resetGraphUpdater)
        {
#if UNITY_REFERENCES
            resetEditorMarker.Begin();
#endif
            this.IsLoading = false;

            foreach (GraphVariable variable in this.variables.GetEntities().ToArray())
            {
                DeleteVariable(0, variable.Id);
            }

            foreach (GraphController graphController in this.graphControllers.GetEntities().ToArray())
            {
                // graph with sub graph will delete their sub graph instance controllers by themselves
                if (this.graphControllers.GetEntity(graphController.Graph.Id) is not null)
                    DeleteGraph(graphController.Graph.Id);
            }

#if UNITY_REFERENCES
            Debug.Assert(this.graphControllers.GetEntities().Count() == 0);
#endif

            if (resetGraphUpdater)
            {
                this.availableGraphTypes.Clear();
                this.availableGraphTypes[this.defaultGraphType.Type] = this.defaultGraphType;
                this.GraphUpdater.Clear();
            }

            this.graphControllers.Clear();
            this.globalVariableValues.Clear();

            this.onGlobalVariableChangedSubscribers.Clear();
            this.onVariableTypeChangedSubscribers.Clear();
            this.onVariableDeletedSubscribers.Clear();

#if UNITY_REFERENCES
            resetEditorMarker.End();
#endif
        }

        public void Clear()
        {
            try
            {
                this.views.Clear();
                Reset(true);
                Dispose();
            }
            catch (Exception e)
            {
                this.logger?.LogError($"Graph Editor error : Clear, failed to reset controller: {e.Message}");
            }
        }

#if UNITY_REFERENCES

        public class ColorConverter : JsonConverter<Color>
        {
            public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
            {
                JObject colorObj = new()
                {
                    { "r", value.r },
                    { "g", value.g },
                    { "b", value.b },
                    { "a", value.a }
                };

                colorObj.WriteTo(writer);
            }

            public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                JObject obj = JObject.Load(reader);
                float r = obj["r"]?.Value<float>() ?? 0f;
                float g = obj["g"]?.Value<float>() ?? 0f;
                float b = obj["b"]?.Value<float>() ?? 0f;
                float a = obj["a"]?.Value<float>() ?? 1f;
                return new Color(r, g, b, a);
            }
        }

#endif

        #endregion

        #region Import and Export

        /// <summary>
        /// Export a graph to a file
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="path"></param>
        public async Task ExportGraphAsync(ulong graphId, string path, Action<bool> onFinish)
        {
            IGraphController graphController = this.graphControllers.GetEntity(graphId);

            if (graphController is null)
            {
                this.logger.LogError("Impossible to export graph, no graph found with id " + graphId);
                onFinish?.Invoke(false);
                return;
            }

            HashSet<GraphVariable> globalVariables = new();
            HashSet<IntraverseEvent> events = new();
            graphController.GetGlobalVariablesAndEventsDependency(globalVariables, events);

            GraphSaveData exportedGraph = new()
            {
                GraphEditorVersion = GraphEditorVersion.Version,
                Graph = graphController.Graph,
                GlobalVariables = globalVariables.ToList(),
                Events = events.ToList(),
                GraphDependencies = graphController.GetGraphDependencies().ToList()
            };

            bool success = false;

            await Task.Run(() =>
            {
                try
                {
                    JsonSerializerSettings settings = new();

#if UNITY_REFERENCES
                    settings.Converters.Add(new ColorConverter());
#endif
                    string data = JsonConvert.SerializeObject(exportedGraph, Formatting.Indented, settings);
                    System.IO.File.WriteAllText(path, data);
                    success = true;
                }
                catch (Exception ex)
                {
                    this.logger.LogError("Impossible to export graph, error while saving.\n" + ex.Message);
                }
            });

            onFinish?.Invoke(success);
        }

        /// <summary>
        /// Import graph from files
        /// </summary>
        /// <param name="paths"></param>
        public async Task ImportGraphAsync(IEnumerable<string> paths)
        {
            this.IsLoading = true;

            foreach (string path in paths)
            {
                GraphSaveData graph = await ReadGraphFile(path);

                if (graph is null)
                    continue;

                try
                {
                    ImportGraph(graph);
                }
                catch (Exception ex)
                {
                    this.logger.LogError($"Impossible to load graph from {path}.");
                    this.logger.LogException(ex);
                }
            }

            this.IsLoading = false;
        }

        public ulong ImportGraph(GraphSaveData graph)
        {
            if (graph is null)
                throw new ArgumentNullException(nameof(graph));

            this.IsLoading = true;

            ImportGlobalVariablesEventsDependencies(graph);

            Graph created = DuplicateGraph(graph.Graph, false);
            created.Data = string.Empty;

            this.IsLoading = false;

            return created.Id;
        }

        private struct GraphConversion
        {
            public Dictionary<ulong, ulong> convertedVariables;
            public Dictionary<ulong, ulong> convertedEvents;
            public Dictionary<ulong, (ulong id, bool createdFromScratch)> convertedGraphs;
        }

        /// <summary>
        /// Create all global variables and events required to load <paramref name="graph"/>.
        /// </summary>
        /// <param name="graph"></param>
        private void ImportGlobalVariablesEventsDependencies(GraphSaveData graph)
        {
            Dictionary<ulong, ulong> convertedVariables = ImportGlobalVariables(graph.GlobalVariables);
            Dictionary<ulong, ulong> convertedEvents = ImportEvents(graph.Events);

            Dictionary<ulong, (ulong id, bool createdFromScratch)> convertedGraphs = ImportGraphDependencies(
                graph.GraphDependencies,
                convertedVariables,
                convertedEvents);

            GraphConversion conversion = new()
            {
                convertedVariables = convertedVariables,
                convertedEvents = convertedEvents,
                convertedGraphs = convertedGraphs,
            };

            this.IsLoading = true;

            ImportGlobalVariablesAndEvents(graph.Graph, conversion);

            foreach (Graph dependency in graph.GraphDependencies)
            {
                (ulong graphId, bool createdFromScratch) = conversion.convertedGraphs[dependency.Id];
                if (createdFromScratch)
                {
                    this.graphControllers.GetEntity(graphId).ReplaceGraph(dependency); // Set the new ids to the created sub graph
                }
            }

            this.IsLoading = false;
        }

        /// <summary>
        /// Replace all events and variables ids in <paramref name="graph"/> with data in the conversion dictionaries.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="convertedVariables"></param>
        /// <param name="convertedEvents"></param>
        private void ImportGlobalVariablesAndEvents(Graph graph, GraphConversion conversionData)
        {
            foreach (GraphNode node in graph.Nodes)
            {
                if (node.Type == typeof(GetVariableNode).AssemblyQualifiedName)
                {
                    (ulong graphId, ulong variableId) = ObjectSerializer.Deserialize<(ulong, ulong)>(node.Inputs[0].Data);

                    if (graphId == 0 && conversionData.convertedVariables.ContainsKey(variableId))
                    {
                        node.Inputs[0].Data = ObjectSerializer.Serialize((graphId, conversionData.convertedVariables[variableId]));
                    }
                }
                else if (node.Type == typeof(SetVariableNode).AssemblyQualifiedName)
                {
                    (ulong graphId, ulong variableId) = ObjectSerializer.Deserialize<(ulong, ulong)>(node.Inputs[1].Data);

                    if (graphId == 0 && conversionData.convertedVariables.ContainsKey(variableId))
                    {
                        node.Inputs[1].Data = ObjectSerializer.Serialize((graphId, conversionData.convertedVariables[variableId]));
                    }
                }
                else if (node.Type == typeof(ReceivedEventNode).AssemblyQualifiedName)
                {
                    ulong eventId = ObjectSerializer.Deserialize<ulong>(node.Inputs[0].Data);

                    if (conversionData.convertedEvents.ContainsKey(eventId))
                    {
                        node.Inputs[0].Data = ObjectSerializer.Serialize(conversionData.convertedEvents[eventId]);
                    }
                }
                else if (node.Type == typeof(SendEventNode).AssemblyQualifiedName)
                {
                    ulong eventId = ObjectSerializer.Deserialize<ulong>(node.Inputs[1].Data);
                    if (conversionData.convertedEvents.ContainsKey(eventId))
                    {
                        node.Inputs[1].Data = ObjectSerializer.Serialize(conversionData.convertedEvents[eventId]);
                    }
                }
                else if (node.Type == typeof(SubGraphNode).AssemblyQualifiedName)
                {
                    ulong graphId = ObjectSerializer.Deserialize<ulong>(node.Inputs[0].Data);

                    if (conversionData.convertedGraphs.ContainsKey(graphId))
                    {
                        node.Inputs[0].Data = ObjectSerializer.Serialize(conversionData.convertedGraphs[graphId].id);
                    }
                }
            }
        }

        /// <summary>
        /// Check if <paramref name="globalVariablesToImport"/> variables exist in the project. If not create them.
        /// </summary>
        /// <param name="globalVariablesToImport"></param>
        /// <returns></returns>
        private Dictionary<ulong, ulong> ImportGlobalVariables(List<GraphVariable> globalVariablesToImport)
        {
            Dictionary<ulong, ulong> convertedVariables = new();

            foreach (GraphVariable variableToImport in globalVariablesToImport)
            {
                bool found = false;

                foreach (GraphVariable variable in this.variables.GetEntities())
                {
                    if (variable.ContentEquals(variableToImport))
                    {
                        found = true;
                        convertedVariables[variableToImport.Id] = variable.Id;

                        continue;
                    }
                }

                if (!found)
                {
                    variableToImport.Name = GetUniqueName(variableToImport.Name, this.variables.GetEntities().Select(v => (v as GraphVariable)?.Name).ToHashSet());
                    ulong old = variableToImport.Id;
                    variableToImport.Id = this.variables.GenerateUniqueKey();
                    CreateVariableFromSave(0, variableToImport);
                    convertedVariables[old] = variableToImport.Id;
                }
            }

            return convertedVariables;
        }

        private Dictionary<ulong, (ulong id, bool createdFromScratch)> ImportGraphDependencies(
            IEnumerable<Graph> dependencies,
            Dictionary<ulong, ulong> convertedVariables,
            Dictionary<ulong, ulong> convertedEvents)
        {
            Dictionary<ulong, (Graph graph, bool createdFromScratch)> preCreatedGraphs
                = PreImportGraphDependencies(dependencies, convertedVariables, convertedEvents);

            foreach ((Graph dependency, bool createdFromScratch) in preCreatedGraphs.Values)
            {
                if (!createdFromScratch)
                {
                    continue;
                }

                foreach (GraphNode node in dependency.Nodes)
                {
                    if (node.Type != typeof(SubGraphNode).AssemblyQualifiedName)
                        continue;

                    ulong subGraphId = ObjectSerializer.Deserialize<ulong>(node.Inputs[0].Data);
                    if (preCreatedGraphs.ContainsKey(subGraphId))
                    {
                        (Graph newSubGraph, bool _) = preCreatedGraphs[subGraphId];
                        node.Inputs[0].Data = ObjectSerializer.Serialize(newSubGraph.Id);
                    }
                }

                CreateGraphFromSave(dependency);
            }

            return preCreatedGraphs.ToDictionary(e => e.Key, e => (e.Value.graph.Id, e.Value.createdFromScratch));
        }

        private Dictionary<ulong, (Graph graph, bool createdFromScratch)> PreImportGraphDependencies(
            IEnumerable<Graph> dependencies,
            Dictionary<ulong, ulong> convertedVariables,
            Dictionary<ulong, ulong> convertedEvents)
        {
            Dictionary<ulong, (Graph graph, bool createdFromScratch)> convertedGraphs = new();

            ulong baseId = GenerateGraphInstanceId();

            foreach (Graph dependency in dependencies)
            {
                bool similarGraphFound = false;
                foreach (IGraphController controller in this.graphControllers.GetEntities())
                {
                    if (controller.Graph.IsSimilarTo(dependency))
                    {
                        convertedGraphs[dependency.Id] = (controller.Graph, false);
                        similarGraphFound = true;
                        break;
                    }
                }

                if (similarGraphFound)
                {
                    this.logger.Log($"The graph dependency {dependency.Name} was not imported because there is already a similar graph in the project.");
                    continue;
                }

                dependency.Name = GetUniqueName(dependency.Name, this.graphControllers.GetEntities().Select(g => g.Graph.Name).ToHashSet());
                ImportGlobalVariablesAndEvents(dependency, new GraphConversion()
                {
                    convertedVariables = convertedVariables,
                    convertedEvents = convertedEvents,
                    convertedGraphs = new()
                }); // check if dependencies used converted variables/events

                Graph newGraph = new(dependency) { Id = this.graphControllers.AllocateId() };
                LocalizeGraph(dependency, newGraph);

                convertedGraphs[dependency.Id] = (newGraph, true);
            }

            return convertedGraphs;
        }

        /// <summary>
        /// Check if <paramref name="events"/> events exist in the project. If not create them.
        /// </summary>
        /// <param name="events"></param>
        /// <returns></returns>
        private Dictionary<ulong, ulong> ImportEvents(List<IntraverseEvent> events)
        {
            IInternalEventController eventController = this.ServiceProvider.GetService(typeof(IInternalEventController)) as IInternalEventController;

            Dictionary<ulong, ulong> convertedEvents = new();

            foreach (IntraverseEvent eventToImport in events)
            {
                bool found = false;

                foreach (IntraverseEvent ev in eventController.GetEvents())
                {
                    if (ev.ContentEquals(eventToImport))
                    {
                        convertedEvents[eventToImport.Id.Value] = ev.Id.Value;
                        found = true;

                        break;
                    }
                }

                if (!found)
                {
                    string uniqueName = GetUniqueName(eventToImport.Name, eventController.GetEvents().Select(e => e.Name).ToHashSet());
                    IntraverseEvent newEv = eventController.CreateEvent(uniqueName, true, true);
                    eventController.SetEventAwaitedValues(newEv.Id.Value, eventToImport.awaitedValues);

                    convertedEvents[eventToImport.Id.Value] = newEv.Id.Value;
                }
            }

            return convertedEvents;
        }

        private static string GetUniqueName(string name, HashSet<String> namesAlreayUsed)
        {
            int i = 0;
            string tmp = name;

            while (namesAlreayUsed.Contains(tmp))
            {
                tmp = name + "_" + i.ToString();
                i++;
            }

            return tmp;
        }

        public async Task ReplaceGraphAsync(ulong graphId, string path, Action<bool> onFinish)
        {
            GraphSaveData data = await ReadGraphFile(path);

            bool success = ReplaceGraph(graphId, data);
            onFinish?.Invoke(success);
        }

        public bool ReplaceGraph(ulong graphId, GraphSaveData data)
        {
            if (data is null)
            {
                this.logger.LogError($"Impossible to replace graph, null graph.");
                return false;
            }

            IGraphController graph = GetGraphController(graphId);

            if (graph is null)
            {
                this.logger.LogError($"Impossible to replace graph, no graph found with id {graphId}.");
                return false;
            }

            if (graph.Graph.Type != data.Graph.Type)
            {
                this.logger.LogError($"Impossible to replace graph, graph types do not match.");
                return false;
            }

            bool success = false;

            try
            {
                ImportGlobalVariablesEventsDependencies(data);
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Impossible to load global variables and events from graph data.");
                this.logger.LogException(ex);
            }

            try
            {
                string oldData = graph.Graph.Data;
                graph.ReplaceGraph(data.Graph);
                graph.Graph.Data = oldData; // Keep the old data
                NotifyGraphVariableModified(data.Graph);

                success = true;
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Impossible to replace graph.");
                this.logger.LogException(ex);
            }

            return success;
        }

        protected virtual async Task<GraphSaveData> ReadGraphFile(string path)
        {
            GraphSaveData graph = null;

            await Task.Run(() =>
            {
                try
                {
                    string data = InternalReadGraphFile(path);

                    if (string.IsNullOrEmpty(data))
                    {
                        this.logger.LogError($"{path} is not a valid file for a graph");
                        return;
                    }

                    graph = JsonConvert.DeserializeObject<GraphSaveData>(data);

                    this.GraphUpdater.UpdateGraph(graph.Graph);
                    foreach (Graph g in graph.GraphDependencies)
                    {
                        this.GraphUpdater.UpdateGraph(g);
                    }

                    if (graph.Graph.Type == typeof(GraphController).AssemblyQualifiedName)
                        graph.Graph.Type = Graph.DEFAULT_GRAPH_TYPE;
                }
                catch (Exception e)
                {
                    this.logger.LogError($"{path} is not a valid file for a graph");
                    this.logger.LogException(e);
                    graph = null;
                }
            });

            return graph;
        }

        protected virtual string InternalReadGraphFile(string path)
        {
            if (!System.IO.File.Exists(path))
                return null;

            return System.IO.File.ReadAllText(path);
        }

        public virtual void CreateVariableFromSave(ulong graphId, GraphVariable variable)
        {
            if (graphId == 0)
            {
                this.variables.Register(variable.Id, variable);

                NotifyViewSetEntity(graphId, variable);
            }
            else
            {
                IGraphController controller = this.graphControllers.GetEntity(graphId);

                if (controller is null)
                {
                    this.logger.Log("Impossible to create a variable from save, no graph found with id " + graphId);
                    return;
                }

                controller.RegisterEntity(variable.Id, variable);
                controller.Graph.Variables.Add(variable);

                NotifyViewSetEntity(graphId, variable);
            }
        }

        #endregion

        #region Notifications & Views

        public void RegisterView(IGraphEditorView editorView) => this.views.Add(editorView);

        public void UnregisterView(IGraphEditorView editorView) => this.views.Remove(editorView);

        public virtual void NotifyError(string message)
        {
            this.logger.LogError(message, false);
        }

        public void NotifyViewGraphFlow(ulong graphId, ulong anchorId)
        {
            if (!CanNotifyView())
                return;

            Graph graph = GetGraph(graphId);

            if (graph == null)
            {
                this.logger?.LogError($"Graph Editor error : NotifyViewGraphFlow, the graph {graphId} is modified, but it doesn't exist");
                return;
            }

            foreach (IGraphEditorView view in this.views)
            {
                view.DisplayGraphFlow(graphId, anchorId);
            }
        }

        public void NotifyViewSetEntity(ulong graphId, GraphEntity entity)
        {

            if (!CanNotifyView() || (this.IsLoading && graphId != GraphEditor.Common.GraphEditor.NON_VALID_GRAPH_ID))
                return;

            Graph graph = GetGraph(graphId);

            if (graph == null && graphId != GraphEditor.Common.GraphEditor.NON_VALID_GRAPH_ID)
            {
                this.logger?.LogError($"Graph Editor error : NotifyViewSetEntity, a new entity was created in graph {graphId}, but the graph doesn't exist");
                return;
            }

            foreach (IGraphEditorView view in this.views)
            {
                view.SetEntity(graphId, entity);
            }
        }

        public void NotifyViewDeleteEntity(ulong graphId, ulong entityId)
        {
            if (!CanNotifyView() || this.IsLoading)
                return;

            Graph graph = GetGraph(graphId);

            if (graph == null && graphId != Common.GraphEditor.NON_VALID_GRAPH_ID)
            {
                this.logger?.LogError($"Graph Editor error : NotifyViewDeleteEntity, a new entity was deleted in graph {graphId}, but the graph doesn't exist");
                return;
            }

            foreach (IGraphEditorView view in this.views)
            {
                view.DeleteEntity(graphId, entityId);
            }
        }

        public void NotifyViewAddGraph(Graph graph)
        {
            if (!CanNotifyView() || graph == null)
                return;

            foreach (IGraphEditorView view in this.views)
            {
                view.AddGraph(graph);
            }
        }

        public void NotifyViewDeleteGraph(Graph graph)
        {
            if (!CanNotifyView() || graph == null)
                return;

            foreach (IGraphEditorView view in this.views)
            {
                view.DeleteGraph(graph.Id);
            }
        }

        public void NotifyViewSetGraphProperties(Graph graph)
        {
            if (!CanNotifyView())
                return;

            if (graph == null)
            {
                this.logger?.LogError($"Graph Editor error : NotifyViewSetGraphProperties, a graph is modified, but it's null");
                return;
            }

            foreach (IGraphEditorView view in this.views)
            {
                view.SetGraphProperties(graph);
            }
        }

        private bool CanNotifyView()
        {
#if UNITY_REFERENCES

#if UNITY_EDITOR
            return this.views.Count > 0;
#else
            return !UnityEngine.Application.isBatchMode && views.Count > 0;
#endif
#else
            return this.views.Count > 0;
#endif
        }

        #endregion

        public virtual INodeController InstantiateNode(Type type, IGraphController graphController)
        {
            return Activator.CreateInstance(type, new object[] { graphController }) as INodeController;
        }

        public virtual void Dispose() => (this.ServiceProvider as IDisposable)?.Dispose();
    }
}