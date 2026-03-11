using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    /// <summary>
    /// Base class of all nodes which can be used to design a process.
    /// </summary>
    public abstract class AbstractProcessNodeView : AbstractGraphNodeView
    {
        public AbstractProcessNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is ProcessNodeInformation processNodeInformation)
            {
                Init();
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(ProcessNodeInformation), information.GetType());
            }
        }

        private void Init()
        {
            this.element.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1 && e.button == 1 && !SketchAPI.isUMI3DServerLaunched)
                {
                    SketchAPI.DeleteNodeProcess(graph.Id, Id);
                }
            });

            if (this is IEditableInInspector editableNode)
                editableNode.InspectorTreeAsset = GraphNodeResources.Instance.GetNodeVisualTreeAsset(this.GetType().ToString()).Item2;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Select(bool unSelectOthers = true)
        {
            if (unSelectOthers)
                ProcessEditorWindow.Instance.UnselectAll();

            if (!IsSelected)
                ProcessEditorWindow.Instance.AddToSelection(this);

            base.Select();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Unselect()
        {
            if (IsSelected)
                ProcessEditorWindow.Instance.RemoveFromSelection(this);

            base.Unselect();
        }

        /// <summary>
        /// Sets node parameters from a <see cref="AbstractGraphNodeInformation"/> and updates its UI.
        /// </summary>
        /// <param name="information"></param>
        public abstract void SetParametersFromInformation(AbstractGraphNodeInformation information);

        /// <summary>
        /// Handles a notification sent by the PlayAPI.
        /// </summary>
        /// <param name="notification"></param>
        public abstract void ReceiveNotification(ProcessNodeNotification notification);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            Unselect();
        }
    }
}
