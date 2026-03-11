using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Stopwatch")]
    [NodeFilters(NodeFilters.CORE)]
    public class StopwatchNode : AbstractNodeController
    {
        private DateTime start;

        protected bool playing;

        protected float Current
        {
            get => (float)this.Outputs[1].Value;
            set => this.Outputs[1].Value = value;
        }

        public StopwatchNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "A watch to time everything you want.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Play")
                    .OnTrigger((_, _) => Play())
                    .Tooltip("Start watch")
                    .Build(),
                CreateTriggerInAnchor("Pause")
                    .OnTrigger((_, _) => this.playing = false)
                    .Tooltip("Pause watch")
                    .Build(),
                CreateTriggerInAnchor("Stop")
                    .OnTrigger((_, _) =>
                    {
                        this.playing = false;
                        this.Outputs[0].TriggerObservers();
                    })
                    .Tooltip("Stop watch")
                    .Build(),
                CreateTriggerInAnchor("Reset")
                    .OnTrigger((_, _) =>
                    {
                        this.playing = false;
                        this.start = DateTime.Now;
                        this.Current = 0f;
                    })
                    .Tooltip("Reset watch to 0 seconds")
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                 CreateTriggerOutAnchor("Finished")
                    .Tooltip("Trigger when watch is stopped")
                    .Build(),
                 CreateValueOutAnchor("Current", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Current watch value in seconds")
                    .DefaultValue(0f)
                    .Build()
            };
        }

        public async void Play()
        {
            this.start = DateTime.Now;

            if (this.playing)
                return;

            this.playing = true;

            while (this.playing)
            {
                await Task.Yield();
                if (this.playing)
                {
                    this.Current = (float)((DateTime.Now - this.start).TotalSeconds);
                }
            }
        }

        public override void OnDelete() => this.playing = false;
    }
}