using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Variable
{
    [NodeLabel("Variable/Set Variable")]
    public class SetVariableNode : AbstractNodeController
    {
        #region Methods

        /// <summary>
        /// Original graph id (not graph instance id, variable id).
        /// </summary>
        public (ulong graphId, ulong varId) VariableToObserve { get; private set; }

        #endregion

        private bool triggerMode;

        #region Methods

        public SetVariableNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.variableColor;
            this.Node.Tooltip = "Set a variable value.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor> {
                CreateTriggerInAnchor("Trigger")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Variable", typeof(GraphVariable))
                    .Filter($"{GraphVariableType.Variable};{GraphVariableType.Output}")
                    .ValueInteractable()
                    .OnTrigger(SetVariableToObserve)
                    .Tooltip("Variable to set")
                    .Build(),
                CreateValueInAnchor("Value", typeof(object))
                    .ValueInteractable()
                    .Tooltip("Value to assign")
                    .OnTrigger(SetValue)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor> {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Value set", typeof(object))
                    .Build(),
            };

            if (Common.GraphEditor.controller is not null) // null when documentation is generated
                Common.GraphEditor.controller.OnVariableTypeChanged += OnVariableTypeChanged;
        }

        public override void OnDelete() => Common.GraphEditor.controller.OnVariableTypeChanged -= OnVariableTypeChanged;

        private void OnVariableTypeChanged(ulong graphId, ulong variableId, string type)
        {
            if (graphId == this.VariableToObserve.graphId && variableId == this.VariableToObserve.varId)
            {
                ModifyType(type);
            }
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (!this.triggerMode)
                this.Outputs[1].Value = this.Inputs[2].Value;

            this.GraphController.VariableChanged(this.VariableToObserve.graphId == 0, this.VariableToObserve.varId, this.triggerMode ? null : this.Inputs[2].Value);

            if (!this.triggerMode)
                this.Outputs[0].TriggerObservers();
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
                    UnityEngine.Debug.LogWarning($"GraphId [{graphId}] and this.GraphController.Graph.Id [{this.GraphController.Graph.Id}] are not equal.\n This should only happen during an extract");
                    graphId = this.GraphController.Graph.Id;
                }

                this.VariableToObserve = (graphId, varId);
                anchor.Value = this.VariableToObserve;

                GraphVariable var = Common.GraphEditor.controller.GetVariable(graphId, varId);

                if (var is null)
                    return;

                ModifyType(var.Type);
            }
            else if (value is string)
            {
                UnityEngine.Debug.Log("TODO");
            }
        }

        private void SetValue(GraphAnchor anchor, object value) => anchor.Value = value;

        private void ModifyType(string type)
        {
            bool triggerMode = type == TriggerType.triggerTypeType;

            if (triggerMode != this.triggerMode)
            {
                this.triggerMode = triggerMode;

                UpdateInputs();
                UpdateOutputs();
            }

            if (!this.triggerMode)
            {
                this.Inputs[2].Type = type;
                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);

                foreach (GraphLink link in this.Inputs[2].Links.ToArray())
                {
                    if (!GraphObjectConverter.CanCreateLink(this.GraphController.Entities.GetEntity<GraphAnchor>(link.From), this.Inputs[2]))
                    {
                        this.GraphController.DeleteLink(link.Id);
                    }
                }

                this.Outputs[1].Type = type;
                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[1]);

                foreach (GraphLink link in this.Outputs[1].Links.ToArray())
                {
                    if (!GraphObjectConverter.CanCreateLink(this.GraphController.Entities.GetEntity<GraphAnchor>(link.From), this.Outputs[1]))
                    {
                        this.GraphController.DeleteLink(link.Id);
                    }
                }
            }
        }

        void UpdateInputs()
        {
            if (this.triggerMode)
            {
                int lastIndex = this.InternalInputs.Count - 1;

                foreach (GraphLink link in this.Inputs[lastIndex].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Inputs[lastIndex].Id != 0)
                    this.GraphController.Unregister(this.Inputs[lastIndex].Id);

                this.InternalInputs.RemoveAt(lastIndex);
            }
            else
            {
                GraphAnchor newAnchor = CreateValueInAnchor("Value", typeof(object))
                    .ValueInteractable()
                    .Tooltip("Value to assign")
                    .OnTrigger(SetValue)
                    .Build();
                newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                this.InternalInputs.Add(newAnchor);
            }

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        void UpdateOutputs()
        {
            if (this.triggerMode)
            {
                foreach (GraphAnchor newAnchor in this.InternalOutputs)
                {
                    foreach (GraphLink link in newAnchor.Links.ToList())
                        Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                    if (newAnchor.Id != 0)
                        this.GraphController.Unregister(newAnchor.Id);
                }

                this.InternalOutputs.Clear();
            }
            else
            {
                this.InternalOutputs = new List<GraphAnchor> {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Value set", typeof(object))
                    .Build(),
                };

                foreach (GraphAnchor newAnchor in this.InternalOutputs)
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);

            }

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        #endregion
    }
}

