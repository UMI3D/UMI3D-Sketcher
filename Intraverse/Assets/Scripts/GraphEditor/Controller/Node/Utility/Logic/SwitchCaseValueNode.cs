using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.UtilityLogic
{
    [NodeLabel("Utility/Logic/Value Switch Case")]
    [NodeDocumentation("")]
    public class SwitchCaseValueNode : AbstractNodeController
    {
        public SwitchCaseValueNode(IGraphController controller) : base(controller)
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
                CreateValueInAnchor("Value", typeof(object))
                    .Tooltip("Value to compare")
                    .OnTrigger(OnTrigger)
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
                CreateValueOutAnchor("default", typeof(bool))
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
            anchor.Value = arg2;
            Compute();
        }

        private void Compute()
        {
            object val = this.Inputs[0].Value;

            int count = this.Inputs[1].TryConvertValue<int>();
            int iSkip = 2;
            int oSkip = 1;

            bool @default = true;
            for (int i = 0; i < count; i++)
            {
                if (this.Inputs.Count < i + iSkip || this.Outputs.Count < i + oSkip)
                    break;
                bool res = @default && ((this.Inputs[i + iSkip].Value == val) || (val is not null && val.Equals(this.Inputs[i + iSkip].Value)));
                @default = @default && !res;
                this.Outputs[i + oSkip].Value = res;
            }

            this.Outputs[0].Value = @default;
        }

        private void Update()
        {
            int count = this.Inputs[1].TryConvertValue<int>();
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

                    this.Outputs[i + skip].Type = typeof(bool).ToString();
                    this.Outputs[i + skip].Name = name;
                }
                else
                {
                    GraphAnchor newAnchor = CreateValueOutAnchor(name, typeof(bool)).Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newOutputs.Add(newAnchor);
                }
            }

            for (int i = count + skip; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.InternalOutputs = newOutputs;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }
        public void UpdateInputs(List<(Type, string)> inputs)
        {
            var newInputs = new List<GraphAnchor>()
            {
                this.Inputs[0],
                this.Inputs[1]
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
                        .OnTrigger(OnTriggerCase)
                        .Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newInputs.Add(newAnchor);
                }
            }

            for (int i = count + skip; i < this.Inputs.Count; i++)
            {
                foreach (GraphLink link in this.Inputs[i].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Inputs[i].Id != 0)
                    this.GraphController.Unregister(this.Inputs[i].Id);
            }

            this.InternalInputs = newInputs;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        private void OnTriggerCase(GraphAnchor anchor, object arg2)
        {
            anchor.Value = arg2;
            Compute();
        }
    }
}