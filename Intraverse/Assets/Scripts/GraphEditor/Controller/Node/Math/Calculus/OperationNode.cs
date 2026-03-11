using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Math/Calculus/Operation")]
    public class OperationNode : AbstractNodeController
    {
        private GraphAnchor aValueInAnchor, bValueInAnchor, resValueOutAnchor;

        public OperationNode(IGraphController controller) : base(controller)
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
                    .Build(out this.aValueInAnchor),
                CreateValueInAnchor("B", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(out this.bValueInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("A + B", typeof(float))
                    .ValueDisplayed()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(out this.resValueOutAnchor),
            };

            Compute();
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<OperationMode>(value);

            switch (anchor.Value)
            {
                case OperationMode.Addition:
                    this.resValueOutAnchor.Name = "A + B";
                    break;
                case OperationMode.Subtraction:
                    this.resValueOutAnchor.Name = "A - B";
                    break;
                case OperationMode.Division:
                    this.resValueOutAnchor.Name = "A / B";
                    break;
                case OperationMode.Multiplication:
                    this.resValueOutAnchor.Name = "A x B";
                    break;
                case OperationMode.Modulo:
                    this.resValueOutAnchor.Name = "A % B";
                    break;
                default:
                    break;
            }

            NotifyViewSetEntity(this.resValueOutAnchor);

            Compute();
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            Compute();
        }

        public virtual void Compute()
        {
            Type expectedTypeA = this.aValueInAnchor.Value?.GetType();
            Type expectedTypeB = this.bValueInAnchor.Value?.GetType();

            float a = GraphObjectConverter.TryConvert<float>(this.aValueInAnchor.Value);
            float b = GraphObjectConverter.TryConvert<float>(this.bValueInAnchor.Value);

            switch (this.CurrentOperationMode)
            {
                case OperationMode.Addition:
                    this.resValueOutAnchor.Value = a + b;
                    break;
                case OperationMode.Subtraction:
                    this.resValueOutAnchor.Value = a - b;
                    break;
                case OperationMode.Division:
                    this.resValueOutAnchor.Value = b == 0 ? 0f : (object)(a / b);
                    break;
                case OperationMode.Multiplication:
                    this.resValueOutAnchor.Value = a * b;
                    break;
                case OperationMode.Modulo:
                    this.resValueOutAnchor.Value = a % b;
                    break;
                default:
                    return;
            }

            if (expectedTypeA == null || (expectedTypeA != expectedTypeB))
                return;

            try
            {
                this.resValueOutAnchor.Value = GraphObjectConverter.TryConvertFromType(expectedTypeA, this.resValueOutAnchor.Value);
            }
            catch
            {
                this.GraphController.Logger.LogError("Operation node, impossible to cast result as " + expectedTypeA);
            }
        }
    }
}