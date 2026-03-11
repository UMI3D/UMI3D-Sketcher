using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.core;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation
{
    [NodeLabel("User/Navigation/Set User Perspective Camera")]
    public class SetUserPerspectiveCameraNode : AbstractNodeController
    {
        private ITransactionDispatcher transactionDispatcher;
        private IUMI3DServer iUMI3DServer;

        public SetUserPerspectiveCameraNode(GraphController controller) : base(controller) { }

        public SetUserPerspectiveCameraNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server) : base(controller)
        {
            this.transactionDispatcher = dispatcher;
            this.iUMI3DServer = server;
        }

        public override void OnDelete()
        {
            base.OnDelete();
        }
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.objectColor;
            this.Node.Tooltip = "";
        }
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(ChangePerspective)
                    .Build(),
                CreateValueInAnchor("User", typeof(UMI3DUser))
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        public void ChangePerspective(GraphAnchor anchor, object value)
        {
            UMI3DUser user = this.Inputs[1].TryConvertValue<UMI3DUser>();
            if (user == null)
            {
                this.Outputs[0].TriggerObservers();
                return;
            }

            Transaction trans = new() { reliable = true };
            PerspectiveCameraProperties camOp = (PerspectiveCameraProperties)PerspectiveCameraProperties.GetDefault();
            camOp.users = new HashSet<UMI3DUser> { user };
            trans.AddIfNotNull(camOp);
            if (trans.Count() != 0) { trans.Dispatch(); }

            ;
            this.Outputs[0].TriggerObservers();
        }
    }
}