#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.UtilityVector
{
    [NodeLabel("Utility/Vector/Vector3")]
    public class Vector3Node : AbstractNodeController
    {
        public Vector3Node(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Create a vector 3";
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
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Vector 3", typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .Build()
            };
        }

        private void SetData(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value = new Vector3(GraphObjectConverter.TryConvert<float>(this.Inputs[0].Value),
                GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value),
                GraphObjectConverter.TryConvert<float>(this.Inputs[2].Value));
        }
    }
}
#endif