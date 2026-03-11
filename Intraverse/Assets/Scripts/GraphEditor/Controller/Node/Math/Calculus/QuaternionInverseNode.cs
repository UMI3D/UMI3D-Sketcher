#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Invert Rotation")]
    public class QuaternionInverseNode : AbstractNodeController
    {
        private GraphAnchor valueInAnchor, resOutAnchor;

        public QuaternionInverseNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Inverse a rotation";
            this.Node.Color = GraphEditorColor.vectorColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Rotation", typeof(Quaternion))
                    .ValueInteractable()
                    .DefaultValue(Quaternion.identity)
                    .Tooltip("Rotation to invert")
                    .OnTrigger(Invert)
                    .Build(out this.valueInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Inverse", typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .Build(out this.resOutAnchor)
            };
        }

        private void Invert(GraphAnchor anchor, object value)
        {
            Quaternion q = GraphObjectConverter.TryConvert<Quaternion>(value);
            anchor.Value = q;

            this.resOutAnchor.Value = Quaternion.Inverse(q);
        }
    }
}
#endif