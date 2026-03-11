using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Math/Calculus/Comparator")]
    public class ComparatorNode : AbstractNodeController
    {
        public const string DIFFERENT_LABEL = "A - B";
        public const string EQUAL_LABEL = "A == B";
        public const string GREATER_LABEL = "A > B";
        public const string LOWER_LABEL = "A < B";
        public const string GREATER_OR_EQUAL_LABEL = "A >= B";
        public const string LOWER_OR_EQUAL_LABEL = "A <= B";

        #region Fields

        private GraphAnchor modeInAnchor, valueAInAnchor, valueBInAnchor, resOutAnchor;

        public enum ComparatorMode { Different, Equal, Greater, Lower, GreaterOrEqual, LowerOrEqual }

        internal ComparatorMode CurrentComparatorMode => this.modeInAnchor.TryConvertValue<ComparatorMode>();

        #endregion

        #region Methods

        public ComparatorNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Compare two values A and B (==, !=, >, >=, <, <=)";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Mode", typeof(ComparatorMode))
                    .ValueInteractable()
                    .DefaultValue(ComparatorMode.Equal)
                    .OnTrigger(SetMode)
                    .Build(out this.modeInAnchor),
                CreateValueInAnchor("A", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(out this.valueAInAnchor),
                CreateValueInAnchor("B", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(out this.valueBInAnchor),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("A == B", typeof(bool))
                    .ValueDisplayed()
                    .DefaultValue(false)
                    .Build(out this.resOutAnchor)
            };

            Compute();
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<ComparatorMode>(value);

            Compute();

            switch (anchor.Value)
            {
                case ComparatorMode.Different:
                    this.Outputs[0].Name = DIFFERENT_LABEL;
                    break;
                case ComparatorMode.Equal:
                    this.Outputs[0].Name = EQUAL_LABEL;
                    break;
                case ComparatorMode.Greater:
                    this.Outputs[0].Name = GREATER_LABEL;
                    break;
                case ComparatorMode.Lower:
                    this.Outputs[0].Name = LOWER_LABEL;
                    break;
                case ComparatorMode.GreaterOrEqual:
                    this.Outputs[0].Name = GREATER_OR_EQUAL_LABEL;
                    break;
                case ComparatorMode.LowerOrEqual:
                    this.Outputs[0].Name = LOWER_OR_EQUAL_LABEL;
                    break;
            }

            NotifyViewSetEntity(this.Outputs[0]);
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<float>(value);

            Compute();
        }

        public virtual void Compute()
        {
            float a = this.valueAInAnchor.TryConvertValue<float>();
            float b = this.valueBInAnchor.TryConvertValue<float>();
            bool res = false;

            switch (this.CurrentComparatorMode)
            {
                case ComparatorMode.Different:
                    res = a != b;
                    break;
                case ComparatorMode.Equal:
                    res = a == b;
                    break;
                case ComparatorMode.Greater:
                    res = a > b;
                    break;
                case ComparatorMode.Lower:
                    res = a < b;
                    break;
                case ComparatorMode.GreaterOrEqual:
                    res = a >= b;
                    break;
                case ComparatorMode.LowerOrEqual:
                    res = a <= b;
                    break;
            }

            this.resOutAnchor.Value = res;
        }

        #endregion
    }
}