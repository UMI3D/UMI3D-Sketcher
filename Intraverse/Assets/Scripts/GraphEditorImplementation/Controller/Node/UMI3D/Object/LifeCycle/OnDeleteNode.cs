using Intraverse.GraphEditor.Common;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle
{
    [NodeLabel("Object/LifeCycle/On Delete")]
    public class OnDeleteNode : AbstractNodeController
    {
        public OnDeleteNode(IGraphController controller) : base(controller)
        {
            this.GraphController.OnDelete += Trigger;
        }

        public override void OnDelete()
        {
            base.OnDelete();

            this.GraphController.OnDelete -= Trigger;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Raised when this graph is removed or object which have this graph are destroyed.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new();

            this.InternalOutputs = new()
                {
                    CreateTriggerOutAnchor("").Build()
                };
        }

        public void Trigger()
        {
            if (this.GraphController.Context is null)
                return;

            this.Outputs[0].TriggerObservers();
        }
    }
}

