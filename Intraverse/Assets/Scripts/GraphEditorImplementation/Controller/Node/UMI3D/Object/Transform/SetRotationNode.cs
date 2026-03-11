using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    [NodeLabel("Object/Transform/Set Rotation")]
    public class SetRotationNode : AbstractSetTransformNode<Quaternion, Vector4Dto>
    {
        public SetRotationNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher, server)
        {
        }

        public SetRotationNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override UMI3DAsyncProperty<Quaternion> GetPropertyToModify(UMI3DNode node) => node.objectRotation;

        /// <inheritdoc/>
        protected override Quaternion GetStartValue(UMI3DNode node)
        {
            switch (this.Space)
            {
                case Space.World:
                    return node.transform.rotation;
                case Space.Self:
                    return node.transform.localRotation;
                default:
                    break;
            }

            return Quaternion.identity;
        }

        /// <inheritdoc/>
        protected override Vector4Dto GetStartValueSerialized(UMI3DNode node) => GetStartValue(node).Dto();

        /// <inheritdoc/>
        protected override Vector4Dto GetStopValueSerialized(UMI3DNode node) => node.transform.localRotation.Dto();

        /// <inheritdoc/>
        protected override Quaternion GetEndValue(UMI3DNode node, Vector3 value) => Quaternion.Euler(value);

        /// <inheritdoc/>
        protected override IEnumerable<Operation> SetValue(UMI3DNode node, float progress, Quaternion start, Quaternion target, IEnumerable<UMI3DUser> users)
        {
            switch (this.Space)
            {
                case Space.World:
                    node.transform.rotation = Quaternion.Lerp(start, target, progress);
                    break;
                case Space.Self:
                    node.transform.localRotation = Quaternion.Lerp(start, target, progress);
                    break;
                default:
                    break;
            }

            List<Operation> operations = new();
            if (users is null)
            {
                operations.Add(node.objectRotation.SetValue(node.transform.localRotation));
            }
            else
            {
                foreach (UMI3DUser user in users)
                    operations.Add(node.objectRotation.SetValue(user, node.transform.localRotation));
            }

            return operations;
        }
    }
}