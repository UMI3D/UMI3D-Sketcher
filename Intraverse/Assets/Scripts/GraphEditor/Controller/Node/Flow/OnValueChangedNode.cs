using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Flow
{
    [NodeLabel("Flow/On Value Changed")]
    [NodeFilters(NodeFilters.CORE)]
    public class OnValueChangedNode : AbstractNodeController
    {
        private GraphAnchor valueOutput;

        private GraphAnchor triggerOutput;

        private object previousValue = null;

        public OnValueChangedNode(IGraphController controller) : base(controller)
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
            if (this.previousValue != arg2)
            {
                this.previousValue = arg2;

                anchor.Value = arg2;
                this.valueOutput.Value = arg2;
                this.triggerOutput.TriggerObservers();
            }
        }
    }
}