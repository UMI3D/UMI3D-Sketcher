using dtm.process;
using Gfi.Utils.Json;
using System;

namespace dtm.graph
{
    /// <summary>
    /// Represents the connection between two <see cref="AbstractGraphNode"/>.
    /// </summary>
    public class NodeConnection
    {
        #region Fields

        /// <summary>
        /// Unique id.
        /// </summary>
        public ulong Id { get; private set; }

        /// <summary>
        /// Start port.
        /// </summary>
        public NodePort startPort;

        /// <summary>
        /// End port.m
        /// </summary>
        public NodePort endPort;

        /// <summary>
        /// Is this connection a straight line (instead of a curve) for the view.
        /// </summary>
        private bool isDisplayedStraight = false;

        #endregion

        #region Methods

        /// <summary>
        /// Creates a new connection between two <see cref="NodePort"/>.
        /// Pre condition :
        ///     - <param name="portA"> and <param name="portB"> must not have the same type.
        /// </summary>
        /// <param name="portA"></param>
        /// <param name="portB"></param>
        public NodeConnection(NodePort portA, NodePort portB)
        {
            if (portA.Type == portB.Type)
            {
                throw new ImpossibleToCreateNodeConnection(portA, portB, " Port with the same type, impossible to connect them.");
            }
            else
            {
                if (portA.Type == NodePortType.Output)
                {
                    this.startPort = portA;
                    this.endPort = portB;
                }
                else
                {
                    this.startPort = portB;
                    this.endPort = portA;
                }

                this.Id = GraphGeneratorId.GenerateNodeConnectionID();

                this.startPort.Node.Graph.RegisterNodeConnection(this);
            }
        }

        /// <summary>
        /// Deletes the connection.
        /// </summary>
        public void Delete()
        {
            startPort.RemoveConnection(this);
            endPort.RemoveConnection(this);

            this.startPort.Node.Graph.UnregisterNodeConnection(this);
            GraphGeneratorId.connectionIds.Remove(Id);
        }

        /// <summary>
        /// Returns a serializable description of the connection.
        /// </summary>
        /// <returns></returns>
        public NodeConnectionInformation GetInformation()
        {
            var information = new NodeConnectionInformation
            {
                id = Id.ToString(),
                startNodeId = startPort.Node.Id.ToString(),
                startPortId = startPort.Id.ToString(),
                endNodeId = endPort.Node.Id.ToString(),
                endPortId = endPort.Id.ToString(),
                isDisplayedStraight = isDisplayedStraight
            };

            return information;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is NodeConnection co)
            {
                return ((startPort.Id == co.startPort.Id && endPort.Id == co.endPort.Id) || (startPort.Id == co.endPort.Id && endPort.Id == co.startPort.Id));
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Setter for <see cref="isDisplayedStraight"/>.
        /// </summary>
        /// <param name="val"></param>
        public void SetIsDisplayedStraight(bool val)
        {
            isDisplayedStraight = val;

            DigitalTwinMaker.TwinPlayer twinPlayer = DigitalTwinMaker.TwinPlayer.Instance;
            if (!twinPlayer.IsSceneDiffLoading() && !twinPlayer.IsSceneLoading() && ProcessEditorModel.Instance.IsLoaded)
            {
                PlayAPI.onProcessConnectionModified?.Invoke(this.startPort.Node.Graph.Id, this.Id, GetInformation());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return base.GetHashCode() + startPort.GetHashCode() + endPort.GetHashCode();
        }

        /// <summary>
        /// Handles the <see cref="ProcessNodeConnectionMessage"/> received from the SketchAPI.
        /// </summary>
        /// <param name="message"></param>
        public virtual void ReceiveMessage(ProcessNodeConnectionMessage message)
        {
            switch (message)
            {
                case SetDisplayedStraightNodeConnectionMessage setDisplayedStraightNodeConnectionMessage:
                    if (isDisplayedStraight != setDisplayedStraightNodeConnectionMessage.displayStraight)
                    {
                        isDisplayedStraight = setDisplayedStraightNodeConnectionMessage.displayStraight;
                        PlayAPI.onProcessConnectionModified?.Invoke(startPort.Node.Graph.Id, Id, GetInformation());
                    }
                    break;
                default:
                    break;
            }
        }

        #endregion

        #region Exception

        public class ImpossibleToCreateNodeConnection : Exception
        {
            public ImpossibleToCreateNodeConnection(NodePort startPort, NodePort endPort, string message) : base("Impossible to create a connection between " + startPort.Node.GetType() + " and " +
                endPort.Node.GetType() + " : " + message)
            {
            }
        }

        #endregion
    }

    public class NodeConnectionInformation : JsonEntity
    {
        public string id = string.Empty;

        public string startNodeId = string.Empty;

        public string startPortId = string.Empty;

        public string endNodeId = string.Empty;

        public string endPortId = string.Empty;

        public bool isDisplayedStraight = false;
    }

    public class ProcessNodeConnectionMessage : JsonEntity
    {
    }

    public class SetDisplayedStraightNodeConnectionMessage : ProcessNodeConnectionMessage
    {
        public bool displayStraight = false;
    }
}
