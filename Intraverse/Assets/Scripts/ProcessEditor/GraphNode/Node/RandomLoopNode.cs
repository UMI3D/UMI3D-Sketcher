using dtm.graph;

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Random Loop")]
    public class RandomLoopNode : AbstractProcessNode, IGoalObserver, ISwitchNode
    {
        #region Fields

        /// <summary>
        /// Next nodes chosen randomly each time the server is started or its associated goal is finished.
        /// </summary>
        private readonly List<AbstractProcessNode> nextRandomNodes = new List<AbstractProcessNode>();

        /// <summary>
        /// List of first real nodes for each path chosen (stored in <see cref="nextRandomNodes"/>.
        /// </summary>
        private readonly List<AbstractProcessNode> nextRealRandomNodes = new List<AbstractProcessNode>();
        private int nbOfPathDone = 0;

        #endregion

        #region Methods


        /// <summary>
        /// Creates a new random node.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public RandomLoopNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            Init(goalGraph);
        }

        /// <summary>
        /// Constructs a new random node from <see cref="RandomNodeInformation"/>.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public RandomLoopNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            Init(goalGraph);
        }

        /// <summary>
        /// Inits the node.
        /// </summary>
        private void Init(GoalGraphModel goalGraph)
        {
            PlayAPI.onUMI3DLaunched.AddListener(ChooseNextRandomNode);

            goalGraph.SuscribeToUpdate(this);
        }

        /// <summary>
        /// Chooses a random next node among <see cref="AbstractProcessNode.GetNextNodes"/>
        /// </summary>
        private void ChooseNextRandomNode()
        {
            nbOfPathDone = 0;
            nextRandomNodes.Clear();
            nextRealRandomNodes.Clear();

            var nextNodesOrdered = new List<(AbstractProcessNode, AbstractProcessNode)>();
            foreach (NodeConnection connection in outputPorts[0].GetConnections())
            {
                if (connection.endPort.Node is ISwitchNode switchNode)
                    foreach (AbstractProcessNode n in switchNode.GetNextNodes())
                        nextNodesOrdered.Add((n, switchNode as AbstractProcessNode));
                else if (connection.endPort.Node is AbstractProcessNode processNode)
                    nextNodesOrdered.Add((processNode, processNode));
                else
                    Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
            }

            while (nextNodesOrdered.Count > 0)
            {
                (AbstractProcessNode, AbstractProcessNode) n = nextNodesOrdered[Random.Range(0, nextNodesOrdered.Count)];
                nextNodesOrdered.Remove(n);
                nextRandomNodes.Add(n.Item1);
                nextRealRandomNodes.Add(n.Item2);
            }
        }

        public override List<AbstractProcessNode> GetNextNodes()
        {
            if (nbOfPathDone == nextRandomNodes.Count)
            {
                var res = new List<AbstractProcessNode>();

                foreach (NodeConnection connection in outputPorts[1].GetConnections())
                {
                    if (connection.endPort.Node is ISwitchNode switchNode)
                        res.AddRange(switchNode.GetNextNodes());
                    else if (connection.endPort.Node is AbstractProcessNode processNode)
                        res.Add(processNode);
                    else
                        Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
                }

                return res;
            }
            else
            {
                return new List<AbstractProcessNode> { nextRandomNodes[nbOfPathDone] };
            }
        }

        public override List<AbstractProcessNode> GetRealNextNodes()
        {
            if (nbOfPathDone == nextRandomNodes.Count)
            {
                var res = new List<AbstractProcessNode>();

                foreach (NodeConnection connection in outputPorts[1].GetConnections())
                {
                    if (connection.endPort.Node is AbstractProcessNode processNode)
                        res.Add(processNode);
                    else
                        Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
                }

                return res;
            }
            else
            {
                return new List<AbstractProcessNode> { nextRealRandomNodes[nbOfPathDone] };
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var info = new RandomLoopNodeInformation();

            SetNodeInformation(info, false);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort> { new NodePort(this, NodePortType.Output, true), new NodePort(this, NodePortType.Output, true) };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            PlayAPI.onUMI3DLaunched.RemoveListener(ChooseNextRandomNode);
            (graph as GoalGraphModel)?.UnsuscribeToUpdate(this);
        }

        public void OnGoalUpdate(GoalGraphModel model, GoalSimulator.GoalState state, AbstractProcessNode nodeTriggeredUpdate)
        {
            if (state == GoalSimulator.GoalState.Success)
                ChooseNextRandomNode();
            else if (state == GoalSimulator.GoalState.Update)
            {
                if (nodeTriggeredUpdate is OperationNode opNode && IsThisNodeADirectNodeOf(opNode))
                {
                    //We detect if a loop of the node is done.
                    bool isThisNodeAlsoAPreviousParent = false;
                    if (opNode.GetRealPreviousNodes().Count > 0)
                    {
                        AbstractProcessNode tmp = opNode;

                        while (tmp != null && !isThisNodeAlsoAPreviousParent && tmp.GetRealPreviousNodes().Count > 0)
                        {
                            if (tmp.GetRealPreviousNodes().Contains(this))
                                isThisNodeAlsoAPreviousParent = true;
                            else
                                tmp = tmp.GetRealPreviousNodes()[0];
                        }

                        if (isThisNodeAlsoAPreviousParent)
                        {
                            nbOfPathDone = Mathf.Clamp(nbOfPathDone + 1, 0, nextRandomNodes.Count);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Is <paramref name="node"/> a direct node of this node ?
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private bool IsThisNodeADirectNodeOf(AbstractProcessNode node)
        {
            if (node == null)
                return false;

            if (node.GetRealNextNodes().Contains(this))
                return true;

            bool res = false;

            foreach (AbstractProcessNode next in node.GetRealNextNodes().Where(n => n is ISwitchNode))
            {
                if (IsThisNodeADirectNodeOf(next))
                {
                    res = true;
                    break;
                }
            }

            return res;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            return new RandomLoopNode(this.graph as GoalGraphModel, this.position, false);
        }

        #endregion
    }

    #region Messages 

    public class RandomLoopNodeInformation : ProcessNodeInformation
    {
    }

    #endregion
}
