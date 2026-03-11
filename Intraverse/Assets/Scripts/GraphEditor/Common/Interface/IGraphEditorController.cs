using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Common.Interface
{

    /// <summary>
    /// Base Controller for graph editor.
    /// </summary>
    public interface IGraphEditorController
    {
        #region Graph

        /// <summary>
        /// Get All existing <see cref="Graph"/>
        /// </summary>
        /// <returns></returns>
        List<Graph> GetAllGraphs();

        /// <summary>
        /// Get All existing template graph that can be use in a graph <see cref="Graph"/>
        /// </summary>
        /// <param name="id">id of the graph</param>
        /// <returns></returns>
        List<Graph> GetAllSubGraphsAvailableFor(ulong id);

        /// <summary>
        /// Creates a new <see cref="Graph"/>.
        /// </summary>
        /// <returns>Graph created</returns>
        Graph CreateGraph(string graphType);

        /// <summary>
        /// Returns <see cref="Graph"/> associated to <paramref name="id"/>.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Graph GetGraph(ulong id);

        /// <summary>
        /// Deletes <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <returns>Graph deleted</returns>
        Graph DeleteGraph(ulong graphId);

        /// <summary>
        /// Create a graph from a given template
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        Graph CreateFromTemplate(Graph template);

        /// <summary>
        /// Create a graph from a given template id
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        Graph CreateFromTemplate(ulong templateId);

        /// <summary>
        /// Duplicate a graph and its controller. To only copy a graph use <see cref="CreateFromTemplate(ulong)"/>.
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        Graph DuplicateGraph(ulong templateId);

        /// <summary>
        /// Returns all available <see cref="GraphNode"/>.
        /// </summary>
        /// <returns>(node name, node type, node template)</returns>
        IReadOnlyList<(string, string, GraphNode)> GetAllAvailableNodes(string graphType);

        /// <summary>
        /// Sets graph properties (data, type), not its links or nodes
        /// </summary>
        /// <param name="graph"></param>
        /// <returns>(Snapshot of the old graph, snapshot of the new graph)</returns>
        (Graph oldGraph, Graph newGraph) SetGraphProperties(Graph graph);

        public class GraphType
        {
            /// <summary>
            /// Sets the Graph.Type
            /// </summary>
            public string Type { get; set; }

            /// <summary>
            /// Graph type label for end user.
            /// </summary>
            public string Label { get; set; }

            /// <summary>
            /// A filter to limit the nodes that can be used in this type of graph. If null or empty, all nodes are allowed.
            /// </summary>
            public IReadOnlyList<string> NodeFilters { get; set; }

            /// <summary>
            /// Action called when a graph of this type is created to create default nodes or variables.
            /// </summary>
            public Action<Graph> InitGraph { get; set; }
        }

        /// <summary>
        /// Adds a new type of graph that can be created.
        /// </summary>
        void AddGraphType(GraphType graphType);

        /// <summary>
        /// Removes a new type of graph that can be created.
        /// </summary>
        void RemoveGraphType(string graphType);

        /// <summary>
        /// Returns all graph types that can be created.
        /// </summary>
        /// <param name="graphTypes"></param>
        IReadOnlyList<(string label, string type)> GetAllAvailableGraphTypes();

        #endregion

        #region Node

        /// <summary>
        /// Creates a new nodes from a node types inside <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="nodeTypes"></param>
        /// <param name="positions"></param>
        /// <param name="nodeTemplates"></param>
        IEnumerable<GraphNode> CreateNodes(ulong graphId, IEnumerable<string> nodeTypes, IEnumerable<Vector2> positions, IEnumerable<GraphNode> nodeTemplates);

        /// <summary>
        /// Creates a new nodes from a node types inside <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="nodeTypes"></param>
        /// <param name="positions"></param>
        IEnumerable<GraphNode> CreateNodes(ulong graphId, IEnumerable<string> nodeTypes, IEnumerable<Vector2> positions);

        /// <summary>
        /// Creates a new sub graph node inside <see cref="Graph"/> associated to <paramref name="graphId"/> and set it to <paramref name="templateId"/>
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="position"></param>
        /// <param name="templateId"></param>
        /// <returns></returns>
        GraphNode CreateSubGraphNode(ulong graphId, Vector2 position, ulong templateId);

        /// <summary>
        /// Create automatically a get variable node.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="position"></param>
        GraphNode CreateGetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable);

        /// <summary>
        /// Create automatically a set variable node.
        /// </summary
        /// <param name="graphId"></param>
        /// <param name="position"></param>
        GraphNode CreateSetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable);

        /// <summary>
        /// Create automatically a get variable node.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="position"></param>
        GraphNode CreateGetEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id);

        /// <summary>
        /// Create automatically a set variable node.
        /// </summary
        /// <param name="graphId"></param>
        /// <param name="position"></param>
        GraphNode CreateSetEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id);

        /// <summary>
        /// Creates a new start function node in the graph.
        /// </summary>
        /// <param name="graphId">The unique identifier of the graph where the node will be created.</param>
        /// <param name="position">The position of the node within the graph, specified as a 2D vector.</param>
        /// <param name="id">The event identifier associated with the start function node.</param>
        /// <returns>A <see cref="GraphNode"/> representing the newly created start function node.</returns>
        GraphNode CreateStartFunctionNode(ulong graphId, Vector2 position, ulong function);

        /// <summary>
        /// Creates a new end function node in the graph.
        /// </summary>
        /// <param name="graphId">The unique identifier of the graph where the node will be created.</param>
        /// <param name="position">The position of the node within the graph, specified as a 2D vector.</param>
        /// <param name="id">The event identifier associated with the end function node.</param>
        /// <returns>A <see cref="GraphNode"/> representing the newly created end function node.</returns>
        GraphNode CreateEndFunctionNode(ulong graphId, Vector2 position, ulong function);

        /// <summary>
        /// Deletes <see cref="GraphNode"/> associated to <paramref name="nodeIds"/> in <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="nodeIds"></param>
        /// <returns>(nodes deleted, links deleted)</returns>
        (GraphNode[], GraphLink[]) DeleteNodes(ulong graphId, params ulong[] nodeIds);

        /// <summary>
        /// Moves nodes of <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="positions"></param>
        /// <returns>A list of modified nodes (nodeId, oldPosition, newPosition)</returns>
        List<(ulong, Vector2, Vector2)> MoveNodes(ulong graphId, List<(ulong, Vector2)> positions);

        /// <summary>
        /// Moves nodes of <paramref name="graphId"/> with an argument.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="positions"></param>
        /// <returns>A list of modified nodes (nodeId, oldPosition, newPosition, argument)</returns>
        List<(ulong, Vector2, Vector2, string)> MoveNodesWithArg(ulong graphId, List<(ulong, Vector2, string)> positions);

        #endregion

        #region Anchor

        /// <summary>
        ///  Set a node input value
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="nodeId"></param>
        /// <param name="anchorId"></param>
        /// <param name="value"></param>
        /// <returns>(old value, new value)</returns>
        (string, string) SetNodeInputValue(ulong graphId, ulong nodeId, ulong anchorId, string value);

        #endregion

        #region Link

        /// <summary>
        /// Creates a link between to <see cref="GraphAnchor"/> inside <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="fromAnchorId"></param>
        /// <param name="toAnchorId"></param>
        GraphLink CreateLink(ulong graphId, ulong fromAnchorId, ulong toAnchorId);

        /// <summary>
        /// Deletes a <see cref="GraphLink"/> inside <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="linkId"></param>
        GraphLink DeleteLink(ulong graphId, ulong linkId);

        /// <summary>
        /// Modifies graph link properties
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="link"></param>
        /// <returns></returns>
        GraphLink SetLink(ulong graphId, GraphLink link);

        #endregion

        #region Variables

        /// <summary>
        /// Event to notify a global variable changed (variableId; value)
        /// </summary>
        void SubscribeOnGlobalVariableChanged(Action<ulong, object> onGlobalVariableChanged);

        void UnSubscribeOnGlobalVariableChanged(Action<ulong, object> onGlobalVariableChanged);

        /// <summary>
        /// Event to notify a variable type changed. (graphId, variableId, string type).
        /// </summary>
        void SubscribeOnVariableTypeChanged(Action<ulong, ulong, string> onVariableTypeChanged);

        void UnSubscribeOnVariableTypeChanged(Action<ulong, ulong, string> onVariableTypeChanged);

        /// <summary>
        /// Event to notify a variable was deleted (graphId, variableId);
        /// </summary>
        void SubscribeOnVariableDeleted(Action<ulong, ulong> onVariableDeleted);

        void UnSubscribeOnVariableDeleted(Action<ulong, ulong> onVariableDeleted);

        /// <summary>
        /// Returns all variables accessible for a <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <returns></returns>
        IReadOnlyList<(ulong graphid, GraphVariable variable)> GetAllVariables(ulong graphId);

        /// <summary>
        /// Get a <see cref="GraphVariable"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="variableId"></param>
        /// <returns></returns>
        GraphVariable GetVariable(ulong graphId, ulong variableId);

        /// <summary>
        /// Change global variable runtime value, not its stored data.
        /// </summary>
        /// <param name="variableId">Variable id</param>
        /// <param name="value">New value</param>
        void GlobalVariableChanged(ulong variableId, object value);

        /// <summary>
        /// Returns the current value of a global variable.
        /// </summary>
        /// <param name="variableId"></param>
        /// <returns></returns>
        object GetGlobalVariableValue(ulong variableId);

        /// <summary>
        /// Creates a new variable for <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId">If 0, create a global variable</param>
        /// <param name="defaultValue">Serialized default value</param>
        /// <returns>Variable created</returns>
        GraphVariable CreateVariable(ulong graphId, GraphVariable template, string defaultValue);

        /// <summary>
        /// Deletes global variable associated to <paramref name="variableId"/>.
        /// </summary>
        /// <param name="graphId">0 to delete a global variable</param>
        /// <param name="variableId"></param>
        /// <returns></returns>
        GraphVariable DeleteVariable(ulong graphId, ulong variableId);

        /// <summary>
        /// Sets variable data.
        /// </summary>
        /// <param name="graphId">If 0 set variable data for a global variable.</param>
        /// <param name="variable"></param>
        /// <returns>(snapshot of variable before being modified, snapshot of variable after being modified)</returns>
        (GraphVariable, GraphVariable) SetVariable(ulong graphId, GraphVariable variable);

        /// <summary>
        /// Reset all global variables to their default values
        /// </summary>
        void ResetGlobalVariableValues();

        /// <summary>
        /// Reset the collection of GameObject created by the graph.
        /// </summary>
        void ResetGameObjectCreatedByTheGraph();

        #endregion

        #region Functions

        IReadOnlyList<(ulong graphid, GraphFunction function)> GetAllFunctions(ulong graphId);

        /// <summary>
        /// Creates a new graph function for <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId">The unique identifier of the graph to which the function will be added.</param>
        /// <param name="template">The template used to define the structure and behavior of the new graph function. Cannot be null.</param>
        /// <param name="defaultValue">The default value to initialize the graph function with. Cannot be null or empty.</param>
        /// <returns>A <see cref="GraphFunction"/> instance representing the newly created graph function.</returns>
        GraphFunction CreateGraphFunction(ulong graphId, GraphFunction template, string defaultValue);

        /// <summary>
        /// Deletes a graph function associated to <paramref name="functionId"/> in <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId">The unique identifier of the graph.</param>
        /// <param name="functionId">The unique identifier of the function.</param>
        /// <returns></returns>
        GraphFunction DeleteGraphFunction(ulong graphId, ulong functionId);

        (GraphFunction, GraphFunction) SetGraphFunction(ulong graphId, GraphFunction variable);
        #endregion

        #region Save and load

        bool IsLoading { get; set; }

        event Action OnLoadingFinished;

        void Reset(bool resetGraphUpdater);

        /// <summary>
        /// Returns a serialized data which stores the current state of the whole graphEditor;
        /// </summary>
        /// <returns></returns>
        string SaveEditor(bool indent = true);

        /// <summary>
        /// Resets and loads the editor from a serialized data <paramref name="save"/>.
        /// </summary>
        /// <param name="save"></param>
        void LoadEditor(string save);

        void Clear();

        #endregion

        #region Import & Export

        /// <summary>
        /// Import graph from files and all their dependencies.
        /// </summary>
        /// <param name="paths"></param>
        /// <returns></returns>
        Task ImportGraphAsync(IEnumerable<string> paths);

        /// <summary>
        /// Import a graph content from a save and all its dependencies.
        /// </summary>
        /// <param name="graph"></param>
        /// <returns>The id of the imported graph</returns>
        ulong ImportGraph(GraphSaveData graph);

        /// <summary>
        /// Exports a graph to a file.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="path"></param>
        /// <param name="onFinish"></param>
        /// <returns></returns>
        Task ExportGraphAsync(ulong graphId, string path, Action<bool> onFinish);

        /// <summary>
        /// Replaces a graph by a graph file.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="path"></param>
        /// <param name="onFinish"></param>
        /// <returns></returns>
        Task ReplaceGraphAsync(ulong graphId, string path, Action<bool> onFinish);

        /// <summary>
        /// Replaces the content of graph associated to <paramref name="graphId"/> by the content of <paramref name="data"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        bool ReplaceGraph(ulong graphId, GraphSaveData data);

        #endregion

        #region Views & Notifications

        void RegisterView(IGraphEditorView editorView);

        void UnregisterView(IGraphEditorView editorView);

        void NotifyError(string message);

        void NotifyViewGraphFlow(ulong graphId, ulong anchorId);

        void NotifyViewSetEntity(ulong graphId, GraphEntity entity);

        void NotifyViewDeleteEntity(ulong graphId, ulong entityId);

        void NotifyViewAddGraph(Graph graph);

        void NotifyViewDeleteGraph(Graph graph);

        void NotifyViewSetGraphProperties(Graph graph);

        #endregion
    }
}
