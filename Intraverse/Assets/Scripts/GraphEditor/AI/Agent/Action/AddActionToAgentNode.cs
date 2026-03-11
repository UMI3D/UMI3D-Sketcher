using com.inetum.agent;
using com.inetum.agent.actions;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Add Action To Agent")]
    public class AddActionToAgentNode : AbstractAgentNode
    {
        private GraphAnchor actionAnchor, agentAnchor;

        public AddActionToAgentNode(IGraphController controller) : base(controller)
        {
        }

        public override void OnDelete()
        {
            base.OnDelete();

            IAgent agent = this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            AgentAction action = this.actionAnchor.TryConvertValue<AgentAction>();

            if (agent != null && action != null)
            {
                agent.RemoveAction(action);
            }
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "Add an action to detect to an agent. An action can be removed via Remove Action From Agent node\n"
                + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(AddAction)
                    .Build(),
                CreateValueInAnchor("Action", typeof(AgentAction))
                    .Tooltip("Action to detect")
                    .Build(out this.actionAnchor),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void AddAction(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context == null)
                return;

            IAgent agent = this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            AgentAction action = this.actionAnchor.TryConvertValue<AgentAction>();

            if (agent != null && action != null)
            {
                if (string.IsNullOrEmpty(action.Name) || string.IsNullOrEmpty(action.Description))
                {
                    this.GraphController.Logger.LogWarning("Action Name and Description cannot be empty. Please set them via a Create Agent Action Node.");
                }
                else
                {
                    agent.AddAction(action);
                }
            }
            else
            {
                this.GraphController.Logger.LogWarning("[AddActionToAgentNode] Agent or Action is null. Cannot add action to agent.");
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}