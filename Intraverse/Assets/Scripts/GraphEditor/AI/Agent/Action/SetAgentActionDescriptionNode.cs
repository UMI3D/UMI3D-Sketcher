using com.inetum.agent.actions;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Set Agnt Action Description")]
    public class SetAgentActionDescriptionNode : AbstractAgentNode
    {
        private GraphAnchor actionAnchor, descriptionAnchor, actionOutAnchor;

        public SetAgentActionDescriptionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Change the description of an agent action. Action can be created via Create Agent Action node";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(SetDescription)
                    .Build(),
                CreateValueInAnchor("Action", typeof(AgentAction))
                    .Build(out this.actionAnchor),
                CreateValueInAnchor("Description", typeof(string))
                    .ValueInteractable()
                    .Build(out this.descriptionAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Action", typeof(AgentAction))
                    .Tooltip("Action modified")
                    .Build(out this.actionOutAnchor)
            };
        }

        private void SetDescription(GraphAnchor anchor, object _)
        {
            AgentAction action = this.actionAnchor.TryConvertValue<AgentAction>();

            if (action is not null)
            {
                action.Description = this.descriptionAnchor.TryConvertValue<string>();
            }

            this.actionOutAnchor.Value = action;
            this.Outputs[0].TriggerObservers();
        }
    }
}
