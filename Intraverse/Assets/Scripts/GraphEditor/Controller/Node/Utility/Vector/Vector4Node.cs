#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.UtilityVector
{
    [NodeLabel("Utility/Vector/Vector4")]
    public class Vector4Node : AbstractNodeController
    {
        public Vector4Node(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Create a vector 4";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("x", typeof(float))
                    .OnTrigger(SetData)
                    .DefaultValue(0f)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("y", typeof(float))
                    .OnTrigger(SetData)
                    .DefaultValue(0f)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("z", typeof(float))
                    .OnTrigger(SetData)
                    .DefaultValue(0f)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("w", typeof(float))
                    .OnTrigger(SetData)
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Vector 4", typeof(Vector4))
                    .DefaultValue(Vector4.zero)
                    .Build()
            };
        }

        private void SetData(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value = new Vector4(GraphObjectConverter.TryConvert<float>(this.Inputs[0].Value),
                GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value),
                GraphObjectConverter.TryConvert<float>(this.Inputs[2].Value),
                GraphObjectConverter.TryConvert<float>(this.Inputs[3].Value));
        }
    }
}
#endif