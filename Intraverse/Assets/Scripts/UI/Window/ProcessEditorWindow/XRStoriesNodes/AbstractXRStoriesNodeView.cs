using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public abstract class AbstractXRStoriesNodeView : AbstractProcessNodeView, IEditableInInspector
    {
        #region Fields

        protected string nodeTitle;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public VisualTreeAsset InspectorTreeAsset { get; set; }


        #endregion

        #region Methods

        public AbstractXRStoriesNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is XRStoriesNodeInformation nodeInformation)
            {
                SetParametersFromInformation(nodeInformation);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(XRStoriesNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is XRStoriesNodeInformation nodeInformation)
            {
                nodeTitle = nodeInformation.currentTitleValue;
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(XRStoriesNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="inspectorElement"></param>
        public virtual void BindInspectorElementToData(VisualElement inspectorElement)
        {
            TextField titleInput = inspectorElement.Q<TextField>("title-input");
            titleInput.SetValueWithoutNotify(nodeTitle);
            titleInput.RegisterCallback<FocusOutEvent>(e =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetXRStoriesNodeTitleMessage { title = titleInput.value });
            });
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="notification"></param>
        public override void ReceiveNotification(ProcessNodeNotification notification)
        {

        }

        #endregion
    }
}
