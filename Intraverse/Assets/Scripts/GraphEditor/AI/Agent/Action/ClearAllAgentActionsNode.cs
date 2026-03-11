using com.inetum.agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Clear All Agent Actions")]
    public class ClearAllAgentActionsNode : AbstractAgentNode
    {
        private GraphAnchor agentAnchor;

        public ClearAllAgentActionsNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "Remove all actions that can be detected by an agent.\n"
                + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Clear)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void Clear(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            (this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent)?.ClearActions();

            this.Outputs[0].TriggerObservers();
        }
    }
}
