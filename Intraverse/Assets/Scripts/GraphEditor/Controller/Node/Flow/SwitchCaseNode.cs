using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/Switch Case")]
    [NodeFilters(NodeFilters.CORE)]
    public class SwitchCaseNode : AbstractNodeController
    {
        public SwitchCaseNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.defaultColor;
            this.Node.Tooltip = "Compare a given value to other value";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .Tooltip("Trigger the comparison")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Value", typeof(object))
                    .Tooltip("Value to compare")
                    .Build(),
                CreateValueInAnchor("Case count", typeof(int))
                    .Tooltip("Number of cases")
                    .OnTrigger(OnCountChange)
                    .ValueDisplayed()
                    .ValueInteractable()
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("default")
                    .Tooltip("Is triggered when no matching case where found")
                    .Build(),
            };
        }

        private void OnCountChange(GraphAnchor anchor, object arg2)
        {
            anchor.Value = arg2;
            int count = anchor.TryConvertValue<int>();
            if (count < 0)
                anchor.Value = 0;
            Update();
        }

        private void OnTrigger(GraphAnchor anchor, object arg2)
        {
            object val = this.Inputs[1].Value;

            int count = this.Inputs[2].TryConvertValue<int>();
            int iSkip = 3;
            int oSkip = 1;

            object caseInput;

            for (int i = 0; i < count; i++)
            {
                if (this.Inputs.Count < i + iSkip || this.Outputs.Count < i + oSkip)
                    break;

                caseInput = this.Inputs[i + iSkip].Value;

                if ((caseInput == null && val == null) || (caseInput?.Equals(val) ?? false))
                {
                    this.Outputs[i + oSkip].TriggerObservers();
                    return;
                }
            }

            this.Outputs[0].TriggerObservers();
        }

        private void Update()
        {
            int count = this.Inputs[2].TryConvertValue<int>();
            List<(Type, string)> inputs = new();
            List<string> outputs = new();

            for (int i = 0; i < count; i++)
            {
                inputs.Add((typeof(object), $"case {i}"));
                outputs.Add($"{i}");
            }

            UpdateInputs(inputs);
            UpdateOutputs(outputs);
        }

        public void UpdateOutputs(List<string> outputs)
        {
            var newOutputs = new List<GraphAnchor>()
            {
                this.Outputs[0]
            };
            int skip = newOutputs.Count;
            int count = outputs?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                string name = outputs[i];

                if (this.Outputs.Count > i + skip)
                {
                    newOutputs.Add(this.Outputs[i + skip]);

                    this.Outputs[i + skip].Type = typeof(TriggerType).ToString();
                    this.Outputs[i + skip].Name = name;
                }
                else
                {
                    GraphAnchor newAnchor = CreateTriggerOutAnchor(name).Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newOutputs.Add(newAnchor);
                }
            }

            for (int i = count + skip; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToList())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.InternalOutputs = newOutputs;

            NotifyViewSetEntity(this.Node);
        }

        public void UpdateInputs(List<(Type, string)> inputs)
        {
            var newInputs = new List<GraphAnchor>()
            {
                this.Inputs[0],
                this.Inputs[1],
                this.Inputs[2]
            };

            int skip = newInputs.Count;

            int count = inputs?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                (Type type, string name) = inputs[i];

                if (this.Inputs.Count > i + skip)
                {
                    newInputs.Add(this.Inputs[i + skip]);

                    this.Inputs[i + skip].Type = type.ToString();
                    this.Inputs[i + skip].Name = name;
                }
                else
                {
                    GraphAnchor newAnchor = CreateValueInAnchor(name, type)
                        .ValueInteractable()
                        .Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newInputs.Add(newAnchor);
                }
            }

            for (int i = count + skip; i < this.Inputs.Count; i++)
            {
                foreach (GraphLink link in this.Inputs[i].Links.ToList())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Inputs[i].Id != 0)
                    this.GraphController.Unregister(this.Inputs[i].Id);
            }

            this.InternalInputs = newInputs;

            NotifyViewSetEntity(this.Node);
        }
    }
}