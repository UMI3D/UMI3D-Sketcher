using DigitalTwinMaker.Component;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.UI.Manipulators;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Implementation.View;
using Intraverse.GraphEditor.View.CustomElement.GenericInput;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentGraphInspector : AbstractModifierInspector
    {
        private Foldout componentFoldout;
        private VisualElement graphVariablesContainer;
        private Button editGraph;

        private int currentGraphId;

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
                (Intraverse.GraphEditor.Common.GraphEditor.view as IntraverseGraphWindow).Open(230, 230);
                (Intraverse.GraphEditor.Common.GraphEditor.view as IntraverseGraphWindow).DisplayGraph((ulong) this.currentGraphId);
            };

            // Remove
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        public override void UpdateUI()
        {
            InformationComponentGraph message = null;

            this.componentFoldout.text = string.Empty;

            List<int> graphIds = new();
            HashSet<string> graphNames = new();

            foreach (AbstractComponent component in this.Components)
            {
                message = component.GetInformation() as InformationComponentGraph;
                graphNames.Add(message.graphName);
                graphIds.Add(message.graphId);
            }

            this.componentFoldout.text = string.Join(";", graphNames) + " (Graph)";

            //  Display or not variables
            if (this.Components.Count > 1)
                this.graphVariablesContainer.Hide();
            else
                this.graphVariablesContainer.Display();

            // Display or not edit graph button
            if (graphIds.Any(id => id != graphIds.First()))
            {
                this.editGraph.Hide();
            }
            else
            {
                this.currentGraphId = graphIds.First();
                this.editGraph.Display();
            }

            if (this.Components.Count > 1)
                return;

            this.graphVariablesContainer.Clear();

            foreach (GraphVariable variable in message.variables)
            {
                DisplayVariableEntry(variable, (ulong)message.graphId, message.overriddenVariables.Contains((int)variable.Id));
            }
        }

        private void DisplayVariableEntry(GraphVariable variable, ulong graphId, bool overridden)
        {
            Type type = variable.Type != TriggerType.triggerTypeType ? Type.GetType(variable.Type) : null;

            if (variable.GraphVariableType != Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input && !overridden)
                return;

            VisualElement elt = GenericInputFactory.GetInputFieldForType(type,
                val =>
                {
                    var message = new SetVariableValueComponentGraph { variableId = variable.Id, data = GraphObjectSerializer.TrySerialize(val) };
                    SketchAPI.SendMessageToComponents(message, this.Components, true);
                }
            ,graphId, variable.Filter);

            VisualElement entryContainer = new() { name = "entry-container" };
            entryContainer.style.flexDirection = FlexDirection.Row;
            entryContainer.style.marginBottom = 2;
            entryContainer.style.alignItems = Align.Center;

            Label varNameLabel = new () { text = variable.Name };
            varNameLabel.style.flexGrow = 1;
            varNameLabel.style.overflow = Overflow.Hidden;
            varNameLabel.style.textOverflow = TextOverflow.Ellipsis;
            varNameLabel.style.unityTextAlign = TextAnchor.MiddleLeft;

            if (overridden)
                varNameLabel.style.unityFontStyleAndWeight = FontStyle.Bold;

            entryContainer.Add(varNameLabel);

            VisualElement valueContainer = new() { name = "value-container" };
            valueContainer.style.flexDirection = FlexDirection.Row;
            valueContainer.style.alignItems = Align.Center;
            valueContainer.style.width = new Length(70, LengthUnit.Percent);
            entryContainer.Add(valueContainer);

            if (elt is not null)
            {
                elt.style.height = 22;
                elt.style.flexGrow = 1;
                valueContainer.Add(elt);
                GenericInputFactory.SetDataForGenericInput(type, elt, variable.Data);
            }

            if (variable.GraphVariableType != Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input)
            {
                entryContainer.style.borderBottomColor = entryContainer.style.borderLeftColor = entryContainer.style.borderTopColor = entryContainer.style.borderRightColor = Color.yellow;
                entryContainer.style.borderBottomWidth = entryContainer.style.borderLeftWidth = entryContainer.style.borderTopWidth = entryContainer.style.borderRightWidth = 2;

                entryContainer.tooltip = varNameLabel.tooltip = $"This parameter is a '{variable.GraphVariableType}' but should be an '{Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input}'.";

                entryContainer.AddManipulator(new ToolTipManipulator(UIManager.Instance.toolTip, ToolTipPositionningHint.Left));
                varNameLabel.AddManipulator(new ToolTipManipulator(UIManager.Instance.toolTip, ToolTipPositionningHint.Left));
            }

            if (overridden)
            {
                Button revert = new() { text = "Revert" };
                revert.clickable.clicked += () => SketchAPI.SendMessageToComponents(new RevertVariableComponentGraph { variableId = variable.Id }, this.Components, true);
                valueContainer.Add(revert);
            }

            this.graphVariablesContainer.Add(entryContainer);
        }
    }
}
