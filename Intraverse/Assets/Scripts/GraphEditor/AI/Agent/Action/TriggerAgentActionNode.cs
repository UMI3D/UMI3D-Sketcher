using com.inetum.agent;
using com.inetum.agent.actions;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using System;
using System.Linq;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Action/Trigger Agent action")]
    public class TriggerAgentActionNode : AbstractAgentNode
    {
        private GraphAnchor agentAnchorIn, actionNameAnchorIn, userAnchorIn, descriptionAnchorOut, nameAnchorOut, triggerOutAnchor;

        public TriggerAgentActionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "A node to trigger an agent action by using its name (like conclusion) \nNo effect if the action does not already exist";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(TriggerAction)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentAnchorIn),
                CreateValueInAnchor("ActionName", typeof(string))
                    .ValueInteractable()
                    .Build(out this.actionNameAnchorIn),
                CreateValueInAnchor("User", typeof(IConversationParticipant))
                    .Build(out this.userAnchorIn)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Name", typeof(string))
                    .Build(out this.nameAnchorOut),
                CreateValueOutAnchor("Description", typeof(string))
                    .Build(out this.descriptionAnchorOut),
            };
        }

        private void TriggerAction(GraphAnchor anchor, object _)
        {
            IAgent agent = this.agentAnchorIn.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            AgentAction action = agent?.GetActions()
                .FirstOrDefault(x => string.Equals(x.Name?.Trim(), ((string)this.actionNameAnchorIn.Value)?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (action == null)
            {
                this.GraphController.Logger.LogError($"[TriggerNPCActionNode] Could not find an action with name : {this.actionNameAnchorIn.Value}");
                this.nameAnchorOut.Value = string.Empty;
                this.descriptionAnchorOut.Value = string.Empty;
            }
            else
            {
                this.nameAnchorOut.Value = action.Name;
                this.descriptionAnchorOut.Value = action.Description;

                IConversationParticipant participant = this.userAnchorIn.TryConvertValue<IConversationParticipant>();

                if (participant != null)
                {
                    this.GraphController.Logger.Log($"[TriggerNPCActionNode] {participant.Name} Triggered action {this.actionNameAnchorIn.Value} on Agent {agent?.Name}");
                    action.Trigger(participant);
                }
                else
                {
                    this.GraphController.Logger.Log($"[TriggerNPCActionNode] No User triggered action {this.actionNameAnchorIn.Value} on Agent {agent?.Name}");
                    action.Trigger(null);
                }
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}