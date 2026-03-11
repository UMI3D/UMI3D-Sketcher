using com.inetum.agent;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Properties/Get Agent Properties")]
    public class GetAgentPropertiesNode : AbstractAgentNode
    {
        private GraphAnchor agentAnchor, descriptionAnchor, situationAnchor, behaviorAnchor, postPromptAnchor, propertiesAnchor;

        public GetAgentPropertiesNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "A node to get a Agent properties (situation, persona, behavior, post prompt) from an Agent component";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Get)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Description", typeof(string))
                    .Tooltip("Return Persona Description of Agent Component")
                    .DefaultValue(string.Empty)
                    .Build(out this.descriptionAnchor),
                CreateValueOutAnchor("Situation", typeof(string))
                    .Tooltip("Return Situation Description of Agent Component")
                    .DefaultValue(string.Empty)
                    .Build(out this.situationAnchor),
                CreateValueOutAnchor("Behavior", typeof(string))
                    .Tooltip("Return Behavior & Emotions of Agent Component")
                    .DefaultValue(string.Empty)
                    .Build(out this.behaviorAnchor),
               CreateValueOutAnchor("Post Prompt", typeof(string))
                    .Tooltip("Return Post Prompt of Agent Component")
                    .DefaultValue(string.Empty)
                    .Build(out this.postPromptAnchor),
               CreateValueOutAnchor("Persona", typeof(AgentPersona))
                    .Tooltip("An object which contains persona, situation, behavior and post prompt of Agent.\nCan be used other nodes directly instead of passing each single value")
                    .DefaultValue(new AgentPersona())
                    .Build(out this.propertiesAnchor)
            };
        }

        private void Get(GraphAnchor anchor, object _)
        {
            IAgent agent = this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            AgentPersona npcPersona = new();
            string postPrompt = string.Empty;

            if (agent == null)
            {
                this.GraphController.Logger.LogWarning($"{nameof(GetAgentPropertiesNode)}.Get : NPC Component not set");
            }
            else
            {
                npcPersona.description = agent.Persona.Description;
                npcPersona.situation = agent.Persona.Situation;
                npcPersona.behavior = agent.Persona.Behaviour;
                postPrompt = agent.PostPromptInstruction;
            }

            this.descriptionAnchor.Value = npcPersona.description;
            this.situationAnchor.Value = npcPersona.situation;
            this.behaviorAnchor.Value = npcPersona.behavior;
            this.postPromptAnchor.Value = postPrompt;

            this.propertiesAnchor.Value = npcPersona;

            this.Outputs[0].TriggerObservers();
        }
    }
}