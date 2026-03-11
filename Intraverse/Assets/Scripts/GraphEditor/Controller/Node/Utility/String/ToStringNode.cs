using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeLabel("Utility/String/To String")]
    public class ToStringNode : AbstractNodeController
    {
        public ToStringNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.stringColor;
            this.Node.Tooltip = "Convert an object to a string value.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Value", typeof(object))
                    .ValueInteractable()
                    .DefaultValue("")
                    .OnTrigger((anchor, value) =>
                    {
                        anchor.Value = value;
                        this.Outputs[0].Value = value?.ToString();
                    })
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("", typeof(string))
                    .ValueDisplayed()
                    .DefaultValue("")
                    .Build()
            };
        }
    }
}