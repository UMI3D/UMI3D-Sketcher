#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Multiply Rotations")]
    public class QuaternionMultiplyNode : AbstractNodeController
    {
        GraphAnchor a, b;

        public QuaternionMultiplyNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Multiply two rotations";
            this.Node.Color = GraphEditorColor.vectorColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("A", typeof(Quaternion))
                    .ValueInteractable()
                    .DefaultValue(Quaternion.identity)
                    .OnTrigger(Set)
                    .Build(out this.a),
                CreateValueInAnchor("B", typeof(Quaternion))
                    .ValueInteractable()
                    .DefaultValue(Quaternion.identity)
                    .OnTrigger(Set)
                    .Build(out this.b)
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("A * B", typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .Build()
            };
        }

        private void Set(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            Compute();
        }

        private void Compute()
        {
            Quaternion qA = this.a.TryConvertValue<Quaternion>();
            Quaternion qB = this.b.TryConvertValue<Quaternion>();

            this.Outputs[0].Value = qA * qB;
        }
    }
}
#endif