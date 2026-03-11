using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.Manipulator;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class GraphWindowInspector
    {
        private VisualElement addLocalVariableToolbox, addProjectVariableToolbox, addInputToolbox, addOutputToolbox;
        private VisualElement globalVariableContainer, localVariableContainer, inputVariableContainer, outputVariableContainer;

        private Dictionary<ulong, GraphVariableElement> globalVariables = new();
        private Dictionary<ulong, GraphVariableElement> localVariables = new();
        private Dictionary<ulong, GraphVariableElement> inputVariables = new();
        private Dictionary<ulong, GraphVariableElement> outputVariables = new();

        private GraphWindow window;

        private bool globalSectionOpen = true, localSectionOpen = true, inputSectionOpen = true, outputSectionOpen = true, graphSelected = false;

        public GraphWindowInspector(GraphWindow window, VisualElement inspector)
        {
            this.window = window;
            Debug.Assert(inspector != null);

            BindInputToolbox(inspector, ref this.addLocalVariableToolbox, "add-local-variable-toolbox", ref this.localVariableContainer, "myVar", Common.Interface.GraphVariableType.Variable, false, (b) => this.localSectionOpen = b, "Local variables are specific to a graph and cannot be accessed outside.", "Create a new local variable.");
            BindInputToolbox(inspector, ref this.addProjectVariableToolbox, "add-project-variable-toolbox", ref this.globalVariableContainer, "myVar", Common.Interface.GraphVariableType.Variable, true, (b) => this.globalSectionOpen = b, "Project variables are shared between all graphs.", "Create a new project variable.");
            BindInputToolbox(inspector, ref this.addInputToolbox, "add-input-toolbox", ref this.inputVariableContainer, "myInput", Common.Interface.GraphVariableType.Input, false, (b) => this.inputSectionOpen = b, "Input variables are local variables that can only be set on a graph node", "Create a new input variable");
            BindInputToolbox(inspector, ref this.addOutputToolbox, "add-output-toolbox", ref this.outputVariableContainer, "myOutput", Common.Interface.GraphVariableType.Output, false, (b) => this.outputSectionOpen = b, "Output variables are local variables that can be get on a graph node", "Create a new output variable");

            window.OnGraphDisplayed += OnGraphDisplayed;

            UpdateSectionLayout();
        }

        #region Binding

        private void BindInputToolbox(
            VisualElement inspector,
            ref VisualElement toolbox,
            string uiElementName,
            ref VisualElement container,
            string inputName,
            Common.Interface.GraphVariableType variableType,
            bool isGlobal,
            System.Action<bool> updateStatus,
            string tooltips,
            string ButtonTooltips)
        {
            toolbox = inspector.Q<VisualElement>(uiElementName);

            toolbox.Q<Label>()
                .AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
                { Tooltip = tooltips });

            Button button = toolbox.Q<Button>("variable-toolbox__add-btn");
            button.clickable.clicked += () =>
            {
                if (!isGlobal && this.window.CurrentGraphDisplayed is null)
                    return;
                Common.GraphEditor.controller.CreateVariable(isGlobal ? 0 : this.window.CurrentGraphDisplayed.Graph.Id, inputName, typeof(string).AssemblyQualifiedName, "", variableType);
            };
            button.AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
            { Tooltip = ButtonTooltips });

            container = toolbox.Q<VisualElement>("variable-container");

            if (!isGlobal)
                toolbox.style.display = DisplayStyle.None;

            BindOpenCloseSectionBtn(toolbox, container, updateStatus);
        }

        private void BindOpenCloseSectionBtn(VisualElement buttonContainer, VisualElement sectionContainer, System.Action<bool> updateStatus)
        {
            Button openCloseVariableSectionBtn = buttonContainer.Q<Button>("open-close-variable-section-btn");
            openCloseVariableSectionBtn.clickable.clicked += () =>
            {
                if (sectionContainer.resolvedStyle.display == DisplayStyle.None)
                {
                    openCloseVariableSectionBtn.AddToClassList("process-foldout-btn-open");
                    openCloseVariableSectionBtn.RemoveFromClassList("process-foldout-btn-close");
                    sectionContainer.style.display = DisplayStyle.Flex;
                    updateStatus(true);
                }
                else
                {
                    openCloseVariableSectionBtn.RemoveFromClassList("process-foldout-btn-open");
                    openCloseVariableSectionBtn.AddToClassList("process-foldout-btn-close");
                    sectionContainer.style.display = DisplayStyle.None;
                    updateStatus(false);
                }

                UpdateSectionLayout();
            };
        }

        private void UpdateSectionLayout()
        {
            int globalSectionWeight = this.globalSectionOpen ? 1 : 0;
            int localSectionWeight = (this.localSectionOpen && this.graphSelected) ? 1 : 0;
            int inputSectionWeight = (this.inputSectionOpen && this.graphSelected) ? 1 : 0;
            int outputSectionWeight = (this.outputSectionOpen && this.graphSelected) ? 1 : 0;

            int total = globalSectionWeight + localSectionWeight + inputSectionWeight + outputSectionWeight;

            this.addProjectVariableToolbox.style.flexGrow = globalSectionWeight;
            this.addLocalVariableToolbox.style.flexGrow = localSectionWeight;
            this.addInputToolbox.style.flexGrow = inputSectionWeight;
            this.addOutputToolbox.style.flexGrow = outputSectionWeight;

            if (total > 0)
            {
                float globalSectionPercent = 100f * globalSectionWeight / total;
                float localSectionPercent = 100f * localSectionWeight / total;
                float inputSectionPercent = 100f * inputSectionWeight / total;
                float outputSectionPercent = 100f * outputSectionWeight / total;

                this.addProjectVariableToolbox.style.maxHeight = (globalSectionPercent > 0) ? new Length(globalSectionPercent, LengthUnit.Percent) : StyleKeyword.Auto;
                this.addLocalVariableToolbox.style.maxHeight = (localSectionPercent > 0) ? new Length(localSectionPercent, LengthUnit.Percent) : StyleKeyword.Auto;
                this.addInputToolbox.style.maxHeight = (inputSectionPercent > 0) ? new Length(inputSectionPercent, LengthUnit.Percent) : StyleKeyword.Auto;
                this.addOutputToolbox.style.maxHeight = (outputSectionPercent > 0) ? new Length(outputSectionPercent, LengthUnit.Percent) : StyleKeyword.Auto;
            }
        }

        #endregion

        /// <summary>
        /// Sets an global entity.
        /// </summary>
        /// <param name="entity"></param>
        internal void SetGlobalEntity(GraphEntity entity) => SetEntity(0, this.globalVariables, this.globalVariableContainer, entity);

        /// <summary>
        /// Sets an entity from a graph displayed in the inspector.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="entity"></param>
        internal void SetGraphEntity(ulong graphId, GraphEntity entity)
        {
            switch (entity)
            {
                case GraphVariable variable:

                    switch (variable.GraphVariableType)
                    {
                        case Common.Interface.GraphVariableType.Variable:
                            SetEntity(graphId, this.localVariables, this.localVariableContainer, variable);
                            break;
                        case Common.Interface.GraphVariableType.Input:
                            SetEntity(graphId, this.inputVariables, this.inputVariableContainer, variable);
                            break;
                        case Common.Interface.GraphVariableType.Output:
                            SetEntity(graphId, this.outputVariables, this.outputVariableContainer, variable);
                            break;
                    }

                    break;
                default:
                    //Debug.LogError("Graph inspector doesn't handle " + entity?.GetType().ToString() + " type of entity");
                    break;
            }
        }

        /// <summary>
        /// Internal method to set an entity.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="variableDictionary"></param>
        /// <param name="variableContainer"></param>
        /// <param name="entity"></param>
        private void SetEntity(ulong graphId, Dictionary<ulong, GraphVariableElement> variableDictionary, VisualElement variableContainer, GraphEntity entity)
        {
            switch (entity)
            {
                case GraphVariable variable:
                    SetEntity(graphId, variableDictionary, variableContainer, variable);
                    break;
                default:
                    //Debug.LogError("Graph inspector doesn't handle " + entity?.GetType().ToString() + " type of entity");
                    break;
            }
        }

        private void SetEntity(ulong graphId, Dictionary<ulong, GraphVariableElement> variableDictionary, VisualElement variableContainer, GraphVariable variable)
        {
            if (variableDictionary.ContainsKey(variable.Id))
            {
                variableDictionary[variable.Id].SetData(variable);
            }
            else
            {
                GraphVariableElement variableElt = new(graphId, variable);
                variableContainer.Add(variableElt);
                variableDictionary.Add(variable.Id, variableElt);
            }
        }

        /// <summary>
        /// Deletes a global entity.
        /// </summary>
        /// <param name="entity"></param>
        internal void DeleteGlobalEntity(ulong entity) => DeleteEntity(this.globalVariables, entity);

        /// <summary>
        /// Deletes an entity from a graph dislayed in the inspector.
        /// </summary>
        /// <param name="entityId"></param>
        internal bool DeleteGraphEntity(ulong entityId)
        {
            return DeleteEntity(this.localVariables, entityId) || DeleteEntity(this.inputVariables, entityId) || DeleteEntity(this.outputVariables, entityId);
        }

        /// <summary>
        /// Internal method to delete an entity.
        /// </summary>
        /// <param name="variableDictionary"></param>
        /// <param name="entityId"></param>
        private bool DeleteEntity(Dictionary<ulong, GraphVariableElement> variableDictionary, ulong entityId)
        {
            if (variableDictionary.ContainsKey(entityId))
            {
                variableDictionary[entityId].Delete();
                variableDictionary.Remove(entityId);

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Displays selected graph.
        /// </summary>
        /// <param name="graph"></param>
        private void OnGraphDisplayed(Graph graph)
        {
            this.localVariables.Clear();
            this.localVariableContainer.Clear();
            this.inputVariables.Clear();
            this.inputVariableContainer.Clear();
            this.outputVariables.Clear();
            this.outputVariableContainer.Clear();

            this.graphSelected = graph is not null;

            if (graph is null)
            {
                this.addLocalVariableToolbox.style.display = DisplayStyle.None;
                this.addInputToolbox.style.display = DisplayStyle.None;
                this.addOutputToolbox.style.display = DisplayStyle.None;
            }
            else
            {
                this.addLocalVariableToolbox.style.display = DisplayStyle.Flex;
                this.addInputToolbox.style.display = DisplayStyle.Flex;
                this.addOutputToolbox.style.display = DisplayStyle.Flex;

                foreach (GraphVariable variable in graph.Variables)
                {
                    var varElt = new GraphVariableElement(graph.Id, variable);

                    switch (variable.GraphVariableType)
                    {
                        case Common.Interface.GraphVariableType.Variable:
                            this.localVariableContainer.Add(varElt);
                            this.localVariables.Add(variable.Id, varElt);
                            break;
                        case Common.Interface.GraphVariableType.Input:
                            this.inputVariableContainer.Add(varElt);
                            this.inputVariables.Add(variable.Id, varElt);
                            break;
                        case Common.Interface.GraphVariableType.Output:
                            this.outputVariableContainer.Add(varElt);
                            this.outputVariables.Add(variable.Id, varElt);
                            break;
                    }
                }
            }

            UpdateSectionLayout();
        }
    }
}
