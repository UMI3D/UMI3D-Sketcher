using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Environment
{
    [NodeLabel("Environment/Get Session Information")]
    public class GetSessionInformationNode : AbstractNodeController
    {
        public GetSessionInformationNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "Returns information about the session. \nOnly relevant when the environment is deployed on portal";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new();

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("World Id", typeof(int))
                    .DefaultValue(DTMWorldController.WorldId)
                    .Build(),
                CreateValueOutAnchor("Place Id", typeof(string))
                    .DefaultValue(DTMWorldController.VirtualPlaceInstanceGuid)
                    .Build(),
                CreateValueOutAnchor("Organization Id", typeof(int))
                    .DefaultValue(DTMWorldController.OrganizationId)
                    .Build()
            };
        }
    }
}
