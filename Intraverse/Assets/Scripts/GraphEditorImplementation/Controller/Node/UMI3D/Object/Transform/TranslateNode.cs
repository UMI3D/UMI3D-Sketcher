using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    [NodeLabel("Object/Transform/Translate")]
    public class TranslateNode : AbstractMovementNode<Vector3>
    {
        public TranslateNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override string GetNodeTooltip() => "Translate a 3d object";

        protected override IEnumerable<Operation> Perform(UMI3DNode node, Space space, Vector3 value, IEnumerable<UMI3DUser> users)
        {
            List<Operation> operations = new();

            node.transform.Translate(value, space);

            if (users is null)
            {
                operations.Add(node.objectPosition.SetValue(node.transform.localPosition));

                if (node.objectPosition.Sync() is SetEntityProperty sync)
                    operations.Add(sync);
            }
            else
            {
                foreach (UMI3DUser user in users)
                {
                    operations.Add(node.objectPosition.SetValue(user, node.transform.localPosition));
                }
            }

            return operations;
        }
    }
}

