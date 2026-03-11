using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Pulser")]
    [NodeFilters(NodeFilters.CORE)]
    public class PulserNode : AbstractNodeController
    {
        private bool run = false;

        public PulserNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Trigger output every x seconds.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Active", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .OnTrigger(SetActive)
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
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void SetActive(GraphAnchor anchor, object value)
        {
            bool val = GraphObjectConverter.TryConvert<bool>(value);

            anchor.Value = val;
            this.run = val;

            if (this.run)
                Run();
        }

        private void SetDelay(GraphAnchor anchor, object value)
        {
            float val = GraphObjectConverter.TryConvert<float>(value);

            if (val <= 0f)
                val = 0.001f;

            anchor.Value = val;
        }

        private async void Run()
        {
            while (this.GraphController.Controller.IsLoading)
                await Task.Yield();

            while (this.run)
            {
                this.Outputs[0].TriggerObservers();

                float val = GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value);

                await Task.Delay(TimeSpan.FromSeconds(val));
#if UNITY_REFERENCES
                if (UnityEngine.Application.exitCancellationToken.IsCancellationRequested)
                    this.run = false;
#endif
            }
        }

        public override void OnDelete() => this.run = false;
    }
}