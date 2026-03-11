using Intraverse.GraphEditor.Common;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle
{
    [NodeLabel("Object/LifeCycle/On Update")]
    public class OnUpdateNode : AbstractNodeController
    {
        public OnUpdateNode(IGraphController controller) : base(controller)
        {
            this.GraphController.OnUpdate += Trigger;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;
            this.Node.Tooltip = "Raised an event every frame.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        public override void OnDelete()
        {
            base.OnDelete();

            this.GraphController.OnUpdate -= Trigger;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new();

            this.InternalOutputs = new()
                {
                    CreateTriggerOutAnchor("").Build(),
                    CreateValueOutAnchor("Delta time", typeof(float))
                        .Tooltip("Time period in seconds between last frame and the current")
                        .Build()
                };
        }

        public void Trigger()
        {
            if (this.GraphController.Context is null)
                return;

            this.Outputs[1].Value = Time.deltaTime;
            this.Outputs[0].TriggerObservers();
        }
    }
}
