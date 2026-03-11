using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Timer")]
    [NodeFilters(NodeFilters.CORE)]
    public class TimerNode : AbstractNodeController
    {
        private GraphAnchor delayInAnchor;

        protected bool playing;

        protected float Current
        {
            get => (float)this.Outputs[1].Value;
            set => this.Outputs[1].Value = value;
        }

        public TimerNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Timer that can be played, paused or reset. Counts down from delay to 0 second.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Play")
                    .OnTrigger((_,_) => Play())
                    .Tooltip("Starts counting down")
                    .Build(),
                CreateTriggerInAnchor("Pause")
                    .OnTrigger((_,_) => this.playing = false)
                    .Tooltip("Pause timer")
                    .Build(),
                CreateTriggerInAnchor("Reset")
                    .OnTrigger((_,_) =>
                    {
                        this.playing = false;
                        this.Current = 0f;
                    })
                    .Build(),
                CreateValueInAnchor("Delay", typeof(float))
                    .ValueInteractable()
                    .OnTrigger((a, o) =>
                    {
                        a.Value = System.Math.Clamp(GraphObjectConverter.TryConvert<float>(o), 0f, float.MaxValue);
                    })
                    .DefaultValue(1f)
                    .Tooltip("Delay in seconds, negative values will be set to 0")
                    .Build(out this.delayInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                 CreateTriggerOutAnchor("Finished")
                    .Tooltip("Trigger when count down reach 0s")
                    .Build(),
                 CreateValueOutAnchor("Current", typeof(float))
                    .ValueDisplayed()
                    .DefaultValue(0f)
                    .Build()
            };
        }

        public async void Play()
        {
            if (this.playing)
                return;

            this.playing = true;

            var stopwatch = new Stopwatch();
            stopwatch.Start();

            while (this.playing)
            {
                await Task.Yield();

                if (this.playing)
                {
                    float time = (float)stopwatch.Elapsed.TotalSeconds;

                    float delay = this.delayInAnchor.TryConvertValue<float>();

                    if (time > delay)
                    {
                        this.Current = delay;

                        this.Outputs[0].TriggerObservers();

                        this.playing = false;
                        stopwatch.Stop();
                        return;
                    }

                    this.Current = time;
                }
            }
        }
    }
}