using com.inetum.agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Interrupt Agent Chat")]
    public class InterruptAgentChatNode : AbstractAgentNode
    {
        internal GraphAnchor agentChatTriggerOutAnchor;

        internal GraphAnchor agentChatAnchor, agentChatTriggerInAnchor, agentChatForceInterruptAnchor;

        private const string AGENT_FORCE_INTERRUPT_NAME = "Force interrupt";
        private const string AGENT_FORCE_INTERRUPT_TOOLTIP = "When true, interrupt the agent even if interruption is disabled.";

        public InterruptAgentChatNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "A node to get npc sentences when they chat with users.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(InterruptAgent)
                    .Build(out this.agentChatTriggerInAnchor),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(this.ServiceProvider.GetService(typeof(IAgent)))
                    .Build(out this.agentChatAnchor),
                CreateValueInAnchor(AGENT_FORCE_INTERRUPT_NAME, typeof(bool))
                    .Tooltip(AGENT_FORCE_INTERRUPT_TOOLTIP)
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(out this.agentChatForceInterruptAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Triggered directly after interruption")
                    .Build(out this.agentChatTriggerOutAnchor),
            };
        }

        private void InterruptAgent(GraphAnchor anchor, object value)
        {
            IAgent agent = GraphObjectConverter.TryConvert<IAgent>(this.agentChatAnchor.Value) ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            this.agentChatAnchor.Value = agent;
            bool forceInterrupt = GraphObjectConverter.TryConvert<bool>(this.agentChatForceInterruptAnchor.Value);

            if (agent == null)
                return;

            agent.Interrupt(forceInterrupt);

            this.agentChatTriggerOutAnchor.TriggerObservers();
        }
    }
}