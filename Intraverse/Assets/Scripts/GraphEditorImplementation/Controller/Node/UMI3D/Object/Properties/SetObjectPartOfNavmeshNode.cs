using Intraverse.GraphEditor.Common;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties
{
    [NodeLabel("Object/Properties/Set Object Part Of Navmesh")]
    public class SetObjectPartOfNavmeshNode : AbstractSetObjectPropertyNode<bool>
    {
        public SetObjectPartOfNavmeshNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {

            this.Node.Color = GraphEditorColor.booleanColor;
            this.Node.Tooltip = "Set an object part of navmesh or not.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override IEnumerable<Operation> ModifyProperty(UMI3DNode node, IEnumerable<UMI3DUser> users, bool newValue)
        {
            List<Operation> ops = new();

            if (node is UMI3DModel model)
            {
                if (users is null)
                {
                    ops.Add(model.objectPartOfNavmesh.SetValue(newValue));

                    if (model.objectPartOfNavmesh.Sync() is SetEntityProperty sync)
                        ops.Add(sync);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        ops.Add(model.objectPartOfNavmesh.SetValue(user, newValue));
                }
            }
            else if (node is UMI3DSubModel subModel)
            {
                if (users is null)
                {
                    ops.Add(subModel.objectPartOfNavmesh.SetValue(newValue));

                    if (subModel.objectPartOfNavmesh.Sync() is SetEntityProperty sync)
                        ops.Add(sync);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        ops.Add(subModel.objectPartOfNavmesh.SetValue(user, newValue));
                }
            }

            return ops;
        }

        protected override string GetPropertyTooltip() => "If true set part of navmesh, otherwise not";
    }
}