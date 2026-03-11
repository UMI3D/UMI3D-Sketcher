using com.inetum.agent;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Properties/Set Agent Situation")]
    public class SetAgentSituationNode : AbstractSetAgentPropertyNode<string>
    {
        public SetAgentSituationNode(IGraphController controller) : base(controller)
        {
        }

        protected override string GetPropertyName() => "Situation";

        protected override void SetProperty(IAgent agent, string newValue) => agent.Persona.Situation = newValue;
    }
}