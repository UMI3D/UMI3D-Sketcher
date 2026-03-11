#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Vector Operation")]
    public class VectorOperationNode : AbstractNodeController
    {
        public const string ADDITION_MODE_LABEL = "A + B";

        public const string SUBSTRACTION_MODE_LABEL = "A - B";

        public const string MULTIPLY_BY_SCALAR_MODE_LABEL = "A * B";

        public const string DOT_MODE_LABEL = "A . B";

        public const string CROSS_MODE_LABEL = "A ^ B";

        private GraphAnchor valueAInAnchor, valueBInAnchor, modeInAnchor, resOutAnchor;

        public VectorOperationNode(IGraphController controller) : base(controller)
        {
        }

        public enum VectorOperationMode { Addition, Subtraction, MultiplyByScalar, DotProduct, CrossProduct }

        protected VectorOperationMode CurrentOperationMode => this.modeInAnchor.TryConvertValue<VectorOperationMode>();

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Perform mathematical operations for vectors (addition, subtraction, multiplication by scalar, dot and cross product).";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Mode", typeof(VectorOperationMode))
                    .ValueInteractable()
                    .DefaultValue(VectorOperationMode.Addition)
                    .OnTrigger(SetMode)
                    .Build(out this.modeInAnchor),
                CreateValueInAnchor("A", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(SetInput)
                    .Build(out this.valueAInAnchor),
                CreateValueInAnchor("B", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(SetInput)
                    .Build(out this.valueBInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor(ADDITION_MODE_LABEL, typeof(Vector3))
                    .Build(out this.resOutAnchor),
            };

            Compute();
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<VectorOperationMode>(value);

            switch (this.CurrentOperationMode)
            {
                case VectorOperationMode.Addition:
                    this.resOutAnchor.Name = ADDITION_MODE_LABEL;
                    break;
                case VectorOperationMode.Subtraction:
                    this.resOutAnchor.Name = SUBSTRACTION_MODE_LABEL;
                    break;
                case VectorOperationMode.MultiplyByScalar:
                    this.resOutAnchor.Name = MULTIPLY_BY_SCALAR_MODE_LABEL;
                    break;
                case VectorOperationMode.DotProduct:
                    this.resOutAnchor.Name = DOT_MODE_LABEL;
                    break;
                case VectorOperationMode.CrossProduct:
                    this.resOutAnchor.Name = CROSS_MODE_LABEL;
                    break;
            }

            if (this.CurrentOperationMode == VectorOperationMode.MultiplyByScalar)
            {
                this.valueAInAnchor.Type = typeof(Vector3).AssemblyQualifiedName;
                this.valueBInAnchor.Type = typeof(float).AssemblyQualifiedName;
            }
            else
            {
                this.valueAInAnchor.Type = typeof(Vector3).AssemblyQualifiedName;
                this.valueBInAnchor.Type = typeof(Vector3).AssemblyQualifiedName;
            }

            if (this.CurrentOperationMode == VectorOperationMode.DotProduct)
            {
                this.resOutAnchor.Type = typeof(float).AssemblyQualifiedName;
            }
            else
            {
                this.resOutAnchor.Type = typeof(Vector3).AssemblyQualifiedName;
            }

            NotifyViewSetEntity(this.Inputs[0]);
            NotifyViewSetEntity(this.valueAInAnchor);
            NotifyViewSetEntity(this.valueBInAnchor);
            NotifyViewSetEntity(this.resOutAnchor);

            Compute();
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            Compute();
        }

        public virtual void Compute()
        {
            switch (this.CurrentOperationMode)
            {
                case VectorOperationMode.Addition:
                    this.resOutAnchor.Value = this.valueAInAnchor.TryConvertValue<Vector3>()
                        + this.valueBInAnchor.TryConvertValue<Vector3>();
                    break;
                case VectorOperationMode.Subtraction:
                    this.resOutAnchor.Value = this.valueAInAnchor.TryConvertValue<Vector3>()
                        - this.valueBInAnchor.TryConvertValue<Vector3>();
                    break;
                case VectorOperationMode.MultiplyByScalar:
                    this.resOutAnchor.Value = this.valueAInAnchor.TryConvertValue<Vector3>()
                        * this.valueBInAnchor.TryConvertValue<float>();
                    break;
                case VectorOperationMode.DotProduct:
                    this.resOutAnchor.Value = Vector3.Dot(this.valueAInAnchor.TryConvertValue<Vector3>(),
                        this.valueBInAnchor.TryConvertValue<Vector3>());
                    break;
                case VectorOperationMode.CrossProduct:
                    this.resOutAnchor.Value = Vector3.Cross(this.valueAInAnchor.TryConvertValue<Vector3>(),
                       this.valueBInAnchor.TryConvertValue<Vector3>());
                    break;
            }
        }
    }
}
#endif