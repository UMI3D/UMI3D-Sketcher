using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Rotate Vector")]
    public class RotateVectorNode : AbstractNodeController
    {
        public RotateVectorNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Multiply a vector by a quaternion to rotate it.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Rotation", typeof(Quaternion))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Rotation")
                    .DefaultValue(Quaternion.identity)
                    .OnTrigger(Compute)
                    .Build(),
                CreateValueInAnchor("Vector3", typeof(Vector3))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Vector to rotate")
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(Compute)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Result", typeof(Vector3))
                    .Tooltip("Result = Quaternion * Vector3")
                    .DefaultValue(Vector3.zero)
                    .Build(),
            };
        }

        private void Compute(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value =
                GraphObjectConverter.TryConvert<Quaternion>(this.Inputs[0].Value) * GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value);
        }
    }
}

