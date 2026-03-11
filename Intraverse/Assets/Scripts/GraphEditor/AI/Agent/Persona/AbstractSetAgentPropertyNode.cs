using com.inetum.agent;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;

namespace Intraverse.GraphEditor.AI.Agent
{
    public abstract class AbstractSetAgentPropertyNode<PropertyType> : AbstractAgentNode
    {
        private GraphAnchor agentInAnchor;

        public AbstractSetAgentPropertyNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = $"Set {GetPropertyName()} property of a Agent Component.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected abstract string GetPropertyName();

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
                CreateValueInAnchor(GetPropertyName(), typeof(PropertyType))
                    .Tooltip($"Value to set for the Agent { GetPropertyName() }")
                    .ValueInteractable()
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void Set(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            IAgent agent = this.agentInAnchor.TryConvertValue<IAgent>() ?? this.ServiceProvider.GetService(typeof(IAgent)) as IAgent;

            if (agent != null)
            {
                SetProperty(agent, GraphObjectConverter.TryConvert<PropertyType>(this.Inputs[2].Value));
            }
            else
            {
                this.GraphController.Logger.LogWarning($"{GetType().Name}.Set : Agent not set");
            }

            this.Outputs[0].TriggerObservers();
        }

        protected abstract void SetProperty(IAgent agent, PropertyType newValue);
    }
}