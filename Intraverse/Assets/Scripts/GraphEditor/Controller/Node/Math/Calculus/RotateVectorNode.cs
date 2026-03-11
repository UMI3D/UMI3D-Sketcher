#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Rotate Vector")]
    public class RotateVectorNode : AbstractNodeController
    {
        private GraphAnchor rotationInAnchor, vectorInAnchor, resultOutAnchor;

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
                    .Build(out this.rotationInAnchor),
                CreateValueInAnchor("Vector3", typeof(Vector3))
                    .ValueInteractable()
                    .ValueDisplayed()
                    .Tooltip("Vector to rotate")
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(Compute)
                    .Build(out this.vectorInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Result", typeof(Vector3))
                    .Tooltip("Result = Quaternion * Vector3")
                    .DefaultValue(Vector3.zero)
                    .Build(out this.resultOutAnchor),
            };
        }

        private void Compute(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.resultOutAnchor.Value =
                this.rotationInAnchor.TryConvertValue<Quaternion>() * this.vectorInAnchor.TryConvertValue<Vector3>();
        }
    }
}
#endif