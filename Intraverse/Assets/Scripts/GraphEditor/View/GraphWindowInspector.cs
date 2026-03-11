using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.CustomElement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{

    public class GraphWindowInspector : GraphTabMenu<GraphWindowInspector.Tab, GraphWindowInspector.TabContent>
    {
        #region sub class definition
        #region Tab Class
        public abstract class Tab : GraphTabMenuTab
        {
            public abstract string ButtonName { get; }

            public Tab(string name, string tooltip) : base(name, tooltip)
            { }

            public abstract void AddButtonClicked(GraphWindowInspector window);
        }

        class EventTab : Tab
        {
            public EventTab(string name, string tooltip) : base(name, tooltip) { }

            public override string ButtonName => "Add Event";

            public override void AddButtonClicked(GraphWindowInspector window)
            {
                IEventController controller = EventModuleController.Controller;

                controller.CreateEvent("myEvent", canBeDeletedByUser: true, canBeModifiedByUser: true);
            }

            public Dictionary<ulong, EventElement> events = new();
        }

        class FunctionTab : Tab
        {
            private static readonly ProfilerMarker addVariableMarker = new("GraphEditor.Window.AddVariable");
            private readonly string newFunctionName;

            public FunctionTab(string name, string tooltip, string newFunctionName) : base(name, tooltip)
            {
                this.newFunctionName = newFunctionName;
            }

            public override string ButtonName => "Add Function";

            public override void AddButtonClicked(GraphWindowInspector window)
            {

                var template = new GraphFunction()
                {
                    Name = this.newFunctionName,
                };

                addVariableMarker.Begin();
                Common.GraphEditor.controller.CreateGraphFunction(window.window.CurrentGraphDisplayed.Graph.Id,
                                                             template, string.Empty);
                addVariableMarker.End();
            }

            public Dictionary<ulong, GraphFunctionElement> functions = new();
        }

        class VariableTab : Tab
        {
            private static readonly ProfilerMarker addVariableMarker = new("GraphEditor.Window.AddVariable");
            public VariableTab(string name, string tooltip, string newVariableName, GraphVariableType newVariableType) : base(name, tooltip)
            {
                this.newVariableName = newVariableName;
                this.newVariableType = newVariableType;
            }

            public Dictionary<ulong, GraphVariableElement> variables = new();
            public override string ButtonName => "Add Variable";
            public string newVariableName;
            public GraphVariableType newVariableType;

            public override void AddButtonClicked(GraphWindowInspector window)
            {
                bool isGlobal = this == window.globalTab;

                if (!isGlobal && window.window.CurrentGraphDisplayed is null)
                    return;

                GraphVariable newVariable = new()
                {
                    Name = this.newVariableName,
                    Type = typeof(string).AssemblyQualifiedName,
                    GraphVariableType = this.newVariableType,
                    Editable = true
                };

                addVariableMarker.Begin();
                Common.GraphEditor.controller.CreateVariable(isGlobal ? 0 : window.window.CurrentGraphDisplayed.Graph.Id,
                                                             newVariable, string.Empty);
                addVariableMarker.End();
            }
        }
        #endregion Tab Class

        #region Tab Content
        public class TabContent : GraphTabMenuTabContent
        {
            public Button add;

            public TabContent(VisualElement container) : base(container)
            {
                this.add = container.Q<Button>();
            }
        }
        #endregion Tab Content

        #endregion sub class definition

        private VariableTab globalTab = new("Global Variables", null, "myVar", GraphVariableType.Variable);

        public GraphWindowInspector(GraphWindow window, VisualElement inspector) : base(window, inspector, false)
        { }

        /// <summary>
        /// Add button clicked callback.
        /// Call the current tab callback.
        /// </summary>
        private void Add_clicked() => this.current?.AddButtonClicked(this);

        #region Binding

        protected override void InitTabs()
        {
            this.tabs = new(){
                this.globalTab,
                new VariableTab("Local Variables", null, "myVar", GraphVariableType.Variable),
                new VariableTab("Inputs", null, "myInput", GraphVariableType.Input),
                new VariableTab("Outputs", null, "myOutput", GraphVariableType.Output),
                new EventTab("Events", null),
                new FunctionTab("Functions", "This Graph Functions", "myFunction"),
            };
        }

        protected override TabContent CreateTabContent(VisualElement v)
        {
            var tab = new TabContent(v);
            tab.add.clicked += Add_clicked;
            return tab;
        }

        /// <summary>
        /// Create header button for a given tab.
        /// </summary>
        /// <param name="tab"></param>
        protected override void CreateTabHeaderButton(Tab tab)
        {
            base.CreateTabHeaderButton(tab);

            if (tab is VariableTab vTab)
            {
                if (vTab != this.globalTab)
                {
                    vTab.header.style.display = DisplayStyle.None;
                    vTab.variables.Clear();
                }
            }
            else if (tab is FunctionTab fTab)
            {
                fTab.header.style.display = DisplayStyle.None;
                fTab.functions.Clear();
            }
        }

        /// <summary>
        /// Select a tab
        /// </summary>
        /// <param name="tab"></param>
        protected override void Select(Tab tab)
        {
            if (tab == null || tab == this.current)
                return;

            base.Select(tab);

            this.tabContent.add.text = tab.ButtonName;

            if (tab is VariableTab vTab)
                foreach (KeyValuePair<ulong, GraphVariableElement> variable in vTab.variables.OrderBy(k => k.Key))
                    this.contentContainer.Add(variable.Value);
            else if (tab is EventTab eTab)
                foreach (KeyValuePair<ulong, EventElement> variable in eTab.events.OrderBy(k => k.Key))
                    this.contentContainer.Add(variable.Value);
            else if (tab is FunctionTab fTab)
                foreach (KeyValuePair<ulong, GraphFunctionElement> variable in fTab.functions.OrderBy(k => k.Key))
                    this.contentContainer.Add(variable.Value);
        }

        #endregion

        /// <summary>
        /// Sets an global entity.
        /// </summary>
        /// <param name="entity"></param>
        internal async void SetEventAsync(IntraverseEvent entity, IEventController controller)
        {
            try
            {
                foreach (Tab _tab in this.tabs)
                    if (_tab is EventTab tab)
                        await SetEvent(tab, entity, controller);
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to draw Intraverse Event " + entity.Name);
                Debug.LogException(ex);
            }
        }

        /// <summary>
        /// Sets an global entity.
        /// </summary>
        /// <param name="entity"></param>
        internal void SetGlobalEntity(GraphEntity entity) => SetGraphEntity(0, this.globalTab, entity);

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
                    foreach (Tab _tab in this.tabs)
                        if (_tab is VariableTab tab)
                        {
                            if (tab.newVariableType == variable.GraphVariableType)

                                if (tab != this.globalTab)
                                {
                                    if (tab.newVariableType == variable.GraphVariableType)
                                    {
                                        SetVariable(graphId, tab, variable);
                                    }
                                }
                        }

                    break;

                case GraphFunction function:
                    foreach (Tab _tab in this.tabs)
                        if (_tab is FunctionTab tab)
                        {
                            SetFunction(graphId, tab, function);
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
        private void SetGraphEntity(ulong graphId, VariableTab tab, GraphEntity entity)
        {
            switch (entity)
            {
                case GraphVariable variable:
                    SetVariable(graphId, tab, variable);
                    break;
                default:
                    //Debug.LogError("Graph inspector doesn't handle " + entity?.GetType().ToString() + " type of entity");
                    break;
            }
        }

        /// <summary>
        /// Update variable element data or create a new variable element
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="variableDictionary"></param>
        /// <param name="variable"></param>
        /// <param name="addToContainer"></param>
        private async Task SetVariable(ulong graphId, VariableTab tab, GraphVariable variable)
        {
            if (tab.variables.ContainsKey(variable.Id))
            {
                tab.variables[variable.Id].SetData(variable);
            }
            else
            {
                GraphVariableElement variableElt = new(graphId, variable, this.window);

                tab.variables.Add(variable.Id, variableElt);

                if (tab == this.current)
                {
                    this.contentContainer.Add(variableElt);
                    await Task.Yield();
                    this.contentContainer.ScrollTo(variableElt);
                }
            }
        }

        private async Task SetFunction(ulong graphId, FunctionTab tab, GraphFunction function)
        {
            if (tab.functions.ContainsKey(function.Id))
            {
                tab.functions[function.Id].SetData(function);
            }
            else
            {
                GraphFunctionElement functionElt = new(graphId, function, this.window);

                tab.functions.Add(function.Id, functionElt);

                if (tab == this.current)
                {
                    this.contentContainer.Add(functionElt);
                    await Task.Yield();
                    this.contentContainer.ScrollTo(functionElt);
                }
            }
        }

        private async Task SetEvent(EventTab tab, IntraverseEvent graphEvent, IEventController controller)
        {
            if (!graphEvent.Id.HasValue)
                return;

            if (tab.events.ContainsKey(graphEvent.Id.Value))
            {
                tab.events[graphEvent.Id.Value].SetData(graphEvent);
            }
            else
            {
                EventElement variableElt = new(graphEvent, this.window, controller);
                tab.events.Add(graphEvent.Id.Value, variableElt);

                if (tab == this.current)
                {
                    this.contentContainer.Add(variableElt);
                    await Task.Yield();
                    if (this.contentContainer.Contains(variableElt))
                        this.contentContainer.ScrollTo(variableElt);
                }
            }
        }

        /// <summary>
        /// Deletes a global entity.
        /// </summary>
        /// <param name="entity"></param>
        internal void DeleteEvent(ulong entityId)
        {
            foreach (Tab _tab in this.tabs)
                if (_tab is EventTab eTab)
                {
                    if (eTab.events.ContainsKey(entityId))
                    {
                        eTab.events[entityId].Delete();
                        eTab.events.Remove(entityId);
                        return;
                    }
                }
        }

        /// <summary>
        /// Deletes a global entity.
        /// </summary>
        /// <param name="entity"></param>
        internal void DeleteGlobalEntity(ulong entity) => DeleteGraphEntity(entity);

        /// <summary>
        /// Deletes an entity from a graph displayed in the inspector.
        /// </summary>
        /// <param name="entityId"></param>
        internal bool DeleteGraphEntity(ulong entityId)
        {
            foreach (Tab _tab in this.tabs)
                if (_tab is VariableTab tab)
                {
                    if (tab.variables.ContainsKey(entityId))
                    {
                        tab.variables[entityId].Delete();
                        tab.variables.Remove(entityId);
                        return true;
                    }
                }
                else if (_tab is FunctionTab fTab)
                {
                    if (fTab.functions.ContainsKey(entityId))
                    {
                        fTab.functions[entityId].Delete();
                        fTab.functions.Remove(entityId);
                        return true;
                    }
                }

            return false;
        }

        /// <summary>
        /// Displays selected graph.
        /// </summary>
        /// <param name="graph"></param>
        protected override void OnGraphDisplayed(Graph graph)
        {
            if (this.current != this.globalTab && this.current is not EventTab)
                this.contentContainer.Clear();

            if (graph is null)
            {
                foreach (Tab _tab in this.tabs)
                    if (_tab is VariableTab tab)
                    {
                        if (tab != this.globalTab)
                        {
                            tab.header.style.display = DisplayStyle.None;
                            tab.variables.Clear();
                        }
                    }
                    else if (_tab is FunctionTab fTab)
                    {
                        fTab.header.style.display = DisplayStyle.None;
                        fTab.functions.Clear();
                    }
            }
            else
            {
                VariableTab local = null;
                VariableTab input = null;
                VariableTab output = null;

                foreach (Tab _tab in this.tabs)
                    if (_tab is VariableTab tab)
                    {
                        if (tab != this.globalTab)
                        {
                            tab.header.style.display = DisplayStyle.Flex;
                            switch (tab.newVariableType)
                            {
                                case Common.Interface.GraphVariableType.Variable:
                                    local = tab;
                                    break;
                                case Common.Interface.GraphVariableType.Input:
                                    input = tab;
                                    break;
                                case Common.Interface.GraphVariableType.Output:
                                    output = tab;
                                    break;
                            }
                        }
                    }
                    else if (_tab is FunctionTab fTab)
                    {
                        fTab.header.style.display = DisplayStyle.Flex;

                        foreach (GraphFunction function in graph.Functions)
                        {
                            var varElt = new GraphFunctionElement(graph.Id, function, this.window);

                            if (this.current == fTab)
                                this.contentContainer.Add(varElt);
                            fTab.functions.Add(function.Id, varElt);
                        }
                    }

                foreach (GraphVariable variable in graph.Variables)
                {
                    var varElt = new GraphVariableElement(graph.Id, variable, this.window);
                    switch (variable.GraphVariableType)
                    {
                        case Common.Interface.GraphVariableType.Variable:
                            if (this.current == local)
                                this.contentContainer.Add(varElt);
                            local.variables.Add(variable.Id, varElt);
                            break;
                        case Common.Interface.GraphVariableType.Input:
                            if (this.current == input)
                                this.contentContainer.Add(varElt);
                            input.variables.Add(variable.Id, varElt);
                            break;
                        case Common.Interface.GraphVariableType.Output:
                            if (this.current == output)
                                this.contentContainer.Add(varElt);
                            output.variables.Add(variable.Id, varElt);
                            break;
                    }
                }
            }
        }
    }
}
