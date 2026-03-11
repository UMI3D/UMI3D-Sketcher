using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Timer")]
    public class TimerNode : AbstractNodeController
    {
        protected bool playing;

        protected float Current
        {
            get => (float)this.Outputs[1].Value;
            set => this.Outputs[1].Value = value;
        }

        public TimerNode(GraphController controller) : base(controller)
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
                    .DefaultValue(1f)
                    .Tooltip("Delay in seconds")
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                 CreateTriggerOutAnchor("Finished")
                    .Tooltip("Trigger when count down reach 0s")
                    .Build(),
                 CreateValueOutAnchor("Current", typeof(float))
                    .ValueDisplayed()
                    .DefaultValue(0f)
                    .OnTrigger((anchor, value) =>
                    {
                        float val = GraphObjectConverter.TryConvert<float>(value);

                        if (val <= 0f)
                            val = 0.001f;

                        anchor.Value = val;
                    })
                    .Build()
            };
        }

        public async void Play()
        {
            if (this.playing)
                return;

            this.playing = true;

            while (this.playing)
            {
                await Task.Yield();
                if (this.playing)
                {
                    float time = this.Current + Time.deltaTime;

                    if (time > GraphObjectConverter.TryConvert<float>(this.Inputs[3].Value))
                    {
                        this.Current = GraphObjectConverter.TryConvert<float>(this.Inputs[3].Value);

                        this.Outputs[0].TriggerObservers();

                        this.playing = false;
                        return;
                    }

                    this.Current = time;
                }
            }
        }
    }
}