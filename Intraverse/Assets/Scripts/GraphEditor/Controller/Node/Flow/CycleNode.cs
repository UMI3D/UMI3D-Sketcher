using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Cycle")]
    [NodeFilters(NodeFilters.CORE)]
    public class CycleNode : AbstractNodeController
    {
        public enum CycleMode { Loop, Random, RandomLoop }

        #region Fields

        private const int MAX_NB_OUTPUTS = 100;

        protected int currentOutput = -1;

        protected CycleMode CurrentCycleMode => GraphObjectConverter.TryConvert<CycleMode>(this.Inputs[3].Value);

        private List<int> possibleValues = new();

        private readonly Random random = new();

        #endregion

        #region Methods

        public CycleNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "Cycle between different outputs.";
        }

        protected override void DefineInputsAndOutputs()
        {
            int outputCount = 5;

            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateTriggerInAnchor("Reset")
                    .OnTrigger((anchor, value) => Reset())
                    .Build(),
                CreateValueInAnchor("OutputCount", typeof(int))
                    .ValueInteractable()
                    .DefaultValue(outputCount)
                    .OnTrigger(SetOutputCount)
                    .Build(),
                CreateValueInAnchor("Mode", typeof(CycleMode))
                    .ValueInteractable()
                    .DefaultValue(CycleMode.Loop)
                    .OnTrigger(SetCycleMode)
                    .Build(),
                CreateValueInAnchor("Loop", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(true)
                    .OnTrigger((anchor, value) => anchor.Value = GraphObjectConverter.TryConvert<bool>(value))
                    .Build(),
            };

            this.InternalOutputs = new();

            for (int i = 0; i < outputCount; i++)
            {
                this.InternalOutputs.Add(CreateTriggerOutAnchor(i.ToString()).Build());
            }
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            Next();

            if (this.currentOutput >= 0 && this.Outputs.Count > this.currentOutput)
                this.Outputs[this.currentOutput].TriggerObservers();
        }

        private void SetOutputCount(GraphAnchor anchor, object value)
        {
            int val = GraphObjectConverter.TryConvert<int>(value);
            if (val < 0)
                val = 0;
            else if (val > MAX_NB_OUTPUTS)
                val = MAX_NB_OUTPUTS;

            anchor.Value = val;

            // Update number of outputs

            List<GraphAnchor> newOutputs = new();

            // 1. Use already created output or create new ones.
            for (int i = 0; i < val; i++)
            {
                if (i < this.Outputs.Count)
                {
                    newOutputs.Add(this.Outputs[i]);
                }
                else
                {
                    GraphAnchor newAnchor = CreateTriggerOutAnchor(i.ToString()).Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newOutputs.Add(newAnchor);
                }
            }

            // 2. If required delete useless anchors and links associated to them.

            for (int i = val; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToArray())
                {
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                }

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            // 3. Update model
            this.InternalOutputs = newOutputs;

            // 4. Notify view
            NotifyViewSetEntity(this.Node);
        }

        private void SetCycleMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<CycleMode>(value);
            Reset();
        }

        protected virtual void Next()
        {
            bool val;

            switch (this.CurrentCycleMode)
            {
                case CycleMode.Loop:
                    this.currentOutput++;

                    val = GraphObjectConverter.TryConvert<bool>(this.Inputs[4].Value);

                    if (val && this.currentOutput >= this.Outputs.Count)
                        this.currentOutput = 0;
                    break;
                case CycleMode.Random:
                    this.currentOutput = this.random.Next(0, this.Outputs.Count);
                    break;
                case CycleMode.RandomLoop:
                    int i;

                    val = GraphObjectConverter.TryConvert<bool>(this.Inputs[4].Value);

                    if (val && this.possibleValues.Count == 0)
                    {
                        for (i = 0; i < this.Outputs.Count; i++)
                            this.possibleValues.Add(i);
                    }

                    if (this.possibleValues.Count == 0)
                    {
                        this.currentOutput = -1;
                        break;
                    }

                    i = this.random.Next(0, this.possibleValues.Count);
                    this.currentOutput = this.possibleValues[i];
                    this.possibleValues.RemoveAt(i);

                    break;
            }
        }

        private void Reset()
        {
            this.currentOutput = -1;
            this.possibleValues.Clear();

            for (int i = 0; i < this.Outputs.Count; i++)
                this.possibleValues.Add(i);
        }

        #endregion
    }
}