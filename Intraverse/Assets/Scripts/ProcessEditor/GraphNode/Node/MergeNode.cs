using dtm.graph;

using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Merge")]

    public class MergeNode : AbstractProcessNode, ISwitchNode
    {
        #region Methods

        /// <summary>
        /// Is the node flipped for the UI ?
        /// </summary>
        private bool isNodeFlipped = false;

        /// <summary>
        /// Creates a new merge node.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public MergeNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
        }

        /// <summary>
        /// Constructs a new random node from <see cref="RandomNodeInformation"/>.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public MergeNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            if (information is MergeNodeInformation mergeNodeInformation)
            {
                isNodeFlipped = mergeNodeInformation.isFlipped;
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(MergeNode), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var info = new MergeNodeInformation { isFlipped = isNodeFlipped };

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
            if (message is FlipMergeNodeView)
            {
                isNodeFlipped = !isNodeFlipped;
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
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
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            return new MergeNode(this.graph as GoalGraphModel, this.position, false);
        }

        #endregion
    }

    #region Messages 

    public class MergeNodeInformation : ProcessNodeInformation
    {
        public bool isFlipped = false;
    }

    public class FlipMergeNodeView : ProcessNodeMessage
    {

    }

    #endregion
}