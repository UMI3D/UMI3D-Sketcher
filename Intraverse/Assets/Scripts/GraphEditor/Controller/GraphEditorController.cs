using Intraverse.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Converter;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
#if !UNITY_EDITOR
    using System.Reflection;
#endif

using Unity.Profiling;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller
{
    public class GraphEditorController : IGraphEditorController
    {
        /// <summary>
        /// Profiler marker to monitor saving time.
        /// </summary>
        private static readonly ProfilerMarker saveEditorMarker = new("GraphEditor.SaveEditor");

        /// <summary>
        /// Profiler marker to monitor loading time.
        /// </summary>
        private static readonly ProfilerMarker loadEditorMarker = new("GraphEditor.SaveEditor");

        #region Fields

        protected EntityCollection<GraphController> graphControllers = new();

        protected EntityCollection<GraphEntity> variables = new();

        /// <inheritdoc/>
        public event Action<ulong, object> OnGlobalVariableChanged;

        /// <inheritdoc/>
        public event Action<ulong, ulong, string> OnVariableTypeChanged;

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

        #endregion

        #region Init

        public GraphEditorController()
        {
            LoadModules();
        }

        protected virtual void LoadModules()
        {
            GraphObjectSerializer.AddModule(new BaseGraphObjectSerializerModule());
            GraphObjectSerializer.AddModule(new EnumSerializerModule());
            GraphObjectSerializer.AddModule(new DropdownTypeSerializerModule());

            GraphObjectConverter.AddModule(new IntConverterModule());
            GraphObjectConverter.AddModule(new FloatConverterModule());
            GraphObjectConverter.AddModule(new Vector2ConverterModule());
            GraphObjectConverter.AddModule(new Vector3ConverterModule());
            GraphObjectConverter.AddModule(new Vector4ConverterModule());
            GraphObjectConverter.AddModule(new QuaternionConverterModule());
            GraphObjectConverter.AddModule(new ColorConverterModule());
            GraphObjectConverter.AddModule(new BoolConverterModule());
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
        public List<Graph> GetAllSubGraphsAvailabeFor(ulong id)
        {
            var list = new HashSet<ulong>() { id };
            return this.graphControllers.GetEntities<GraphController>().Where(g => g.Graph.GraphTemplateId == null && !ChecksForSubGraphReference(g, ref list)).Select(x => x.Graph).ToList();
        }

        /// <summary>
        /// Checks if a graph controller or one of its sub graph controller contain a reference to another graph
        /// </summary>
        /// <param name="g">controller to check</param>
        /// <param name="graphId">collection of ids that contains a reference to the graph or the graph itself</param>
        /// <returns></returns>
        bool ChecksForSubGraphReference(GraphController g, ref HashSet<ulong> graphId)
        {
            if (g == null)
                return false;

            if (graphId.Contains(g.Graph.Id))
                return true;

            foreach (Interface.INodeController Inode in g.NodeControllers.GetEntities())
                if (Inode is SubGraphNode sub)
                {
                    ulong subid = GraphObjectConverter.TryConvert<ulong>(sub.Inputs[0].Value);
                    GraphController subController = (Common.GraphEditor.controller as GraphEditorController)?.GetGraphController(subid);
                    if (ChecksForSubGraphReference(subController, ref graphId))
                    {
                        graphId.Add(g.Graph.Id);
                        return true;
                    }
                }

            return false;
        }

        /// <inheritdoc/>
        public virtual Graph CreateGraph()
        {
            var controller = new GraphController();
            controller.Graph.Id = this.graphControllers.Register(controller);

            Common.GraphEditor.NotifyViewAddGraph(controller.Graph);

            OnGraphCreated?.Invoke(controller.Graph);

            return controller.Graph;
        }

        public virtual void CreateGraphFromSave(Graph graph)
        {
            GraphController controller = new(graph);
            this.graphControllers.Register(graph.Id, controller);
            controller.Load();

            Common.GraphEditor.NotifyViewAddGraph(graph);

            OnGraphCreated?.Invoke(graph);
        }

        /// <inheritdoc/>
        public Graph GetGraph(ulong id) => this.graphControllers.GetEntity(id)?.Graph;

        public GraphController GetGraphController(ulong id) => this.graphControllers.GetEntity(id);

        /// <inheritdoc/>
        public virtual Graph DeleteGraph(ulong graphId)
        {
            GraphController controller = this.graphControllers.GetEntity(graphId);

            controller?.Delete();

            this.graphControllers.Unregister(graphId);

            Common.GraphEditor.NotifyViewDeleteGraph(graphId);

            OnGraphDeleted?.Invoke(controller?.Graph);

            return controller?.Graph;
        }

        public Graph CreateFromTemplate(Graph template)
        {
            Graph copy = new(template);
            copy.Id = this.GenerateGraphInstanceId();
            copy.GraphTemplateId = template.Id;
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
                Debug.LogError($"Impossible to duplicate graph, no graph found with id {templateId}");
                return null;
            }
        }

        internal protected Graph DuplicateGraph(Graph template, bool addCopySuffix)
        {
            Common.GraphEditor.isLoading = true;

            Graph copy = null;
            try
            {
                copy = CreateFromTemplate(template);
                copy.GraphTemplateId = null; // when we duplicate, we want to lost the link from original
                if (addCopySuffix)
                    copy.Name += " (Copy)";
                CreateGraphFromSave(copy);
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to duplicate graph.");
                Debug.LogException(ex);
            }

            Common.GraphEditor.isLoading = false;

            return copy;
        }

        /// <inheritdoc/>
        public IReadOnlyList<(string, string)> GetAllAvailableNodes()
        {
            var types = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x => x.GetTypes())
                  .Where(x => typeof(INodeController).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract).ToList();

#if !UNITY_EDITOR
            types = types.Where(t => t.GetCustomAttribute<DebugNodeAttribute>() is null).ToList();
#endif

            List<(string, string)> nodes = new();

            foreach (Type type in types)
                foreach (string label in NodeLabelAttribute.TryGetLabel(type))
                    nodes.Add((label, type.AssemblyQualifiedName));

            return nodes;
        }

        /// <inheritdoc/>
        public virtual (Graph oldGraph, Graph newGraph) SetGraphProperties(Graph graph)
        {
            GraphController graphController = this.graphControllers.GetEntity(graph.Id);

            if (graphController is null)
            {
                Debug.LogError("Impossible to set graph property, no graph found with id " + graph.Id);
                OnGraphModified?.Invoke(GetGraph(graph.Id));
                return (null, null);
            }
            else
            {
                if (!graphController.Graph.ContentEquals(graph))
                {
                    var old = new Graph(graphController.Graph);

                    graphController.Graph.Name = graph.Name;
                    graphController.Graph.Data = graph.Data;

                    Common.GraphEditor.NotifyViewSetGraphProperties(graphController.Graph);

                    OnGraphModified?.Invoke(GetGraph(graph.Id));

                    return (old, new Graph(graphController.Graph));
                }
                else
                {
                    OnGraphModified?.Invoke(GetGraph(graph.Id));

                    return (null, null);
                }
            }
        }

        public void CreateGraphInstance(GraphController controller)
        {
            controller.Graph.Id = this.graphControllers.Register(controller);

            Common.GraphEditor.NotifyViewAddGraph(controller.Graph);
        }

        public void DeleteGraphInstance(GraphController controller)
        {
            this.graphControllers.Unregister(controller.Graph.Id);

            Common.GraphEditor.NotifyViewDeleteGraph(controller.Graph.Id);
        }

        #endregion

        #region Node

        /// <inheritdoc/>
        public virtual IEnumerable<GraphNode> CreateNodes(ulong graphId, IEnumerable<string> nodeTypes, IEnumerable<Vector2> positions)
        {
            if (nodeTypes.Count() != positions.Count())
            {
                Debug.LogError("Impossible to create nodes : nodeTypes.Count != positions.Count");
                return new List<GraphNode>();
            }

            GraphController controller = this.graphControllers.GetEntity(graphId);

            HashSet<GraphNode> res = new();

            if (controller is null)
            {
                Debug.LogError("Impossible to add node, no graph found with id " + graphId);
            }
            else
            {
                for (int i = 0; i < nodeTypes.Count(); i++)
                {
                    res.Add(controller.CreateNode(nodeTypes.ElementAt(i), positions.ElementAt(i)));
                }
            }

            return res.ToArray();
        }

        public virtual GraphNode CreateSubGraphNode(ulong graphId, Vector2 position, ulong templateId)
        {
            GraphNode node = CreateNodes(graphId, new List<string>() { typeof(SubGraphNode).AssemblyQualifiedName }, new List<Vector2>() { position }).FirstOrDefault();
            string value = GraphObjectSerializer.TrySerialize(templateId);
            GetGraphController(graphId).SetNodeInputValue(node.Id, node.Inputs.First().Id, value);

            return node;
        }

        public virtual GraphNode CreateGetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable) { return null; }

        public virtual GraphNode CreateSetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable) { return null; }

        /// <inheritdoc/>
        public virtual void CreateNodeFromSave(ulong graphId, GraphNode node) => this.graphControllers.GetEntity(graphId)?.CreateNodeFromSave(node);

        /// <inheritdoc/>
        public virtual (GraphNode[], GraphLink[]) DeleteNodes(ulong graphId, params ulong[] nodeIds)
        {
            GraphController controller = this.graphControllers.GetEntity(graphId);

            (HashSet<GraphNode> deletedNodes, HashSet<GraphLink> deletesLinks) = (new(), new());

            if (controller is null)
            {
                Debug.LogError("Impossible to delete nodes, no graph found with id " + graphId);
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

        #endregion

        #region Anchor

        /// <inheritdoc/>
        public virtual (string, string) SetNodeInputValue(ulong graphId, ulong nodeId, ulong anchorId, string value) => this.graphControllers.GetEntity(graphId)?.SetNodeInputValue(nodeId, anchorId, value) ?? (string.Empty, string.Empty);

        #endregion

        #region Variables

        internal protected void NotifyGraphVariableModified(Graph graph) => this.OnGraphVariableModified?.Invoke(graph);

        /// <inheritdoc/>
        public List<(ulong graphid, GraphVariable variable)> GetAllVariables(ulong graphId)
        {
            var result = new List<(ulong, GraphVariable)>();

            foreach (GraphVariable variable in this.variables.GetEntities())
            {
                result.Add((0, variable));
            }

            GraphController controller = this.graphControllers.GetEntity(graphId);

            if (controller is not null)
            {
                foreach (GraphVariable variable in controller.Graph.Variables)
                {
                    result.Add((controller.Graph.Id, variable));
                }
            }

            return result;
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
                GraphController controller = this.graphControllers.GetEntity(graphId);

                if (controller is not null)
                {
                    return controller.Graph.Variables.Find(v => v.Id == variableId);
                }
                else
                {
                    Debug.LogWarning("Impossible to get variable, no controller found with id " + graphId);
                }

                return null;
            }
        }

        /// <inheritdoc/>
        public virtual GraphVariable CreateVariable(ulong graphId, string name, string type, string defaultValue, GraphVariableType variableType, string filter = "")
        {
            EntityCollection<GraphEntity> entities = null;
            GraphController controller = null;

            if (graphId == 0)
            {
                entities = this.variables;
            }
            else
            {
                controller = this.graphControllers.GetEntity(graphId);

                if (controller is not null)
                    entities = controller.Entities;
            }

            if (entities is not null)
            {
                GraphVariable variable = new()
                {
                    Name = name,
                    Type = string.IsNullOrEmpty(type) ? typeof(string).ToString() : type,
                    GraphVariableType = variableType
                };

                variable.Id = entities.Register(variable);
                variable.Data = defaultValue;
                variable.Filter = filter;

                controller?.Graph.Variables.Add(variable);

                Common.GraphEditor.NotifyViewSetEntity(graphId, variable);

                OnGraphVariableModified?.Invoke(GetGraph(graphId));

                return variable;
            }
            else
            {
                OnGraphVariableModified?.Invoke(GetGraph(graphId));
                Debug.LogError("Impossible to create variable");
                return null;
            }
        }

        /// <inheritdoc/>
        public virtual GraphVariable DeleteVariable(ulong graphId, ulong variableId)
        {
            EntityCollection<GraphEntity> entities = null;
            GraphController controller = null;

            if (graphId == 0)
            {
                entities = this.variables;
            }
            else
            {
                controller = this.graphControllers.GetEntity(graphId);

                if (controller is not null)
                    entities = controller.Entities;
            }

            if (entities is not null)
            {
                GraphVariable variable = entities.GetEntity<GraphVariable>(variableId);

                if (variable is null)
                {
                    Debug.LogError("Impossible to delete variable, no variable found with id " + variableId);

                    OnGraphVariableModified?.Invoke(GetGraph(graphId));
                    return null;
                }

                entities.Unregister(variableId);

                controller?.Graph.Variables.Remove(variable);

                Common.GraphEditor.NotifyViewDeleteEntity(graphId, variableId);

                OnGraphVariableModified?.Invoke(GetGraph(graphId));

                return variable;
            }
            else
            {
                Debug.LogError("Impossible to delete variable");

                OnGraphVariableModified?.Invoke(GetGraph(graphId));
                return null;
            }
        }

        /// <inheritdoc/>
        public virtual (GraphVariable, GraphVariable) SetVariable(ulong graphId, GraphVariable copy)
        {
            GraphVariable variable = null;
            GraphController controller = null;

            if (graphId == 0)
            {
                variable = this.variables.GetEntity<GraphVariable>(copy.Id);
            }
            else
            {
                controller = this.graphControllers.GetEntity(graphId);

                if (controller is null)
                    Debug.LogError("Impossible to set variable, no graph found with id " + graphId);
                else
                    variable = controller.Entities.GetEntity<GraphVariable>(copy.Id);
            }

            if (variable is null)
            {

                OnGraphVariableModified?.Invoke(GetGraph(graphId));
                Debug.LogError("Impossible to set variable, no variable found with id " + copy.Id);
                return (null, null);
            }
            else
            {
                if (!variable.ContentEquals(copy))
                {
                    var old = new GraphVariable(variable);

                    variable.SetFrom(copy);

                    if (old.Type != variable.Type)
                        this.OnVariableTypeChanged?.Invoke(graphId, variable.Id, variable.Type);

                    if (graphId == 0)
                        this.GlobalVariableChanged(variable.Id, GraphObjectSerializer.TryDeserialize(variable.Type, variable.Data));
                    else
                        controller.VariableChanged(false, variable.Id, GraphObjectSerializer.TryDeserialize(variable.Type, variable.Data));

                    Common.GraphEditor.NotifyViewSetEntity(graphId, variable);

                    OnGraphVariableModified?.Invoke(GetGraph(graphId));
                    return (old, new GraphVariable(variable));
                }
                else
                {

                    OnGraphVariableModified?.Invoke(GetGraph(graphId));
                    return (null, null);
                }
            }
        }

        /// <inheritdoc/>
        public void GlobalVariableChanged(ulong variableId, object value) => this.OnGlobalVariableChanged?.Invoke(variableId, value);

        /// <inheritdoc/>
        public void ResetGlobalVariableValues()
        {
            foreach (GraphVariable variable in this.variables.GetEntities())
            {
                this.GlobalVariableChanged(variable.Id, GraphObjectSerializer.TryDeserialize(variable.Type, variable.Data));
            }
        }

        #endregion

        #region Save and Load

        /// <inheritdoc/>
        public virtual string SaveEditor()
        {
            saveEditorMarker.Begin();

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
                save = JsonConvert.SerializeObject(data);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            saveEditorMarker.End();

            return save;
        }

        /// <inheritdoc/>
        public virtual void LoadEditor(string save)
        {
            loadEditorMarker.Begin();

            this.Reset();

            Common.GraphEditor.isLoading = true;

            try
            {
                GraphEditorData data = JsonConvert.DeserializeObject<GraphEditorData>(save);

                foreach ((ulong id, GraphVariable variable) in data.Variables)
                {
                    this.variables.Register(id, variable);
                    Common.GraphEditor.NotifyViewSetEntity(0, variable);
                }

                foreach ((GraphController controller, Graph graph) in data.Graphs.Select(c =>
                {
                    GraphController controller = new(c.Value);
                    this.graphControllers.Register(c.Key, controller);
                    return (controller, c.Value);
                }).ToList())
                {
                    controller.Load();

                    Common.GraphEditor.NotifyViewAddGraph(graph);
                }

                foreach (GraphController controller in this.graphControllers.GetEntities())
                {
                    controller.CheckAfterLoad();
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }

            loadEditorMarker.End();

            Common.GraphEditor.isLoading = false;

            foreach (GraphController graph in this.graphControllers.GetEntities().ToList())
            {
                OnGraphCreated?.Invoke(graph.Graph);
            }
        }

        public virtual void Reset()
        {
            Common.GraphEditor.isLoading = false;

            foreach (GraphVariable variable in this.variables.GetEntities().ToArray())
            {
                this.DeleteVariable(0, variable.Id);
            }

            foreach (GraphController graphController in this.graphControllers.GetEntities().ToArray())
            {
                // graph with sub graph will delete their sub graph instance controllers by themselves
                if (this.graphControllers.GetEntity(graphController.Graph.Id) is not null)
                    this.DeleteGraph(graphController.Graph.Id);
            }

            Debug.Assert(this.graphControllers.GetEntities().Count() == 0);

            this.graphControllers.Clear();

            LabelEnumMapper.ClearMapping();
        }

        #endregion

        public virtual void NotifyError(string message)
        {
            Debug.LogError(message);
        }
    }
}