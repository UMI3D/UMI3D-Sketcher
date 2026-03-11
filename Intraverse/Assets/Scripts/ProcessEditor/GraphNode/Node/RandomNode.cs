using dtm.graph;

using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Random")]
    public class RandomNode : AbstractProcessNode, IGoalObserver, ISwitchNode
    {
        #region Fields

        /// <summary>
        /// Next node chosen randomly each time the server is started or its associated goal is finished.
        /// </summary>
        private AbstractProcessNode nextNode;
        private AbstractProcessNode nextRealNode;

        #endregion

        #region Methods


        /// <summary>
        /// Creates a new random node.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public RandomNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            Init(goalGraph);
        }

        /// <summary>
        /// Constructs a new random node from <see cref="RandomNodeInformation"/>.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public RandomNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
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
            List<AbstractProcessNode> nextNodes = base.GetRealNextNodes();
            nextRealNode = nextNodes[Random.Range(0, nextNodes.Count)];

            if (nextRealNode is ISwitchNode && nextRealNode.GetNextNodes().Count > 0)
                nextNode = nextRealNode.GetNextNodes()[0];
            else
                nextNode = nextRealNode;
        }

        public override List<AbstractProcessNode> GetNextNodes()
        {
            return new List<AbstractProcessNode> { nextNode };
        }

        public override List<AbstractProcessNode> GetRealNextNodes()
        {
            return new List<AbstractProcessNode> { nextRealNode };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var info = new RandomNodeInformation();

            SetNodeInformation(info, false);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort> { new NodePort(this, NodePortType.Output, true) };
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
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            return new RandomNode(this.graph as GoalGraphModel, this.position, false);
        }

        #endregion
    }

    #region Messages 

    public class RandomNodeInformation : ProcessNodeInformation
    {
    }

    #endregion
}
