using DigitalTwinMaker;
using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Pose;
using Gfi.Utils.Json;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.Controller;
using Intraverse.GraphEditor.View;
using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.CustomElement.GenericInput;
using Intraverse.UI;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.Implementation.View
{
    public class IntraverseGraphWindow : GraphWindow
    {
        #region Fields

        public static new IntraverseGraphWindow Instance { get; set; }

        [SerializeField]
        private string parentElementName = "";

        private Label countRedo, countUndo;

        private Button undoBtn, redoBtn;

        public bool IsOpen { get; private set; }

        private HashSet<GraphNodeElement> nodesCopied = new();

        private bool isLoaded = false;

        #endregion

        #region Methods

        #region Start and binding

        protected override void Awake()
        {
            base.Awake();

            Instance = this;

            SketchAPI.OnReset += OnReset;
            SketchAPI.OnLoadFinished += OnLoadFinished;
        }

        protected override void Start()
        {
            base.Start();

            Close();
        }

        protected async override void CreateAndBindUI()
        {
            base.CreateAndBindUI();

            VisualElement parent = this.document.rootVisualElement.Q<VisualElement>(this.parentElementName);

            if (parent is not null)
                parent.Add(this.Window);
            else
                Debug.LogError("Impossible to add graph editor window, not parent found with name " + this.parentElementName);

            this.Window.Q<Button>("close-graph-editor-btn").clickable.clicked += Close;

            this.undoBtn = this.Window.Q<Button>("process-undo-btn");
            this.undoBtn.clickable.clicked += () => SketchAPI.Undo();
            this.countUndo = this.undoBtn.Q<Label>("count-undo");
            Debug.Assert(this.countUndo != null);

            this.redoBtn = this.Window.Q<Button>("process-redo-btn");
            this.redoBtn.clickable.clicked += () => SketchAPI.Redo();
            this.countRedo = this.redoBtn.Q<Label>("count-redo");
            Debug.Assert(this.countRedo != null);

            SketchAPI.OnUndoRedoChanged += UpdateUndoRedoUI;

            BindBorders();

            await Task.Yield();

            this.Window.Q<ServerToolElement>("server-tools-graph").Init(UIManager.Instance.toolTip, UIManager.Instance.serverSettingsPopUp);
        }

        private void BindBorders()
        {
            VisualElement leftResizeBorder = this.Window.Q<VisualElement>("left-side-resize-border");
            VisualElement leftSideContainer = this.Window.Q<VisualElement>("left-side-container");
            leftResizeBorder.AddManipulator(new ResizableManipulator(leftSideContainer, ResizeDirection.Horizontal));

            VisualElement rightResizeBorder = this.Window.Q<VisualElement>("right-side-resize-border");
            VisualElement rightSideContainer = this.Window.Q<VisualElement>("right-side-container");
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

        private void OnDestroy()
        {
            (Common.GraphEditor.controller as IntraverseGraphEditorController).Reset();
        }

        protected override void LoadModules()
        {
            base.LoadModules();

            GenericInputFactory.AddModule(new IntraverseEntityInputFactory());

            GraphVariableElement.AddVariableType(GraphEditorName.abstractAssetName, typeof(AbstractAsset), null);
            GraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName, typeof(ResourceInformation), null);
            GraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Texture", typeof(ResourceInformation), null, GraphEditorFilter.imageResourceFilter);
            GraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Video", typeof(ResourceInformation), null, GraphEditorFilter.videoResourceFilter);
            GraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Sound", typeof(ResourceInformation), null, GraphEditorFilter.soundResourceFilter);
            GraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - 3D Object", typeof(ResourceInformation), null, GraphEditorFilter.objectResourceFilter);
            GraphVariableElement.AddVariableType(GraphEditorName.resourceInformationName + " - Pose", typeof(PoseAnimation), null, GraphEditorFilter.poseResourceFilter);
            GraphVariableElement.AddVariableType("Event", typeof(EventModule.Common.IntraverseEvent), null);
            GraphVariableElement.AddVariableType("Operation", typeof(ProcessOperationEvent), null);
            GraphVariableElement.AddVariableType("Material", typeof(MaterialSO), null);
            GraphVariableElement.AddVariableType("Component", typeof(AbstractComponent), null);
            GraphVariableElement.AddVariableType("Color", typeof(Color), Color.white);
            GraphVariableElement.AddVariableType("User", typeof(UMI3DUser), null);
            GraphVariableElement.AddVariableType("Interaction", typeof(AbstractInteraction), null);
            GraphVariableElement.AddVariableType("Tool", typeof(AbstractTool), null);
            GraphVariableElement.AddVariableType("Trigger", typeof(TriggerType), null, null, new Common.Interface.GraphVariableType[] { Common.Interface.GraphVariableType.Output, Common.Interface.GraphVariableType.Input });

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

            VisualElement leftSideContainer = this.Window.Q<VisualElement>("left-side-container");
            leftSideContainer.style.width = leftInspectorWidth;

            VisualElement rightSideContainer = this.Window.Q<VisualElement>("right-side-container");
            rightSideContainer.style.width = rightInspectorWidth;

            CenterViewAsync();

            Open();
        }

        private async void Open()
        {
            this.IsOpen = true;

            UIManager.Instance.IsSceneEditorDisplayed = false;

            this.Window.Display();
            this.Window.StretchToParentSize();
            this.Window.style.position = Position.Absolute;

            await Task.Yield();
            await Task.Yield();

            RefreshCurrentGraphDrawing();
        }

        public void Close()
        {
            this.IsOpen = false;

            UIManager.Instance.IsSceneEditorDisplayed = true;
            this.Window.Hide();
        }

        /// <summary>
        /// Duplicate selected nodes.
        /// </summary>
        public void Duplicate()
        {
            var copy = this.nodesCopied.ToList();

            Copy();
            Paste();

            this.nodesCopied.Clear();
            foreach (GraphNodeElement n in copy)
                this.nodesCopied.Add(n);
        }

        public void ExtractSubGraph()
        {
            if (this.Window.panel.focusController.focusedElement is TextField)
                return;

            if (this.SelectedNodes.Count == 0 || !Application.isFocused)
                return;

            IEnumerable<GraphNode> newNodes = (Common.GraphEditor.controller as IntraverseGraphEditorController)
                .ExtractNodes(this.CurrentGraphDisplayed.Id, this.SelectedNodes.Select(n => n.Model).ToArray(), this.CurrentGraphDisplayed.Name + "_Sub");

        }

        /// <summary>
        /// Copy selected nodes.
        /// </summary>
        public void Copy()
        {
            if (this.Window.panel.focusController.focusedElement is TextField)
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
            if (this.Window.panel.focusController.focusedElement is TextField)
                return;

            if (!string.IsNullOrEmpty(GUIUtility.systemCopyBuffer))
                return;

            if (this.CurrentGraphDisplayed is null || this.nodesCopied.Count == 0)
                return;

            List<Vector2> positions = new();

            Vector2 centerOfMass = Vector2.zero;

            foreach (GraphNodeElement node in this.nodesCopied)
            {
                centerOfMass += node.Model.Position;
            }

            centerOfMass /= this.nodesCopied.Count;

            Vector2 mousePos = new(Input.mousePosition.x, Screen.height - Input.mousePosition.y);

            foreach (GraphNodeElement node in this.nodesCopied)
            {
                Vector2 position = this.CurrentGraphDisplayed.WorldPositionToLocalFromCenter(mousePos) + node.Model.Position - centerOfMass;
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
            };
        }

        protected override List<ContextualMenuAction> GetGraphEntryContextualActions(Graph graph)
        {
            List<ContextualMenuAction> res = base.GetGraphEntryContextualActions(graph);

            ContextualMenuAction exportAction = new()
            {
                label = "Export To File",
                action = () =>
                {
                    FileExplorer.SaveFileAsync("Export graph", FileExplorer.GRAPH_FOLDER_KEY, IntraverseGraphData.EXTENSION, (path) =>
                    {
                        if (string.IsNullOrWhiteSpace(path))
                            return;

                        UIManager.Instance.SetLoadingScreen("Export Graph", true);

                        (Common.GraphEditor.controller as IntraverseGraphEditorController)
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

                        (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController)
                            .ReplaceGraphAsync(graph.Id, paths.FirstOrDefault(), (_) => UIManager.Instance.SetLoadingScreen("Replace Graph", false));

                    }, new FileExplorer.FileExtension[] { new() { fileTypeName = "Graph", extensions = new string[] { IntraverseGraphData.EXTENSION } } });
                }
            };

            res.Add(exportAction);
            res.Add(replaceAction);

            return res;
        }

        /// <summary>
        /// Save current window state
        /// </summary>
        /// <returns></returns>
        internal IntraverseGraphWindowSave Save()
        {
            return new IntraverseGraphWindowSave()
            {
                graphTabs = this.graphViews.Keys.Select(id => id.ToString()).ToList(),
                graphDisplayed = this.CurrentGraphDisplayed?.Id.ToString() ?? ""
            };
        }

        internal async void Load(IntraverseGraphWindowSave save)
        {
            if (save.graphTabs is not null)
            {
                while (!this.isLoaded)
                    await UMI3DAsyncManager.Yield();

                foreach (string idStr in save.graphTabs)
                {
                    if (ulong.TryParse(idStr, out ulong id))
                    {
                        DisplayGraph(id);
                    }
                }
            }

            if (ulong.TryParse(save.graphDisplayed, out ulong currentGraphId))
                DisplayGraph(currentGraphId);
        }

        #endregion
    }

    [System.Serializable]
    public class IntraverseGraphWindowSave : JsonEntity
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
