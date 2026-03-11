using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Controller.Node.Function
{
    [NodeLabel("Function/Execute External Function")]
    [NodeFilters(NodeFilters.CORE)]
    public class ExecuteExternalFunctionNode : AbstractExecuteFunctionNode
    {
        /// <summary>
        /// Id of the type of graph set.
        /// </summary>
        private ulong? graphTemplateId = null;
        private ulong? graphId = null;

        private IGraphController instanceGraphController;

        public ExecuteExternalFunctionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void LateDefineInputsAndOutputs()
        {
            base.LateDefineInputsAndOutputs();

            this.InternalInputs.Insert(
                0,
                CreateValueInAnchor("Graph Type", typeof(Graph))
                    .OnTrigger(SetGraphType)
                    .ValueInteractable()
                    .Build());
            this.InternalInputs.Insert(
                1,
                CreateValueInAnchor("Instance", typeof(IGraphController))
                                .Tooltip("Graph Instance to trigger")
                                .OnTrigger(SetGraphInstance)
                                .Build()
                );

            this.functionAnchor.Filter = $"{0}";

        }

        protected override ulong? GetGraphTemplateId() => this.graphTemplateId;
        protected override ulong GetGraphId() => this.graphId ?? this.graphTemplateId ?? 0;

        /// <summary>
        /// Setter for <see cref="instanceGraphController"/>.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="newValue"></param>
        private void SetGraphInstance(GraphAnchor anchor, object newValue)
        {
            if (this.instanceGraphController is not null)
            {
                this.instanceGraphController.Controller.UnSubscribeOnGraphFunctionChanged(OnGraphFunctionChanged);
                this.instanceGraphController.Controller.UnSubscribeOnGraphFunctionDeleted(OnFunctionDeleted);
            }

            IGraphController controller = GraphObjectConverter.TryConvert<IGraphController>(newValue);
            anchor.Value = controller;

            if (controller is null || controller.Graph.GraphTemplateId != this.graphTemplateId)
            {
                this.instanceGraphController = null;
                return;
            }

            this.instanceGraphController = controller;
            this.graphId = this.instanceGraphController.Graph.Id;
            this.functionAnchor.Filter = $"{GetGraphId()}";

            RefreshFunction();
        }

        /// <summary>
        /// Setter for <see cref="graphTemplateId"/>.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="newValue"></param>
        private void SetGraphType(GraphAnchor anchor, object newValue)
        {
            ulong? graphId = GraphObjectConverter.TryConvert<ulong?>(newValue);
            anchor.Value = graphId;

            if (graphId == this.graphTemplateId)
                return;

            this.graphTemplateId = graphId;
            this.functionAnchor.Filter = $"{GetGraphId()}";

            RefreshFunction();

            NotifyViewSetEntity(this.Node);
        }
    }
}