using DigitalTwinMaker.Component;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
using Intraverse.Common.GenericUIElement.CustomElement;
#endif
using Intraverse.Common.Serialization;
using Intraverse.Front.Sketcher.Windows;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.View;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentGraphInspector : AbstractModifierInspector
    {
        #region CLASS NAME

        private const string USS_CLASS_NAME = "generic-component";

        private const string USS_CLASS_NAME_PROPERTY = USS_CLASS_NAME + "__property";

        private const string USS_CLASS_NAME_PROPERTY__INPUTFIELD = USS_CLASS_NAME_PROPERTY + "__input-field";

        private const string SCROLLVIEW_INPUTFIELD = USS_CLASS_NAME_PROPERTY + "__scrollview-input-field";

        #endregion

        private Foldout componentFoldout;
        private VisualElement graphVariablesContainer;
        private Button editGraph;

        private Dictionary<ulong, (VisualElement element, VisualElement input, VisualElement revert, string type)> variablesDisplayed = new();

        private int nbOfComponents = 0;

        public ComponentGraphInspector(string componentLabel, string type, List<AbstractComponent> components) : base(componentLabel, type, components)
        {
        }

        public override void BindUI()
        {
            this.componentFoldout = this.inspectorUi.Q<Foldout>("component-foldout");

            this.graphVariablesContainer = this.inspectorUi.Q<VisualElement>("graph-variables-container");

            this.editGraph = this.inspectorUi.Q<Button>("edit-graph-button");
            this.editGraph.clickable.clicked += () =>
            {
                IWindowManager windowManager = UIManager.Instance.ServiceProvider.GetRequiredService<IWindowManager>();
                IntraverseGraphWindow window = windowManager.GetWindowSingletonOfType<IntraverseGraphWindow>();
                window.Open(230, 230);
                window.DisplayGraph((ulong)this.graphIds.FirstOrDefault());
            };

            // Remove
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private List<InformationComponentGraph> componentInformation = new();
        private List<int> graphIds = new();
        private HashSet<string> graphNames = new();
        private List<object> tmpVariableData = new();

        public override void UpdateUI()
        {
            this.componentFoldout.text = string.Empty;

            this.componentInformation.Clear();
            this.graphIds.Clear();
            this.graphNames.Clear();

            if (this.Components.Count <= 0)
                return;

            if (this.nbOfComponents != this.Components.Count)
            {
                this.variablesDisplayed.Clear();
                this.nbOfComponents = this.Components.Count;
                this.graphVariablesContainer.Clear();
            }

            InformationComponentGraph message = null;

            foreach (AbstractComponent component in this.Components)
            {
                message = component.GetInformation() as InformationComponentGraph;
                this.graphNames.Add(message.graphName);
                this.graphIds.Add(message.graphId);

                this.componentInformation.Add(message);
            }

            // 1. Draw foldout title
            this.componentFoldout.text = string.Join(";", this.graphNames) + " (Graph)";

            //2. Display variables and edit button if all graph are the same
            if (!this.componentInformation.Any(info => info.graphId != message.graphId))
            {
                this.graphVariablesContainer.Display();
                this.editGraph.Display();
            }
            else
            {
                this.graphVariablesContainer.Hide();
                this.editGraph.Hide();

                return;
            }

            if (this.componentInformation.Any(info => info.variables.Count != message.variables.Count))
            {
                SketchAPI.Log("Impossible to draw graph component inspector", LOG_SEVERITY.High);
                Debug.Log("All component information variable array must have the same length");

                return;
            }

            // 3. Draw variables
            this.tmpVariableData = new();
            for (int i = 0; i < message.variables.Count; i++)
            {
                this.tmpVariableData.Clear();
                bool overridden = false;

                foreach (InformationComponentGraph info in this.componentInformation)
                {
                    this.tmpVariableData.Add(ObjectSerializer.Deserialize(info.variables[i].Type, info.variables[i].Data));

                    if (info.overriddenVariables.Contains((int)info.variables[i].Id))
                    {
                        overridden = true;
                    }
                }

                DisplayVariableEntry(message.variables[i], (ulong)message.graphId, overridden, this.tmpVariableData);
            }
        }

        private void DisplayVariableEntry(GraphVariable variable, ulong graphId, bool overridden, List<object> values)
        {
            Type type = variable.Type != TriggerType.triggerTypeType ? Type.GetType(variable.Type) : null;

            if (variable.GraphVariableType != Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input && !overridden)
                return;

            (VisualElement element, VisualElement input, VisualElement revert, string type) entry;

            if (!this.variablesDisplayed.TryGetValue(variable.Id, out entry) || entry.type != variable.Type)
            {
                entry.element?.RemoveFromHierarchy();
#if UNITY_REFERENCES
                entry.input = InputFieldFactory.GetInputForType(type,
                    val => OnValueChanged(val, entry.input, variable)
                , variable.Filter, graphId, "");
#endif
                VisualElement entryContainer = new() { name = "entry-container" };
                entryContainer.style.flexDirection = FlexDirection.Row;
                entryContainer.style.marginBottom = 2;
                entryContainer.style.alignItems = Align.Center;
                entry.element = entryContainer;

                if (entry.input is not null)
                    entryContainer.Add(entry.input);

                Button revert = new() { text = "Revert" };
                revert.clickable.clicked += () => SketchAPI.SendMessageToComponents(new RevertVariableComponentGraph { variableId = variable.Id }, this.Components, true);
                if (entry.input is Foldout)
                {
                    entryContainer.Add(revert);
                    revert.style.position = Position.Absolute;
                    revert.style.right = 0;
                    revert.style.top = 0;
                }
                else
                    entryContainer.Add(revert);

                entry.revert = revert;
                this.graphVariablesContainer.Add(entry.element);

                entry.type = variable.Type;
                this.variablesDisplayed[variable.Id] = entry;
            }

            Debug.Assert(this.variablesDisplayed.ContainsKey(variable.Id));

#if UNITY_REFERENCES
            if (entry.input is not null)
            {
                if (entry.input is ILabelElement inputWithLabel)
                    inputWithLabel.Label = variable.Name;
                else
                    Debug.LogError("Impossible to draw label");

                InputFieldFactory.SetDataInputFromMultipleValues(type, entry.input, values);
            }
#endif

            if (overridden)
                entry.revert.Display();
            else
                entry.revert.Hide();
        }

        private void OnValueChanged(object value, VisualElement input, GraphVariable variable)
        {
#if UNITY_REFERENCES
            if (!((input as IMultiValueField)?.IsValueDefined ?? true))
                return;
#endif

            var message = new SetVariableValueComponentGraph { variableId = variable.Id, data = ObjectSerializer.Serialize(value) };
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
        }

        public override void Hide()
        {
            base.Hide();
            this.variablesDisplayed.Clear();
            this.graphVariablesContainer.Clear();
        }
    }
}
