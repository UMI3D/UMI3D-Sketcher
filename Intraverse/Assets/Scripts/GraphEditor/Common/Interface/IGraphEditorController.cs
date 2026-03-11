using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using UnityEngine;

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
        List<Graph> GetAllSubGraphsAvailabeFor(ulong id);

        /// <summary>
        /// Creates a new <see cref="Graph"/>.
        /// </summary>
        /// <returns>Graph created</returns>
        Graph CreateGraph();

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
        /// Returns all available <see cref="GraphNode"/>
        /// </summary>
        /// <returns>(node name, node type)</returns>
        IReadOnlyList<(string, string)> GetAllAvailableNodes();

        /// <summary>
        /// Sets graph properties (data, type), not its links or nodes
        /// </summary>
        /// <param name="graph"></param>
        /// <returns>(Snapshot of the old graph, snaphsot of the new graph)</returns>
        (Graph oldGraph, Graph newGraph) SetGraphProperties(Graph graph);

        #endregion

        #region Node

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

        #endregion

        #region Variables

        /// <summary>
        /// Event to notify a global variable changed (variableId; value)
        /// </summary>
        event Action<ulong, object> OnGlobalVariableChanged;

        /// <summary>
        /// Event to notify a variable type changed. (graphId, variableId, string type).
        /// </summary>
        event Action<ulong, ulong, string> OnVariableTypeChanged;

        /// <summary>
        /// Returns all variables accessible for a <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId"></param>
        /// <returns></returns>
        List<(ulong graphid, GraphVariable variable)> GetAllVariables(ulong graphId);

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
        /// Creates a new variable for <see cref="Graph"/> associated to <paramref name="graphId"/>.
        /// </summary>
        /// <param name="graphId">If 0, create a global variable</param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="defaultValue">Serialized default value</param>
        /// <param name="filter">Optional extra to constraint type to some values, <see cref="GraphEditorFilter"/></param>
        /// <returns>Variable created</returns>
        GraphVariable CreateVariable(ulong graphId, string name, string type, string defaultValue, GraphVariableType variableType, string filter = "");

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

        #endregion

        #region Save and load

        /// <summary>
        /// Returns a serialized data which stores the current state of the whole graphEditor;
        /// </summary>
        /// <returns></returns>
        string SaveEditor();

        /// <summary>
        /// Resets and loads the editor from a serialized data <paramref name="save"/>.
        /// </summary>
        /// <param name="save"></param>
        void LoadEditor(string save);

        #endregion

        #region Error

        void NotifyError(string message);

        #endregion
    }
}
