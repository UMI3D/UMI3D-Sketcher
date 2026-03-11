using com.inetum.agent;
using com.inetum.agent.actions;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/On Conversation End")]

    public class OnConversationEndNode : AbstractAgentNode
    {
        private AgentAction action;

        private GraphAnchor triggerOutAnchor, userAnchor, messageAnchor;

        public OnConversationEndNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Listen to an conversation ending between users and an agent.\n"
                + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .OnTrigger(SetComponent)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("On Conversation End")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("User", typeof(IConversationParticipant))
                    .Tooltip("User who triggered the action")
                    .Build(out this.userAnchor),
                CreateValueOutAnchor("Message", typeof(string))
                    .Tooltip("Message which triggers the action")
                    .Build(out this.messageAnchor)
            };
        }

        private void SetComponent(GraphAnchor anchor, object value)
        {
            if (this.action != null)
                this.action.OnActionDetected -= OnActionDetected;

            IAgent agent = GraphObjectConverter.TryConvert<IAgent>(value) ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            anchor.Value = agent;

            if (agent == null)
                return;

            this.action = agent.GetConclusionAction();

            if (this.action == null)
            {
                this.action = new AgentAction() { Name = AgentActionConsts.CONCLUSION_ACTION_NAME };
                agent.AddAction(this.action);
            }

            this.action.OnActionDetected += OnActionDetected;
        }

        private void OnActionDetected(AgentAction.AgentActionEventArgs ev)
        {
            if (this.GraphController.Context == null)
                return;

            this.userAnchor.Value = ev.participant;
            //this.messageAnchor.Value = ev.message;

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}