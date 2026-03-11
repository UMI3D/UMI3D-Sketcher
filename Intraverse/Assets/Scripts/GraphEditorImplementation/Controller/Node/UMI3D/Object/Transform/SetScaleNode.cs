using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    [NodeLabel("Object/Transform/Set Scale")]
    public class SetScaleNode : AbstractSetTransformNode<Vector3, Vector3Dto>
    {
        public SetScaleNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher, server)
        {
        }

        public SetScaleNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.Inputs[3].Value = Space.Self;
        }

        /// <inheritdoc/>
        protected override UMI3DAsyncProperty<Vector3> GetPropertyToModify(UMI3DNode node) => node.objectScale;

        /// <inheritdoc/>
        protected override Vector3 GetStartValue(UMI3DNode node) => node.transform.localScale;

        /// <inheritdoc/>
        protected override Vector3Dto GetStartValueSerialized(UMI3DNode node) => node.transform.localScale.Dto();

        /// <inheritdoc/>
        protected override Vector3Dto GetStopValueSerialized(UMI3DNode node) => node.transform.localScale.Dto();

        /// <inheritdoc/>
        protected override Vector3 GetEndValue(UMI3DNode node, Vector3 value)
        {
            switch (this.Space)
            {
                case Space.World:
                    Vector3 currentWorldScale = node.transform.lossyScale; // Current world scale
                    Vector3 localScale = node.transform.localScale; // Current local scale

                    Vector3 scaleRatio = new(
                        currentWorldScale.x != 0 ? (value.x / currentWorldScale.x) : 0,
                        currentWorldScale.y != 0 ? (value.y / currentWorldScale.y) : 0,
                        currentWorldScale.z != 0 ? (value.z / currentWorldScale.z) : 0
                    );

                    return new Vector3(localScale.x * scaleRatio.x, localScale.y * scaleRatio.y, localScale.z * scaleRatio.z);
                case Space.Self:
                    return value;
                default:
                    break;
            }

            return Vector3.one;
        }

        /// <inheritdoc/>
        protected override IEnumerable<Operation> SetValue(UMI3DNode node, float progress, Vector3 start, Vector3 target, IEnumerable<UMI3DUser> users)
        {
            node.transform.localScale = Vector3.Lerp(start, target, progress);

            List<Operation> operations = new();

            if (users is null)
            {
                operations.Add(node.objectScale.SetValue(node.transform.localScale));
            }
            else
            {
                foreach (UMI3DUser user in users)
                    operations.Add(node.objectScale.SetValue(user, node.transform.localScale));
            }

            return operations;
        }
    }
}