#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
using Intraverse.Common.GenericUIElement.CustomElement;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using static Intraverse.Common.GenericUIElement.CustomElement.GenericObjectDropdownField;

namespace Intraverse.GraphEditor.View.CustomElement.GenericInput
{
    public class GraphInputFactoryModule : InputFieldFactoryModule
    {
        const string DEFAULT_DROPDOWN_CHOICE = "---";

        private readonly IEventController eventController;

        public GraphInputFactoryModule(IEventController eventController)
        {
            this.eventController = eventController;
        }

        public override bool CanHandle(Type type)
        {
            switch (type)
            {
                case Type _ when type == typeof(GraphFunction):
                case Type _ when type == typeof(GraphVariable):
                case Type _ when type == typeof(Graph):
                case Type _ when type == typeof(TriggerType):
                case Type _ when type == typeof(IntraverseEvent):
                    return true;
                default:
                    return false;
            }
        }

        public override VisualElement GenerateInput(Type type, Action<object> onValueChanged, string filter, object context)
        {
            VisualElement input = null;

            if (context is not ulong graphId)
            {
                graphId = 0;

                if (type != typeof(IntraverseEvent))
                    UnityEngine.Debug.LogError($"{nameof(GraphInputFactoryModule)}.{nameof(GenerateInput)} error : context expected is graphId:ulong, not {context}");
            }

            switch (type)
            {
                case Type when type == typeof(GraphFunction):

                    input = new GenericObjectDropdownField(new FunctionDropdownUpdater(graphId, filter));
                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                case Type when type == typeof(GraphVariable):

                    input = new GenericObjectDropdownField(new VariableDropdownUpdater(graphId, filter));
                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                case Type when type == typeof(Graph):

                    input = new GenericObjectDropdownField(new GraphDropdownUpdater(graphId, filter));
                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                case Type _ when type == typeof(TriggerType):
                    input = null;
                    break;
                case Type when type == typeof(IntraverseEvent):

                    input = new GenericObjectDropdownField(new EventDropdownUpdater(filter, this.eventController));
                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                default:
                    break;
            }

            return input;
        }

        public override void SetValueForInput(Type type, VisualElement input, object value)
        {
            switch (type)
            {
                case Type _ when type == typeof(GraphVariable):
                case Type _ when type == typeof(Graph):
                case Type _ when type == typeof(IntraverseEvent):
                case Type _ when type == typeof(GraphFunction):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    break;

                case Type _ when type == typeof(TriggerType):
                    break;
                default:
                    break;
            }
        }

        public override void SetValuesForInput(Type type, VisualElement input, IEnumerable<object> values)
        {
            switch (type)
            {
                case Type _ when type == typeof(GraphVariable):
                case Type _ when type == typeof(Graph):
                case Type _ when type == typeof(IntraverseEvent):
                case Type _ when type == typeof(GraphFunction):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values);
                    break;

                case Type _ when type == typeof(TriggerType):
                    break;
                default:
                    break;
            }
        }

        #region Dropdown Updater

        private class VariableDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private List<Common.Interface.GraphVariableType> typeFilers = new();

            private ulong graphId;

            public VariableDropdownUpdater(ulong graphId, string filter)
            {
                this.graphId = graphId;

                if (!string.IsNullOrEmpty(filter))
                    foreach (string f in filter.Split(';'))
                        if (Enum.TryParse(f, out Common.Interface.GraphVariableType type))
                            this.typeFilers.Add(type);
            }

            public override void Register() => GraphWindow.OnVariableChanged += NotifyChoicesChanged;

            public override void Unregister() => GraphWindow.OnVariableChanged -= NotifyChoicesChanged;

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add(DEFAULT_DROPDOWN_CHOICE);
                values.Add(null);

                foreach ((ulong id, GraphVariable variable) in Common.GraphEditor.controller.GetAllVariables(this.graphId).OrderBy(v => v.variable.Name))
                {
                    if (this.typeFilers.Count > 0 && !this.typeFilers.Contains(variable.GraphVariableType))
                        continue;

                    values.Add((id, variable.Id));
                    labels.Add(variable.Name + GenerateSuffix(id, variable));
                }
            }

            private string GenerateSuffix(ulong graphId, GraphVariable variable)
            {
                if (graphId == 0)
                    return " (global)";
                return variable.GraphVariableType switch
                {
                    Common.Interface.GraphVariableType.Input => " (input)",
                    Common.Interface.GraphVariableType.Output => " (output)",
                    _ => "",
                };
            }
        }

        private class FunctionDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private ulong graphId;
            private ulong? templateGraphId = null;

            public FunctionDropdownUpdater(ulong graphId, string filter)
            {
                this.graphId = graphId;
                if (!string.IsNullOrEmpty(filter) && ulong.TryParse(filter, out ulong templateId))
                    this.templateGraphId = templateId;
            }

            public override void Register() => GraphWindow.OnFunctionChanged += NotifyChoicesChanged;

            public override void Unregister() => GraphWindow.OnFunctionChanged -= NotifyChoicesChanged;

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add(DEFAULT_DROPDOWN_CHOICE);
                values.Add(null);

                foreach ((ulong id, GraphFunction function) in Common.GraphEditor.controller.GetAllFunctions(this.templateGraphId ?? this.graphId).OrderBy(v => v.function.Name))
                {
                    values.Add((id, function.Id));
                    labels.Add(function.Name);
                }
            }
        }

        private class GraphDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private ulong graphId;

            private string filter;

            public GraphDropdownUpdater(ulong graphId, string filter)
            {
                this.graphId = graphId;
                this.filter = filter;
            }

            public override void Register() => GraphWindow.OnGraphChanged += NotifyChoicesChanged;

            public override void Unregister() => GraphWindow.OnGraphChanged -= NotifyChoicesChanged;

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add(DEFAULT_DROPDOWN_CHOICE);
                values.Add(null);

                IEnumerable<Graph> graphs;

                if (this.filter == InputFieldFactory.ONLY_ALLOWED_SUBGRAPHS)
                    graphs = Common.GraphEditor.controller.GetAllSubGraphsAvailableFor(this.graphId);
                else
                    graphs = Common.GraphEditor.controller.GetAllGraphs().Where(g => g.Id != this.graphId);

                foreach (Graph graph in graphs)
                {
                    values.Add(graph.Id);
                    labels.Add(graph.Name);
                }
            }
        }

        private class EventDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private readonly string filter;

            private readonly IEventController eventController;

            public EventDropdownUpdater(string filter, IEventController eventController)
            {
                this.eventController = eventController;
                this.filter = filter;
            }

            public override void Register() => this.eventController.OnCollectionChanged += NotifyChoicesChanged;

            public override void Unregister() => this.eventController.OnCollectionChanged -= NotifyChoicesChanged;

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add(DEFAULT_DROPDOWN_CHOICE);
                values.Add(null);

                bool onlyModifiable = this.filter == InputFieldFactory.ONLY_MODIFIABLE_EVENT;

                foreach (IntraverseEvent ev in this.eventController.GetEvents())
                {
                    if (onlyModifiable && !ev.canBeModifiedByUser)
                        continue;

                    values.Add(ev);
                    labels.Add(ev.Name);
                }
            }
        }

        #endregion
    }
}
#endif