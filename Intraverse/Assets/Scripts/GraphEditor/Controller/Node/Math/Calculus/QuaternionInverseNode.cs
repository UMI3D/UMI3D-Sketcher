using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Invert Rotation")]
    public class QuaternionInverseNode : AbstractNodeController
    {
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
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Inverse", typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .Build()
            };
        }

        private void Invert(GraphAnchor anchor, object value)
        {
            Quaternion q = GraphObjectConverter.TryConvert<Quaternion>(value);
            anchor.Value = q;

            this.Outputs[0].Value = Quaternion.Inverse(q);
        }
    }
}

