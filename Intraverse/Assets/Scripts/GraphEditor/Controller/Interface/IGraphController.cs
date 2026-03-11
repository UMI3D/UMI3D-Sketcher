using Intraverse.Common;
using Intraverse.Common.Logging;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Controller
{
    public interface IGraphController
    {
        #region Properties

        /// <summary>
        /// Context of the graph, use for instance by "this" node.
        /// Context could the entity which has a graph instance for instance.
        /// </summary>
        object Context { get; set; }

        /// <summary>
        /// Associated model.
        /// </summary>
        Graph Graph { get; }

        /// <summary>
        /// Entities managed by the graph.
        /// </summary>
        EntityCollection<GraphEntity> Entities { get; }

        INodeBuilder NodeBuilder { get; }

        IGenericLogger Logger { get; }

        IInternalGraphEditorController Controller { get; }

        #endregion

        #region Events

        /// <summary>
        /// Raised when <see cref="Context"/> changes.
        /// </summary>
        event Action<object> OnContextChanged;

        /// <summary>
        /// Raised when graph is destroyed.
        /// </summary>
        event Action OnDelete;

        /// <summary>
        /// Raised when a local variable value is modified.
        /// Params : (variableId:ulong, newVariableValue:object)/
        /// </summary>
        event Action<ulong, object> OnLocalVariableChanged;

        /// <summary>
        /// Raised when a node is created.
        /// </summary>
        event Action<GraphNode> OnNodeCreated;

        /// <summary>
        /// Raised when a node is deleted.
        /// </summary>
        event Action<GraphNode> OnNodeDeleted;

        /// <summary>
        /// Raised when a link is created.
        /// </summary>
        event Action<GraphLink> OnLinkCreated;

        /// <summary>
        /// Raised when a link is deleted.
        /// </summary>
        event Action<GraphLink> OnLinkDeleted;

        /// <summary>
        /// Raised when a variable is created.
        /// </summary>
        event Action<GraphVariable> OnVariableCreated;

        /// <summary>
        /// Raised when a variable is created.
        /// </summary>
        event Action<GraphVariable> OnVariableDeleted;

        /// <summary>
        /// Raised when a variable is modified.
        /// </summary>
        event Action<GraphVariable> OnVariableModified;

        /// <summary>
        /// Raised when a Function is created.
        /// </summary>
        event Action<GraphFunction> OnFunctionCreated;

        /// <summary>
        /// Raised when a Function is created.
        /// </summary>
        event Action<GraphFunction> OnFunctionDeleted;

        /// <summary>
        /// Raised when a Function is modified.
        /// </summary>
        event Action<GraphFunction> OnFunctionModified;

        /// <summary>
        /// Occurs when a graph function is triggered, providing the function and its associated imputs.
        /// </summary>
        /// <remarks>
        /// This event is raised whenever a graph function is executed. Subscribers can use this event to 
        /// respond to the function being triggered and access the provided imputs.
        /// </remarks>
        event Action<GraphFunction, IEnumerable<object>> OnFunctionTriggered;

        /// <summary>
        /// Raised when a node anchor defaut value is set.
        /// </summary>
        event Action<GraphNode, GraphAnchor> OnNodeInputSet;

        /// <summary>
        /// Raised when controller is fully initialized.
        /// </summary>
        event Action OnStart;

        /// <summary>
        /// Raised every tick when the controller is alive.
        /// </summary>
        event Action OnUpdate;

        #endregion

        #region API

        /// <summary>
        /// List of all controllers for each <see cref="GraphNode"/> of the graph.
        /// </summary>
        public EntityCollection<INodeController> NodeControllers { get; }

        INodeController GetNodeController(ulong id);

        GraphLink CreateLink(ulong fromAnchorId, ulong toAnchorId, GraphLink baseLink = null);

        void CreateLinkFromSave(GraphLink originalLink);

        GraphNode CreateNode(string nodeTypeStr, Vector2 position, GraphNode baseNode = null);

        GraphNode CreateNodeFromSave(GraphNode node);

        List<(ulong, Vector2, Vector2)> MoveNodes(List<(ulong, Vector2)> positions);

        List<(ulong, Vector2, Vector2, string)> MoveNodesWithArg(List<(ulong, Vector2, string)> positions);

        (string, string) SetNodeInputValue(ulong nodeId, ulong anchorId, string value);

        GraphLink SetLink(GraphLink newLinkData);

        GraphLink DeleteLink(ulong linkId);

        (GraphNode[], GraphLink[]) DeleteNode(ulong nodeId);

        void Delete();

        /// <summary>
        /// Fills <paramref name="events"/> and <paramref name="globalVariables"/> with all global variables and events required by this graph and its sub graphs.
        /// </summary>
        /// <param name="globalVariables"></param>
        /// <param name="events"></param>
        void GetGlobalVariablesAndEventsDependency(HashSet<GraphVariable> globalVariables, HashSet<IntraverseEvent> events);

        /// <summary>
        /// Returns all <see cref="Graph"/> required to execute this graph (it includes all sub graphs uses and their own dependencies).
        /// </summary>
        /// <returns></returns>
        IEnumerable<Graph> GetGraphDependencies();

        /// <summary>
        /// Replace all the graph data (no the id) with <paramref name="graph"/>.
        /// </summary>
        /// <param name="graph"></param>
        void ReplaceGraph(Graph graph);

        #endregion

        #region Load

        void Load();

        void CheckAfterLoad();

        #endregion

        #region Entities

        ulong RegisterEntity(GraphEntity entity, bool force = false);

        void RegisterEntity(ulong id, GraphEntity entity);

        #endregion

        void Unregister(ulong id);

        #region Events handling

        void VariableChanged(bool isGlobalVariable, ulong variableId, object value);

        void OtherGraphVariableChanged(ulong graphId, ulong variableId, object value);

        void NotifyVariableCreated(GraphVariable variable);

        void NotifyVariableDeleted(GraphVariable variable);

        void NotifyVariableModified(GraphVariable variable);

        void NotifyLocalFunctionEnd(ulong functionId, IEnumerable<object> outputs);

        Task<FunctionCallingManager.FunctionCallOutputs> TriggerFunction(ulong functionId, IEnumerable<object> inputs);

        void ClearFunctionCalling(ulong? functionId);

        void NotifyUpdateEvent();

        #endregion
    }
}