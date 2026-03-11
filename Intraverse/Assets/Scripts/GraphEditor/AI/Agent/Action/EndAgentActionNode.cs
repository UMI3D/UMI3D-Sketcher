using com.inetum.agent.actions;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace com.inetum.agent.nodes.action
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/End Agent Action")]
    public class EndAgentActionNode : AbstractAgentNode
    {
        private GraphAnchor actionInAnchor, triggerInAnchor, resultsInAnchor;

        private AgentAction action;
        private string results = "";

        public EndAgentActionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "End an Agent Action and provide its results.\n"
                + "Actions without such a node will provide no result to the agent.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Action", typeof(AgentAction))
                    .OnTrigger(SetAction)
                    .Tooltip("Action to end")
                    .Build(out this.actionInAnchor),
                CreateTriggerInAnchor("End")
                    .OnTrigger(OnTrigger)
                    .Tooltip("To trigger at the end of the action.")
                    .Build(out this.triggerInAnchor),
                CreateValueInAnchor("Results", typeof(string))
                    .ValueInteractable()
                    .OnTrigger(SetResults)
                    .DefaultValue(string.Empty)
                    .Tooltip("Action description")
                    .Build(out this.resultsInAnchor),
            };

            this.InternalOutputs = new()
            {
            };
        }

        private void SetAction(GraphAnchor anchor, object value)
        {
            AgentAction action = GraphObjectConverter.TryConvert<AgentAction>(value);
            anchor.Value = action;
            this.action = action;
        }

        private void SetResults(GraphAnchor anchor, object value)
        {
            string description = GraphObjectConverter.TryConvert<string>(value);
            anchor.Value = description;
            this.results = description;
        }

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            AgentAction action = this.actionInAnchor.TryConvertValue<AgentAction>() ?? this.action;
            string results = this.resultsInAnchor.TryConvertValue<string>() ?? this.results;

            if (action == null)
                return;

            action.End(results);
        }
    }
}