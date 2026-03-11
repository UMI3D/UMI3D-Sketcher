using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Delay")]
    [NodeFilters(NodeFilters.CORE)]
    public class DelayNode : AbstractNodeController
    {
        public DelayNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.defaultColor;
            this.Node.Tooltip = "Wait for a delay before triggering the next.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(TriggerWithDelay)
                    .Build(),
                CreateValueInAnchor("Delay", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(1f)
                    .Tooltip("Delay in seconds")
                    .OnTrigger(SetDelay)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Trigger after waiting for delay")
                    .Build()
            };
        }

        protected async void TriggerWithDelay(GraphAnchor anchor, object _)
        {
            float delay = GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value);

            await Task.Delay(TimeSpan.FromSeconds(delay));

            this.Outputs[0].TriggerObservers();
        }

        private void SetDelay(GraphAnchor anchor, object value)
        {
            float val = GraphObjectConverter.TryConvert<float>(value);

            if (val <= 0f)
                val = 0f;

            anchor.Value = val;
        }
    }
}