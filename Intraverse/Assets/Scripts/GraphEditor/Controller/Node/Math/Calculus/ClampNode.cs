using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Clamp")]
    public class ClampNode : AbstractNodeController
    {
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
                    .Build(),
                CreateValueInAnchor("Min", typeof(float))
                    .ValueInteractable()
                    .OnTrigger(Clamp)
                    .Tooltip("Lower bound of the result")
                    .DefaultValue(0f)
                    .Build(),
                CreateValueInAnchor("Max", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Upper bound of the result")
                    .DefaultValue(0f)
                    .OnTrigger(Clamp)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Result", typeof(float))
                    .Tooltip("Value clamped to [Min; Max]")
                    .Build()
            };
        }

        private void Clamp(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value = Mathf.Clamp(GraphObjectConverter.TryConvert<float>(this.Inputs[0].Value),
                GraphObjectConverter.TryConvert<float>(this.Inputs[1]),
                GraphObjectConverter.TryConvert<float>(this.Inputs[2].Value));
        }
    }
}
