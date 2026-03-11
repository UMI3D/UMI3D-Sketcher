using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Comparator")]
    public class ComparatorNode : AbstractNodeController
    {
        #region Fields

        public enum ComparatorMode { Different, Equal, Greater, Lower, GreaterOrEqual, LowerOrEqual }

        internal ComparatorMode CurrentComparatorMode => GraphObjectConverter.TryConvert<ComparatorMode>(this.Inputs[0].Value);

        #endregion

        #region Methods

        public ComparatorNode(GraphController controller) : base(controller)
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
                    .Build(),
                CreateValueInAnchor("A", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(),
                CreateValueInAnchor("B", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .OnTrigger(SetInput)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("A == B", typeof(bool))
                    .ValueDisplayed()
                    .DefaultValue(false)
                    .Build()
            };

            this.Compute();
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<ComparatorMode>(value);

            this.Compute();

            switch (anchor.Value)
            {
                case ComparatorMode.Different:
                    this.Outputs[0].Name = "A - B";
                    break;
                case ComparatorMode.Equal:
                    this.Outputs[0].Name = "A == B";
                    break;
                case ComparatorMode.Greater:
                    this.Outputs[0].Name = "A > B";
                    break;
                case ComparatorMode.Lower:
                    this.Outputs[0].Name = "A < B";
                    break;
                case ComparatorMode.GreaterOrEqual:
                    this.Outputs[0].Name = "A >= B";
                    break;
                case ComparatorMode.LowerOrEqual:
                    this.Outputs[0].Name = "A <= B";
                    break;
                default:
                    break;
            }

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[0]);
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<float>(value);

            this.Compute();
        }

        public virtual void Compute()
        {
            float a = GraphObjectConverter.TryConvert<float>(this.Inputs[1].Value);
            float b = GraphObjectConverter.TryConvert<float>(this.Inputs[2].Value);

            switch (this.CurrentComparatorMode)
            {
                case ComparatorMode.Different:
                    this.Outputs[0].Value = a != b;
                    break;
                case ComparatorMode.Equal:
                    this.Outputs[0].Value = a == b;
                    break;
                case ComparatorMode.Greater:
                    this.Outputs[0].Value = a > b;
                    break;
                case ComparatorMode.Lower:
                    this.Outputs[0].Value = a < b;
                    break;
                case ComparatorMode.GreaterOrEqual:
                    this.Outputs[0].Value = a >= b;
                    break;
                case ComparatorMode.LowerOrEqual:
                    this.Outputs[0].Value = a <= b;
                    break;
                default:
                    return;
            }
        }

        #endregion
    }
}