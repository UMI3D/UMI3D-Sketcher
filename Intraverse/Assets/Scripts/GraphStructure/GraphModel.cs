using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace dtm.graph
{
    /// <summary>
    /// This class provides a graph structure.
    /// </summary>
    public class GraphModel
    {
        #region Fields

        /// <summary>
        /// Unique id for a graph.
        /// </summary>
        public ulong Id { get; private set; }

        /// <summary>
        /// Stores all <see cref="AbstractGraphNode"/> of the graph (key : node.id, node).
        /// </summary>
        private readonly Dictionary<ulong, AbstractGraphNode> nodes = new Dictionary<ulong, AbstractGraphNode>();

        /// <summary>
        /// Stores all <see cref="NodeConnection"/> of the graph (key : connection.id, connection)
        /// </summary>
        private readonly Dictionary<ulong, NodeConnection> connections = new Dictionary<ulong, NodeConnection>();

        /// <summary>
        /// Size of the graph container.
        /// </summary
        private Vector2 graphSize;

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new graph.
        /// </summary>
        /// <param name="graphSize"></param>
        public GraphModel(Vector2 graphSize)
        {
            this.Id = GraphGeneratorId.GenerateGraphModelID();
            this.graphSize = graphSize;
        }

        /// <summary>
        /// Constructs a new graph from an <see cref="GraphModelInformation"/>.
        /// </summary>
        /// <param name="information"></param>
        /// <param name="recreateNodeFromInformation">If true will recreate all nodes and connections from data stored in information.</param>
        public GraphModel(GraphModelInformation information, bool recreateNodeFromInformation = true)
        {
            this.Id = Convert.ToUInt64(information.id);
            GraphGeneratorId.graphIds.Add(this.Id);
            this.graphSize = information.graphSize;

            if (recreateNodeFromInformation)
                RecreateNodesAndConnectionFromSave(information);
        }

        /// <summary>
        /// Load all nodes and their connections from an information in this graph.
        /// </summary>
        /// <param name="information"></param>
        /// <returns>All <see cref="NodeConnection"/> created.</returns>
        protected List<NodeConnection> RecreateNodesAndConnectionFromSave(GraphModelInformation information)
        {
            foreach (AbstractGraphNodeInformation nodeInformation in information.nodes)
            {
                var nodeType = Type.GetType(nodeInformation.nodeType);
                if (nodeType != null)
                {
                    var node = (AbstractGraphNode)Activator.CreateInstance(nodeType, this, nodeInformation);
                    AddNode(node);
                }
                else
                {
                    Debug.LogError("Impossible to load node, type not found " + nodeInformation.nodeType);
                }
            }
            var connections = new List<NodeConnection>();

            foreach (NodeConnectionInformation connectionInformation in information.connections)
            {
                AbstractGraphNode startNode = null, endNode = null;
                NodePort startPort = null, endPort = null;

                startNode = GetNode(Convert.ToUInt64(connectionInformation.startNodeId));
                endNode = GetNode(Convert.ToUInt64(connectionInformation.endNodeId));

                if (startNode == null || endNode == null)
                {
                    Debug.LogError("Impossible to find nodes associated to this connection " + connectionInformation.startNodeId + " and " + connectionInformation.endNodeId);
                    continue;
                }

                startPort = startNode.GetPort(Convert.ToUInt64(connectionInformation.startPortId));
                endPort = endNode.GetPort(Convert.ToUInt64(connectionInformation.endPortId));
                if (startNode == null || endPort == null)
                {
                    Debug.LogError("Impossible to find ports associated to this connection");
                    continue;
                }

                NodeConnection co = startNode.ConnectTo(startPort, endPort).Item1;
                co.SetIsDisplayedStraight(connectionInformation.isDisplayedStraight);

                if (co != null)
                    connections.Add(co);
            }

            return connections;
        }

        /// <summary>
        /// Deletes the goal and all its nodes.
        /// </summary>
        public virtual void Delete()
        {
            foreach (AbstractGraphNode node in nodes.Values.ToList())
                node.Delete();
        }

        /// <summary>
        /// Adds a node to the graph.
        /// </summary>
        /// <param name="node"></param>
        public void AddNode(AbstractGraphNode node)
        {
            if (!nodes.ContainsKey(node.Id))
            {
                nodes.Add(node.Id, node);
            }
            else
            {
                throw new ImpossibleToAddNodeToGraphException("This node already exists in the graph.");
            }
        }

        /// <summary>
        /// Deletes a node from the graph.
        /// </summary>
        /// <param name="node"></param>
        public void DeleteNode(AbstractGraphNode node)
        {
            if (!nodes.ContainsKey(node.Id))
            {
                Debug.Log("Try to delete a node not stored by the graph manager, should not happen.");
            }
            else
            {
                nodes.Remove(node.Id);
            }
        }

        /// <summary>
        /// Gets a <see cref="AbstractGraphNode"/> with its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AbstractGraphNode GetNode(ulong id)
        {
            if (nodes.ContainsKey(id))
                return nodes[id];
            else
                return null;
        }

        /// <summary>
        /// Returns all nodes of the graph.
        /// </summary>
        /// <returns></returns>
        public List<AbstractGraphNode> GetNodes()
        {
            return nodes.Values.ToList();
        }

        /// <summary>
        /// Get a serializable object which describes all graph data.
        /// </summary>
        /// <returns></returns>
        public virtual GraphModelInformation GetInformation()
        {
            var nodesData = new List<AbstractGraphNodeInformation>();
            var connectionData = new Dictionary<ulong, NodeConnectionInformation>();
            var connectionInformation = new List<NodeConnectionInformation>();

            foreach (AbstractGraphNode node in nodes.Values)
            {
                nodesData.Add(node.GetInformationForUI());
            }

            foreach (NodeConnection connection in connections.Values)
                connectionInformation.Add(connection.GetInformation());

            var information = new GraphModelInformation
            {
                id = this.Id.ToString(),
                graphSize = graphSize,
                nodes = nodesData,
                connections = connectionInformation,
            };

            return information;
        }

        /// <summary>
        /// Registers a new <see cref="NodeConnection"/> to its <see cref="GraphModel"/>.
        /// </summary>
        /// <param name="connection"></param>
        internal void RegisterNodeConnection(NodeConnection connection)
        {
            if (!connections.ContainsKey(connection.Id))
                connections.Add(connection.Id, connection);
            else
                Debug.LogError("Internal error : impossible to register NodeConnection because a connection with this id was already resgistered : " + connection.Id);
        }

        /// <summary>
        /// Unregisters a <see cref="NodeConnection"/> from its <see cref="GraphModel"/>.
        /// </summary>
        /// <param name="connection"></param>
        internal void UnregisterNodeConnection(NodeConnection connection)
        {
            if (connections.ContainsKey(connection.Id))
                connections.Remove(connection.Id);
            else
                Debug.LogError("Internal error : impossible to unregister NodeConnection because no connection found with this id : " + connection.Id);
        }

        /// <summary>
        /// Gets a <see cref="NodeConnection"/> from its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public NodeConnection GetNodeConnection(ulong id)
        {
            NodeConnection co = null;

            if (connections.ContainsKey(id))
                co = connections[id];
            else
                Debug.LogError("Impossible to find a node connection with this id " + id);

            return co;
        }

        #endregion

        #region Exception

        public class ImpossibleToAddNodeToGraphException : Exception
        {
            public ImpossibleToAddNodeToGraphException(string message) : base(message)
            {
            }
        }

        #endregion
    }

    /// <summary>
    ///  Serializable class to save data about a <see cref="GraphModel"/>.
    /// </summary>
    public class GraphModelInformation : JsonEntity
    {
        public string id = string.Empty;

        public SerializableVector2 graphSize = Vector2.zero;

        public List<AbstractGraphNodeInformation> nodes = new List<AbstractGraphNodeInformation>();

        public List<NodeConnectionInformation> connections = new List<NodeConnectionInformation>();
    }
}

