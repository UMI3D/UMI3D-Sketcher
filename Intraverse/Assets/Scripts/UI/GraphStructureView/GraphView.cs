using dtm.graph;
using dtm.graphview.manipulator;
using dtm.graphview.visualelement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview
{
    /// <summary>
    /// This class is responsible for displaying a <see cref="GraphModel"/>.
    /// </summary>
    public class GraphView
    {
        #region Fields

        /// <summary>
        /// Stores all nodes of the graph by id.
        /// </summary>
        private readonly Dictionary<ulong, AbstractGraphNodeView> nodes = new Dictionary<ulong, AbstractGraphNodeView>();

        /// <summary>
        /// Stores all <see cref="NodeConnectionView"/> of the graph;
        /// </summary>
        private readonly Dictionary<ulong, NodeConnectionView> connections = new Dictionary<ulong, NodeConnectionView>();

        /// <summary>
        /// Unique id, it is same as its related <see cref="GraphModel"/>.
        /// </summary>
        public ulong Id { get; set; }

        #region UI

        /// <summary>
        /// VisualElement which contains all nodes' VisualElements.
        /// </summary>
        public GridElement Container { get; protected set; }

        /// <summary>
        /// Windows which has this graph.
        /// </summary>
        public GraphEditorWindow Window { get; private set; }

        #endregion

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a graph view from a <see cref="GraphModelInformation"/>.
        /// </summary>
        /// <param name="information"></param>
        public GraphView(GraphModelInformation information, GraphEditorWindow window, bool recreateNodeFromSave = false)
        {
            this.Id = Convert.ToUInt64(information.id);
            this.Window = window;
            InitUI(information.graphSize);

            if (!recreateNodeFromSave)
                return;

            foreach (AbstractGraphNodeInformation nodeInformation in information.nodes)
            {
                string nodeTypeStr = "dtm.process.view.nodes." + nodeInformation.nodeType.Split('.').Last() + "View";

                var nodeType = Type.GetType(nodeTypeStr);
                if (nodeType != null)
                {
                    var node = (AbstractGraphNodeView)Activator.CreateInstance(nodeType, this, nodeInformation);
                    AddNode(node);
                }
                else
                {
                    Debug.LogError("Impossible to load node, type not found " + nodeTypeStr);
                }
            }

            foreach (NodeConnectionInformation connectionInformation in information.connections)
            {
                AbstractGraphNodeView startNode = null, endNode = null;
                NodePortView startPort = null, endPort = null;

                startNode = GetNode(Convert.ToUInt64(connectionInformation.startNodeId));
                endNode = GetNode(Convert.ToUInt64(connectionInformation.endNodeId));

                if (startNode == null || endNode == null)
                {
                    Debug.LogError("Impossible to find nodes associated to this connection " + connectionInformation.startNodeId + " and " + connectionInformation.endNodeId);
                    return;
                }

                startPort = startNode.GetPort(Convert.ToUInt64(connectionInformation.startPortId));
                endPort = endNode.GetPort(Convert.ToUInt64(connectionInformation.endPortId));
                if (startNode == null || endPort == null)
                {
                    Debug.LogError("Impossible to find ports associated to this connection");
                    return;
                }

                startNode.ConnectTo(System.Convert.ToUInt64(connectionInformation.id), startPort, endPort);
            }
        }

        /// <summary>
        /// Creates the UI of the graph.
        /// <pare
        /// <param name="graphSize">Size of <see cref="Container"/></param>
        private void InitUI(Vector2 graphSize)
        {
            Container = new GridElement(50, 5, Color.blue, Color.red);
            Container.style.width = graphSize.x;
            Container.style.height = graphSize.y;
            Container.style.position = Position.Absolute;
            Container.AddManipulator(new MoveElementManipulator(MouseButton.MiddleMouse));
        }

        /// <summary>
        /// Adds a node to the graph.
        /// </summary>
        /// <param name="node"></param>
        public void AddNode(AbstractGraphNodeView node)
        {
            if (!nodes.ContainsKey(node.Id))
            {
                nodes.Add(node.Id, node);
                Container.Add(node.GetVisualElement());
                node.Draw();
            }
            else
            {
                throw new ImpossibleToAddNodeToGraphException("This node already exists in the graph.");
            }
        }


        /// <summary>
        /// Removes node from the graph.
        /// </summary>
        /// <param name="nodeId"></param>
        public void RemoveNode(ulong nodeId)
        {
            if (!nodes.ContainsKey(nodeId))
            {
                Debug.Log("Try to delete a node not stored by the graph manager, should not happen.");
            }
            else
            {
                nodes.Remove(nodeId);
            }
        }

        /// <summary>
        /// Gets a node from its id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AbstractGraphNodeView GetNode(ulong id)
        {
            if (nodes.ContainsKey(id))
                return nodes[id];
            else return null;
        }

        /// <summary>
        /// Registers a new <see cref="NodeConnectionView"/> to its <see cref="GraphView"/>.
        /// </summary>
        /// <param name="connection"></param>
        internal void RegisterNodeConnection(NodeConnectionView connection)
        {
            if (!connections.ContainsKey(connection.Id))
                connections.Add(connection.Id, connection);
            else
                Debug.LogError("Internal error : impossible to register NodeConnectionView because a connection with this id was already resgistered : " + connection.Id);
        }

        /// <summary>
        /// Unregisters a <see cref="NodeConnectionView"/> from its <see cref="GraphView"/>.
        /// </summary>
        /// <param name="connection"></param>
        internal void UnregisterNodeConnection(NodeConnectionView connection)
        {
            if (connections.ContainsKey(connection.Id))
                connections.Remove(connection.Id);
            else
                Debug.LogError("Internal error : impossible to unregister NodeConnectionView because no connection found with this id : " + connection.Id);
        }

        /// <summary>
        /// Gets a <see cref="NodeConnectionView"/> from its id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public NodeConnectionView GetNodeConnection(ulong id)
        {
            NodeConnectionView co = null;

            if (connections.ContainsKey(id))
                co = connections[id];
            else
                Debug.LogError("Impossible to find a node connection view with this id " + id);

            return co;
        }


        /// <summary>
        /// Hides the graph UI.
        /// </summary>
        public void Hide()
        {
            Container.RemoveFromHierarchy();
        }

        /// <summary>
        /// Gets all nodes of the graph.
        /// </summary>
        /// <returns></returns>
        public List<AbstractGraphNodeView> GetNodes()
        {
            return nodes.Values.ToList();
        }

        /// <summary>
        /// Redraws all nodes the next frame.
        /// </summary>
        public void RefreshView()
        {
            GraphNodeResources.StartCoroutine(RefreshViewCoroutine());
        }

        private IEnumerator RefreshViewCoroutine()
        {
            yield return null;
            foreach (AbstractGraphNodeView node in nodes.Values)
                node.Draw();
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
}

