using dtm.graph;
using dtm.graphview.manipulator;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview
{
    /// <summary>
    /// This class represents teh view of <see cref="NodePort"/>.
    /// </summary>
    public class NodePortView
    {
        #region Fields

        /// <summary>
        /// Unique id, same as its related <see cref="NodePort"/>.
        /// </summary>
        public ulong Id;

        /// <summary>
        /// List all connections from this port to another by ids.
        /// </summary>
        private readonly Dictionary<ulong, NodeConnectionView> connections = new Dictionary<ulong, NodeConnectionView>();

        /// <summary>
        /// Visualement which represents the port. 
        /// </summary>
        private readonly VisualElement element;

        /// <summary>
        /// References to the associated <see cref="AbstractGraphNodeView"/>.
        /// </summary>
        public AbstractGraphNodeView Node { get; private set; }

        /// <summary>
        /// Stores if the port is an input or output port.
        /// </summary>
        public NodePortType Type { get; private set; }


        public NodePortView(ulong id, AbstractGraphNodeView node, VisualElement element, NodePortType type)
        {
            this.element = element;
            Debug.Assert(this.element != null);
            element.AddManipulator(new PortManipulator(this, MouseButton.LeftMouse));

            this.Node = node;
            this.Id = id;
            this.Type = type;
        }

        /// <summary>
        /// Draws all connections from this port.
        /// </summary>
        public void Draw()
        {
            foreach (NodeConnectionView connection in connections.Values)
                connection.Draw();
        }

        /// <summary>
        /// Connects this port to another if it is authorized.
        /// </summary>
        /// <param name="endPort"></param>
        public void ConnectTo(ulong connectionId, NodePortView endPort)
        {
            var newConnection = new NodeConnectionView(connectionId, this, endPort);

            connections.Add(connectionId, newConnection);
            endPort.connections.Add(connectionId, newConnection);
        }

        /// <summary>
        /// Deletes all connection from this port
        /// </summary>
        public void DeleteAllConnections()
        {
            foreach (NodeConnectionView connection in connections.Values.ToArray())
                connection.Delete();
        }

        public void RemoveConnection(ulong connectionId)
        {
            if (!connections.ContainsKey(connectionId))
            {
                UnityEngine.Debug.Log("Connection to remove not found");
            }
            else
            {
                connections.Remove(connectionId);
            }
        }

        #region Getter
        public Vector2 GetWordCenter()
        {
            return element.worldBound.center;
        }

        public List<NodeConnectionView> GetConnections()
        {
            return connections.Values.ToList();
        }

        public VisualElement GetElement()
        {
            return element;
        }

        #endregion

        #endregion
    }
}
