using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/On Value Changed")]
    public class OnValueChangedNode : AbstractNodeController
    {
        GraphAnchor valueOutput;
        GraphAnchor triggerOutput;

        public OnValueChangedNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Trigger its output when its input changed";
        }

        protected override void DefineInputsAndOutputs()
        {
            var linker = new ElementLinker(this, 0, null);
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Value",typeof(object))
                    .OnLinkCreate(linker.OnLinkCreated)
                    .OnLinkDeleted(linker.OnLinkDeleted)
                    .CanLink(linker.CanLink)
                    .OnTrigger(OnTrigger)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(out this.triggerOutput),
                CreateValueOutAnchor("",typeof(object)).Build(out this.valueOutput)
            };

            linker.anchorSetters.Add(new AnchorSetter(this, this.valueOutput));
        }

        private void OnTrigger(GraphAnchor anchor, object arg2)
        {
            this.valueOutput.Value = arg2;
            this.triggerOutput.TriggerObservers();
        }
    }
}