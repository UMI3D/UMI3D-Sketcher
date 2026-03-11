using com.inetum.agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Properties/Set Agent Persona")]
    public class SetAgentPersonaNode : AbstractAgentNode
    {
        private GraphAnchor agentInAnchor, descriptionAnchor, situationAnchor, behaviorAnchor;

        public SetAgentPersonaNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "A node to set persona of an agent component\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Set)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentInAnchor),
                CreateValueInAnchor("Description", typeof(string))
                    .Tooltip("Value to set for Agent persona")
                    .Build(out this.descriptionAnchor),
                CreateValueInAnchor("Situation", typeof(string))
                    .Tooltip("Value to set for Agent situation")
                    .Build(out this.situationAnchor),
                CreateValueInAnchor("Behavior", typeof(string))
                    .Tooltip("Value to set for Agent behavior")
                    .Build(out this.behaviorAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
            };
        }

        private void Set(GraphAnchor anchor, object _)
        {
            IAgent agent = this.agentInAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            if (agent != null)
            {
                string description = GraphObjectConverter.TryConvert<string>(this.descriptionAnchor.Value);
                string situation = GraphObjectConverter.TryConvert<string>(this.situationAnchor.Value);
                string behavior = GraphObjectConverter.TryConvert<string>(this.behaviorAnchor.Value);

                agent.Persona.Description = description;
                agent.Persona.Situation = situation;
                agent.Persona.Behaviour = behavior;
            }
            else
            {
                this.GraphController.Logger.LogWarning($"{nameof(SetAgentPersonaNode)}.Get : NPC Component not set");
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}