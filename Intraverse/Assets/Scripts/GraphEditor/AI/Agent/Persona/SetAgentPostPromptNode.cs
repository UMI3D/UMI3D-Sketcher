using com.inetum.agent;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Properties/Set Agent Post Prompt")]
    public class SetAgentPostPromptNode : AbstractSetAgentPropertyNode<string>
    {
        public SetAgentPostPromptNode(IGraphController controller) : base(controller)
        {
        }

        protected override string GetPropertyName() => "Post Prompt";

        protected override void SetProperty(IAgent agent, string newValue) => agent.PostPromptInstruction = newValue;
    }
}