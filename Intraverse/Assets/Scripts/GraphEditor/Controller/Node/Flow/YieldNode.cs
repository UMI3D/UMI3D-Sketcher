using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Yield")]
    [NodeFilters(NodeFilters.CORE)]
    public class YieldNode : AbstractNodeController
    {
        public YieldNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.defaultColor;
            this.Node.Tooltip = "Wait for one frame before triggering the next.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(TriggerWithDelay)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Trigger after waiting for one frame")
                    .Build()
            };
        }

        protected async void TriggerWithDelay(GraphAnchor anchor, object _)
        {
            await Task.Yield();

            this.Outputs[0].TriggerObservers();
        }
    }
}