using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Function
{

    [NodeLabel("Function/Start Function")]
    [NodeFilters(NodeFilters.CORE)]
    public class StartFunctionNode : AbstractFunctionNode
    {
        GraphAnchor startTrigger;

        public StartFunctionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Node triggered when a function is called.\n Only one call can be execute at a time.\n Call are queued.\n The call end when the end Function node is called";
            this.GraphController.OnFunctionTriggered += OnFunctionTriggered;
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalOutputs.Add(
                CreateTriggerOutAnchor("Start")
                    .Tooltip("Triggered when the function is called")
                    .Build(out this.startTrigger));

            this.generator = CreateOutputGenerator<int>();
        }

        public override void OnDelete()
        {
            base.OnDelete();
            this.GraphController.OnFunctionTriggered -= OnFunctionTriggered;
        }

        protected override List<(Type valueType, string name)> GetValues(GraphFunction graph) => graph?.awaitedInputValues;

        private void OnFunctionTriggered(GraphFunction function, IEnumerable<object> enumerable)
        {
            if (!this.functionToObserve.HasValue || function.Id != this.functionToObserve.Value.funcId)
                return;

            for (int i = 0; i < enumerable.Count(); i++)
            {
                if (this.generator.MapsVariableId.TryGetValue(i, out GraphAnchor anchorOut))
                    anchorOut.Value = enumerable.ElementAt(i);
            }

            this.startTrigger.TriggerObservers();
        }
    }
}