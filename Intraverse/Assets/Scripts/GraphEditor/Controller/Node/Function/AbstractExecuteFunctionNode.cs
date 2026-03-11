using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Function
{
    public abstract class AbstractExecuteFunctionNode : AbstractNodeController
    {
        protected GraphAnchor functionAnchor, endAnchor, errorAnchor;

        protected ProceduralAnchorGenerator<int> inputGenerator;
        protected ProceduralAnchorGenerator<int> outputGenerator;

        public (ulong graphId, ulong funcId)? functionToObserve;

        public (ulong graphId, ulong funcId) FunctionToObserve => this.functionToObserve ?? default;

        public AbstractExecuteFunctionNode(IGraphController controller) : base(controller)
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
                CreateTriggerInAnchor("Start")
                    .ValueInteractable()
                    .Tooltip("Function to start")
                    .OnTrigger(OnStartTrigger)
                    .Build(),
            };
            this.InternalOutputs = new List<GraphAnchor>
            {
                CreateTriggerOutAnchor("End")
                    .ValueInteractable()
                    .Tooltip("Function to start")
                    .Build(out this.endAnchor),
                CreateTriggerOutAnchor("Error")
                    .ValueInteractable()
                    .Tooltip("Function to start")
                    .Build(out this.errorAnchor)
            };

            LateDefineInputsAndOutputs();

            this.inputGenerator = CreateInputGenerator<int>();
            this.outputGenerator = CreateOutputGenerator<int>();
        }

        private async void OnStartTrigger(GraphAnchor anchor, object arg2)
        {
            if (this.FunctionToObserve.graphId == 0)
            {
                this.errorAnchor.TriggerObservers();
                return;
            }

            IGraphController graphController = this.GraphController.Controller.GetGraphController(this.FunctionToObserve.graphId);

            if (graphController is null)
            {
                this.endAnchor.TriggerObservers();
                return;
            }

            FunctionCallingManager.FunctionCallOutputs res = await graphController.TriggerFunction(this.FunctionToObserve.funcId, this.inputGenerator.Variables.Select(v => v.Value).ToList());

            if (!res.Success)
            {
                this.errorAnchor.TriggerObservers();
                return;
            }

            if (res.Outputs.Count() != this.outputGenerator.Variables.Count())
            {
                this.errorAnchor.TriggerObservers();
                return;
            }

            foreach ((object value, GraphAnchor anchorOut) in res.Outputs.Zip(this.outputGenerator.Variables, (value, anchorOut) => (value, anchorOut)))
                anchorOut.Value = value;

            this.endAnchor.TriggerObservers();
        }

        protected virtual void LateDefineInputsAndOutputs() { }

        protected virtual ulong? GetGraphTemplateId() => this.GraphController.Graph.GraphTemplateId;

        protected virtual ulong GetGraphId() => this.GraphController.Graph.Id;

        protected void RefreshFunction()
        {
            SetFunctionToObserve(this.functionAnchor, this.functionAnchor.Value);
        }

        private void SetFunctionToObserve(GraphAnchor anchor, object value)
        {
            if (value is (ulong graphId, ulong varId))
            {
                ulong? templateId = GetGraphTemplateId();

                if (templateId.HasValue && graphId == templateId.Value)
                    graphId = GetGraphId();

                if (graphId != 0 && graphId != GetGraphId())
                {
#if UNITY_REFERENCES
                    UnityEngine.Debug.LogWarning($"GraphId [{graphId}] and this.GraphController.Graph.Id [{GetGraphId()}] are not equal.\n This should only happen during an extract");
#endif
                    graphId = GetGraphId();
                    anchor.Data = ObjectSerializer.Serialize((graphId, varId));
                }

                this.functionToObserve = (graphId, varId);
                anchor.Value = this.functionToObserve;

                GraphFunction function = this.GraphController.Controller.GetGraphFunction(graphId, varId);

                ForceUpdateTemplate(function);
            }
            else
            {
                this.functionToObserve = null;
                anchor.Value = this.functionToObserve;
                ForceUpdateTemplate(null);
            }
        }

        protected void OnGraphFunctionChanged(ulong graphId, ulong functionId, GraphFunction function)
        {
            if (graphId == this.FunctionToObserve.graphId && functionId == this.FunctionToObserve.funcId)
            {
                if (function is null)
                    return;

                ForceUpdateTemplate(function);
            }
        }

        protected virtual void ForceUpdateTemplate(GraphFunction graph)
        {
            //Function inputs are node outputs
            int id = 0;
            List<AnchorDescription<int>> inputs = (graph?.awaitedInputValues ?? new())
                .Select(variable => new AnchorDescription<int>()
                {
                    id = id++,
                    type = variable.valueType,
                    name = variable.name,
                }).ToList();

            id = 1000000; //different range to avoid id conflict
            List<AnchorDescription<int>> outputs = (graph?.awaitedOutputValues ?? new())
                .Select(variable => new AnchorDescription<int>()
                {
                    id = id++,
                    type = variable.valueType,
                    name = variable.name,
                }).ToList();

            this.inputGenerator.Update(inputs);
            this.outputGenerator.Update(outputs);

            NotifyViewSetEntity(this.Node);
        }

        protected void OnFunctionDeleted(ulong graphId, ulong functionId)
        {
            if (graphId == this.FunctionToObserve.graphId && functionId == this.FunctionToObserve.funcId)
            {
                this.functionToObserve = default;
                this.functionAnchor.Value = this.FunctionToObserve;

                ForceUpdateTemplate(null);
            }
        }
    }
}