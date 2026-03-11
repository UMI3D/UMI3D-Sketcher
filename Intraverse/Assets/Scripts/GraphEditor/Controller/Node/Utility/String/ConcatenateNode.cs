using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeLabel("Utility/String/Concatenate")]
    public class ConcatenateNode : AbstractNodeController
    {
        public ConcatenateNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.stringColor;
            this.Node.Tooltip = "Concatenate two strings.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("A", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .OnTrigger(SetText)
                    .Build(),
                CreateValueInAnchor("B", typeof(string))
                    .ValueInteractable()
                    .OnTrigger(SetText)
                    .DefaultValue(string.Empty)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("A + B", typeof(string))
                    .Build()
            };
        }

        private void SetText(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            this.Outputs[0].Value = GraphObjectConverter.TryConvert<string>(this.Inputs[0].Value) + GraphObjectConverter.TryConvert<string>(this.Inputs[1].Value);
        }
    }
}

