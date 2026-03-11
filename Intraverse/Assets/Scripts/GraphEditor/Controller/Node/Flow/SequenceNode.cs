using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Sequence")]
    public class SequenceNode : AbstractNodeController
    {
        public SequenceNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Triggers all outputs in order.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                .OnTrigger(Trigger)
                .Build(),
                CreateValueInAnchor("Outputs", typeof(int))
                    .Tooltip("Number of outputs")
                    .DefaultValue(0)
                    .ValueInteractable()
                    .OnTrigger(ChangeOutputCount)
                    .Build()
            };

            this.InternalOutputs = new();
        }

        protected void ChangeOutputCount(GraphAnchor anchor, object value)
        {
            int val = GraphObjectConverter.TryConvert<int>(value);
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
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                }

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            // 3. Update model
            this.InternalOutputs = newOutputs;

            // 4. Notify view
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            foreach (GraphAnchor output in this.Outputs)
            {
                try
                {
                    output.TriggerObservers();
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                }
            }
        }
    }
}
