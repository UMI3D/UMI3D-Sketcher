using com.inetum.agent.actions;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Get Agent Action Data")]
    public class GetAgentActionDataNode : AbstractAgentNode
    {
        private GraphAnchor actionAnchor, descriptionAnchor, nameAnchor, triggerOutAnchor;

        public GetAgentActionDataNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "A node to get a Agent Action information (name, description)";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(GetActionData)
                    .Build(),
                CreateValueInAnchor("Action", typeof(AgentAction))
                    .Build(out this.actionAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Name",  typeof(string))
                    .Build(out this.nameAnchor),
                CreateValueOutAnchor("Description",  typeof(string))
                    .Build(out this.descriptionAnchor),
            };
        }

        private void GetActionData(GraphAnchor anchor, object _)
        {
            AgentAction action = this.actionAnchor.TryConvertValue<AgentAction>();

            string name = string.Empty, description = string.Empty;
            if (action is not null)
            {
                name = action.Name;
                description = action.Description;
            }

            this.nameAnchor.Value = name;
            this.descriptionAnchor.Value = description;

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}
