using Intraverse.GraphEditor.Common;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties
{
    [NodeLabel("Object/Properties/Set Object Traversable")]
    public class SetObjectTraversableNode : AbstractSetObjectPropertyNode<bool>
    {
        public SetObjectTraversableNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = "Set an object traversable or not.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override IEnumerable<Operation> ModifyProperty(UMI3DNode node, IEnumerable<UMI3DUser> users, bool newValue)
        {
            List<Operation> ops = new();

            if (node is UMI3DModel model)
            {
                if (users is null)
                {
                    ops.Add(model.objectTraversable.SetValue(newValue));

                    if (model.objectTraversable.Sync() is SetEntityProperty sync)
                        ops.Add(sync);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        ops.Add(model.objectTraversable.SetValue(user, newValue));
                }
            }
            else if (node is UMI3DSubModel subModel)
            {
                if (users is null)
                {
                    ops.Add(subModel.objectTraversable.SetValue(newValue));

                    if (subModel.objectTraversable.Sync() is SetEntityProperty sync)
                        ops.Add(sync);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        ops.Add(subModel.objectTraversable.SetValue(user, newValue));
                }
            }

            return ops;
        }

        protected override string GetPropertyTooltip() => "If true set traversable, otherwise non traversable";
    }
}