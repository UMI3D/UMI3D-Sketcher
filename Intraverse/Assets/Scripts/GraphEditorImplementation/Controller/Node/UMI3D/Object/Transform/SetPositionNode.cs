using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    [NodeLabel("Object/Transform/Set Position")]
    public class SetPositionNode : AbstractSetTransformNode<Vector3, Vector3Dto>
    {
        public SetPositionNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher, server)
        {
        }

        public SetPositionNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        /// <inheritdoc/>
        protected override UMI3DAsyncProperty<Vector3> GetPropertyToModify(UMI3DNode node) => node.objectPosition;

        /// <inheritdoc/>
        protected override Vector3 GetStartValue(UMI3DNode node)
        {
            switch (this.Space)
            {
                case Space.World:
                    return node.transform.position;
                case Space.Self:
                    return node.transform.localPosition;
                default:
                    break;
            }

            return Vector3.zero;
        }

        /// <inheritdoc/>
        protected override Vector3Dto GetStartValueSerialized(UMI3DNode node) => GetStartValue(node).Dto();

        /// <inheritdoc/>
        protected override Vector3Dto GetStopValueSerialized(UMI3DNode node) => node.transform.localPosition.Dto();

        /// <inheritdoc/>
        protected override Vector3 GetEndValue(UMI3DNode node, Vector3 value) => value;

        /// <inheritdoc/>
        protected override IEnumerable<Operation> SetValue(UMI3DNode node, float progress, Vector3 start, Vector3 target, IEnumerable<UMI3DUser> users)
        {
            switch (this.Space)
            {
                case Space.World:
                    node.transform.position = Vector3.Lerp(start, target, progress);
                    break;
                case Space.Self:
                    node.transform.localPosition = Vector3.Lerp(start, target, progress);
                    break;
                default:
                    break;
            }

            List<Operation> operations = new();

            if (users is null)
            {
                operations.Add(node.objectPosition.SetValue(node.transform.localPosition));
            }
            else
            {
                foreach (UMI3DUser user in users)
                    operations.Add(node.objectPosition.SetValue(user, node.transform.localPosition));
            }

            return operations;
        }
    }
}