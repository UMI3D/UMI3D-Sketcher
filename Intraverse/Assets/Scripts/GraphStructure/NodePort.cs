using System;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.graph
{
    /// <summary>
    /// Represents a port for a <see cref="AbstractGraphNode"/>.
    /// </summary>
    public class NodePort
    {
        #region Fields

        /// <summary>
        /// Unique id.
        /// </summary>
        public ulong Id;

        /// <summary>
        /// True is this port is connected to at least another.
        /// </summary>
        public bool HasConnection => connections.Count > 0;

        /// <summary>
        /// List all connections from this port to another.
        /// </summary>
        private readonly List<NodeConnection> connections = new List<NodeConnection>();

        /// <summary>
        /// References to the associated <see cref="AbstractGraphNode"/>.
        /// </summary>
        public AbstractGraphNode Node { get; private set; }

        /// <summary>
        /// Stores if the port is an input or output port.
        /// </summary>
        public NodePortType Type { get; private set; }

        /// <summary>
        /// True if this port can be connected to several other <see cref="NodePort"/>.
        /// </summary>
        private readonly bool acceptMultipleConnection = false;

        #endregion

        #region Methods

        /// <summary>
        /// Creates a new port for a <see cref="AbstractGraphNode"/>
        /// </summary>
        /// <param name="node"></param>
        /// <param name="type"></param>
        /// <param name="acceptMultipleConnection"></param>
        public NodePort(AbstractGraphNode node, NodePortType type, bool acceptMultipleConnection)
        {
            this.Type = type;
            this.Node = node;
            this.acceptMultipleConnection = acceptMultipleConnection;

            this.Id = GraphGeneratorId.GenerateNodePortID();
        }

        /// <summary>
        /// Connects this port to another if it is authorized.
        /// </summary>
        /// <param name="endPort"></param>
        /// <returns>(connection created if it is accepted; list of connections deleted if <see cref="acceptMultipleConnection"/> equals to false</returns>
        public (NodeConnection, List<NodeConnection>) ConnectTo(NodePort endPort)
        {
            NodeConnection newConnection = null;
            var connectionsDeleted = new List<NodeConnection>();
            try
            {
                bool alreadyExist = connections.Find(c => (c.startPort == this && c.endPort == endPort) || (c.endPort == this && c.startPort == endPort)) != null;

                if (alreadyExist)
                {
                    Debug.Log("A connection between these two nodes already exist. ");
                    return (null, connectionsDeleted);
                }

                newConnection = new NodeConnection(this, endPort);

                if (!acceptMultipleConnection)
                {
                    connectionsDeleted.AddRange(DeleteAllConnections());
                }

                if (!endPort.acceptMultipleConnection)
                {
                    connectionsDeleted.AddRange(endPort.DeleteAllConnections());
                }

                connections.Add(newConnection);
                endPort.connections.Add(newConnection);
                return (newConnection, connectionsDeleted);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }

            return (newConnection, connectionsDeleted);
        }

        /// <summary>
        /// Deletes all connection from this port
        /// </summary>
        /// <returns>All connections removed.</returns>
        public List<NodeConnection> DeleteAllConnections()
        {
            var removed = new List<NodeConnection>();
            foreach (NodeConnection connection in connections.ToArray())
            {
                removed.Add(connection);
                connection.Delete();
            }
            return removed;
        }

        /// <summary>
        /// Removes a connection from this port.
        /// </summary>
        /// <param name="connection"></param>
        public void RemoveConnection(NodeConnection connection)
        {
            if (!connections.Remove(connection))
            {
                Debug.Log("Connection to remove not found");
            }
        }

        /// <summary>
        /// Returns all <see cref="NodeConnection"/> from this port.
        /// </summary>
        /// <returns></returns>
        public List<NodeConnection> GetConnections()
        {
            return connections;
        }

        #endregion
    }

    public enum NodePortType { Input, Output }

}