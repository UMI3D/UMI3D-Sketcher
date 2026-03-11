using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.CustomElement.GenericInput;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class GraphWindow : MonoBehaviour, IGraphEditorView
    {
        /// <summary>
        /// Event called when a variable is created/modified/deleted.
        /// </summary>
        public event Action OnVariableChanged;

        public event Action OnGraphChanged;

        public const float SNAP_GRID_INCREMENT = 25;

        #region Fields

        public static GraphWindow Instance { get; set; }

        [SerializeField]
        protected UIDocument document;

        [SerializeField]
        private VisualTreeAsset template;

        [SerializeField]
        private Color lineColor, caseColor;

        private ContentZoomer zoomer;

        #region Window Visualelements

        public VisualElement Window { get; private set; }

        private VisualElement createFirstGraphContainer, viewport, viewportTab, viewportInstanceWarning;

        private DragAndDropCursor dragAndDropCursor;

        public VisualElement Viewport => this.viewport;

        public DragAndDropCursor DragAndDropCursor => this.dragAndDropCursor;

        private GraphWindowInspector inspector;

        private GraphWindowTreeView graphTreeView;

        #endregion

        #region Data

        private Dictionary<ulong, Graph> graphs = new();

        protected internal Dictionary<ulong, (GraphElement element, VisualElement tab)> graphViews = new();

        /// <summary>
        /// Gets current zoom of the Window.
        /// </summary>
        internal float Zoom => this.zoomer == null ? 1 : this.zoomer.Zoom;

        /// <summary>
        /// All current selected nodes.
        /// </summary>
        private HashSet<GraphNodeElement> selectedNodes = new();

        /// <summary>
        /// All current selected nodes.
        /// </summary>
        public IReadOnlyList<GraphNodeElement> SelectedNodes => new List<GraphNodeElement>(this.selectedNodes);

        internal bool IsSnapModeEnabled { get; private set; } = false;

        internal event Action<Graph> OnGraphDisplayed;

        private GraphElement currentGraphDisplayed;

        public GraphElement CurrentGraphDisplayed
        {
            get => this.currentGraphDisplayed;
            set
            {
                if (this.currentGraphDisplayed != value)
                {
                    this.currentGraphDisplayed = value;
                    OnGraphDisplayed?.Invoke(this.currentGraphDisplayed?.Graph ?? null);
                }
            }
        }

        #endregion

        #endregion

        #region Methods 

        #region IGraphView

        /// <inheritdoc/>
        public void SetEntity(ulong graphId, GraphEntity entity)
        {
            if (graphId == 0)
            {
                this.inspector.SetGlobalEntity(entity);
            }
            else if (this.graphs.ContainsKey(graphId))
            {
                if (this.graphViews.ContainsKey(graphId))
                {
                    this.graphViews[graphId].element.SetEntity(entity);
                }
                else
                {
                    // If the graph is not open, don't do anything, its data will be pull totally when it will be open.
                }
            }
            else
            {
                Debug.Log("Impossible to set graph entity, no graph found with id " + graphId);
            }

            if (entity is GraphVariable)
                OnVariableChanged?.Invoke();
        }

        /// <inheritdoc/>
        public void DeleteEntity(ulong graphId, ulong entityId)
        {
            if (graphId == 0)
            {
                this.inspector.DeleteGlobalEntity(entityId);
            }
            else if (this.graphs.ContainsKey(graphId))
            {
                if (this.graphViews.ContainsKey(graphId))
                {
                    this.graphViews[graphId].element.DeleteEntity(entityId);
                }
                else
                {
                    // If the graph is not open, don't do anything, its data will be pull totally when it will be open.
                }
            }
            else
            {
                Debug.LogError("Impossible to set entity, no graph found with id " + graphId);
            }

            OnVariableChanged?.Invoke(); // Can be optimized.
        }

        /// <inheritdoc/>
        public void AddGraph(Graph graph)
        {
            Debug.Assert(graph != null);
            this.graphs.Add(graph.Id, graph);

            this.graphTreeView.AddGraph(graph);

            OnGraphChanged?.Invoke();
        }

        /// <inheritdoc/>
        public void DeleteGraph(ulong graphId)
        {
            //1. If open, delete graphElement et graph tab.

            DeleteGraphTab(graphId);

            //2. Delete graph entity
            if (this.graphs.ContainsKey(graphId))
            {
                this.graphs.Remove(graphId);
            }
            else
            {
                Debug.LogError("Impossible to remove graph, no graph found with id " + graphId);
            }

            this.graphTreeView.DeleteGraph(graphId);

            OnGraphChanged?.Invoke();
        }

        /// <inheritdoc/>
        public void SetGraphProperties(Graph graph)
        {
            // If graph opened, updates its tab
            if (this.graphViews.ContainsKey(graph.Id))
            {
                this.graphViews[graph.Id].tab.Q<Label>().text = graph.Name;
            }

            this.graphTreeView.SetGraph(graph);
        }

        /// <inheritdoc/>
        public void DisplayGraphFlow(ulong graphId, ulong anchorId)
        {
            if (this.CurrentGraphDisplayed?.Id == graphId)
            {
                this.graphViews[graphId].element.DisplayFlow(anchorId);
            }
        }

        /// <summary>
        /// Returns additional actions for graph entries contextual menu.
        /// </summary>
        /// <param name="graph"></param>
        /// <returns></returns>
        internal protected virtual List<ContextualMenuAction> GetGraphEntryContextualActions(Graph graph)
        {
            return new List<ContextualMenuAction>();
        }

        #endregion

        protected virtual void Awake() => Instance = this;

        protected virtual void Start()
        {
            LoadModules();

            Common.GraphEditor.SetView(this);

            CreateAndBindUI();
        }

        protected virtual void LoadModules()
        {
            GenericInputFactory.AddModule(new BaseGenericInputFactoryModule());
            GenericInputFactory.AddModule(new DropdownInputFactoryModule());

            GraphVariableElement.AddVariableType("String", typeof(string), "");
            GraphVariableElement.AddVariableType("Int", typeof(int), 0);
            GraphVariableElement.AddVariableType("Float", typeof(float), 0f);
            GraphVariableElement.AddVariableType("Bool", typeof(bool), false);
            GraphVariableElement.AddVariableType("Vector 2", typeof(Vector2), Vector2.zero);
            GraphVariableElement.AddVariableType("Vector 3", typeof(Vector3), Vector3.zero);
            GraphVariableElement.AddVariableType("Vector 4", typeof(Vector4), Vector4.zero);
            GraphVariableElement.AddVariableType("Quaternion", typeof(Quaternion), Quaternion.identity);
            GraphVariableElement.AddVariableType("Any", typeof(object), null);
        }

        #region Binding

        protected virtual void CreateAndBindUI()
        {
            VisualElement root = this.document.rootVisualElement;
            root.Add(new ContextualMenuElement());

            this.Window = this.template.Instantiate();
            this.Window.name = "graph-editor-template";

            this.dragAndDropCursor = new DragAndDropCursor(this.Window);

            BindRightInspector(this.Window);

            BindViewport(this.Window);

            BindContextualMenu();

            this.inspector = new GraphWindowInspector(this, this.Window.Q<VisualElement>("toolbox-container"));
        }

        private void BindRightInspector(VisualElement root)
        {
            this.graphTreeView = new(this, root);
        }

        private void BindViewport(VisualElement root)
        {
            this.viewport = this.Window.Q<VisualElement>("viewport");
            Debug.Assert(this.viewport != null);
            this.zoomer = new ContentZoomer();
            this.viewport.AddManipulator(this.zoomer);

            this.createFirstGraphContainer = root.Q<VisualElement>("create-first-graph-container");
            this.createFirstGraphContainer.Q<Button>("create-first-graph-btn").clickable.clicked += () =>
            {
                Graph graph = Common.GraphEditor.controller.CreateGraph();
                DisplayGraph(graph.Id);
            };

            this.viewportInstanceWarning = root.Q<VisualElement>("viewport-instance-warning");
            this.viewportInstanceWarning.style.display = DisplayStyle.None;

            VisualElement tabContainer = this.Window.Q<VisualElement>("tab-container");
            VisualElement endToolBarContainer = this.Window.Q<VisualElement>("end-toolbar-container");
            VisualElement viewportToolTab = this.Window.Q<VisualElement>("viewport-tool-tab");
            viewportToolTab.RegisterCallback<GeometryChangedEvent>(e =>
            {
                tabContainer.style.maxWidth = viewportToolTab.layout.width - endToolBarContainer.layout.width;
            });

            this.viewportTab = tabContainer.Q<ScrollView>("viewport-tab-items");
            Scroller horizontalScroller = this.viewportTab.Q<Scroller>("", ScrollView.hScrollerUssClassName);
            horizontalScroller.valueChanged += (v) =>
            {
                if (horizontalScroller.resolvedStyle.display != DisplayStyle.Flex)
                    return;

                if (v == 0)
                    this.viewportTab.style.paddingLeft = 20;
                else
                    this.viewportTab.style.paddingLeft = 27;
            };
            horizontalScroller.RegisterCallback<GeometryChangedEvent>(e =>
            {
                switch (horizontalScroller.resolvedStyle.display)
                {
                    case DisplayStyle.Flex:
                        this.viewportTab.style.paddingLeft = 20;
                        this.viewportTab.style.paddingRight = 27;
                        break;
                    case DisplayStyle.None:
                        this.viewportTab.style.paddingLeft = this.viewportTab.style.paddingRight = 0;
                        break;
                    default:
                        break;
                }
            });

            Button addNewGraphBtn = this.Window.Q<Button>("add-new-graph-btn");
            addNewGraphBtn.clickable.clicked += () =>
            {
                Graph graph = Common.GraphEditor.controller.CreateGraph();
                DisplayGraph(graph.Id);
            };
            addNewGraphBtn.AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
            { Tooltip = "Create a new graph." });

            Button centerGraphViewBtn = this.Window.Q<Button>("center-graph-view-btn");
            centerGraphViewBtn.clickable.clicked += () => CenterViewAsync();

            Button documentationBtn = this.Window.Q<Button>("documentation-btn");
            documentationBtn.clickable.clicked += OpenDocumentation;

            Button snapModeBtn = root.Q<Button>("snap-mode-btn");
            TooltipManipulator snapBtnTooltip = new((Common.GraphEditor.view as GraphWindow).Window) { Tooltip = "Enable snap mode" };
            snapModeBtn.AddManipulator(snapBtnTooltip);
            snapModeBtn.clickable.clicked += () =>
            {
                this.IsSnapModeEnabled = !this.IsSnapModeEnabled;

                if (this.IsSnapModeEnabled)
                {
                    snapBtnTooltip.Tooltip = "Disable snap mode";
                    snapModeBtn.RemoveFromClassList("snap-mode-btn-disabled");
                    snapModeBtn.AddToClassList("snap-mode-btn-enabled");
                }
                else
                {
                    snapBtnTooltip.Tooltip = "Enable snap mode";
                    snapModeBtn.AddToClassList("snap-mode-btn-disabled");
                    snapModeBtn.RemoveFromClassList("snap-mode-btn-enabled");
                }
            };
        }

        private void OpenDocumentation()
        {
#if !UNITY_EDITOR
            string documentationPath = System.IO.Path.Combine(Application.dataPath, "../Documentation/", "graph-editor-node-manual.html");

            if (System.IO.File.Exists(documentationPath))
                Application.OpenURL(documentationPath);
            else
                Debug.Log("Documentation file does not exist " + documentationPath);
#else
            Debug.Log("Documentation file only works in build.");
#endif
        }

        private void BindContextualMenu()
        {
            var contextualMenu = new ContextualMenuContainer();

            this.viewport.AddManipulator(new Manipulator.ContextualMenuManipulator(UpdateContextualMenu, () => this.CurrentGraphDisplayed is not null, true, "Create Node"));
        }

        /// <summary>
        /// Updates contextual menu content.
        /// </summary>
        private void UpdateContextualMenu(ContextualMenuContainer menu)
        {
            void createNodeAction(string type)
            {
                if (this.CurrentGraphDisplayed is not null)
                {
                    Common.GraphEditor.controller.CreateNodes(this.CurrentGraphDisplayed.Id, new List<string> { type },
                        new List<Vector2> { this.CurrentGraphDisplayed.WorldPositionToLocalFromCenter(ContextualMenuElement.Instance.OpeningPosition) });
                }
            }

            foreach ((string name, string type) in Common.GraphEditor.controller?.GetAllAvailableNodes())
            {
                if (name.Contains("/"))
                {
                    string[] categories = name.Split('/');

                    if (categories.Length == 1)
                    {
                        menu.AddAction(new ContextualMenuAction { label = name, action = () => createNodeAction(type) });
                    }
                    else
                    {
                        ContextualMenuContainer tmp = menu;

                        for (int i = 0; i < categories.Length - 1; i++)
                        {
                            if (tmp.Find(a => a is ContextualMenuContainer && a.label == categories[i]) is not ContextualMenuContainer existingContainer)
                            {
                                existingContainer = new ContextualMenuContainer { label = categories[i] };
                                tmp.AddAction(existingContainer);
                            }

                            tmp = existingContainer;
                        }

                        tmp.AddAction(new ContextualMenuAction { label = categories.Last(), action = () => createNodeAction(type) });
                    }
                }
                else
                {
                    menu.AddAction(new ContextualMenuAction { label = name, action = () => createNodeAction(type) });
                }
            }
        }

        #endregion

        #region Graph Display

        public void DisplayGraph(ulong graphId)
        {
            if (graphId == 0 || !this.graphs.ContainsKey(graphId))
                return;

            this.createFirstGraphContainer.style.display = DisplayStyle.None;

            OnGraphChanged?.Invoke();

            if (this.CurrentGraphDisplayed?.Id == graphId)
                return;

            ClearSelection();

            HideCurrentGraph();

            GraphElement view;
            VisualElement tab;

            if (this.graphViews.ContainsKey(graphId))
            {
                view = this.graphViews[graphId].element;
                tab = this.graphViews[graphId].tab;
            }
            else
            {
                this.graphs[graphId] = Common.GraphEditor.controller.GetGraph(graphId);

                view = new GraphElement(this.graphs[graphId], this.inspector);
                view.Set(50, 5, this.lineColor, this.caseColor);

                tab = CreateGoalTab(this.graphs[graphId]);

                this.graphViews.Add(graphId, (view, tab));
            }

            this.CurrentGraphDisplayed = view;

            this.zoomer.SetContainer(this.CurrentGraphDisplayed);

            this.viewport.Add(this.CurrentGraphDisplayed);

            this.viewportInstanceWarning.style.display = (this.graphs[graphId].IsInstance) ? DisplayStyle.Flex : DisplayStyle.None;

            tab.AddToClassList("graph-tab--selected");

            if (this.CurrentGraphDisplayed.transform.position == Vector3.zero) // if the graph has never be opened before
                CenterViewAsync();
        }

        private void HideCurrentGraph()
        {
            if (this.CurrentGraphDisplayed is null)
                return;

            this.CurrentGraphDisplayed?.RemoveFromHierarchy();

            if (this.graphViews.ContainsKey(this.CurrentGraphDisplayed.Id))
            {
                VisualElement tab = this.graphViews[this.CurrentGraphDisplayed.Id].tab;
                tab.RemoveFromClassList("graph-tab--selected");
            }

            this.CurrentGraphDisplayed = null;
        }

        /// <summary>
        /// Creates a tab to select a goal and displays it.
        /// </summary>
        /// <param name="goal"></param>
        private VisualElement CreateGoalTab(Graph graph)
        {
            var tab = new VisualElement { name = "graph-tab" };
            tab.AddToClassList("graph-tab");

            var tabRenameField = new TextField();
            tabRenameField.AddToClassList("grab-tab__rename-field");
            tabRenameField.style.display = DisplayStyle.None;
            tab.Add(tabRenameField);

            var tabLabel = new Label();
            tabLabel.AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
            { Tooltip = "Double click to rename." });
            tabLabel.AddToClassList("grab-tab__label");
            tabLabel.text = graph.Name;
            tab.Add(tabLabel);

            tabRenameField.RegisterCallback<FocusOutEvent>(e =>
            {
                tabRenameField.style.display = DisplayStyle.None;
                tabLabel.style.display = DisplayStyle.Flex;

                RenameGraph(graph, tabRenameField.value);
            });

            tab.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.button == (int)MouseButton.LeftMouse)
                {
                    if (e.clickCount == 1)
                        DisplayGraph(graph.Id);
                    else if (e.clickCount == 2)
                    {
                        tabRenameField.SetValueWithoutNotify(graph.Name);
                        tabRenameField.style.display = DisplayStyle.Flex;
                        tabRenameField.Focus();
                        tabLabel.style.display = DisplayStyle.None;
                    }
                }
            });

            var tabButton = new Button
            {
                text = "\u00D7"
            };
            tabButton.AddManipulator(new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window)
            { Tooltip = "Click to close graph tab" });
            tabButton.AddToClassList("grab-tab__button");
            tabButton.clickable.clicked += () => DeleteGraphTab(graph.Id);
            tab.Add(tabButton);

            this.viewportTab.Add(tab);

            return tab;
        }

        protected virtual void RenameGraph(Graph graph, string newName)
        {
            if (graph.Name == newName)
                return;

            Common.GraphEditor.controller.SetGraphProperties(new Graph(graph)
            {
                Name = newName
            });
        }

        /// <summary>
        /// Deletes a graph tab from tabs view.
        /// </summary>
        /// <param name="id"></param>
        private void DeleteGraphTab(ulong id)
        {
            bool graphDisplayed = false;

            if (this.CurrentGraphDisplayed?.Id == id)
            {
                graphDisplayed = true;
                HideCurrentGraph();
            }

            if (this.graphViews.ContainsKey(id))
            {
                (GraphElement view, VisualElement tab) = this.graphViews[id];

                view.RemoveFromHierarchy();
                tab.RemoveFromHierarchy();

                this.graphViews.Remove(id);
            }

            if (this.graphViews.Count > 0 && graphDisplayed)
                DisplayGraph(this.graphViews.Last().Key);
            else if (this.graphViews.Count == 0)
            {
                this.createFirstGraphContainer.style.display = DisplayStyle.Flex;
                this.viewportInstanceWarning.style.display = DisplayStyle.None;
            }
        }

        #endregion

        #region Window

        /// <summary>
        /// Centers view to center of current graph selected. Call <see cref="CenterViewCoroutine"/> if the graph was displayed at this frame.
        /// </summary>
        protected async void CenterViewAsync()
        {
            await Task.Yield();
            await Task.Yield();
            await Task.Yield();

            if (this.CurrentGraphDisplayed is not null)
            {
                this.CurrentGraphDisplayed.Add(new VisualElement());

                Vector3 sum = Vector3.zero;
                Vector2 widthBounds = Vector2.zero, heightBounds = Vector2.zero;
                int nb = 0;

                await Task.Run(() =>
                {
                    Vector3 pos;

                    foreach (GraphNodeElement node in this.currentGraphDisplayed.NodeElements)
                    {
                        pos = node.transform.position + new Vector3(50, 50);
                        sum += pos;

                        if (nb == 0)
                        {
                            widthBounds = Vector2.one * pos.x;
                            heightBounds = Vector2.one * pos.y;
                        }
                        else
                        {
                            widthBounds.x = Mathf.Min(widthBounds.x, pos.x);
                            widthBounds.y = Mathf.Max(widthBounds.y, pos.x + 100);
                            heightBounds.x = Mathf.Min(heightBounds.x, pos.y);
                            heightBounds.y = Mathf.Max(heightBounds.y, pos.y + 100);
                        }

                        nb++;
                    }
                });

                Vector3 centerOfMass = (nb != 0) ? (sum / nb) : new(this.CurrentGraphDisplayed.layout.width / 2f, this.CurrentGraphDisplayed.layout.height / 2f);
                float bounds = Mathf.Max(Mathf.Abs(widthBounds.y - widthBounds.x), Mathf.Abs(heightBounds.y - heightBounds.x));

                // 1. center
                Vector2 worldContainerCenter = this.CurrentGraphDisplayed.LocalToWorld(centerOfMass);
                Vector2 worldViewportCenter = this.viewport.LocalToWorld(new Vector2(this.viewport.layout.width / 2, this.viewport.layout.height / 2));
                Vector2 offset = worldViewportCenter - worldContainerCenter;

                this.CurrentGraphDisplayed.transform.position += (Vector3)offset;

                // 2. zoom to see everything
                float factor = (bounds != 0) ? Mathf.Min((this.viewport.layout.width - 30) / bounds, 1.2626f) : 1.2626f;
                this.zoomer.SetZoom(factor, centerOfMass);
            }
        }

        /// <summary>
        /// If a graph is currently displayed, refresh node drawing.
        /// </summary>
        protected void RefreshCurrentGraphDrawing()
        {
            if (this.CurrentGraphDisplayed is not null)
            {
                foreach (GraphNodeElement node in this.CurrentGraphDisplayed.NodeElements)
                {
                    node.DrawLinks();
                }

                OnGraphChanged?.Invoke();
            }
        }

        #endregion

        #region Selection

        /// <summary>
        /// Adds a node to the selection.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="unSelectAllOthers">If true unselects all previous selected nodes.</param>
        internal void AddNodeToSelection(GraphNodeElement node, bool unSelectAllOthers = true)
        {
            if (unSelectAllOthers)
            {
                foreach (GraphNodeElement n in this.SelectedNodes)
                    n.UnSelect();
            }

            this.selectedNodes.Add(node);
        }

        /// <summary>
        /// Removes a node from selected node list.
        /// </summary>
        /// <param name="node"></param>
        internal void RemoveNodeFromSelection(GraphNodeElement node)
        {
            if (this.selectedNodes.Contains(node))
            {
                this.selectedNodes.Remove(node);
            }
        }

        /// <summary>
        /// Unselects all nodes.
        /// </summary>
        internal protected void ClearSelection()
        {
            foreach (GraphNodeElement n in this.SelectedNodes)
                n.UnSelect();

            this.selectedNodes.Clear();
        }

        /// <summary>
        /// Select all nodes.
        /// </summary>
        public void SelectAll()
        {
            if (this.Window.panel.focusController.focusedElement is TextField)
                return;

            ClearSelection();

            foreach (GraphNodeElement node in this.currentGraphDisplayed.NodeElements)
                node.Select(false);
        }

        #endregion

        #endregion
    }
}

