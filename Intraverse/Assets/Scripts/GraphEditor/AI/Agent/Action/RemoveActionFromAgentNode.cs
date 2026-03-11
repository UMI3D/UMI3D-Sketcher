using com.inetum.agent;
using com.inetum.agent.actions;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Remove Action From Agent")]
    public class RemoveActionFromAgentNode : AbstractAgentNode
    {
        private GraphAnchor actionAnchor, agentAnchor;

        public RemoveActionFromAgentNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Remove an Agent action from an Agent. Action can be create via Create Agent Action node and added to an agent with an Add Action To Agent   node\n"
                + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(RemoveAction)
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

        private void RemoveAction(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context == null)
                return;

            IAgent agent = this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            AgentAction action = this.actionAnchor.TryConvertValue<AgentAction>();

            if (agent != null && action != null)
            {
                agent.RemoveAction(action);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}