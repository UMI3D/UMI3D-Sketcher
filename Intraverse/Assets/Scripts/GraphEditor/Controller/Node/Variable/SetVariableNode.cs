using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.Variable
{
    [NodeLabel("Variable/Set Variable")]
    [NodeFilters(NodeFilters.CORE)]
    public class SetVariableNode : AbstractNodeController
    {
        #region Fields

        /// <summary>
        /// Original graph id (not graph instance id, variable id).
        /// </summary>
        public (ulong graphId, ulong varId) VariableToObserve { get; private set; }

        private GraphAnchor variableInAnchor, valueInAnchor, triggerOutAnchor, newValueOutAnchor;

        #endregion

        private bool triggerMode;

        #region Methods

        public SetVariableNode(IGraphController controller) : base(controller)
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
                    .Build(out this.variableInAnchor),
                CreateValueInAnchor("Value", typeof(object))
                    .ValueInteractable()
                    .Tooltip("Value to assign")
                    .OnTrigger(SetValue)
                    .Build(out this.valueInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor> {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Value set", typeof(object))
                    .Build(out this.newValueOutAnchor),
            };

            this.GraphController.Controller.SubscribeOnVariableTypeChanged(OnVariableTypeChanged);
            this.GraphController.Controller.SubscribeOnVariableDeleted(OnVariableDeleted);
        }

        public override void OnDelete()
        {
            this.GraphController.Controller.UnSubscribeOnVariableTypeChanged(OnVariableTypeChanged);
            this.GraphController.Controller.UnSubscribeOnVariableDeleted(OnVariableDeleted);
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
                this.VariableToObserve = default;
                this.variableInAnchor.Value = this.VariableToObserve;

                this.newValueOutAnchor.Type = typeof(object).AssemblyQualifiedName;
                this.newValueOutAnchor.Value = null;
                NotifyViewSetEntity(this.newValueOutAnchor);

                this.valueInAnchor.Type = typeof(object).AssemblyQualifiedName;
                this.valueInAnchor.Value = null;
                NotifyViewSetEntity(this.valueInAnchor);
            }
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (!this.triggerMode)
                this.newValueOutAnchor.Value = this.valueInAnchor.Value;

            this.GraphController.VariableChanged(this.VariableToObserve.graphId == 0, this.VariableToObserve.varId, this.triggerMode ? null : this.valueInAnchor.Value);

            if (!this.triggerMode)
                this.triggerOutAnchor.TriggerObservers();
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
                    this.GraphController.Logger.LogWarning($"GraphId [{graphId}] and this.GraphController.Graph.Id [{this.GraphController.Graph.Id}] are not equal.\n This should only happen during an extract");

                    graphId = this.GraphController.Graph.Id;
                    anchor.Data = ObjectSerializer.Serialize((graphId, varId));
                }

                this.VariableToObserve = (graphId, varId);
                anchor.Value = this.VariableToObserve;

                GraphVariable var = this.GraphController.Controller.GetVariable(graphId, varId);

                if (var is null)
                    return;

                ModifyType(var.Type);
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
                this.valueInAnchor.Type = type;
                NotifyViewSetEntity(this.valueInAnchor);

                foreach (GraphLink link in this.valueInAnchor.Links.ToArray())
                {
                    if (!GraphObjectConverter.CanCreateLink(this.GraphController.Entities.GetEntity<GraphAnchor>(link.From), this.valueInAnchor))
                    {
                        this.GraphController.DeleteLink(link.Id);
                    }
                }

                this.newValueOutAnchor.Type = type;
                NotifyViewSetEntity(this.newValueOutAnchor);

                foreach (GraphLink link in this.newValueOutAnchor.Links.ToArray())
                {
                    if (!GraphObjectConverter.CanCreateLink(this.GraphController.Entities.GetEntity<GraphAnchor>(link.To), this.newValueOutAnchor))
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
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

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

            NotifyViewSetEntity(this.Node);
        }

        void UpdateOutputs()
        {
            if (this.triggerMode)
            {
                foreach (GraphAnchor newAnchor in this.InternalOutputs)
                {
                    foreach (GraphLink link in newAnchor.Links.ToList())
                        this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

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

            NotifyViewSetEntity(this.Node);
        }

        #endregion
    }
}

