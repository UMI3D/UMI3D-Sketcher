using dtm.graph;
using Gfi.Utils.Json;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    /// <summary>
    /// This class is a node for Process Editor of Dreamtime.
    /// </summary>
    public abstract class AbstractProcessNode : AbstractGraphNode
    {
        /// <summary>
        /// Can the node be deleted in the Sketcher.
        /// </summary>
        public bool canBeDeleted = true;

        /// <summary>
        /// Constructs a new node.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        protected AbstractProcessNode(GraphModel graph, Vector2 position, bool sendNodeCreatedEvent) : base(graph, position)
        {
            if (sendNodeCreatedEvent)
                PlayAPI.onProcessNodeCreated?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
        }

        /// <summary>
        /// Constructs a new node from an <see cref="AbstractGraphNodeInformation"/>.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        protected AbstractProcessNode(GraphModel graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is ProcessNodeInformation processNodeInformation)
            {
                SetParametersFromInformation(processNodeInformation);

                PlayAPI.onProcessNodeCreated?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(ProcessNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// Set all parameters of the node from a an information.
        /// </summary>
        /// <param name="information"></param>
        public abstract void SetParametersFromInformation(AbstractGraphNodeInformation information);

        /// <summary>
        /// Handles messages received from SketchAPI to update some data.
        /// </summary>
        /// <param name="message"></param>
        public abstract void ReceiveMessage(ProcessNodeMessage message);

        /// <summary>
        /// Returns the next nodes which will be used for goal simulation. Can be override for specific node. 
        /// To get the real next nodes, <see cref="AbstractProcessNode.GetRealNextNodes"/>
        /// </summary>
        /// <returns></returns>
        public virtual List<AbstractProcessNode> GetNextNodes()
        {
            var res = new List<AbstractProcessNode>();
            foreach (NodePort port in outputPorts)
            {
                foreach (NodeConnection connection in port.GetConnections())
                {
                    if (connection.endPort.Node is ISwitchNode switchNode)
                        res.AddRange(switchNode.GetNextNodes());
                    else if (connection.endPort.Node is AbstractProcessNode processNode)
                        res.Add(processNode);
                    else
                        Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general such as " + connection.endPort.Node.GetType());
                }
            }
            return res;
        }

        /// <summary>
        /// Returns by default all direct nodes connected to outputs ports. For goal simulation purpose, <see cref="AbstractProcessNode.GetNextNodes"/>.
        /// </summary>
        public virtual List<AbstractProcessNode> GetRealNextNodes()
        {
            var res = new List<AbstractProcessNode>();
            foreach (NodePort port in outputPorts)
            {
                foreach (NodeConnection connection in port.GetConnections())
                {
                    if (connection.endPort.Node is AbstractProcessNode processNode)
                        res.Add(processNode);
                    else
                        Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
                }
            }
            return res;
        }

        /// <summary>
        /// Returns by default all nodes connected to all input ports. 
        /// Override this method to customise the possible node before this one.
        /// </summary>
        /// <returns></returns>
        public virtual List<AbstractProcessNode> GetRealPreviousNodes()
        {
            var res = new List<AbstractProcessNode>();
            foreach (NodePort port in inputPorts)
            {
                foreach (NodeConnection connection in port.GetConnections())
                {
                    if (connection.startPort.Node is AbstractProcessNode processNode)
                        res.Add(processNode);
                    else
                        Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
                }
            }

            return res;
        }

        /// <summary>
        /// Returns all ancestors of this node which do not have previous nodes.
        /// </summary>
        /// <returns></returns>
        public virtual List<AbstractProcessNode> FindAllFirstAncestors()
        {
            var res = new List<AbstractProcessNode>();

            bool hasPreviousNode = false;
            foreach (NodePort port in inputPorts)
            {
                foreach (NodeConnection connection in port.GetConnections())
                {
                    hasPreviousNode = true;
                    res.AddRange((connection.startPort.Node as AbstractProcessNode).FindAllFirstAncestors());
                }
            }

            if (!hasPreviousNode)
            {
                res.Add(this);
            }

            return res;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Delete()
        {
            if (canBeDeleted)
            {
                base.Delete();
                PlayAPI.onProcessNodeDeleted?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
            else
            {
                PlayAPI.Log("Impossible to remove this node.", DigitalTwinMaker.LOG_SEVERITY.Medium);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformationForUI()
        {
            return GetInformation();
        }
    }

    public class ProcessNodeInformation : AbstractGraphNodeInformation
    {

    }

    public class ProcessNodeMessage : JsonEntity
    {

    }

    public class ProcessNodeNotification : JsonEntity
    {

    }
}
