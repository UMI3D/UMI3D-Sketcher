using com.inetum.agent.actions;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Create Agent Action (flow)")]
    public class CreateAgentActionFlowNode : AbstractAgentNode
    {
        private AgentAction action = new();

        private GraphAnchor nameAnchor, descriptionAnchor, actionOutAnchor, triggerOutAnchor, onActionDetectedOutAnchor, userAnchor;

        public CreateAgentActionFlowNode(IGraphController controller) : base(controller)
        {
            this.action.OnActionDetected += OnActionDetected;
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Create a Agent Action when triggered. An action is a user intention which can be detected by an agent.\n"
                + "To make it detectable, use Add Action To Agent Node.\nName and Description are required, they cannot be empty.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(CreateAction)
                    .Build(),
                CreateValueInAnchor("Name", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Action name")
                    .OnTrigger(SetName)
                    .DefaultValue(string.Empty)
                    .Build(out this.nameAnchor),
                CreateValueInAnchor("Description", typeof(string))
                    .ValueInteractable()
                    .OnTrigger(SetDescription)
                    .DefaultValue(string.Empty)
                    .Tooltip("Action description")
                    .Build(out this.descriptionAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Action", typeof(AgentAction))
                    .Tooltip("Action created")
                    .DefaultValue(this.action)
                    .Build(out this.actionOutAnchor),
                CreateTriggerOutAnchor("On Action Detected")
                    .Build(out this.onActionDetectedOutAnchor),
                CreateValueOutAnchor("User", typeof(IConversationParticipant))
                    .Tooltip("User who triggered the action")
                    .Build(out this.userAnchor),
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

        private void CreateAction(GraphAnchor anchor, object value)
        {
            AgentAction createdAction = new();
            createdAction.Name = this.nameAnchor.TryConvertValue<string>();
            createdAction.Description = this.descriptionAnchor.TryConvertValue<string>();
            createdAction.OnActionDetected += OnActionDetected;

            this.actionOutAnchor.Value = createdAction;
            this.actionOutAnchor.TriggerObservers();

            this.triggerOutAnchor.TriggerObservers();
        }

        public override void OnDelete()
        {
            base.OnDelete();

            this.action.OnActionDetected -= OnActionDetected;
        }

        private void OnActionDetected(AgentAction.AgentActionEventArgs ev)
        {
            this.actionOutAnchor.Value = ev.action;
            this.userAnchor.Value = ev.participant;

            this.onActionDetectedOutAnchor.TriggerObservers();
        }
    }
}