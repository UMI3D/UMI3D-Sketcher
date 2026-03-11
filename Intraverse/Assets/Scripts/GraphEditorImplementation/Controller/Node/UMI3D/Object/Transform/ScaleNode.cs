using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    [NodeLabel("Object/Transform/Scale")]
    public class ScaleNode : AbstractMovementNode<Vector3>
    {
        public ScaleNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override string GetNodeTooltip() => "Scale a 3d object";

        protected override IEnumerable<Operation> Perform(UMI3DNode node, Space space, Vector3 value, IEnumerable<UMI3DUser> users)
        {
            List<Operation> operations = new();

            switch (space)
            {
                case Space.World:
                    value = Vector3.Scale(node.transform.localScale, value);

                    Vector3 currentWorldScale = node.transform.lossyScale; // Current world scale
                    Vector3 localScale = node.transform.localScale; // Current local scale

                    Vector3 scaleRatio = new(
                        currentWorldScale.x != 0 ? (value.x / currentWorldScale.x) : 0,
                        currentWorldScale.y != 0 ? (value.y / currentWorldScale.y) : 0,
                        currentWorldScale.z != 0 ? (value.z / currentWorldScale.z) : 0
                    );

                    node.transform.localScale = new Vector3(localScale.x * scaleRatio.x, localScale.y * scaleRatio.y, localScale.z * scaleRatio.z);

                    break;
                case Space.Self:
                    node.transform.localScale = Vector3.Scale(node.transform.localScale, value);
                    break;
                default:
                    break;
            }

            if (users is null)
            {
                operations.Add(node.objectScale.SetValue(node.transform.localScale));

                if (node.objectScale.Sync() is SetEntityProperty sync)
                    operations.Add(sync);
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    operations.Add(node.objectScale.SetValue(user, node.transform.localScale));
                }
            }

            return operations;
        }
    }
}

