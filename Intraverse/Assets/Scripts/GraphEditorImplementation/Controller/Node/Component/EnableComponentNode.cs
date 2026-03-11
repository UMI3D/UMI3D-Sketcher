using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component
{
    [NodeLabel("Component/Enable Component")]
    public class EnableComponentNode : AbstractNodeController
    {
        private GraphAnchor componentAnchor, enableAnchor;

        private GraphAnchor triggerOutAnchor;

        public EnableComponentNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Enable or disable a component which can be enabled/disabled.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Enable)
                    .Build(),
                CreateValueInAnchor("Component", typeof(AbstractComponent))
                    .ValueInteractable()
                    .Build(out this.componentAnchor),
                CreateValueInAnchor("Enable", typeof(bool))
                    .DefaultValue(true)
                    .ValueInteractable()
                    .Build(out this.enableAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor)
            };
        }

        private void Enable(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractComponent c = this.componentAnchor.TryConvertValue<AbstractComponent>();

            if (c is not null)
                c.Enabled = this.enableAnchor.TryConvertValue<bool>();

            this.triggerOutAnchor.TriggerObservers();
        }

        public override void OnDelete()
        {
            base.OnDelete();

            if (this.GraphController.Context is not null)
            {
                AbstractComponent c = this.componentAnchor.TryConvertValue<AbstractComponent>();

                if (c is not null)
                    c.Enabled = true;
            }
        }
    }
}
