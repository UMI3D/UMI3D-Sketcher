using com.inetum.agent;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Properties/Set Agent Behavior")]
    public class SetAgentBehaviorNode : AbstractSetAgentPropertyNode<string>
    {
        public SetAgentBehaviorNode(IGraphController controller) : base(controller)
        {
        }

        protected override string GetPropertyName() => "Behavior";

        protected override void SetProperty(IAgent agent, string newValue) => agent.Persona.Behaviour = newValue;
    }
}