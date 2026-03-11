using Intraverse.GraphEditor.Common;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties
{
    [NodeLabel("Object/Properties/Set Object Active")]
    public class SetObjectActiveNode : AbstractSetObjectPropertyNode<bool>
    {
        #region Methods

        public SetObjectActiveNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = "Activate/Deactivate an object.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override IEnumerable<Operation> ModifyProperty(UMI3DNode node, IEnumerable<UMI3DUser> users, bool newValue)
        {
            List<Operation> ops = new();

            if (users is null)
            {
                ops.Add(node.objectActive.SetValue(newValue));

                if (node.objectActive.Sync() is SetEntityProperty sync)
                    ops.Add(sync);
            }
            else
            {
                foreach (UMI3DUser user in users)
                    ops.Add(node.objectActive.SetValue(user, newValue));
            }

            return ops;
        }

        protected override string GetPropertyTooltip() => "If true activate, otherwise deactivate";

        #endregion
    }
}