using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    [NodeLabel("Object/Transform/Rotate")]
    public class RotateNode : AbstractMovementNode<Quaternion>
    {
        public RotateNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override string GetNodeTooltip() => "Rotate a 3d object";

        protected override IEnumerable<Operation> Perform(UMI3DNode node, Space space, Quaternion value, IEnumerable<UMI3DUser> users)
        {
            List<Operation> operations = new();

            node.transform.Rotate(value.eulerAngles, space);

            if (users is null)
            {
                operations.Add(node.objectRotation.SetValue(node.transform.localRotation));

                if (node.objectRotation.Sync() is SetEntityProperty sync)
                    operations.Add(sync);
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    operations.Add(node.objectRotation.SetValue(user, node.transform.localRotation));
                }
            }

            return operations;
        }
    }
}

