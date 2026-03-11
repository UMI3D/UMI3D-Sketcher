using DigitalTwinMaker;
using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.inputs;
using Dreamtime.Pose;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
using Intraverse.Common.Services;
using Intraverse.EventModule.Common;

#endif
using Intraverse.Front.Sketcher.Windows;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Implementation.Controller;
using Intraverse.GraphEditor.View;
using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;
using UnityEngine.UIElements;
using static Intraverse.Front.Sketcher.SketcherView;
#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
#endif

namespace Intraverse.GraphEditor.Implementation.View
{
    public class IntraverseGraphWindow : GraphWindow, IWindow
    {
        private const string PARENT_NAME = "windowContainer";

        #region Fields

        private VisualElement parent;

        private Label countRedo, countUndo;

        private Button undoBtn, redoBtn;

        public bool IsOpen { get; private set; }

        public bool IsFocused => this.IsOpen;

        public Type Type => GetType();

        private HashSet<GraphNodeElement> nodesCopied = new();

        private bool isLoaded = false;

        #endregion

        #region Methods

        #region Start and binding

        public IntraverseGraphWindow(GraphWindowData windowData, UIDocument document, IEventController eventController)
            : base(windowData.template, document.rootVisualElement, windowData.lineColor, windowData.caseColor, eventController)
        {
            this.parent = document.rootVisualElement.Q<VisualElement>(PARENT_NAME);

            SketchAPI.OnReset += OnReset;
            SketchAPI.OnLoadFinished += OnLoadFinished;

            Close();
        }

        protected override async void CreateAndBindUI(VisualTreeAsset asset, VisualElement root)
        {
            base.CreateAndBindUI(asset, root);

            this.WindowElement.Q<Label>("window-name").text = "Graph Editor";
            this.WindowElement.Q<Button>("close-graph-editor-btn").clickable.clicked += Close;

            this.undoBtn = this.WindowElement.Q<Button>("process-undo-btn");
            this.undoBtn.clickable.clicked += () => SketchAPI.Undo();
            this.countUndo = this.undoBtn.Q<Label>("count-undo");
            Debug.Assert(this.countUndo != null);

            this.redoBtn = this.WindowElement.Q<Button>("process-redo-btn");
            this.redoBtn.clickable.clicked += () => SketchAPI.Redo();
            this.countRedo = this.redoBtn.Q<Label>("count-redo");
            Debug.Assert(this.countRedo != null);

            SketchAPI.OnUndoRedoChanged += UpdateUndoRedoUI;

            BindBorders();

            await Task.Yield();

            this.WindowElement.Q<ServerToolElement>("server-tools-graph").Init(UIManager.Instance.toolTip, UIManager.Instance.serverSettingsPopUp);
        }

        private void BindBorders()
        {
            VisualElement leftResizeBorder = this.WindowElement.Q<VisualElement>("left-side-resize-border");
            VisualElement leftSideContainer = this.WindowElement.Q<VisualElement>("left-side-container");
            leftResizeBorder.AddManipulator(new ResizableManipulator(leftSideContainer, ResizeDirection.Horizontal));

            VisualElement rightResizeBorder = this.WindowElement.Q<VisualElement>("right-side-resize-border");
            VisualElement rightSideContainer = this.WindowElement.Q<VisualElement>("right-side-container");
            rightResizeBorder.AddManipulator(new ResizableManipulator(rightSideContainer, ResizeDirection.Horizontal, true));
        }

        /// <summary>
        /// Displays or hides undo/redo buttons if theses actions are available or not.
        /// </summary>
        /// <param name="canUndoRedo"></param>
        /// <param name="undoCount"></param>
        /// <param name="redoCount"></param>
        private void UpdateUndoRedoUI(bool canUndoRedo, int undoCount, int redoCount)
        {
            this.undoBtn.ClearClassList();
            this.redoBtn.ClearClassList();

            this.countUndo.text = undoCount.ToString();
            this.countRedo.text = redoCount.ToString();

            if (canUndoRedo && undoCount > 0)
                this.undoBtn.AddToClassList("enable-undo");
            else
            {
                this.undoBtn.AddToClassList("disable-undo");
                this.countUndo.text = string.Empty;
            }

            if (canUndoRedo && redoCount > 0)
                this.redoBtn.AddToClassList("enable-redo");
            else
            {
                this.redoBtn.AddToClassList("disable-redo");
                this.countRedo.text = string.Empty;
            }
        }

        protected override void LoadModules()
        {
            base.LoadModules();
#if UNITY_REFERENCES
            InputFieldFactory.AddModule(new IntraverseInputFactoryModule(this.eventController));
#endif

            BaseGraphVariableElement.AddVariableType(GraphEditorName.abstractAssetName, typeof(AbstractAsset), null);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.umi3dNodeVariableTypeName, typeof(UMI3DNode), null);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName, typeof(ResourceInformation), null);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Texture", typeof(ResourceInformation), null, GraphEditorFilter.imageResourceFilter);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Video", typeof(ResourceInformation), null, GraphEditorFilter.videoResourceFilter);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Sound", typeof(ResourceInformation), null, GraphEditorFilter.soundResourceFilter);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - 3D Object", typeof(ResourceInformation), null, GraphEditorFilter.objectResourceFilter);
            BaseGraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Pose", typeof(PoseAnimation), null, GraphEditorFilter.poseResourceFilter);
            BaseGraphVariableElement.AddVariableType("Event", typeof(EventModule.Common.IntraverseEvent), null);
            BaseGraphVariableElement.AddVariableType("File", typeof(IFile), null);
            BaseGraphVariableElement.AddVariableType("Operation", typeof(ProcessOperationEvent), null);
            BaseGraphVariableElement.AddVariableType("Material", typeof(MaterialSO), null);
            BaseGraphVariableElement.AddVariableType("Component", typeof(AbstractComponent), null);
            BaseGraphVariableElement.AddVariableType("Color", typeof(Color), Color.white);
            BaseGraphVariableElement.AddVariableType("User", typeof(UMI3DUser), null);
            BaseGraphVariableElement.AddVariableType("Interaction", typeof(AbstractInteraction), null);
            BaseGraphVariableElement.AddVariableType("Tool", typeof(AbstractTool), null);
            BaseGraphVariableElement.AddVariableType("Binding", typeof(umi3d.edk.userCapture.binding.BoneBinding), null);
            BaseGraphVariableElement.AddVariableType("Trigger", typeof(TriggerType), null, null, new Common.Interface.GraphVariableType[] { Common.Interface.GraphVariableType.Output, Common.Interface.GraphVariableType.Input });

            GraphEditorColor.AddColorForType(typeof(IFile), GraphEditorColor.resourceInformationColor);
            GraphEditorColor.AddColorForType(typeof(UMI3DUser), GraphEditorColor.userColor);
            GraphEditorColor.AddColorForType(typeof(UMI3DNode), GraphEditorColor.objectColor);
            GraphEditorColor.AddColorForType(typeof(AbstractAsset), GraphEditorColor.objectColor);
            GraphEditorColor.AddColorForType(typeof(ResourceInformation), GraphEditorColor.resourceInformationColor);
            GraphEditorColor.AddColorForType(typeof(AbstractInteraction), GraphEditorColor.interactionColor);
            GraphEditorColor.AddColorForType(typeof(AbstractTool), GraphEditorColor.interactionColor);
            GraphEditorColor.AddColorForType(typeof(PoseAnimation), GraphEditorColor.poseAnimationColor);
        }

        #endregion

        /// <summary>
        /// Opens the Window and sets the width of the left and right inspectors at the same time.
        /// </summary>
        /// <param name="leftInspectorWidth"></param>
        /// <param name="rightInspectorWidth"></param>
        public void Open(float leftInspectorWidth, float rightInspectorWidth)
        {
            SketchAPI.UnSelectAll();

            VisualElement leftSideContainer = this.WindowElement.Q<VisualElement>("left-side-container");
            leftSideContainer.style.width = leftInspectorWidth;

            VisualElement rightSideContainer = this.WindowElement.Q<VisualElement>("right-side-container");
            rightSideContainer.style.width = rightInspectorWidth;

            CenterViewAsync();

            Open();
        }

        private async void Open()
        {
            this.IsOpen = true;

            UIManager.Instance.IsSceneEditorDisplayed = false;

            this.parent.Add(this.WindowElement);
            this.WindowElement.StretchToParentSize();
            this.WindowElement.style.position = Position.Absolute;

            await Task.Yield();
            await Task.Yield();

            RefreshCurrentGraphDrawing();
        }

        public void Close()
        {
            this.IsOpen = false;

            UIManager.Instance.IsSceneEditorDisplayed = true;
            this.WindowElement.RemoveFromHierarchy();
        }

        /// <summary>
        /// Duplicate selected nodes.
        /// </summary>
        public void Duplicate()
        {
            List<GraphNodeElement> copy = this.nodesCopied.ToList();

            Copy();
            Paste();

            this.nodesCopied.Clear();
            foreach (GraphNodeElement n in copy)
                this.nodesCopied.Add(n);
        }

        public void ExtractSubGraph()
        {
            if (this.WindowElement.panel.focusController.focusedElement is TextField)
                return;

            if (this.SelectedNodes.Count == 0 || !Application.isFocused)
                return;

            IEnumerable<GraphNode> newNodes = (Common.GraphEditor.controller as IntraverseGraphEditorController)
                .ExtractNodes(this.CurrentGraphDisplayed.Id, this.CurrentGraphDisplayed.Graph.Type, this.SelectedNodes.Select(n => n.Model).ToArray(), this.CurrentGraphDisplayed.Name + "_Sub");

        }

        /// <summary>
        /// Copy selected nodes.
        /// </summary>
        public void Copy()
        {
            if (this.WindowElement.panel.focusController.focusedElement is TextField)
                return;

            if (this.SelectedNodes.Count > 0 && Application.isFocused)
                GUIUtility.systemCopyBuffer = string.Empty;

            this.nodesCopied.Clear();

            foreach (GraphNodeElement node in this.SelectedNodes)
            {
                this.nodesCopied.Add(node);
            }
        }

        /// <summary>
        /// Pastes all nodes copied previously.
        /// </summary>
        public void Paste()
        {
            if (this.WindowElement.panel.focusController.focusedElement is TextField)
                return;

            if (!string.IsNullOrEmpty(GUIUtility.systemCopyBuffer))
                return;

            if (this.CurrentGraphDisplayed is null || this.nodesCopied.Count == 0)
                return;

            List<Vector2> positions = new();

            Vector2 centerOfMass = Vector2.zero;

            foreach (GraphNodeElement node in this.nodesCopied)
            {
#if UNITY_REFERENCES
                centerOfMass += node.Model.Position;
#endif
            }

            centerOfMass /= this.nodesCopied.Count;

            Vector2 mousePos = new(Input.mousePosition.x, Screen.height - Input.mousePosition.y);

            foreach (GraphNodeElement node in this.nodesCopied)
            {
                Vector2 position =
#if UNITY_REFERENCES
                    this.CurrentGraphDisplayed.WorldPositionToLocalFromCenter(mousePos) + node.Model.Position - centerOfMass;
#else
                    new();
#endif
                positions.Add(position);
            }

            //Select new nodes
            IEnumerable<GraphNode> newNodes = (Common.GraphEditor.controller as IntraverseGraphEditorController)
                .DuplicateNodes(this.CurrentGraphDisplayed.Id, this.nodesCopied.Select(n => n.Model).ToArray(), positions);

            if (newNodes.Count() > 0)
            {
                ClearSelection();

                foreach (GraphNode node in newNodes)
                {
                    this.CurrentGraphDisplayed?.GetNode(node.Id)?.Select(false);
                }
            }
        }

        /// <summary>
        /// Deletes all selected nodes.
        /// </summary>
        public void Delete()
        {
            if (this.SelectedNodes.Count > 0 && this.CurrentGraphDisplayed is not null)
                Common.GraphEditor.controller.DeleteNodes(this.CurrentGraphDisplayed.Id, this.SelectedNodes.Select(n => n.Id).ToArray());
        }

        private void OnReset()
        {
            this.isLoaded = false;
            this.nodesCopied.Clear();
        }

        private void OnLoadFinished(ProjectType _)
        {
            this.isLoaded = true;
        }

        protected override void RenameGraph(Graph graph, string newName)
        {
            if (graph.Name == newName)
                return;

            if (UIManager.Instance.assetsPanel.GraphToAsset.TryGetValue(graph.Id, out GraphAssetItem graphAsset))
            {
                graphAsset.SetName(newName);
            }
        }

#if UNITY_REFERENCES
        protected override List<ContextualMenuAction> GetGraphEntryContextualActions(Graph graph)
        {
            List<ContextualMenuAction> res = base.GetGraphEntryContextualActions(graph);

            ContextualMenuAction exportAction = new()
            {
                label = "Export To File",
                action = () =>
                {
                    FileExplorer.SaveFileAsync("Export graph", FileExplorer.GRAPH_FOLDER_KEY, GraphSaveData.EXTENSION, (path) =>
                    {
                        if (string.IsNullOrWhiteSpace(path))
                            return;

                        UIManager.Instance.SetLoadingScreen("Export Graph", true);

                        _ = (Common.GraphEditor.controller as IntraverseGraphEditorController)
                            .ExportGraphAsync(graph.Id, path, (_) => UIManager.Instance.SetLoadingScreen("Export Graph", false));
                    });
                }
            };

            ContextualMenuAction replaceAction = new()
            {
                label = "Replace From File",
                action = () =>
                {
                    FileExplorer.OpenFileAsync("Replace graph", FileExplorer.GRAPH_FOLDER_KEY, false, (paths) =>
                    {
                        if (paths.Length == 0)
                            return;

                        UIManager.Instance.SetLoadingScreen("Replace Graph", true);

                        _ = (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController)
                            .ReplaceGraphAsync(graph.Id, paths.FirstOrDefault(), (_) => UIManager.Instance.SetLoadingScreen("Replace Graph", false));

                    }, new FileExplorer.FileExtension[] { new() { fileTypeName = "Graph", extensions = new string[] { GraphSaveData.EXTENSION } } });
                }
            };

            res.Add(exportAction);
            res.Add(replaceAction);

            return res;
        }
#endif

        /// <summary>
        /// Save current window state
        /// </summary>
        /// <returns></returns>
        AbstractWindowSave IWindow.Save()
        {
            return new IntraverseGraphWindowSave()
            {
                graphTabs = this.graphViews.Keys.Select(id => id.ToString()).ToList(),
                graphDisplayed = this.CurrentGraphDisplayed?.Id.ToString() ?? ""
            };
        }

        async void IWindow.Load(AbstractWindowSave save)
        {
            if (save is not IntraverseGraphWindowSave windowSave)
            {
                Debug.LogError("Impossible to load Graph Editor window, incompatible save format " + save?.GetType());
                return;
            }

            try
            {
                if (windowSave.graphTabs is not null)
                {
                    while (!this.isLoaded)
                        await Task.Yield();

                    foreach (string idStr in windowSave.graphTabs)
                    {
                        if (ulong.TryParse(idStr, out ulong id))
                        {
                            DisplayGraph(id);
                        }
                    }
                }

                if (ulong.TryParse(windowSave.graphDisplayed, out ulong currentGraphId))
                    DisplayGraph(currentGraphId);
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to load Graph Editor window, error occured");
                Debug.LogException(ex);
            }
        }

        public void CheckShortcuts(IInputManager inputManager)
        {
            if (inputManager.GetCopyInputDown())
            {
                Copy();
            }
            else if (inputManager.GetPasteInputDown())
            {
                Paste();
            }
            else if (inputManager.GetDuplicateInputDown())
            {
                Duplicate();
            }
            else if (inputManager.GetExtractSubGraphInputDown())
            {
                ExtractSubGraph();
            }
            else if (inputManager.GetDeleteInputDown())
            {
                Delete();
            }
            else if (inputManager.GetSelectAllInputDown())
            {
                SelectAll();
            }
        }

#if UNITY_REFERENCES
        /// <inheritdoc/>
        protected override async void UpdateContextualMenu(ContextualMenuContainer menu)
        {
            base.UpdateContextualMenu(menu);

            this.lastPullRemoteGraphDescriptions = await (Intraverse.GraphEditor.Common.GraphEditor.controller as IIntraverseGraphEditorController).PullRemoteGraphDescription();

            if (this.lastPullRemoteGraphDescriptions == null)
                return;

            base.UpdateContextualMenu(menu);
            ContextualMenuElement.Instance.Display(menu);

        }
#endif

        private List<RemoteGraphDescription> lastPullRemoteGraphDescriptions = new();

        private const string REMOTE_FOLDER = "Remote/";

        protected override IEnumerable<(string, string, GraphNode)> GetAllAvailableNodes()
        {
            List<(string, string, GraphNode)> nodes = base.GetAllAvailableNodes().ToList();

            if (this.lastPullRemoteGraphDescriptions != null)
                foreach ((RemoteGraphDescription description, GraphNode node) in this.lastPullRemoteGraphDescriptions.Select(DescriptionSelect))
                    nodes.Add(($"{REMOTE_FOLDER}{description.name}", typeof(RemoteGraphNode).AssemblyQualifiedName, node));

            return nodes;

            static (RemoteGraphDescription, GraphNode) DescriptionSelect(RemoteGraphDescription description)
            {
                GraphNode node = new()
                {
                    Inputs = new()
                        {
                            new(),
                            new(){ Data = Intraverse.Common.Serialization.ObjectSerializer.Serialize(description) }
                        }
                };

                return (description, node);
            }
        }

        #endregion
    }

    [System.Serializable]
    public class IntraverseGraphWindowSave : AbstractWindowSave
    {
        /// <summary>
        /// List of all graphs which are opened when save is performed. 
        /// </summary>
        public List<string> graphTabs = new();

        /// <summary>
        /// Id of graph displayed when save is performed.
        /// </summary>
        public string graphDisplayed = "";
    }
}
