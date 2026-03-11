using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Function
{
    public abstract class AbstractFunctionNode : AbstractNodeController
    {
        protected GraphAnchor functionAnchor;

        protected ProceduralAnchorGenerator<int> generator;

        public (ulong graphId, ulong funcId)? functionToObserve;

        public (ulong graphId, ulong funcId) FunctionToObserve => this.functionToObserve ?? default;

        public AbstractFunctionNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.eventColor;

            this.GraphController.Controller.SubscribeOnGraphFunctionChanged(OnGraphFunctionChanged);
            this.GraphController.Controller.SubscribeOnGraphFunctionDeleted(OnFunctionDeleted);
        }

        public override void OnDelete()
        {
            this.GraphController.Controller.UnSubscribeOnGraphFunctionChanged(OnGraphFunctionChanged);
            this.GraphController.Controller.UnSubscribeOnGraphFunctionDeleted(OnFunctionDeleted);
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor> {
                CreateValueInAnchor("Function", typeof(GraphFunction))
                    .ValueInteractable()
                    .Tooltip("Function to start")
                    .OnTrigger(SetFunctionToObserve)
                    .Build(out this.functionAnchor),
            };
            this.InternalOutputs = new List<GraphAnchor>
            {

            };
        }

        private void SetFunctionToObserve(GraphAnchor anchor, object value)
        {
            if (value is (ulong graphId, ulong varId))
            {
                ulong? templateId = this.GraphController.Graph.GraphTemplateId;

                if (templateId.HasValue && graphId == templateId.Value)
                    graphId = this.GraphController.Graph.Id;

                if (graphId != 0 && graphId != this.GraphController.Graph.Id)
                {
                    this.GraphController.Logger.LogWarning($"GraphId [{graphId}] and this.GraphController.Graph.Id [{this.GraphController.Graph.Id}] are not equal.\n This should only happen during an extract");

                    graphId = this.GraphController.Graph.Id;
                    anchor.Data = ObjectSerializer.Serialize((graphId, varId));
                }

                this.functionToObserve = (graphId == 0 && varId == 0) ? null : (graphId, varId);
                anchor.Value = this.functionToObserve;

                GraphFunction function = this.GraphController.Controller.GetGraphFunction(graphId, varId);

                ForceUpdateTemplate(function);
            }
        }

        private void OnGraphFunctionChanged(ulong graphId, ulong functionId, GraphFunction function)
        {
            if (graphId == this.FunctionToObserve.graphId && functionId == this.FunctionToObserve.funcId)
            {
                if (function is null)
                    return;

                ForceUpdateTemplate(function);
            }
        }

        protected abstract List<(Type valueType, string name)> GetValues(GraphFunction graph);

        protected virtual void ForceUpdateTemplate(GraphFunction graph)
        {
            //Function inputs are node outputs
            int id = 0;
            List<AnchorDescription<int>> outputs = (GetValues(graph) ?? new())
                .Select(variable => new AnchorDescription<int>()
                {
                    id = id++,
                    type = variable.valueType,
                    name = variable.name,
                }).ToList();

            this.generator.Update(outputs);

            NotifyViewSetEntity(this.Node);
        }

        private void OnFunctionDeleted(ulong graphId, ulong functionId)
        {
            if (graphId == this.FunctionToObserve.graphId && functionId == this.FunctionToObserve.funcId)
            {
                this.functionToObserve = default;
                this.functionAnchor.Value = this.functionToObserve;

                ForceUpdateTemplate(null);
            }
        }
    }
}