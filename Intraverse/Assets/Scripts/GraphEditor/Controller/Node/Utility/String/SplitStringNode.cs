using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeLabel("Utility/String/Split String")]
    [NodeFilters(NodeFilters.CORE)]
    public class SplitStringNode : AbstractNodeController
    {
        GraphAnchor value, separator, output;

        public SplitStringNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.stringColor;
            this.Node.Tooltip = "Split a string using the separator and return a collection containing all the results.";
        }

        protected override void DefineInputsAndOutputs()
        {

            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Value", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .OnTrigger(Split)
                    .Build(out this.value),
                CreateValueInAnchor("Separator", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .OnTrigger(Split)
                    .Build(out this.separator)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("", typeof(IEnumerable<string>))
                    .ValueDisplayed()
                    .DefaultValue("")
                    .Build(out this.output)
            };
        }

        void Split(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            string anchorValue = this.value.TryConvertValue<string>();
            string separatorValue = this.separator.TryConvertValue<string>();

            if (anchorValue == null)
            {
                this.output.Value = string.Empty;
                return;
            }

            if (separatorValue == null)
            {
                this.output.Value = anchorValue;
                return;
            }

            this.output.Value = anchorValue.Split(separatorValue);
        }
    }
}