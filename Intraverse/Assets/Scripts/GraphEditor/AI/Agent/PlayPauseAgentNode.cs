using com.inetum.agent;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    [NodeFilters(AgentConstants.AGENT_NODE_FILTER)]
    [NodeLabel("Addon/Agent/Play Pause Agent")]
    public class PlayPauseAgentNode : AbstractAgentNode
    {
        private GraphAnchor agentAnchor;

        public PlayPauseAgentNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();

            this.Node.Tooltip = "Play/Pause an agent Component. When a npc is paused, it stops listening to users";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("Play")
                    .OnTrigger(Play)
                    .Build(),
                CreateTriggerInAnchor("Pause")
                    .OnTrigger(Pause)
                    .Build(),
                CreateValueInAnchor(AGENT_COMPONENT_NAME, typeof(IAgent))
                    .Tooltip(AGENT_COMPONENT_TOOLTIP)
                    .ValueInteractable()
                    .Build(out this.agentAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void Play(GraphAnchor anchor, object _)
        {
            IAgent agent = this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;
            if (agent != null)
            {
                agent.Enable();
            }
            else
            {
                this.GraphController.Logger.LogWarning("[PlayPauseAgentNode] No agent provided", false);
            }

            this.Outputs[0].TriggerObservers();
        }

        private void Pause(GraphAnchor anchor, object _)
        {
            IAgent agent = this.agentAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            if (agent != null)
            {
                agent.Disable();
            }
            else
            {
                this.GraphController.Logger.LogWarning("[PlayPauseAgentNode] No agent provided", false);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}

