using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeLabel("Utility/String/Is String Null Or Empty")]
    [NodeFilters(NodeFilters.CORE)]
    public class IsStringNullOrEmptyNode : AbstractNodeController
    {
        private GraphAnchor valueInAnchor, orWhitespaceInAnchor;

        private GraphAnchor resultOutAnchor;

        public IsStringNullOrEmptyNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.stringColor;
            this.Node.Tooltip = "Tests if a string value is either nul or empty (\"\").\n"
                + "If or whitespace is checked, the node returns true also if the string is only composed of whitespaces.\n"
                + "Without or whitespace checked, multine \"empty\" lines returns false";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Value", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .OnTrigger(OnValueChanged)
                    .Build(out this.valueInAnchor),
                CreateValueInAnchor("Or Whitespace", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("If checked, the node returns true also if the string is only composed of whitespaces.")
                    .OnTrigger(OnOrWhitespaceChanged)
                    .DefaultValue(true)
                    .Build(out this.orWhitespaceInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("", typeof(bool))
                    .Tooltip("Result")
                    .ValueDisplayed()
                    .DefaultValue(true)
                    .Build(out this.resultOutAnchor)
            };
        }

        private void OnValueChanged(GraphAnchor anchor, object newValue)
        {
            string value = GraphObjectConverter.TryConvert<string>(newValue);
            anchor.Value = value;
            Check(value, this.orWhitespaceInAnchor.TryConvertValue<bool>());
        }

        private void OnOrWhitespaceChanged(GraphAnchor anchor, object newValue)
        {
            bool orWhitespace = GraphObjectConverter.TryConvert<bool>(newValue);
            anchor.Value = orWhitespace;

            Check(this.valueInAnchor.TryConvertValue<string>(), orWhitespace);
        }

        private void Check(string value, bool orWhitespace)
        {
            if (orWhitespace)
                this.resultOutAnchor.Value = string.IsNullOrWhiteSpace(value);
            else
                this.resultOutAnchor.Value = string.IsNullOrEmpty(value);
        }
    }
}