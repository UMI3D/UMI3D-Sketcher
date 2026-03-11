using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Math/Calculus/Vector Operation")]
    public class VectorOperationNode : AbstractNodeController
    {
        public VectorOperationNode(GraphController controller) : base(controller)
        {
        }

        public enum VectorOperationMode { Addition, Subtraction, MultiplyByScalar, DotProduct, CrossProduct }

        protected VectorOperationMode CurrentOperationMode => GraphObjectConverter.TryConvert<VectorOperationMode>(this.Inputs[0].Value);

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
                    .Build(),
                CreateValueInAnchor("A", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(SetInput)
                    .Build(),
                CreateValueInAnchor("B", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(SetInput)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("A + B", typeof(Vector3))
                    .Build(),
            };

            this.Compute();
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<VectorOperationMode>(value);

            switch (this.CurrentOperationMode)
            {
                case VectorOperationMode.Addition:
                    this.Outputs[0].Name = "A + B";

                    break;
                case VectorOperationMode.Subtraction:
                    this.Outputs[0].Name = "A - B";
                    break;
                case VectorOperationMode.MultiplyByScalar:
                    this.Outputs[0].Name = "A * B";
                    break;
                case VectorOperationMode.DotProduct:
                    this.Outputs[0].Name = "A . B";
                    break;
                case VectorOperationMode.CrossProduct:
                    this.Outputs[0].Name = "A ^ B";
                    break;
                default:
                    break;
            }

            if (this.CurrentOperationMode == VectorOperationMode.MultiplyByScalar)
            {
                this.Inputs[1].Type = typeof(Vector3).AssemblyQualifiedName;
                this.Inputs[2].Type = typeof(float).AssemblyQualifiedName;
            }
            else
            {
                this.Inputs[1].Type = typeof(Vector3).AssemblyQualifiedName;
                this.Inputs[2].Type = typeof(Vector3).AssemblyQualifiedName;
            }

            if (this.CurrentOperationMode == VectorOperationMode.DotProduct)
            {
                this.Outputs[0].Type = typeof(float).AssemblyQualifiedName;
            }
            else
            {
                this.Outputs[0].Type = typeof(Vector3).AssemblyQualifiedName;
            }

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[0]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[1]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[0]);

            this.Compute();
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            this.Compute();
        }

        public virtual void Compute()
        {
            switch (this.CurrentOperationMode)
            {
                case VectorOperationMode.Addition:
                    this.Outputs[0].Value = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value)
                        + GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value);
                    break;
                case VectorOperationMode.Subtraction:
                    this.Outputs[0].Value = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value)
                        - GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value);
                    break;
                case VectorOperationMode.MultiplyByScalar:
                    this.Outputs[0].Value = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value)
                        * GraphObjectConverter.TryConvert<float>(this.Inputs[2].Value);
                    break;
                case VectorOperationMode.DotProduct:
                    this.Outputs[0].Value = Vector3.Dot(GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value),
                        GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value));
                    break;
                case VectorOperationMode.CrossProduct:
                    this.Outputs[0].Value = Vector3.Cross(GraphObjectConverter.TryConvert<Vector3>(this.Inputs[1].Value),
                        GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value));
                    break;
                default:
                    break;
            }
        }
    }
}