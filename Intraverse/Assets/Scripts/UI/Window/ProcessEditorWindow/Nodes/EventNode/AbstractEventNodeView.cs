using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public abstract class AbstractEventNodeView : AbstractProcessNodeView
    {
        public ulong eventId { get; protected set; } = 0;

        protected string eventName = string.Empty;

        protected VisualElement nodeSubContainer;

        public AbstractEventNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is EventNodeInformation)
            {
                SetParametersFromInformation(information);

                nodeSubContainer = element.Q<VisualElement>("node-sub-container");
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(EventNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is EventNodeInformation eventNodeInformation)
            {
                eventName = eventNodeInformation.eventName;
                eventId = System.Convert.ToUInt64(eventNodeInformation.eventId);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(EventNodeInformation), information.GetType());
            }
        }
    }
}