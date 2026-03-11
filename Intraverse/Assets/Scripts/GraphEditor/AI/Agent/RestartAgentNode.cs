using com.inetum.agent;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Restart Agent")]
    public class RestartAgentNode : AbstractAgentNode
    {
        private GraphAnchor agentAnchorIn;

        public RestartAgentNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Restart the conversation with an Agent.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Restart)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentAnchorIn),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void Restart(GraphAnchor anchor, object _)
        {
            IAgent agent = this.agentAnchorIn.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            if (agent != null)
            {
                agent.ResetHistory();
            }
            else
            {
                this.GraphController.Logger.LogError($"[RestartAgentNode] There is no Agent set");
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}