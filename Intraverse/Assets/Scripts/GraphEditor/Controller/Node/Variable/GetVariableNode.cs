using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Intraverse.GraphEditor.Controller.Node.Variable
{
    [NodeLabel("Variable/Get Variable")]
    [NodeFilters(NodeFilters.CORE)]
    public class GetVariableNode : AbstractNodeController
    {
        #region Fields

        /// <summary>
        /// Original graph id (not graph instance id, variable id).
        /// </summary>
        public (ulong graphId, ulong varId) VariableToObserve { get; private set; }

        private Type currentType = null;

        private GraphAnchor outAnchor;

        #endregion

        private bool triggerMode;

        #region Fields

        public GetVariableNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.variableColor;
            this.Node.Tooltip = "Get a variable value.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor> {
                CreateValueInAnchor("Variable", typeof(GraphVariable))
                    .Filter($"{GraphVariableType.Variable};{GraphVariableType.Input}")
                    .ValueInteractable()
                    .Tooltip("Variable to read")
                    .OnTrigger(SetVariableToObserve)
                    .Build(),
            };
            this.InternalOutputs = new List<GraphAnchor> {
                CreateValueOutAnchor("Value", typeof(object))
                    .Tooltip("Variable value")
                    .Build(out this.outAnchor),
            };

            this.GraphController.Controller.SubscribeOnGlobalVariableChanged(OnGlobalVariableChanged);
            this.GraphController.OnLocalVariableChanged += OnLocalVariableChanged;
            this.GraphController.Controller.SubscribeOnVariableTypeChanged(OnVariableTypeChanged);
            this.GraphController.Controller.SubscribeOnVariableDeleted(OnVariableDeleted);
        }

        private void OnLocalVariableChanged(ulong variableId, object value)
        {
            if (this.VariableToObserve.graphId == 0)
                return;

            if (variableId == this.VariableToObserve.varId)
            {
                if (this.triggerMode)
                    this.Outputs[0].TriggerObservers();
                else
                    this.Outputs[0].Value = value;

                Debug(value);
            }
        }

        private void OnGlobalVariableChanged(ulong variableId, object value)
        {
            if (this.VariableToObserve.graphId != 0)
                return;

            if (variableId == this.VariableToObserve.varId)
            {
                if (this.triggerMode)
                    this.Outputs[0].TriggerObservers();
                else
                    this.Outputs[0].Value = value;
            }

            Debug(value);
        }

        private void OnVariableTypeChanged(ulong graphId, ulong variableId, string type)
        {
            if (graphId == this.VariableToObserve.graphId && variableId == this.VariableToObserve.varId)
            {
                ModifyType(type);
            }
        }

        private void OnVariableDeleted(ulong graphId, ulong variableId)
        {
            if (graphId == this.VariableToObserve.graphId && variableId == this.VariableToObserve.varId)
            {
                this.VariableToObserve = (0L, 0L);
                this.Inputs[0].Value = this.VariableToObserve;

                this.Outputs[0].Type = typeof(object).AssemblyQualifiedName;
                this.Outputs[0].Value = null;
                NotifyViewSetEntity(this.Outputs[0]);
            }
        }

        public override void OnDelete()
        {
            this.GraphController.OnLocalVariableChanged -= OnLocalVariableChanged;
            this.GraphController.Controller.UnSubscribeOnGlobalVariableChanged(OnGlobalVariableChanged);
            this.GraphController.Controller.UnSubscribeOnVariableTypeChanged(OnVariableTypeChanged);
            this.GraphController.Controller.UnSubscribeOnVariableDeleted(OnVariableDeleted);
        }

        private void SetVariableToObserve(GraphAnchor anchor, object value)
        {
            if (value is (ulong graphId, ulong varId))
            {
                ulong? templateId = this.GraphController.Graph.GraphTemplateId;

                if (templateId.HasValue && graphId == templateId.Value)
                    graphId = this.GraphController.Graph.Id;

                if (graphId != 0 && graphId != this.GraphController.Graph.Id)
                {
                    this.GraphController.Logger.LogWarning($"GraphId [{graphId}] and this.GraphController.Graph.Id [{this.GraphController.Graph.Id}] are not equal.\n This should only happened during an extract");

                    graphId = this.GraphController.Graph.Id;
                    anchor.Data = ObjectSerializer.Serialize((graphId, varId));
                }

                this.VariableToObserve = (graphId, varId);

                anchor.Value = this.VariableToObserve;

                GraphVariable var = this.GraphController.Controller.GetVariable(graphId, varId);

                if (var is null)
                    return;

                ModifyType(var.Type);

                if (!this.triggerMode)
                {
                    this.Outputs[0].Value = graphId != 0
                        ? ObjectSerializer.Deserialize(var.Type, var.Data)
                        : this.GraphController.Controller.GetGlobalVariableValue(varId);
                }
            }
        }

        private void ModifyType(string type)
        {
            var varType = Type.GetType(type);

            // If variable has changed its type
            if (varType != this.currentType)
            {
                this.currentType = varType;

                this.triggerMode = type == TriggerType.triggerTypeType;

                // 1. Change output type.
                this.Outputs[0].AnchorType = this.triggerMode ? AnchorType.TriggerOut : AnchorType.ValueOut;
                this.Outputs[0].Type = varType.AssemblyQualifiedName;
                NotifyViewSetEntity(this.Outputs[0]);

                // 2. Remove links no longer valid.
                foreach (GraphLink link in this.Outputs[0].Links.ToArray())
                {
                    if (!GraphObjectConverter.CanCreateLink(this.Outputs[0], this.GraphController.Entities.GetEntity<GraphAnchor>(link.To)))
                    {
                        this.GraphController.DeleteLink(link.Id);
                    }
                }
            }
        }

        /// <summary>
        /// If <see cref="debugAnchor"/> is not null, display value in this anchor.
        /// </summary>
        /// <param name="value"></param>
        private void Debug(object value)
        {
            if (this.GraphController.Context is null)
                return;

            string debugValue = string.Empty;

            if (value is IEnumerable enumerable)
            {
                StringBuilder builder = new();

                int length = 0;

                foreach (object item in enumerable)
                {
                    builder.AppendLine("- " + item.ToString());
                    length++;
                }

                if (length == 0)
                    builder.Append("Empty collection");

                debugValue = builder.ToString();

                if (debugValue[^1] == '\n')
                    debugValue = debugValue[0..^1];
            }
            else if (value is not null)
            {
                debugValue = value.ToString();
            }

            this.outAnchor.Tooltip = "Current variable value : \n" + debugValue;
            NotifyViewSetEntity(this.outAnchor);
        }

        #endregion
    }
}