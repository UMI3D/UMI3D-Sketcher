using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Operation")]
    public class OperationNode : AbstractNodeController
    {
        public OperationNode(GraphController controller) : base(controller)
        {
        }

        public enum OperationMode { Addition, Subtraction, Division, Multiplication, Modulo }

        protected OperationMode CurrentOperationMode => GraphObjectConverter.TryConvert<OperationMode>(this.Inputs[0].Value);

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Perform a mathematical operation (addition, subtraction, division, multiplication, modulo) between A and B.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Mode", typeof(OperationMode))
                    .ValueInteractable()
                    .DefaultValue(OperationMode.Addition)
                    .OnTrigger(SetMode)
                    .Build(),
                CreateValueInAnchor("A", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(),
                CreateValueInAnchor("B", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("A + B", typeof(float))
                    .ValueDisplayed()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(),
            };

            this.Compute();
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<OperationMode>(value);

            switch (anchor.Value)
            {
                case OperationMode.Addition:
                    this.Outputs[0].Name = "A + B";
                    break;
                case OperationMode.Subtraction:
                    this.Outputs[0].Name = "A - B";
                    break;
                case OperationMode.Division:
                    this.Outputs[0].Name = "A / B";
                    break;
                case OperationMode.Multiplication:
                    this.Outputs[0].Name = "A x B";
                    break;
                case OperationMode.Modulo:
                    this.Outputs[0].Name = "A % B";
                    break;
                default:
                    break;
            }

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[0]);

            this.Compute();
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<float>(value);
            this.Compute();
        }

        public virtual void Compute()
        {
            float a = GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value);
            float b = GraphObjectConverter.TryConvert<float>(this.Inputs[2].Value);

            switch (this.CurrentOperationMode)
            {
                case OperationMode.Addition:

                    this.Outputs[0].Value = a + b;
                    break;
                case OperationMode.Subtraction:

                    this.Outputs[0].Value = a - b;
                    break;
                case OperationMode.Division:
                    this.Outputs[0].Value = b == 0 ? int.MinValue : (object)(a / b);
                    break;
                case OperationMode.Multiplication:

                    this.Outputs[0].Value = a * b;
                    break;
                case OperationMode.Modulo:

                    this.Outputs[0].Value = a % b;
                    break;
                default:
                    return;
            }
        }
    }
}