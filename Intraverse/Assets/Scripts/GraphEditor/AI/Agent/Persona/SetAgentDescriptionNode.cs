using com.inetum.agent;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Properties/Set Agent Description")]
    public class SetAgentDescriptionNode : AbstractSetAgentPropertyNode<string>
    {
        public SetAgentDescriptionNode(IGraphController controller) : base(controller)
        {
        }

        protected override string GetPropertyName() => "Description";

        protected override void SetProperty(IAgent agent, string newValue) => agent.Persona.Description = newValue;
    }
}