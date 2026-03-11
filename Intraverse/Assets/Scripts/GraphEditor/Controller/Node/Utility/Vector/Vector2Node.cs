#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.UtilityVector
{
    [NodeLabel("Utility/Vector/Vector2")]
    public class Vector2Node : AbstractNodeController
    {
        public Vector2Node(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Create a Vector2";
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
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Vector 2", typeof(Vector2))
                    .DefaultValue(Vector2.zero)
                    .Build()
            };
        }

        private void SetData(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value = new Vector2(GraphObjectConverter.TryConvert<float>(this.Inputs[0].Value)
                , GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value));
        }
    }
}
#endif