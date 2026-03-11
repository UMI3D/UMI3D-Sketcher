using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Math/Calculus/Clamp")]
    public class ClampNode : AbstractNodeController
    {
        private GraphAnchor valueInAnchor, minInAnchor, maxInAnchor, valueOutAnchor;

        public ClampNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Return value clamped to the inclusive range of min and max.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Value", typeof(float))
                    .ValueInteractable()
                    .OnTrigger(Clamp)
                    .Tooltip("Value to clamp")
                    .DefaultValue(0f)
                    .Build(out this.valueInAnchor),
                CreateValueInAnchor("Min", typeof(float))
                    .ValueInteractable()
                    .OnTrigger(Clamp)
                    .Tooltip("Lower bound of the result")
                    .DefaultValue(0f)
                    .Build(out this.minInAnchor),
                CreateValueInAnchor("Max", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Upper bound of the result")
                    .DefaultValue(0f)
                    .OnTrigger(Clamp)
                    .Build(out this.maxInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Result", typeof(float))
                    .Tooltip("Value clamped to [Min; Max]")
                    .Build(out this.valueOutAnchor)
            };
        }

        private void Clamp(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            float min = this.Inputs[0].TryConvertValue<float>();
            float max = this.Inputs[1].TryConvertValue<float>();
            float val = this.Inputs[2].TryConvertValue<float>();

            if (min > max)
            {
                (max, min) = (min, max);
            }

            float res = System.Math.Clamp(val, min, max);

            Type expectedType = this.valueInAnchor.Value?.GetType();

            if (expectedType != null)
            {
                this.Outputs[0].Value = GraphObjectConverter.TryConvertFromType(expectedType, res);
            }
            else
            {
                this.Outputs[0].Value = res;
            }
        }
    }
}
