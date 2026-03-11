using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Function
{
    [NodeLabel("Function/End Function")]
    [NodeFilters(NodeFilters.CORE)]
    public class EndFunctionNode : AbstractFunctionNode
    {
        public EndFunctionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Node to end a function execution";
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();
            this.InternalInputs.Add(
                CreateTriggerInAnchor("End")
                    .Tooltip("Triggered to end the current function execution")
                    .OnTrigger(OnEnd)
                    .Build()
                    );
            //no output trigger as the next step of the process is handled somewhere else

            this.generator = CreateInputGenerator<int>();
        }

        private void OnEnd(GraphAnchor anchor, object arg2)
        {
            this.GraphController.NotifyLocalFunctionEnd(this.FunctionToObserve.funcId,
                this.generator.MapsVariableId
                .Select(k => (k.Key, k.Value))
                .OrderBy(k => k.Key)
                .Select(k => k.Value)
                .Select(anchor => anchor.Value)
                .ToList());
        }

        protected override List<(Type valueType, string name)> GetValues(GraphFunction graph) => graph?.awaitedOutputValues;
    }
}