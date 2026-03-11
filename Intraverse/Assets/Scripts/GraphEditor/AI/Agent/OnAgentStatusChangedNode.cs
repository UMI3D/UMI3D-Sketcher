using com.inetum.agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/On Agent Status Changed")]
    public class OnAgentStatusChangedNode : AbstractAgentNode
    {
        private IAgent currentAgent;

        private GraphAnchor onConversationStartedAnchor, onConversationPausedAnchor;

        public OnAgentStatusChangedNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "A node to listen to an agent status modifications.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .OnTrigger(SetAgent)
                    .ValueInteractable()
                    .DefaultValue(this.ServiceProvider.GetService(typeof(IAgent)))
                    .Build()
            };

            this.Inputs[0].Trigger(this.ServiceProvider.GetService(typeof(IAgent)));

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("On Conversation Started")
                    .Build(out this.onConversationStartedAnchor),
               CreateTriggerOutAnchor("On Conversation Paused")
                    .Build(out this.onConversationPausedAnchor),
            };
        }

        private void SetAgent(GraphAnchor anchor, object value)
        {
            IAgent agent = GraphObjectConverter.TryConvert<IAgent>(value) ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            anchor.Value = value;

            OnDelete();

            this.currentAgent = agent;

            if (agent is null)
                return;

            this.currentAgent.OnEnabled += OnConversationStarted;
            this.currentAgent.OnDisabled += OnConversationPaused;
        }

        public override void OnDelete()
        {
            if (this.currentAgent != null)
            {
                this.currentAgent.OnEnabled -= OnConversationStarted;
                this.currentAgent.OnDisabled -= OnConversationPaused;
            }

            this.currentAgent = null;
        }

        private void OnConversationStarted() => this.onConversationStartedAnchor?.TriggerObservers();

        private void OnConversationPaused() => this.onConversationPausedAnchor?.TriggerObservers();
    }
}