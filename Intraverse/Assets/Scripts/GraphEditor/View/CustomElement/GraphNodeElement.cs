
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.Manipulator;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class GraphNodeElement : VisualElement, IGraphEntityView
    {
        public const string NODE_CONTAINER_CLASS = "node-container";

        public static Color nodeContainerColor = new(26f / 255, 26f / 255, 26f / 255);

        public readonly string nodeContainerSelectedClass = NODE_CONTAINER_CLASS + "--selected";

        #region Field

        #region Data

        /// <inheritdoc/>
        public ulong Id => this.Model.Id;

        /// <summary>
        /// Is node currently selected by a user ?
        /// </summary>
        public bool IsSelected { get; protected set; } = false;

        /// <summary>
        /// Associated model.
        /// </summary>
        public GraphNode Model { get; protected set; }

        /// <summary>
        /// Associated graph.
        /// </summary>
        protected GraphElement graph;

        /// <summary>
        /// If true, move all nodes that are contained (in position).
        /// </summary>
        public bool MoveNodesInside { get; protected set; } = false;

        #endregion

        #region VisualElement

        protected readonly IGraphWindow window;

        protected VisualElement content, nodeHeader;

        protected List<(VisualElement, VisualElement, VisualElement)> inputAndOutputContainers = new();

        protected Label nodeHeaderLabel, nodeHeaderTooltip;

        protected TooltipManipulator tooltipManipulator;

        protected Dictionary<ulong, GraphAnchorElement> inputAnchors = new();

        protected Dictionary<ulong, GraphAnchorElement> outputAnchors = new();

        #endregion

        public virtual Vector3 SelectedPosition { get => this.transform.position; set { this.transform.position = value; } }

        #endregion

        #region Methods

        public GraphNodeElement(GraphElement graph, GraphNode nodeModel, IGraphWindow window)
        {
            this.graph = graph;
            this.window = window;
            this.Model = nodeModel;

            this.style.position = Position.Absolute;
            this.usageHints = UsageHints.DynamicTransform;
#if UNITY_REFERENCES
            this.transform.position = this.graph.LocalPositionFromCenterToLocal(this.Model.Position);
#endif
            GenerateVisualElement();

            AddManipulator();

            SetData(nodeModel);

            RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        /// <summary>
        /// Add Node Manipulator
        /// </summary>
        protected virtual void AddManipulator() => this.AddManipulator(new NodeManipulator(this.graph, this, this.window));

        /// <summary>
        /// Generates VisualElement structure.
        /// </summary>
        protected virtual void GenerateVisualElement()
        {
            AddToClassList(NODE_CONTAINER_CLASS);

            this.nodeHeader = new VisualElement { name = "node__header" };
#if UNITY_REFERENCES
            this.nodeHeader.RegisterCallback<MouseEnterEvent>(e => this.nodeHeader.style.backgroundColor = this.Model.Color?.hoverColor ?? GraphEditorColor.defaultColor.hoverColor);
            this.nodeHeader.RegisterCallback<MouseEnterEvent>(e => this.nodeHeader.style.backgroundColor = this.Model.Color?.bckColor ?? GraphEditorColor.defaultColor.bckColor);
#endif
            Add(this.nodeHeader);

            this.nodeHeaderLabel = new Label { name = "node__header__label" };
            this.nodeHeaderLabel.AddToClassList(this.nodeHeaderLabel.name);
            this.nodeHeader.Add(this.nodeHeaderLabel);

            this.nodeHeaderTooltip = new Label { name = "node__header__tooltip", text = "?" };
            this.nodeHeaderTooltip.AddToClassList(this.nodeHeaderTooltip.name);
            this.tooltipManipulator = new TooltipManipulator(this.window.WindowElement);
            this.nodeHeaderTooltip.AddManipulator(this.tooltipManipulator);
            this.nodeHeaderTooltip.RegisterCallback<MouseDownEvent>(OpenDocumentation);
            this.nodeHeader.Add(this.nodeHeaderTooltip);

            this.content = new VisualElement { name = "node__subcontainer" };
            this.content.AddToClassList(this.content.name);
            Add(this.content);
        }

        /// <summary>
        /// Opens node manual at desired not section.
        /// </summary>
        /// <param name="ev"></param>
        private void OpenDocumentation(MouseDownEvent ev)
        {
            if (ev.clickCount != 2 || ev.button != (int)MouseButton.LeftMouse)
                return;

#if !UNITY_EDITOR
            string documentationPath = System.IO.Path.Combine(Application.dataPath, "../Documentation/", "graph-editor-node-manual.html");

            if (System.IO.File.Exists(documentationPath))
            {
                try
                {
                    // Cant use Application.OpenURL to open specific part of html page
                    string val = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(@"\http\shell\open\command")!.GetValue("")!.ToString()!;
                    string pathToDefaultBrowser = val[1..].Split('\"')[0];

                    System.Diagnostics.Process.Start(pathToDefaultBrowser, documentationPath + "#" + this.Model.Name.Split('/').LastOrDefault().Trim().ToLower().Replace(' ', '-'));
                }
                catch
                {
                    Application.OpenURL("file:///" + documentationPath);
                }
            }
            else
                Debug.Log("Documentation file does not exist " + documentationPath);
#else
            Debug.Log("Documentation file only works in build.");
#endif
        }

        protected virtual (VisualElement inputContainer, VisualElement outputContainer, VisualElement container) GenerateInputAndOutputContainer()
        {
            var nodeSubContainer = new VisualElement { name = "node__subcontainer_line" };
            nodeSubContainer.AddToClassList(nodeSubContainer.name);
            this.content.Add(nodeSubContainer);

            var inputContainer = new VisualElement { name = "input-container", pickingMode = PickingMode.Ignore };
            inputContainer.AddToClassList("node__subcontainer__input-container");

            nodeSubContainer.Add(inputContainer);

            var outputContainer = new VisualElement { name = "output-container", pickingMode = PickingMode.Ignore };
            outputContainer.AddToClassList("node__subcontainer__output-container");

            nodeSubContainer.Add(outputContainer);

            return (inputContainer, outputContainer, nodeSubContainer);
        }

        /// <inheritdoc/>
        public virtual void Delete()
        {
            this.inputAnchors?.Clear();
            this.inputAnchors = null;
            this.outputAnchors?.Clear();
            this.outputAnchors = null;

            RemoveFromHierarchy();
        }

        /// <inheritdoc/>
        public virtual async void SetData(GraphEntity entity)
        {
            if (entity is not GraphNode node)
                return;

            this.Model = node;
#if UNITY_REFERENCES
            this.transform.position = this.graph.LocalPositionFromCenterToLocal(this.Model.Position);
#endif
            if (this.nodeHeaderLabel is not null)
                this.nodeHeaderLabel.text = node.Name;

            if (this.nodeHeader is not null)
            {
                this.nodeHeader.ClearClassList();
                this.nodeHeader.AddToClassList(this.nodeHeader.name);
#if UNITY_REFERENCES
                this.nodeHeader.style.backgroundColor = this.Model.Color?.bckColor ?? GraphEditorColor.defaultColor.bckColor;
#endif
            }

            if (this.nodeHeaderTooltip is not null)
                this.nodeHeaderTooltip.style.display = string.IsNullOrEmpty(node.Tooltip) ? DisplayStyle.None : DisplayStyle.Flex;

            if (this.nodeHeaderTooltip is not null)
                this.tooltipManipulator.Tooltip = node.Tooltip;

            GenerateInputAndOutput();

            await Task.Yield();

            DrawLinks();
        }

        /// <summary>
        /// Generates <see cref="VisualElement"/> for anchor and output anchors.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="nodeModel"></param>
        protected virtual void GenerateInputAndOutput()
        {
            foreach ((VisualElement _, VisualElement _, VisualElement container) in this.inputAndOutputContainers)
            {
                container.RemoveFromHierarchy();
            }
            //add factory
            this.inputAndOutputContainers.Clear();
            this.content.Clear();

            var inputs = this.Model.Inputs.ToList();
            var outputs = this.Model.Outputs.ToList();

            while (inputs.Count > 0 || outputs.Count > 0)
            {
                List<GraphAnchor> _inputs = new();
                List<GraphAnchor> _outputs = new();

                (VisualElement inputContainer, VisualElement outputContainer, VisualElement _) c = GenerateInputAndOutputContainer();
                this.inputAndOutputContainers.Add(c);

                while (inputs.Count > 0 || outputs.Count > 0)
                {
                    GraphAnchor input = inputs.FirstOrDefault();
                    GraphAnchor output = outputs.FirstOrDefault();

                    bool sepIn = (input is not null && input.Tags.Contains(Tags.SEPARATOR));
                    bool sepOut = (output is not null && output.Tags.Contains(Tags.SEPARATOR));

                    if (sepIn || sepOut)
                    {
                        // add Separator according to case
                        if (_inputs.Count == 0 && _outputs.Count == 0)
                        {
                            string add = "";
                            //Handle separator only on one side
                            if (!sepIn)
                                add = "_right";
                            else if (!sepOut)
                                add = "_left";

                            var v = new VisualElement { name = $"node__subcontainer_separator{add}" };
                            v.AddToClassList(v.name);

                            var vsub = new VisualElement { name = "node__subcontainer_separator_display" };
                            vsub.AddToClassList(vsub.name);

                            v.Add(vsub);

                            int count = this.content.childCount;
                            this.content.Insert(count - 1, v);
                        }
                        else
                            break;
                    }

                    if (input is not null)
                    {
                        _inputs.Add(input);
                        inputs.RemoveAt(0);
                    }

                    if (output is not null)
                    {
                        _outputs.Add(output);
                        outputs.RemoveAt(0);
                    }
                }

                GenerateAnchors(_inputs, this.inputAnchors, c.inputContainer, false);
                GenerateAnchors(_outputs, this.outputAnchors, c.outputContainer, true);
            }

            CleanAnchors(this.Model.Inputs, this.inputAnchors);
            CleanAnchors(this.Model.Outputs, this.outputAnchors);
        }

        /// <summary>
        /// Generate VisualElement for anchors.
        /// </summary>
        /// <param name="modelAnchors"></param>
        /// <param name="localAnchors"></param>
        /// <param name="anchorContainer"></param>
        /// <param name="isOutput"></param>
        protected virtual void GenerateAnchors(List<GraphAnchor> modelAnchors, Dictionary<ulong, GraphAnchorElement> localAnchors, VisualElement anchorContainer, bool isOutput)
        {
            GraphAnchorElement element;

            // 1. Set an element for each anchor.
            foreach (GraphAnchor anchor in modelAnchors)
            {
                if (localAnchors.ContainsKey(anchor.Id))
                {
                    element = localAnchors[anchor.Id];
                    element.SetData(anchor);
                    element.RemoveFromHierarchy();
                }
                else
                {
                    element = new GraphAnchorElement(this.graph.Graph, anchor, this.window) { pickingMode = PickingMode.Ignore };
                    element.OnLayoutModified += OnAnchorLayoutModified;

                    if (isOutput)
                        element.AddToClassList("node-anchor--output");

                    this.graph.RegisterEntity(anchor, element);
                    localAnchors.Add(anchor.Id, element);
                }

                bool hidden = anchor.Tags.Contains(Tags.HIDDEN);
                element.style.display = hidden ? DisplayStyle.None : DisplayStyle.Flex;

                anchorContainer.Add(element);
            }
        }

        protected virtual void CleanAnchors(List<GraphAnchor> modelAnchors, Dictionary<ulong, GraphAnchorElement> localAnchors)
        {
            // 2. Check if some anchors were deleted.
            foreach (ulong id in localAnchors.Keys.ToArray())
            {
                if (modelAnchors.Find(input => input.Id == id) is null)
                {
                    this.graph.UnregisterEntity(id);
                    localAnchors[id].OnLayoutModified -= OnAnchorLayoutModified;
                    localAnchors[id].Delete();
                    localAnchors.Remove(id);
                }
            }
        }

        private void OnAnchorLayoutModified() => this.style.width = StyleKeyword.Auto;

        /// <summary>
        /// Selects node.
        /// </summary>
        /// <param name="unselectAllOthers"></param>
        public virtual void Select(bool unselectAllOthers = true)
        {
            if (this.IsSelected)
                return;

            this.window.AddNodeToSelection(this, unselectAllOthers);
            this.IsSelected = true;

            AddToClassList(this.nodeContainerSelectedClass);
            SelectPositionFeedback();
        }

        /// <summary>
        /// Apply specific behavior when selected.
        /// </summary>
        protected virtual void SelectPositionFeedback()
        {
            BringToFront();
        }

        /// <summary>
        /// Unselects node?
        /// </summary>
        public virtual void UnSelect()
        {
            if (!this.IsSelected)
                return;

            this.window.RemoveNodeFromSelection(this);
            this.IsSelected = false;

            RemoveFromClassList(this.nodeContainerSelectedClass);

            UnSelectPositionFeedback();
        }

        /// <summary>
        /// Apply specific behavior when unselected.
        /// </summary>
        protected virtual void UnSelectPositionFeedback()
        {
        }

        /// <summary>
        /// Draws every <see cref="GraphLinkElement"/> from every anchors.
        /// </summary>
        public virtual void DrawLinks()
        {
            if (this.inputAnchors is not null) // can be null if Delete was called
            {
                foreach (GraphAnchorElement anchor in this.inputAnchors.Values)
                    anchor.DrawLinks();
            }

            if (this.outputAnchors is not null) // can be null if Delete was called
            {
                foreach (GraphAnchorElement anchor in this.outputAnchors.Values)
                    anchor.DrawLinks();
            }
        }

        private int lastFrameResized = 0;

        /// <summary>
        /// Called each time geometry is drawn to standardize size.
        /// </summary>
        /// <param name="ev"></param>
        protected virtual void OnGeometryChanged(GeometryChangedEvent ev)
        {
            int offset = (int)System.Math.Truncate(this.resolvedStyle.width % GraphWindow.SNAP_GRID_INCREMENT);

            if ((offset > 1) && (UnityEngine.Time.frameCount - this.lastFrameResized > 2))
            {
                this.lastFrameResized = UnityEngine.Time.frameCount;

                float fill = GraphWindow.SNAP_GRID_INCREMENT - offset;
                this.style.width = System.Math.Max(100, this.resolvedStyle.width + fill);
            }

            DrawLinks();
        }

        #endregion
    }
}

