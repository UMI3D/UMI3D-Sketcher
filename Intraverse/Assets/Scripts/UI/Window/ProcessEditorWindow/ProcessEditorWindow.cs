using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using dtm.process.variable;
using dtm.process.view.manipulator;
using dtm.process.view.nodes;
using dtm.xrstories;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.process.view
{
    public class ProcessEditorWindow : GraphEditorWindow
    {
        #region Fields

        #region UI

        public static new ProcessEditorWindow Instance;

        /// <summary>
        /// Cursor texture to add a drag and drop cursor.
        /// </summary>
        public Texture2D dragAndDropCursor;

        /// <summary>
        /// Entry to display a <see cref="ProcessScore"/>.
        /// </summary>
        public VisualTreeAsset scoreEntry;

        /// <summary>
        /// Entry to display a <see cref="ProcessTimer"/>.
        /// </summary>
        public VisualTreeAsset timerEntry;

        /// <summary>
        /// Labels to display helpers for users.
        /// </summary>
        private Label leftClickHelper, middleClickHelper, rightClickHelper, copyPasteHelper;

        private VisualElement additionalShortcutHelperContainer;
        private ListView addOperationListView;
        private VisualElement createFirstgraphContainer;
        private Label countRedo, countUndo;
        private Button undoBtn, redoBtn;

        /// <summary>
        /// Top Bar Visual Elements
        /// </summary>
        private Button closeEditorButton;

        /// <summary>
        /// Is a copy/paste currently occuring ?
        /// </summary>
        private bool isCopyingNode = false;

        #endregion

        private readonly List<AbstractProcessNodeView> nodesCreatedFromCopyPaste = new List<AbstractProcessNodeView>();

        #region Left inspector

        private VisualElement addOperationsContainer;
        private VisualElement addBasicNodesToolbox;
        private VisualElement addVariablesToolbox;

        /// <summary>
        /// Elements where all variables are displayed.
        /// </summary>
        public ScrollView variableContainer;
        private Button openCloseOperationSectionBtn;
        private bool isOperationSectionDisplayed = true;
        private Button openCloseBasicSectionBtn;
        private bool isBasicSectionDisplayed = true;
        private Button openCloseVariableSectionBtn;
        private bool isVariableSectionDisplayed = true;

        #endregion

        #region Node Inspector

        private VisualElement nodeInspector, nodeInspectorContainer;
        private Label nodeInspectorLabel;
        private VisualElement multiEditionWarning;

        #endregion

        #region Goal Inspector

        private VisualElement goalInspector;
        private TextField goalNameField;
        private CustomToggleField displayGuidesToggle;
        private TextField goalDurationField;
        private CustomFloatField goalRequiredScoreField;
        private CustomAssetInput goalThumbnailInput;
        private CustomDropdownMenu<ScoreType> goalScoreTypeDropdown;
        private Button deleteGoalBtn;

        #endregion

        private List<OperationData> operationsVisible = new List<OperationData>();
        public class OperationData { public string id; public string name; }

        private readonly Dictionary<ulong, AbstractProcessVariableView> processVariablesView = new Dictionary<ulong, AbstractProcessVariableView>();

        /// <summary>
        /// Are nodes constraint on grid when they are moved by users ?
        /// </summary>
        public bool IsSnapModeEnabled { get; private set; } = false;

        #region XRStories viewer

        /// <summary>
        /// Local server to preview xrStories.
        /// </summary>
        private XRStoriesServer xRStoriesServer;
        private VisualElement xrStoriesServerTool;
        private Button xrStoriesServerPlay;
        private Button xrStoriesServerStop;

        #endregion

        #endregion

        #region Methods

        #region Abstract Editor Window

        protected override void Awake()
        {
            base.Awake();
            Instance = this;

            xRStoriesServer = new XRStoriesServer();
        }

        /// <summary>
        /// Opens the window and sets the wdith of teh left and right inspectors at the same time.
        /// </summary>
        /// <param name="leftInspectorWitdh"></param>
        /// <param name="rightInspectorWidth"></param>
        public void OpenWindow(float leftInspectorWitdh, float rightInspectorWidth)
        {
            SketchAPI.UnSelectAll();

            VisualElement leftSideContainer = window.Q<VisualElement>("left-side-container");
            leftSideContainer.style.width = leftInspectorWitdh;

            VisualElement rightSideContainer = window.Q<VisualElement>("right-side-container");
            rightSideContainer.style.width = rightInspectorWidth;

            StartCoroutine(CenterViewCoroutine());

            OpenWindow();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void OpenWindow()
        {
            if (!IsWindowDisplayed)
            {
                base.OpenWindow();

                operationsVisible.Clear();

                foreach ((string, string) entry in SketchAPI.GetAllOperations().OrderBy(e => e.Item2))
                {
                    operationsVisible.Add(new OperationData { id = entry.Item1, name = entry.Item2 });
                }

                FilterOperations(window.Q<TextField>("search-operations-field").value);

                if (CurrentGraphDisplayed != null)
                    foreach (AbstractGraphNodeView n in CurrentGraphDisplayed.GetNodes())
                        n.Draw();

                UpdateUI();

                UpdateAvailableNodes(window);

                UpdateLayout();

                if (CurrentGraphDisplayed != null && CurrentGraphDisplayed.GetNodes().Count <= 2)
                    StartCoroutine(CenterViewCoroutine());
            }
        }

        #endregion

        #region UI Binding

        /// <summary>
        /// Binds all VisualElement with their actions.
        /// </summary>
        protected override void BindUI()
        {
            base.BindUI();

            viewportTab = window.Q<VisualElement>("viewport-tab-items");
            Debug.Assert(viewportTab != null);

            VisualElement root = window;

            BindResizeBorders();

            BindGoalInspector(root);

            BindNodeInspector(root);

            BindHelperBar(root);

            BindLeftInspector(root);

            BindViewportToolBox(root);

            BindTopToolBox();

            BindProcessInspector();

            BindXRStoriesViewer(root);

            StartCoroutine(CenterViewCoroutine());
        }

        /// <summary>
        /// UI Binding for nodes creation.
        /// </summary>
        /// <param name="root"></param>
        private void BindLeftInspector(VisualElement root)
        {
            BindNodeToolbox(root);

            addBasicNodesToolbox = root.Q<VisualElement>("add-basic-nodes-toolbox");

            openCloseOperationSectionBtn = root.Q<Button>("open-close-operation-section-btn");
            openCloseOperationSectionBtn.clickable.clicked += () => DisplayOperationSection(!isOperationSectionDisplayed);

            openCloseBasicSectionBtn = root.Q<Button>("open-close-basic-section-btn");
            openCloseBasicSectionBtn.clickable.clicked += () => DisplayBasicSection(!isBasicSectionDisplayed);

            openCloseVariableSectionBtn = root.Q<Button>("open-close-variable-section-btn");
            openCloseVariableSectionBtn.clickable.clicked += () => DisplayVariableSection(!isVariableSectionDisplayed);
        }

        /// <summary>
        /// Displays or hides the operation section.
        /// </summary>
        /// <param name="display"></param>
        private void DisplayOperationSection(bool display)
        {
            isOperationSectionDisplayed = display;
            addOperationsContainer.ClearClassList();

            if (display)
            {
                addOperationsContainer.AddToClassList("big-section-left-inspector-opened");
                addOperationsContainer.Q<ScrollView>().Display();
                addOperationsContainer.Q<VisualElement>("search-operations-container").Display();
                openCloseOperationSectionBtn.AddToClassList("process-foldout-btn-open");
                openCloseOperationSectionBtn.RemoveFromClassList("process-foldout-btn-close");
            }
            else
            {
                addOperationsContainer.Q<ScrollView>().Hide();
                addOperationsContainer.Q<VisualElement>("search-operations-container").Hide();
                openCloseOperationSectionBtn.RemoveFromClassList("process-foldout-btn-open");
                openCloseOperationSectionBtn.AddToClassList("process-foldout-btn-close");
            }

            ComputeLeftInspectorContainersSize();
        }

        /// <summary>
        /// Displays or hides the basic nodes section.
        /// </summary>
        /// <param name="display"></param>
        private void DisplayBasicSection(bool display)
        {
            isBasicSectionDisplayed = display;
            addBasicNodesToolbox.ClearClassList();

            if (display)
            {
                addBasicNodesToolbox.AddToClassList("big-section-left-inspector-opened");
                addBasicNodesToolbox.Q<ScrollView>().Display();
                openCloseBasicSectionBtn.AddToClassList("process-foldout-btn-open");
                openCloseBasicSectionBtn.RemoveFromClassList("process-foldout-btn-close");
            }
            else
            {
                addBasicNodesToolbox.Q<ScrollView>().Hide();
                openCloseBasicSectionBtn.RemoveFromClassList("process-foldout-btn-open");
                openCloseBasicSectionBtn.AddToClassList("process-foldout-btn-close");
            }

            ComputeLeftInspectorContainersSize();
        }

        /// <summary>
        /// Displays or hides the basic nodes section.
        /// </summary>
        /// <param name="display"></param>
        private void DisplayVariableSection(bool display)
        {
            isVariableSectionDisplayed = display;
            addVariablesToolbox.ClearClassList();

            if (display)
            {
                addVariablesToolbox.AddToClassList("little-section-left-inspector-opened");
                addVariablesToolbox.Q<ScrollView>().Display();
                openCloseVariableSectionBtn.AddToClassList("process-foldout-btn-open");
                openCloseVariableSectionBtn.RemoveFromClassList("process-foldout-btn-close");
            }
            else
            {
                addVariablesToolbox.Q<ScrollView>().Hide();
                openCloseVariableSectionBtn.RemoveFromClassList("process-foldout-btn-open");
                openCloseVariableSectionBtn.AddToClassList("process-foldout-btn-close");
            }

            ComputeLeftInspectorContainersSize();
        }

        /// <summary>
        /// Resizes the three sections of the left inspector : operation nodes, basic nodes and variables.
        /// </summary>
        private void ComputeLeftInspectorContainersSize()
        {
            if (SketchAPI.currentProjectType == DigitalTwinMaker.ProjectType.VR)
            {
                //Cannot use flex-grow property because of ScrollViews inside containers.

                float operationWeight = isOperationSectionDisplayed ? 2 : 0;
                float basicWeight = isBasicSectionDisplayed ? 2 : 0;
                float variableWeight = isVariableSectionDisplayed ? 1 : 0;
                float total = operationWeight + basicWeight + variableWeight;

                operationWeight /= total;
                basicWeight /= total;
                variableWeight /= total;

                if (operationWeight == 0)
                    addOperationsContainer.style.height = StyleKeyword.None;
                else
                    addOperationsContainer.style.height = new StyleLength(new Length(operationWeight * 100, LengthUnit.Percent));

                if (basicWeight == 0)
                    addBasicNodesToolbox.style.height = StyleKeyword.None;
                else
                    addBasicNodesToolbox.style.height = new StyleLength(new Length(basicWeight * 100, LengthUnit.Percent));

                if (variableWeight == 0)
                    addVariablesToolbox.style.height = StyleKeyword.None;
                else
                    addVariablesToolbox.style.height = new StyleLength(new Length(variableWeight * 100, LengthUnit.Percent));
            }
            else
            {
                addBasicNodesToolbox.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            }
        }

        /// <summary>
        /// Binds and creates all buttons which allow users to create node.
        /// </summary>
        /// <param name="root"></param>
        private void BindNodeToolbox(VisualElement root)
        {
            UpdateAvailableNodes(root);

            //Creates a list to display all operation nodes.
            addOperationListView = root.Q<ListView>("add-operation-list-view");
            operationsVisible = new List<OperationData>();

            addOperationListView.itemsSource = operationsVisible;
            addOperationListView.makeItem = MakeOperationToolBoxItem;
            addOperationListView.bindItem = BindOperationToolBoxItem;
            addOperationListView.Rebuild();

            TextField searchOperationsField = root.Q<TextField>("search-operations-field");
            searchOperationsField.RegisterValueChangedCallback(e =>
            {
                FilterOperations(e.newValue);
            });
        }

        /// <summary>
        /// Pulls all nodes which can be created.
        /// </summary>
        /// <param name="root"></param>
        private void UpdateAvailableNodes(VisualElement root)
        {
            VisualElement dragAndDropCursor = root.Q<VisualElement>("drag-drop-cursor");
            dragAndDropCursor.Hide();

            //Create a button for each node to create them
            VisualElement basicNodeContainer = root.Q<VisualElement>("basic-node-container");
            basicNodeContainer.Clear();

            foreach ((string label, string type) in SketchAPI.GetAllProcessNodeType())
            {
                var addNodeLabel = new Label { name = "add-node-" + Instance.GetType().ToString(), style = { height = 30, paddingBottom = 5 }, text = label };
                addNodeLabel.AddManipulator(new AddNodeManipulator(dragAndDropCursor, type));
                addNodeLabel.AddToClassList("default-button");
                addNodeLabel.AddToClassList("default-label-button");

                basicNodeContainer.Add(addNodeLabel);
            }
        }

        /// <summary>
        /// Filters all operations to only display ones which matches with <paramref name="research"/>.
        /// </summary>
        /// <param name="research"></param>
        private void FilterOperations(string research)
        {
            operationsVisible.Clear();
            if (string.IsNullOrEmpty(research))
            {
                foreach ((string, string) entry in SketchAPI.GetAllOperations().OrderBy(e => e.Item2))
                    operationsVisible.Add(new OperationData { id = entry.Item1, name = entry.Item2 });
            }
            else
            {
                foreach ((string operationId, string operationName) in SketchAPI.GetAllOperations().OrderBy(e => e.Item2))
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(operationName, research, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        operationsVisible.Add(new OperationData { id = operationId, name = operationName });
                    }
                }
            }
            addOperationListView.Rebuild();
        }

        /// <summary>
        /// Makes elements for the operation list view.
        /// </summary>
        /// <returns></returns>
        private VisualElement MakeOperationToolBoxItem()
        {
            var container = new VisualElement();
            container.style.paddingRight = 5;
            container.style.paddingLeft = 5;

            var addNodeLabel = new Label { name = "add-node-" + Instance.GetType().ToString(), style = { height = 30, paddingBottom = 5 } };
            addNodeLabel.AddManipulator(new AddOperationNodeManipulator(window.Q<VisualElement>("drag-drop-cursor")));
            addNodeLabel.AddToClassList("default-button");
            addNodeLabel.AddToClassList("default-label-button");
            container.Add(addNodeLabel);

            return container;
        }

        /// <summary>
        /// Binds elements for the operation list view.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="i"></param>
        private void BindOperationToolBoxItem(VisualElement element, int i)
        {
            Label label = element.Q<Label>();
            if (i >= 0 && i < operationsVisible.Count && label != null)
            {
                label.userData = operationsVisible[i];
                string operationName = (label.userData as OperationData).name;
                label.text = string.IsNullOrEmpty(operationName) ? "New operation" : operationName;
            }
        }

        /// <summary>
        /// Binds the inspector to edit goal.
        /// </summary>
        /// <param name="root"></param>
        private void BindGoalInspector(VisualElement root)
        {
            goalInspector = root.Q<VisualElement>("goal-inspector");
            goalInspector.Hide();
            Debug.Assert(goalInspector != null);

            goalNameField = goalInspector.Q<TextField>("game-name-field");
            goalNameField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.SetGoalProcessName(CurrentGraphDisplayed.Id, goalNameField.value);
                }
            });

            displayGuidesToggle = new CustomToggleField(goalInspector.Q<Toggle>("display-guides-toggle"));
            displayGuidesToggle.OnValueChanged += (val) =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.SetGoalDisplayGuides(CurrentGraphDisplayed.Id, val);
                }
            };


            goalDurationField = goalInspector.Q<TextField>("goal-duration-field");
            goalDurationField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.SetGoalProcessDuration(CurrentGraphDisplayed.Id, goalDurationField.value);
                }
            });

            goalNameField.RegisterValueChangedCallback(e =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    (CurrentGraphDisplayed as GoalGraphView).Name = e.newValue;
                    graphTabs[CurrentGraphDisplayed].text = e.newValue;
                }
            });

            deleteGoalBtn = goalInspector.Q<Button>("delete-goal-btn");
            deleteGoalBtn.clickable.clicked += () =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.DeleteGoalProcess(CurrentGraphDisplayed.Id);
                }
            };

            goalThumbnailInput = root.Q<VisualElement>("goal-thumbnail-input").Q<CustomAssetInput>();
            goalThumbnailInput.SetUp("Thumbnail", CheckIfThumbnailAllowed);
            goalThumbnailInput.Q<Label>("assetInputLabel").style.unityTextAlign = TextAnchor.MiddleLeft;
            goalThumbnailInput.OnValueChanged += resource =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.SetGoalThumbnail(CurrentGraphDisplayed.Id, (resource as ResourceItem)?.Id ?? string.Empty);
                }
            };

            goalRequiredScoreField = new CustomFloatField(root.Q<TextField>("goal-required-score-input"));
            goalRequiredScoreField.OnFocusOut += () =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.SetGoalRequiredScore(CurrentGraphDisplayed.Id, goalRequiredScoreField.GetValue());
                }
            };

            goalScoreTypeDropdown = new CustomDropdownMenu<ScoreType>("Score Type ", root.Q<VisualElement>("story-score-type-dropdown"));
            goalScoreTypeDropdown.OnValueChanged += type =>
            {
                if (CurrentGraphDisplayed != null)
                {
                    SketchAPI.SetGoalScoreType(CurrentGraphDisplayed.Id, type);
                }
            };
        }

        private bool CheckIfThumbnailAllowed(IDragForAssetInput item)
        {
            var resource = item as ResourceItem;
            if (resource == null)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();

            if (fileExtension.Last() == '/') fileExtension = fileExtension.Substring(0, fileExtension.Length - 1);
            string[] allowedExtensions = new string[] { "jpg", "jpeg", "png", "tiff" };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension.ToLower());
        }

        /// <summary>
        /// Binds the UI which displays helpers for users.
        /// </summary>
        /// <param name="root"></param>
        private void BindHelperBar(VisualElement root)
        {
            leftClickHelper = root.Q<Label>("left-click-helper");
            Debug.Assert(leftClickHelper != null);
            middleClickHelper = root.Q<Label>("middle-click-helper");
            Debug.Assert(middleClickHelper != null);
            rightClickHelper = root.Q<Label>("right-click-helper");
            Debug.Assert(rightClickHelper != null);
            copyPasteHelper = root.Q<Label>("copy-paste-helper");
            Debug.Assert(copyPasteHelper != null);

            additionalShortcutHelperContainer = root.Q<VisualElement>("additional-shortcut-helper-container");
            Debug.Assert(additionalShortcutHelperContainer != null);
        }

        /// <summary>
        /// Binds the inspector which enables users to edit node.
        /// </summary>
        /// <param name="root"></param>
        private void BindNodeInspector(VisualElement root)
        {
            nodeInspector = root.Q<VisualElement>("node-inspector");
            Debug.Assert(nodeInspector != null);
            nodeInspector.Hide();

            nodeInspectorContainer = root.Q<VisualElement>("node-inspector-container");
            Debug.Assert(nodeInspectorContainer != null);

            nodeInspectorLabel = root.Q<Label>("node-inspector-label");
            Debug.Assert(nodeInspectorLabel != null);

            multiEditionWarning = root.Q<VisualElement>("multi-edition-warning");
            Debug.Assert(multiEditionWarning != null);
            multiEditionWarning.Hide();
        }

        /// <summary>
        /// Binds all buttons of the viewport toolbox
        /// </summary>
        /// <param name="root"></param>
        private void BindViewportToolBox(VisualElement root)
        {
            Button addNewGraphBtn = root.Q<Button>("add-new-graph-btn");
            addNewGraphBtn.clickable.clicked += () =>
            {
                SketchAPI.CreateNewGoalProcess();
            };

            Button centerView = root.Q<Button>("center-graph-view-btn");
            centerView.clickable.clicked += CenterView;

            Button snapModebtn = root.Q<Button>("snap-mode-btn");
            snapModebtn.clickable.clicked += () =>
            {
                IsSnapModeEnabled = !IsSnapModeEnabled;
                if (IsSnapModeEnabled)
                {
                    snapModebtn.RemoveFromClassList("snap-mode-btn-disabled");
                    snapModebtn.AddToClassList("snap-mode-btn-enabled");
                }
                else
                {
                    snapModebtn.AddToClassList("snap-mode-btn-disabled");
                    snapModebtn.RemoveFromClassList("snap-mode-btn-enabled");
                }
            };

            SetHelperForEditingMode();

            Button addScoreBtn = root.Q<Button>("add-score-btn");
            addScoreBtn.clickable.clicked += () => SketchAPI.CreateNewProcessVariable(typeof(ProcessScore).ToString());

            Button addTimerBtn = root.Q<Button>("add-timer-btn");
            addTimerBtn.clickable.clicked += () => SketchAPI.CreateNewProcessVariable(typeof(ProcessTimer).ToString());

            variableContainer = root.Q<ScrollView>("variable-container");
            variableContainer.Clear();
        }

        private void BindResizeBorders()
        {
            VisualElement leftResizeBorder = window.Q<VisualElement>("left-side-resize-border");
            VisualElement leftSideContainer = window.Q<VisualElement>("left-side-container");
            leftResizeBorder.AddManipulator(new ResizableManipulator(leftSideContainer, ResizeDirection.Horizontal));

            VisualElement rightResizeBorder = window.Q<VisualElement>("right-side-resize-border");
            VisualElement rightSideContainer = window.Q<VisualElement>("right-side-container");
            rightResizeBorder.AddManipulator(new ResizableManipulator(rightSideContainer, ResizeDirection.Horizontal, true));

            VisualElement reziseBorderOperations = window.Q<VisualElement>("resize-border-operations");
            addOperationsContainer = window.Q<VisualElement>("add-operations-container");
            reziseBorderOperations.AddManipulator(new ResizableManipulator(addOperationsContainer, ResizeDirection.Vertical, true));

            VisualElement reziseBorderScore = window.Q<VisualElement>("resize-border-score");
            addVariablesToolbox = window.Q<VisualElement>("add-variables-toolbox");
            reziseBorderScore.AddManipulator(new ResizableManipulator(addVariablesToolbox, ResizeDirection.Vertical));
        }

        private void BindTopToolBox()
        {
            closeEditorButton = window.Q<Button>("close-process-editor-btn");
            closeEditorButton.clickable.clicked += () => CloseWindow();
            undoBtn = window.Q<Button>("process-undo-btn");
            undoBtn.clickable.clicked += () => SketchAPI.Undo();
            countUndo = undoBtn.Q<Label>("count-undo");
            Debug.Assert(countUndo != null);

            redoBtn = window.Q<Button>("process-redo-btn");
            redoBtn.clickable.clicked += () => SketchAPI.Redo();
            countRedo = redoBtn.Q<Label>("count-redo");
            Debug.Assert(countRedo != null);

            createFirstgraphContainer = window.Q<VisualElement>("create-first-graph-container");
            createFirstgraphContainer.Q<Button>("create-first-graph-btn").clickable.clicked += () => SketchAPI.CreateNewGoalProcess();
        }

        /// <summary>
        /// Binds UI to edit process editor properties.
        /// </summary>
        private void BindProcessInspector()
        {
            /*SketchAPI.EditProcessProperties(new ProcessProperties
            {
                displayOperationGuides = b
            });*/
        }

        private void BindXRStoriesViewer(VisualElement root)
        {
            xrStoriesServerTool = root.Q<VisualElement>("xr-stories-server-tools");
            xrStoriesServerPlay = root.Q<Button>("xr-stories-server-play");
            xrStoriesServerPlay.clickable.clicked += StartXRStoriesServer;

            xrStoriesServerStop = root.Q<Button>("xr-stories-server-stop");

            xrStoriesServerStop.clickable.clicked += StopXRStoriesServer;

            Button exportScormPackageBtn = root.Q<Button>("export-scorm-package-btn");
            exportScormPackageBtn.clickable.clicked += () => UIManager.Instance.exportSCORMPackagePopUp.OpenPopUp();
        }

        #endregion

        #region Events

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void RegisterEvents()
        {
            SketchAPI.OnReset += Reset;
            SketchAPI.OnUndoRedoChanged += UpdateUndoRedoUI;
            SketchAPI.onUMI3DLaunched.AddListener(SetHelperForPlayingMode);
            SketchAPI.onUMI3DStopped.AddListener(SetHelperForEditingMode);

            SketchAPI.OnProcessPropertiesModified += OnProcessPropertiesModified;

            SketchAPI.OnGoalProcessCreated += OnGoalCreated;
            SketchAPI.OnGoalProcessDeleted += OnGoalDeleted;
            SketchAPI.OnGoalNameModified += OnGoalNameModified;
            SketchAPI.OnGoalDisplayGuidesModified += OnGoalDisplayGuidesModified;
            SketchAPI.OnGoalProcessThumbnailModified += OnGoalThumbnailModified;
            SketchAPI.OnGoalProcessScoreTypeModified += OnGoalScoreTypeModified;
            SketchAPI.OnGoalProcessDurationModified += OnGoalDurationModified;
            SketchAPI.OnGoalProcessRequiredScoreModified += OnGoalRequiredScoreModified;

            SketchAPI.OnProcessNodeCreated += OnNodeCreated;
            SketchAPI.OnProcessNodeDeleted += OnNodeDeleted;
            SketchAPI.OnProcessNodeModified += OnNodeModified;
            SketchAPI.OnProcessNodeMoved += OnNodeMoved;
            SketchAPI.OnProcessNotificationReceived += OnNotificationReceived;

            SketchAPI.OnProcessNodeCopyStart += OnNodesCopyStart;
            SketchAPI.OnProcessNodeCopyFinish += OnNodesCopyFinish;

            SketchAPI.OnProcessConnectionCreated += OnConnectionCreated;
            SketchAPI.OnProcessConnectionModified += OnConnectionModified;
            SketchAPI.OnProcessConnectionDeleted += OnConnectionDeleted;

            SketchAPI.OnProcessVariableCreated += OnProcessVariableCreated;
            SketchAPI.OnProcessVariableDeleted += OnProcessVariableDeleted;
            SketchAPI.OnProcessVariableModified += OnProcessVariableModified;

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void UnRegisterEvents()
        {
            SketchAPI.OnReset -= Reset;

            SketchAPI.onUMI3DLaunched.RemoveListener(SetHelperForPlayingMode);
            SketchAPI.onUMI3DStopped.RemoveListener(SetHelperForEditingMode);

            SketchAPI.OnUndoRedoChanged -= UpdateUndoRedoUI;

            SketchAPI.OnGoalProcessCreated -= OnGoalCreated;
            SketchAPI.OnGoalProcessDeleted -= OnGoalDeleted;
            SketchAPI.OnGoalProcessThumbnailModified -= OnGoalThumbnailModified;
            SketchAPI.OnGoalProcessScoreTypeModified -= OnGoalScoreTypeModified;
            SketchAPI.OnGoalProcessDurationModified -= OnGoalDurationModified;
            SketchAPI.OnGoalProcessRequiredScoreModified -= OnGoalRequiredScoreModified;

            SketchAPI.OnProcessNodeCreated -= OnNodeCreated;
            SketchAPI.OnProcessNodeDeleted -= OnNodeDeleted;
            SketchAPI.OnProcessNodeModified -= OnNodeModified;
            SketchAPI.OnProcessNodeMoved -= OnNodeMoved;
            SketchAPI.OnProcessNotificationReceived -= OnNotificationReceived;

            SketchAPI.OnProcessNodeCopyStart -= OnNodesCopyStart;
            SketchAPI.OnProcessNodeCopyFinish -= OnNodesCopyFinish;

            SketchAPI.OnProcessConnectionCreated -= OnConnectionCreated;
            SketchAPI.OnProcessConnectionModified -= OnConnectionModified;
            SketchAPI.OnProcessConnectionDeleted -= OnConnectionDeleted;

            SketchAPI.OnProcessVariableCreated -= OnProcessVariableCreated;
            SketchAPI.OnProcessVariableDeleted -= OnProcessVariableDeleted;
            SketchAPI.OnProcessVariableModified -= OnProcessVariableModified;
        }

        /// <summary>
        /// Resets UI, data, etc when the full project is closed.
        /// </summary>
        private void Reset()
        {
            isCopyingNode = false;
            nodesCreatedFromCopyPaste.Clear();
            CloseWindow();
            nodesCopied.Clear();
            selectedNodes.Clear();

            additionalShortcutHelperContainer.Clear();
            copyPasteHelper.Hide();

            DisplayOperationSection(true);
            DisplayBasicSection(true);
            DisplayVariableSection(true);

            StopXRStoriesServer();
        }

        private void OnProcessPropertiesModified(ProcessProperties properties)
        {
        }

        #region Goal

        private void OnGoalCreated(GoalGraphInformation information)
        {
            var goalGraph = new GoalGraphView(information, this);
            graphs.Add(goalGraph.Id, goalGraph);
            CreateGoalTab(goalGraph);
            DisplayGoalGraph(goalGraph);
        }

        private void OnGoalDeleted(ulong id)
        {
            var goalGraph = GetGraph(id) as GoalGraphView;
            if (goalGraph != null)
            {
                goalGraph.Hide();
                graphTabs[goalGraph].RemoveFromHierarchy();
                graphTabs.Remove(goalGraph);
                graphs.Remove(id);

                if (CurrentGraphDisplayed == goalGraph)
                {
                    CurrentGraphDisplayed = null;

                    if (graphs.Count > 0)
                    {
                        DisplayGoalGraph(graphs.Last().Value as GoalGraphView);
                    }
                    else
                    {
                        createFirstgraphContainer.Display();
                        goalInspector.Hide();
                    }
                }
                else
                {
                    graphs.Remove(id);
                }

                OpenWindow();
            }
            else
            {
                Debug.LogError("No goal process found with this id " + id);
            }
        }

        private void OnGoalNameModified(GoalGraphInformation information)
        {
            var goalGraph = GetGraph(Convert.ToUInt64(information.id)) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);

                goalGraph.Name = information.graphName;
                if (CurrentGraphDisplayed == goalGraph)
                {
                    goalNameField.value = goalGraph.Name;
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + information.id);
            }
        }

        private void OnGoalDisplayGuidesModified(GoalGraphInformation information)
        {
            var goalGraph = GetGraph(Convert.ToUInt64(information.id)) as GoalGraphView;
            if (goalGraph != null)
            {
                goalGraph.DisplayGuides = information.displayOperationGuides;

                DisplayGoalGraph(goalGraph);

                if (CurrentGraphDisplayed == goalGraph)
                {
                    displayGuidesToggle.SetValue(goalGraph.DisplayGuides);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + information.id);
            }
        }

        private void OnGoalDurationModified(ulong goalId, string duration)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);

                goalGraph.Duration = duration;
                if (CurrentGraphDisplayed == goalGraph)
                {
                    goalDurationField.value = goalGraph.Duration;
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnGoalRequiredScoreModified(ulong goalId, float requiredScore)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);

                goalGraph.RequiredScore = requiredScore;
                if (CurrentGraphDisplayed == goalGraph)
                {
                    goalRequiredScoreField.SetValue(goalGraph.RequiredScore);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnGoalThumbnailModified(ulong goalId, ResourceInformation thumbnail)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);

                if (CurrentGraphDisplayed == goalGraph)
                {
                    var resourceThumbnail = AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
                    {
                        if (asset is ResourceItem item)
                            if (item.Id == thumbnail.id)
                                return true;
                            else
                                return false;
                        else
                            return false;
                    }) as ResourceItem;

                    goalGraph.Thumbnail = resourceThumbnail;

                    goalThumbnailInput.SetValueWithoutNotify(resourceThumbnail);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnGoalScoreTypeModified(ulong goalId, ScoreType scoreType)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);

                goalGraph.ScoreType = scoreType;
                if (CurrentGraphDisplayed == goalGraph)
                {
                    goalScoreTypeDropdown.SetValue(goalGraph.ScoreType, false);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        #endregion

        #region Node

        private void OnNodeCreated(ulong goalId, ProcessNodeInformation information)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);
                try
                {
                    string nodeTypeStr = "dtm.process.view.nodes." + information.nodeType.Split('.').Last() + "View";
                    var nodeType = Type.GetType(nodeTypeStr);
                    var nodeView = (AbstractProcessNodeView)Activator.CreateInstance(nodeType, goalGraph, information);
                    goalGraph.AddNode(nodeView);

                    if (isCopyingNode)
                        nodesCreatedFromCopyPaste.Add(nodeView);
                }
                catch (Exception e)
                {
                    Debug.LogError("Impossible to create a node for view window");
                    Debug.LogException(e);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnNodeDeleted(ulong goalId, ProcessNodeInformation information)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);
                var node = goalGraph.GetNode(Convert.ToUInt64(information.id)) as AbstractProcessNodeView;

                if (node != null)
                {
                    node.Delete();
                }
                else
                {
                    Debug.LogError("No node process found with this id " + information.id);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnNodeModified(ulong goalId, ProcessNodeInformation information)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                var node = goalGraph.GetNode(Convert.ToUInt64(information.id)) as AbstractProcessNodeView;

                if (node != null)
                {
                    node.SetParametersFromInformation(information);

                    if (selectedNodes.Contains(node))
                        DrawInspector();

                    if (node is SendEventNodeView sender)
                    {
                        goalGraph.GetNodes().ForEach(n => {
                            if (n is EventReceivedNodeView receiver && receiver.eventId == sender.eventId)
                                receiver.UpdateEventNameDropdown();
                        });
                    }
                }
                else
                {
                    Debug.LogError("No node process found with this id " + information.id);
                }

                DisplayGoalGraph(goalGraph);
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnNodeMoved(ulong goalId, List<(ulong, Vector2)> positions)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);
                foreach ((ulong nodeId, Vector2 position) in positions)
                {
                    goalGraph.GetNode(nodeId)?.SetPosition(position);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnNotificationReceived(ulong goalId, ulong nodeId, ProcessNodeNotification notification)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                var node = goalGraph.GetNode(nodeId) as AbstractProcessNodeView;

                if (node != null)
                {
                    node.ReceiveNotification(notification);
                }
                else
                {
                    Debug.LogError("No node process found with this id " + nodeId);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        #endregion

        #region NodeConnection

        private void OnConnectionCreated(ulong goalId, ulong connectionId, NodeConnectionInformation information)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                DisplayGoalGraph(goalGraph);

                var startNode = goalGraph.GetNode(Convert.ToUInt64(information.startNodeId)) as AbstractProcessNodeView;
                NodePortView startPort = startNode?.GetPort(Convert.ToUInt64(information.startPortId));
                var endNode = goalGraph.GetNode(Convert.ToUInt64(information.endNodeId)) as AbstractProcessNodeView;
                NodePortView endPort = endNode?.GetPort(Convert.ToUInt64(information.endPortId));

                if (startPort != null && endPort != null)
                {
                    startNode.ConnectTo(connectionId, startPort, endPort);
                    startNode.Draw();
                }
                else
                {
                    Debug.LogError("No node port found with these ids " + information.startPortId + " and " + information.endPortId);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        private void OnConnectionModified(ulong goalId, ulong connectionId, NodeConnectionInformation information)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;

            if (goalGraph == null)
            {
                Debug.LogError("Impossible to edit NodeConnectionView because no graphView found with this id : " + goalId);
                return;
            }

            NodeConnectionView nodeConnectionView = goalGraph.GetNodeConnection(connectionId);
            if (nodeConnectionView == null)
            {
                Debug.LogError("Impossible to edit NodeConnectionView because no connection found with this id : " + connectionId);
                return;
            }

            nodeConnectionView.SetParameters(information);
        }

        private void OnConnectionDeleted(ulong goalId, ulong connectionId, NodeConnectionInformation information)
        {
            var goalGraph = GetGraph(goalId) as GoalGraphView;
            if (goalGraph != null)
            {
                NodeConnectionView connection = goalGraph.GetNodeConnection(connectionId);

                if (connection != null)
                {
                    connection.Delete();
                }
                else
                {
                    Debug.LogError("No node conneciton found with this id " + connectionId);
                }
            }
            else
            {
                Debug.LogError("No goal process found with this id " + goalId);
            }
        }

        #endregion

        #region Process Variables

        private void OnProcessVariableCreated(ProcessVariableInformation information)
        {
            AbstractProcessVariableView view = null;

            if (information is ProcessScoreInformation scoreInformation)
            {
                view = new ProcessScoreView(scoreInformation, scoreEntry);
            }
            else if (information is ProcessTimerInformation processTimer)
            {
                view = new ProcessTimerView(processTimer, timerEntry);
            }

            if (view != null)
            {
                processVariablesView.Add(view.Id, view);
                variableContainer.Add(view.element);
            }
        }

        private void OnProcessVariableDeleted(ProcessVariableInformation information)
        {
            ulong id = Convert.ToUInt64(information.id);

            if (processVariablesView.ContainsKey(id))
            {
                processVariablesView[id].element.RemoveFromHierarchy();
                processVariablesView.Remove(id);
            }
        }

        private void OnProcessVariableModified(ProcessVariableInformation information)
        {
            if (information is ProcessScoreInformation scoreInformation)
            {
                ulong id = Convert.ToUInt64(information.id);
                if (processVariablesView.ContainsKey(id))
                {
                    processVariablesView[id].SetParameterFromInformation(scoreInformation);
                }
                else
                {
                    Debug.LogError("Impossible to delete process score");
                }
            }
        }

        #endregion

        private void UpdateUI()
        {
            foreach (GoalGraphView goal in graphs.Values)
                foreach (AbstractProcessNodeView node in goal.GetNodes())
                    if (node is EventReceivedNodeView receivedNode)
                        receivedNode.UpdateEventNameDropdown();
        }

        /// <summary>
        /// Displays a different layout according to the projet type.
        /// </summary>
        private void UpdateLayout()
        {
            if (SketchAPI.currentProjectType == DigitalTwinMaker.ProjectType.VR)
            {
                addOperationsContainer.Display();
                addVariablesToolbox.Display();
                addBasicNodesToolbox.style.height = new StyleLength(new Length(40, LengthUnit.Percent));
                window.Q<VisualElement>("goal-inspector-header").Q<Label>().text = "Goal inspector";
                window.Q<VisualElement>("process-inspector").Display();
                window.Q<VisualElement>("story-inspector").Hide();
                displayGuidesToggle.Show();
                xrStoriesServerTool.Hide();
            }
            else
            {
                addOperationsContainer.Hide();
                addVariablesToolbox.Hide();
                window.Q<VisualElement>("goal-inspector-header").Q<Label>().text = "Story inspector";
                window.Q<VisualElement>("process-inspector").Hide();
                window.Q<VisualElement>("story-inspector").Display();
                displayGuidesToggle.Hide();
                xrStoriesServerTool.Display();
                addBasicNodesToolbox.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            }
        }

        /// <summary>
        /// Displays or hides undo/redo buttons if theses actions are available or not.
        /// </summary>
        /// <param name="canUndoRedo"></param>
        /// <param name="undoCount"></param>
        /// <param name="redoCount"></param>
        private void UpdateUndoRedoUI(bool canUndoRedo, int undoCount, int redoCount)
        {
            undoBtn.ClearClassList();
            redoBtn.ClearClassList();

            countUndo.text = undoCount.ToString();
            countRedo.text = redoCount.ToString();

            if (canUndoRedo && undoCount > 0)
                undoBtn.AddToClassList("enable-undo");
            else
            {
                undoBtn.AddToClassList("disable-undo");
                countUndo.text = string.Empty;
            }

            if (canUndoRedo && redoCount > 0)
                redoBtn.AddToClassList("enable-redo");
            else
            {
                redoBtn.AddToClassList("disable-redo");
                countRedo.text = string.Empty;
            }
        }

        #region Copy/Paste

        private void OnNodesCopyStart()
        {
            nodesCreatedFromCopyPaste.Clear();
            isCopyingNode = true;
        }

        /// <summary>
        /// Selects all nodes added by a copy/paste.
        /// </summary>
        private void OnNodesCopyFinish()
        {
            isCopyingNode = false;

            UnselectAll();

            foreach (AbstractProcessNodeView n in nodesCreatedFromCopyPaste)
                n.Select(false);
        }

        #endregion

        #endregion

        #region Goal display

        /// <summary>
        /// Creates to select a goal and displays it.
        /// </summary>
        /// <param name="goal"></param>
        private void CreateGoalTab(GoalGraphView goal)
        {
            var tab = new Button();
            tab.AddToClassList("graph-tab-unselected");
            tab.text = (goal as GoalGraphView).Name;
            tab.clickable.clicked += () =>
            {
                DisplayGoalGraph(goal);
            };

            viewportTab.Add(tab);
            graphTabs.Add(goal, tab);
        }

        /// <summary>
        /// Displays the graph.
        /// </summary>
        /// <param name="goal"></param>
        private void DisplayGoalGraph(GoalGraphView goal)
        {
            if (goal == CurrentGraphDisplayed)
                return;

            if (!SketchAPI.IsSaveDiffLoading && !SketchAPI.IsSaveLoading)
                OpenWindow();

            createFirstgraphContainer.Hide();

            UnselectAll();

            if (CurrentGraphDisplayed != null)
            {
                CurrentGraphDisplayed.Hide();
                graphTabs[CurrentGraphDisplayed].RemoveFromClassList("graph-tab-selected");
                graphTabs[CurrentGraphDisplayed].AddToClassList("graph-tab-unselected");
                CurrentGraphDisplayed = null;
            }

            CurrentGraphDisplayed = goal;
            zoomer.SetContainer(goal.Container);
            graphTabs[CurrentGraphDisplayed].RemoveFromClassList("graph-tab-unselected");
            graphTabs[CurrentGraphDisplayed].AddToClassList("graph-tab-selected");

            viewport.Add(CurrentGraphDisplayed.Container);
            StartCoroutine(CenterViewCoroutine());
            goal.RefreshView();

            goalNameField.value = goal.Name;
            displayGuidesToggle.SetValue(goal.DisplayGuides);
            goalDurationField.value = goal.Duration;
            goalScoreTypeDropdown.SetValue(goal.ScoreType, false);

            goalThumbnailInput.SetValueWithoutNotify(goal.Thumbnail);
            goalRequiredScoreField.SetValue(goal.RequiredScore);
            goalInspector.Display();

            UpdateUI();
        }

        #endregion

        #region Helper bar

        private void SetHelperForPlayingMode()
        {
            leftClickHelper.Display();
            leftClickHelper.text = "Left click : perform operation";

            middleClickHelper.Display();
            middleClickHelper.text = "Middle click : move graph view";

            rightClickHelper.Hide();
        }

        private void SetHelperForEditingMode()
        {
            leftClickHelper.Display();
            leftClickHelper.text = "Left click : move node";

            middleClickHelper.Display();
            middleClickHelper.text = "Middle click : move graph view";

            rightClickHelper.Display();
            rightClickHelper.text = "Right click : delete node";
        }

        /// <summary>
        /// Adds an helper label to the shortcut helper bar.
        /// </summary>
        /// <param name="label"></param>
        public void DisplayShortcutHelper(Label label)
        {
            additionalShortcutHelperContainer.Add(label);
        }

        #endregion

        #region Selection and inspector

        /// <summary>
        /// Unselects all current <see cref="AbstractProcessNodeView"/> selected.
        /// </summary>
        public void UnselectAll()
        {
            foreach (AbstractGraphNodeView node in selectedNodes.ToList())
                node.Unselect();

            DrawInspector();
        }

        /// <summary>
        /// Adds an element to the selection and deisplay its inspector if it is an <see cref="IEditableInInspector"/>.
        /// </summary>
        /// <param name="node"></param>
        public void AddToSelection(AbstractProcessNodeView node)
        {
            if (selectedNodes.Contains(node))
                return;

            selectedNodes.Add(node);
            copyPasteHelper.Display();

            DrawInspector();
        }

        /// <summary>
        /// Removes <paramref name="node"/> from selection if it was selected.
        /// </summary>
        /// <param name="node"></param>
        public void RemoveFromSelection(AbstractProcessNodeView node)
        {
            if (selectedNodes.Contains(node))
                selectedNodes.Remove(node);

            if (selectedNodes.Count == 0)
                copyPasteHelper.Hide();

            DrawInspector();
        }

        /// <summary>
        /// Draws node inspector if one node is selected.
        /// </summary>
        private void DrawInspector()
        {
            nodeInspector.Display();

            nodeInspectorContainer.Clear();
            nodeInspectorLabel.text = string.Empty;
            multiEditionWarning.Hide();

            if (selectedNodes.Count == 1)
            {
                if (selectedNodes[0] is IEditableInInspector editableNode)
                {
                    TemplateContainer inspector = editableNode.InspectorTreeAsset.CloneTree();
                    editableNode.BindInspectorElementToData(inspector);
                    nodeInspectorContainer.Add(inspector);
                }
                if (selectedNodes[0] is OperationNodeView op)
                    nodeInspectorLabel.text = op.GetOperationName() + " (Operation node)";
                else
                    nodeInspectorLabel.text = selectedNodes[0].GetType().ToString().Split('.').Last();
            }
            else if (selectedNodes.Count > 1)
            {
                Type t = selectedNodes[0].GetType();
                bool areTheyAllSameType = selectedNodes.TrueForAll((x) => x.GetType() == t);
                if (areTheyAllSameType)
                    nodeInspectorLabel.text = t.ToString();
                else
                    nodeInspectorLabel.text = "---";

                multiEditionWarning.Display();
            }
            else
            {
                nodeInspector.Hide();
            }
        }

        #endregion

        #region Copy/Paste

        private readonly HashSet<AbstractGraphNodeView> nodesCopied = new HashSet<AbstractGraphNodeView>();

        /// <summary>
        /// Copies selected nodes.
        /// </summary>
        public void Copy()
        {
            if (selectedNodes.Count > 0 && Application.isFocused)
                GUIUtility.systemCopyBuffer = string.Empty;

            nodesCopied.Clear();

            foreach (AbstractGraphNodeView node in selectedNodes)
            {
                nodesCopied.Add(node);
            }
        }

        /// <summary>
        /// Pastes selected nodes.
        /// </summary>
        public void Paste()
        {
            if (!string.IsNullOrEmpty(GUIUtility.systemCopyBuffer))
                return;

            var nodeIds = new List<ulong>();

            foreach (AbstractGraphNodeView node in nodesCopied)
                nodeIds.Add(node.Id);

            if (nodeIds.Count > 0 && CurrentGraphDisplayed != null)
            {
                var spawnPosition = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
                spawnPosition = CurrentGraphDisplayed.Container.WorldToLocal(spawnPosition);
                SketchAPI.CloneProcessNodes(CurrentGraphDisplayed.Id, nodeIds, spawnPosition);
            }

        }

        #endregion

        #region Top Bar Utility

        public void DisplayViewportButton(bool display)
        {
            if (display)
                closeEditorButton.Display();
            else
                closeEditorButton.Hide();
        }

        #endregion

        #region XRStories Viewer

        private void StopXRStoriesServer()
        {
            ClearSaveCopy();

            xRStoriesServer.Stop();
            xrStoriesServerStop.Hide();
            xrStoriesServerPlay.Display();
        }

        /// <summary>
        /// Generates a save and launch the server preview.
        /// </summary>
        private void StartXRStoriesServer()
        {
            xrStoriesServerStop.Display();
            xrStoriesServerPlay.Hide();

            string path = Application.dataPath + "/../StandardAssets/XRStoriesViewer/data/";
            string tmpPath = Application.dataPath + "/tmp-xrstories.zip";

            string loadingMessage = "Generating data to preview stories.";

            UIManager.Instance.SetLoadingScreen(loadingMessage, true);

            SketchAPI.GetCurrentDTMSaveFile(loadingMessage, (byte[] save) =>
            {
                try
                {
                    File.WriteAllBytes(tmpPath, save);

                    if (Directory.Exists(path))
                    {
                        ClearSaveCopy();
                    }
                    else
                    {
                        Directory.CreateDirectory(path);
                    }

                    ZipFile.ExtractToDirectory(tmpPath, path);
                    File.Delete(tmpPath);
                }
                catch (Exception e)
                {
                    Debug.LogError("Error while generating XRStories preview : " + e.Message);
                }

                xRStoriesServer.Start();
                OpenXRStoriesViewer();

                UIManager.Instance.SetLoadingScreen(loadingMessage, false);
            }, (errorMessage) =>
            {
                SketchAPI.Log("Error while generating XRStories preview : " + errorMessage, DigitalTwinMaker.LOG_SEVERITY.High);
                xrStoriesServerStop.Hide();
                xrStoriesServerPlay.Display();

                ClearSaveCopy();

                UIManager.Instance.SetLoadingScreen(loadingMessage, false);
            });
        }

        public void ClearSaveCopy()
        {
            try
            {
                string path = Application.dataPath + "/../StandardAssets/XRStoriesViewer/data/";

                var di = new DirectoryInfo(path);

                if (!di.Exists)
                    return;

                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    dir.Delete(true);
                }
            }
            catch (Exception e)
            {
                SketchAPI.Log("Error while trying to clean temporary files : " + e.Message, DigitalTwinMaker.LOG_SEVERITY.High);
            }
        }

        private void OpenXRStoriesViewer()
        {
            string url = "http://localhost:3630/index.html";

            try
            {
                System.Diagnostics.Process.Start(url);
            }
            catch
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    url = url.Replace("&", "^&");
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    System.Diagnostics.Process.Start("xdg-open", url);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    System.Diagnostics.Process.Start("open", url);
                }
                else
                {
                    throw;
                }
            }
        }

        #endregion

        #endregion
    }
}

