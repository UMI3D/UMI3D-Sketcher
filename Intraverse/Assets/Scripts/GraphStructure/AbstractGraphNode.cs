using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.graph
{
    /// <summary>
    /// This class provides a node structure for a <see cref="GraphModel"/>.
    /// </summary>
    public abstract class AbstractGraphNode
    {
        #region Fields

        /// <summary>
        /// Unique id for node.
        /// </summary>
        public ulong Id { get; private set; }

        /// <summary>
        /// Position of the node in the graph.
        /// </summary>
        public Vector2 position;

        /// <summary>
        /// List of input ports.
        /// </summary>
        protected List<NodePort> inputPorts;

        /// <summary>
        /// List of output ports.
        /// </summary>
        protected List<NodePort> outputPorts;

        /// <summary>
        /// Reference to the graph which owns this node.
        /// </summary>
        protected GraphModel graph;

        /// <summary>
        /// Getter for <see cref="graph"/>.
        /// </summary>
        public GraphModel Graph => graph;

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new node.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        public AbstractGraphNode(GraphModel graph, Vector2 position)
        {
            this.graph = graph;
            this.position = position;
            this.Id = GraphGeneratorId.GenerateNodeModelID();

            InitPorts(null);
        }

        /// <summary>
        /// Constructs a new node from an information.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        public AbstractGraphNode(GraphModel graph, AbstractGraphNodeInformation information)
        {
            this.graph = graph;
            this.position = information.position;
            this.Id = Convert.ToUInt64(information.id);
            GraphGeneratorId.nodeIds.Add(this.Id);

            InitPorts(information);

            Debug.Assert(inputPorts != null, "InputPorts must be initialized in InitPorts() function.");
            Debug.Assert(outputPorts != null, "OutputPorts must be initialized in InitPorts() function.");

            Debug.Assert(inputPorts.Count == information.inputPortIds.Count, inputPorts.Count + " vs " + information.inputPortIds.Count);
            for (int i = 0; i < inputPorts.Count; i++)
            {
                inputPorts[i].Id = Convert.ToUInt64(information.inputPortIds[i]);
            }

            Debug.Assert(outputPorts.Count == information.outputPortIds.Count, "Number of ports " + outputPorts.Count + " whereas " + information.outputPortIds.Count + " were saved");
            for (int i = 0; i < outputPorts.Count; i++)
            {
                outputPorts[i].Id = Convert.ToUInt64(information.outputPortIds[i]);
            }
        }

        /// <summary>
        /// Creates a connection between the node which has the start port and the node which has the  end port.
        /// Pre condition :
        ///     - startPort and endPort are not null.
        ///     - this must have either startPort and endPort.
        ///     - startPort.Type and endPort.Type must be different.
        /// </summary>
        /// <param name="portA"></param>
        /// <param name="portB"></param>
        /// <returns><returns>(connection created if it is accepted; list of connections deleted/returns>
        public (NodeConnection, List<NodeConnection>) ConnectTo(NodePort portA, NodePort portB)
        {
            NodeConnection connection = null;
            var deleted = new List<NodeConnection>();

            if (portA == null || portB == null)
            {
                throw new ImpossibleToCreateNodeConnection(portA, portB, " at least one port is null.");
            }
            else if (portA.Type == portB.Type)
            {
                throw new ImpossibleToCreateNodeConnection(portA, portB, "same port types.");
            }
            else if (!inputPorts.Contains(portA) && !outputPorts.Contains(portB) && !inputPorts.Contains(portB) && !outputPorts.Contains(portA))
            {
                throw new ImpossibleToCreateNodeConnection(portA, portB, GetType() + "-" + Id + " does not have either startPort or endPort");
            }
            else
            {
                (connection, deleted) = portA.ConnectTo(portB);
            }

            return (connection, deleted);
        }

        /// <summary>
        /// Deletes the node.
        /// </summary>
        public virtual void Delete()
        {
            graph.DeleteNode(this);

            foreach (NodePort port in inputPorts)
                port.DeleteAllConnections();

            foreach (NodePort port in outputPorts)
                port.DeleteAllConnections();

            Clear();

            GraphGeneratorId.nodeIds.Remove(this.Id);
        }

        /// <summary>
        /// Clear all specific data.
        /// </summary>
        protected abstract void Clear();

        /// <summary>
        /// Used to init <see cref="inputPorts"/> and <see cref="outputPorts"/>. 
        /// Warning <paramref name="information"/> can be null if the node is created at runtime.
        /// </summary>
        public abstract void InitPorts(AbstractGraphNodeInformation information);

        /// <summary>
        /// Returns a copy of this node. Can return null if the node is not clonable.
        /// </summary>
        /// <returns></returns>
        public abstract AbstractGraphNode Clone();

        #region Getters and setters

        /// <summary>
        /// Returns all inputPorts.
        /// </summary>
        /// <returns></returns>
        public List<NodePort> GetInputPorts()
        {
            return inputPorts;
        }

        /// <summary>
        /// Returns all outputPorts.
        /// </summary>
        /// <returns></returns>
        public List<NodePort> GetOutputPorts()
        {
            return outputPorts;
        }

        /// <summary>
        /// Returns a <see cref="NodePort"/> from this id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public NodePort GetPort(ulong id)
        {
            NodePort port = inputPorts.Find(p => p.Id == id);

            if (port == null)
                port = outputPorts.Find(p => p.Id == id);

            return port;
        }

        /// <summary>
        /// Fills the information fields with data from this node.
        /// </summary>
        /// <param name="information"></param>
        protected virtual void SetNodeInformation(AbstractGraphNodeInformation information, bool isForUI)
        {
            information.id = Id.ToString();
            information.position = position;
            information.nodeType = GetType().ToString();

            var inputIds = new List<string>();
            var outputIds = new List<string>();

            foreach (NodePort p in inputPorts)
                inputIds.Add(p.Id.ToString());

            foreach (NodePort p in outputPorts)
                outputIds.Add(p.Id.ToString());

            information.inputPortIds = inputIds;
            information.outputPortIds = outputIds;
        }

        /// <summary>
        /// Returns a JSON which describes the node for Sketcher. 
        /// </summary>
        /// <returns></returns>
        public abstract AbstractGraphNodeInformation GetInformationForUI();

        /// <summary>
        /// Returns a JSON which describes the node to save it.
        /// </summary>
        /// <returns></returns>
        public abstract AbstractGraphNodeInformation GetInformation();

        /// <summary>
        /// Sets the position of the node and draw it.
        /// </summary>
        /// <param name="position"></param>
        public void SetPosition(Vector2 position)
        {
            this.position = position;
        }

        #endregion

        #region Exception

        public class WrongInformationReceivedToCreateNodeException : System.Exception
        {
            public WrongInformationReceivedToCreateNodeException(System.Type expectedType, System.Type typeReceived)
                : base("This node can only be created from a " + expectedType + " not a " + typeReceived + ".")
            {
            }
        }

        public class ImpossibleToCreateNodeConnection : Exception
        {
            public ImpossibleToCreateNodeConnection(NodePort startPort, NodePort endPort, string message) : base("Impossible to create a connection between " + startPort.Node.GetType() + " and " +
                endPort.Node.GetType() + " : " + message)
            {
            }
        }

        #endregion

        #endregion
    }

    /// <summary>
    /// Serializable class to save data about a <see cref="AbstractGraphNode"/>.
    /// </summary>
    public class AbstractGraphNodeInformation : JsonEntity
    {
        public string id = string.Empty;

        public string nodeType = string.Empty;

        public SerializableVector2 position = Vector2.zero;

        public List<string> inputPortIds = new List<string>();

        public List<string> outputPortIds = new List<string>();
    }
}