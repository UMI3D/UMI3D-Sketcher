using com.inetum.agent.actions;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Create Agent Action")]
    public class CreateAgentActionNode : AbstractAgentNode
    {
        private AgentAction action = new();

        private GraphAnchor triggerOutAnchor, userAnchor;

        public CreateAgentActionNode(IGraphController controller) : base(controller)
        {
            this.action.OnActionDetected += OnActionDetected;
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Create a Agent Action. An action is a user intention which can be detected by an agent.\n"
                + "To make it detectable, use Add Action To Agent Node.\nName and Description are required, they cannot be empty.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Name", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Action name")
                    .OnTrigger(SetName)
                    .DefaultValue(string.Empty)
                    .Build(),
                CreateValueInAnchor("Description", typeof(string))
                    .ValueInteractable()
                    .OnTrigger(SetDescription)
                    .DefaultValue(string.Empty)
                    .Tooltip("Action description")
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Action", typeof(AgentAction))
                    .Tooltip("Action created")
                    .DefaultValue(this.action)
                    .Build(),
                CreateTriggerOutAnchor("On Action Detected")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("User", typeof(IConversationParticipant))
                    .Tooltip("User who triggered the action")
                    .Build(out this.userAnchor)
            };
        }

        private void SetName(GraphAnchor anchor, object value)
        {
            string name = GraphObjectConverter.TryConvert<string>(value);
            anchor.Value = name;
            this.action.Name = name;
        }

        private void SetDescription(GraphAnchor anchor, object value)
        {
            string description = GraphObjectConverter.TryConvert<string>(value);
            anchor.Value = description;
            this.action.Description = description;
        }

        public override void OnDelete()
        {
            base.OnDelete();

            this.action.OnActionDetected -= OnActionDetected;
        }

        private void OnActionDetected(AgentAction.AgentActionEventArgs ev)
        {
            this.userAnchor.Value = ev.participant;

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}