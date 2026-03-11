using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Intraverse.GraphEditor.Controller.Node.Variable
{
    [NodeLabel("Variable/Get Variable")]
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

        public GetVariableNode(GraphController controller) : base(controller)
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

            if (Common.GraphEditor.controller is not null) // null when documentation is generated
            {
                Common.GraphEditor.controller.OnGlobalVariableChanged += OnGlobalVariableChanged;
                this.GraphController.OnLocalVariableChanged += OnLocalVariableChanged;
                Common.GraphEditor.controller.OnVariableTypeChanged += OnVariableTypeChanged;
            }
        }

        private void OnLocalVariableChanged(ulong variableId, object value)
        {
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
                if (this.triggerMode)
                    this.Outputs[0].TriggerObservers();
                else
                    this.Outputs[0].Value = value;

            Debug(value);
        }

        private void OnVariableTypeChanged(ulong graphId, ulong variableId, string type)
        {
            if (graphId == this.VariableToObserve.graphId && variableId == this.VariableToObserve.varId)
            {
                ModifyType(type);
            }
        }

        public override void OnDelete()
        {
            this.GraphController.OnLocalVariableChanged -= OnLocalVariableChanged;
            Common.GraphEditor.controller.OnGlobalVariableChanged -= OnGlobalVariableChanged;
            Common.GraphEditor.controller.OnVariableTypeChanged -= OnVariableTypeChanged;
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
                    UnityEngine.Debug.LogWarning($"GraphId [{graphId}] and this.GraphController.Graph.Id [{this.GraphController.Graph.Id}] are not equal.\n This should only happened during an extract");
                    graphId = this.GraphController.Graph.Id;
                }

                this.VariableToObserve = (graphId, varId);

                anchor.Value = this.VariableToObserve;

                GraphVariable var = Common.GraphEditor.controller.GetVariable(graphId, varId);
                if (var is null)
                    return;

                ModifyType(var.Type);

                if (!this.triggerMode)
                    this.Outputs[0].Value = GraphObjectSerializer.TryDeserialize(var.Type, var.Data);
            }
            else if (value is string)
            {
                UnityEngine.Debug.Log("TODO");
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
                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[0]);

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
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.outAnchor);
        }

        #endregion
    }
}