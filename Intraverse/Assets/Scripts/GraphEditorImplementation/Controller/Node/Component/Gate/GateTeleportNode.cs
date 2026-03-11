using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component
{
    [NodeLabel("Component/Gate/Teleport User Via Gate")]
    public class GateTeleportNode : AbstractNodeController
    {
        public GateTeleportNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Teleport selected users to a gate destination. Gates can be created via Gate Component."
            + "/n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Teleport)
                    .Build(),
                CreateValueInAnchor("Gate", typeof(AbstractComponent))
                    .Filter(GraphEditorFilter.GetFilterForType(typeof(ComponentGate)))
                    .Tooltip("Users will be teleported to destination linked to this gate.")
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Teleport(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            ComponentGate gate = this.Inputs[1].TryConvertValue<ComponentGate>();

            if (gate is not null)
            {
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2]);
                users ??= UMI3DServer.Instance.UserSetWhenHasJoined();

                foreach (UMI3DUser u in users)
                {
                    gate.OnInteract(u);
                }
            }

            this.Outputs[0].TriggerObservers();

        }
    }
}

