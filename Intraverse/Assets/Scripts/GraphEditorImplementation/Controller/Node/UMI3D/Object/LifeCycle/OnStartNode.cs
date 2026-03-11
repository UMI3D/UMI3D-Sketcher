using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle
{
    [NodeLabel("Object/LifeCycle/On Start")]
    public class OnStartNode : AbstractNodeController
    {
        public OnStartNode(IGraphController controller) : base(controller)
        {
            this.GraphController.OnStart += Trigger;
        }

        public override void OnDelete()
        {
            base.OnDelete();

            this.GraphController.OnStart -= Trigger;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Raised when objects which have this graph are initialized.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new();

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Trigger()
        {
            if (this.GraphController.Context is null)
                return;

            this.Outputs[0].TriggerObservers();
        }
    }
}

