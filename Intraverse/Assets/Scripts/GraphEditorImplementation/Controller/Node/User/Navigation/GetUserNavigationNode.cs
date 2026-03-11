using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation
{
    [NodeLabel("User/Navigation/Get User Navigation")]
    public class GetUserNavigationNode : AbstractNodeController
    {
        private ITransactionDispatcher transactionDispatcher;
        private IUMI3DServer iUMI3DServer;

        public const string IMMERSIVE = "Immersive";
        public const string OMNISCIENT = "Omniscient";
        public const string NULL_MODE = "Null";

        public GetUserNavigationNode(GraphController controller) : base(controller) { }

        public GetUserNavigationNode(IGraphController controller, ITransactionDispatcher object1, IUMI3DServer object2) : base(controller)
        {
            this.transactionDispatcher = object1;
            this.iUMI3DServer = object2;
        }

        public override void OnDelete()
        {
            base.OnDelete();
        }
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = "This node returns the navigation mode of the user, the result could be either " + IMMERSIVE + " or " + OMNISCIENT;
            this.Node.Tooltip += "\nif the user is null returns " + NULL_MODE;
        }
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
        {
            CreateTriggerInAnchor("")
                .OnTrigger(TriggerEvent)
                .Build(),
            CreateValueInAnchor("User", typeof(UMI3DUser))
                .ValueInteractable()
                .Build()
        };

            this.InternalOutputs = new List<GraphAnchor>()
        {
            CreateTriggerOutAnchor("")
                .Build(),
            CreateValueOutAnchor("User Navigation Mode", typeof(string))
                .ValueInteractable()
                .Build()
        };
        }

        public void TriggerEvent(GraphAnchor anchor, object value)
        {
            UMI3DUser user = this.Inputs[1].TryConvertValue<UMI3DUser>();
            string temp = "";

            if (user == null)
            {
                this.Outputs[1].Value = NULL_MODE;
                this.Outputs[0].TriggerObservers();
                return;
            }

            if (user.navigationMode == umi3d.common.NavigationMode.Default)
            {
                temp = IMMERSIVE;
            }
            else if (user.navigationMode == umi3d.common.NavigationMode.Omniscient)
            {
                temp = OMNISCIENT;
            }

            this.Outputs[1].Value = temp;
            this.Outputs[0].TriggerObservers();
        }
    }
}