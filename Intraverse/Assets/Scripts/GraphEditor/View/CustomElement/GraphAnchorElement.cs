using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.CustomElement.GenericInput;
using Intraverse.GraphEditor.View.Manipulator;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class GraphAnchorElement : VisualElement, IGraphEntityView
    {
        #region Fields

        public const string NODE_ANCHOR_CLASS = "node-anchor";

        /// <summary>
        /// Associated model.
        /// </summary>
        private GraphAnchor anchorModel;

        /// <summary>
        /// Associated graph.
        /// </summary>
        private Graph graph;

        protected VisualElement input, anchor;

        /// <summary>
        /// Label use to display anchor name.
        /// </summary>
        private Label label;

        /// <summary>
        /// Type associated to anchor.
        /// </summary>
        private Type type;

        /// <summary>
        /// Returns <see cref="UnityEngine.Color"/> associated to this anchor.
        /// </summary>
        internal (Color bckColor, Color hoverColor) Color { get; private set; }

        /// <inheritdoc/>
        public ulong Id => this.anchorModel.Id;

        /// <summary>
        /// All current links associated to this anchor.
        /// </summary>
        public HashSet<GraphLinkElement> LinkElements { get; protected set; } = new();

        private AnchorManipulator anchorManipulator;

        /// <summary>
        /// Manipulator use to display a tooltip.
        /// </summary>
        private TooltipManipulator tooltipManipulator;

        /// <summary>
        /// Event raised when <see cref="SetData(GraphEntity)"/> is called.
        /// </summary>
        public event Action<GraphEntity> OnSetData;

        public event Action OnLayoutModified;

        #endregion

        #region Methods

        public GraphAnchorElement(Graph graph, GraphAnchor anchorModel, bool isOutput = false)
        {
            this.AddToClassList(NODE_ANCHOR_CLASS);

            this.anchorModel = anchorModel;
            this.graph = graph;

            this.CreateAnchorElement(anchorModel);

            this.CreateLabel();

            this.SetData(anchorModel);

            if (isOutput)
                this.AddToClassList(NODE_ANCHOR_CLASS + "--output");
        }

        protected virtual void CreateLabel()
        {
            this.label = new Label { name = "node-anchor__label" };
            this.label.AddToClassList(this.label.name);
            this.Add(this.label);
            this.tooltipManipulator = new TooltipManipulator((Common.GraphEditor.view as GraphWindow).Window);
            this.label.AddManipulator(this.tooltipManipulator);
        }

        private void CreateAnchorElement(GraphAnchor anchorModel)
        {
            bool isTrigger = anchorModel.AnchorType is AnchorType.TriggerIn or AnchorType.TriggerOut;
            this.anchor = isTrigger
                ? new ArrowElement { name = "node-anchor__anchor" }
                : new VisualElement { name = "node-anchor__anchor" };

            this.anchor.RegisterCallback<MouseEnterEvent>(e =>
            {
                if (isTrigger)
                    this.anchor.style.color = this.Color.hoverColor;
                else
                {
                    if (this.LinkElements.Count > 0)
                    {
                        SetBorderColor(this.anchor, this.Color.hoverColor);
                        this.anchor.style.backgroundColor = this.Color.hoverColor;
                    }
                    else
                    {
                        this.anchor.style.backgroundColor = this.Color.bckColor;
                    }
                }
            });
            this.anchor.RegisterCallback<MouseLeaveEvent>(e => SetAnchorColor());

            this.anchorManipulator = new AnchorManipulator(this, MouseButton.LeftMouse);
            this.anchorManipulator.OnStopManipulating += SetAnchorColor;
            this.anchor.AddManipulator(this.anchorManipulator);
            this.anchor.style.transformOrigin = new StyleTransformOrigin(new TransformOrigin(new Length(50, LengthUnit.Percent), new Length(50, LengthUnit.Percent)));
            this.Add(this.anchor);
        }

        private void UpdateAnchorElement(GraphAnchor anchorModel)
        {
            bool isTrigger = anchorModel.AnchorType is AnchorType.TriggerIn or AnchorType.TriggerOut;
            bool wasTrigger = this.anchor is ArrowElement;

            if (isTrigger == wasTrigger)
                return;

            this.type = null;

            this.anchor.RemoveFromHierarchy();
            CreateAnchorElement(anchorModel);
        }

        private VisualElement GetInputFieldForType()
        {
            void updateModel(object value) => Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.anchorModel.NodeId, this.anchorModel.Id, value?.ToString() ?? string.Empty);

            return GenericInputFactory.GetInputFieldForType(this.type, updateModel, this.graph.Id, this.anchorModel.Filter);
        }

        /// <inheritdoc/>
        public virtual void SetData(GraphEntity entity)
        {
            if (entity is not GraphAnchor anchor)
                return;

            this.anchorModel = anchor;
            if (this.label is not null)
                this.label.text = anchor.Name;
            if (this.tooltipManipulator is not null)
                this.tooltipManipulator.Tooltip = this.anchorModel.Tooltip;

            UpdateAnchorElement(this.anchorModel);

            Type anchorType = anchor?.Type != null ? Type.GetType(anchor.Type) : null;

            if (this.type != anchorType)
            {
                this.type = anchorType;
                SetAnchorColor();

                this.input?.RemoveFromHierarchy();

                this.input = this.GetInputFieldForType();

                if (this.input is not null)
                {
                    this.input.name = "node-anchor__field";
                    this.input.AddToClassList(this.input.name);
                    this.Add(this.input);
                }
            }

            GenericInputFactory.SetDataForGenericInput(this.type, this.input, this.anchorModel.SerializedValue);

            this.DisplayInputField();

            OnSetData?.Invoke(entity);
            OnLayoutModified?.Invoke();
        }

        protected virtual void SetAnchorColor()
        {
            this.anchor.ClearClassList();

            if (this.anchorModel.AnchorType is AnchorType.TriggerIn or AnchorType.TriggerOut)
            {
                this.anchor.AddToClassList(this.anchor.name + "--trigger");

                this.Color = GraphEditorColor.defaultColor;

                return;
            }

            this.anchor.AddToClassList(this.anchor.name);
            this.Color = GraphEditorColor.GetColorForType(this.type);

            SetBorderColor(this.anchor, this.Color.bckColor);

            if (this.LinkElements.Count > 0)
                this.anchor.style.backgroundColor = this.Color.bckColor;
            else
                this.anchor.style.backgroundColor = GraphNodeElement.nodeContainerColor;
        }

        private static void SetBorderColor(VisualElement element, Color color)
        {
            element.style.borderBottomColor = element.style.borderTopColor =
                element.style.borderLeftColor = element.style.borderRightColor = color;
        }

        /// <inheritdoc/>
        public virtual void Delete()
        {
            this.LinkElements.Clear();

            this.RemoveFromHierarchy();
        }

        public Vector3 GetWorldAnchorCenter() => this.anchor.LocalToWorld(this.anchor.layout.size / 2f);

        /// <summary>
        /// Registers a link connected to this element.
        /// </summary>
        /// <param name="link"></param>
        internal void AddLink(GraphLinkElement link)
        {
            this.LinkElements.Add(link);

            this.DisplayInputField();

            SetAnchorColor();

            OnLayoutModified?.Invoke();
        }

        /// <summary>
        /// Unregisters a link no longer connected to this element.
        /// </summary>
        /// <param name="link"></param>
        internal void RemoveLink(GraphLinkElement link)
        {
            this.LinkElements.Remove(link);

            this.DisplayInputField();

            SetAnchorColor();

            OnLayoutModified?.Invoke();
        }

        /// <summary>
        /// Displays or not <see cref="input"/> according to the number of links and <see cref="anchorModel"/>
        /// </summary>
        private void DisplayInputField()
        {
            if (this.input is null || this.LinkElements is null)
                return;

            if (this.LinkElements.Count > 0)
            {
                if (this.anchorModel.ValueDisplayed)
                {
                    this.input.style.display = DisplayStyle.Flex;
                    this.input.SetEnabled(false);
                }
                else
                {
                    this.input.style.display = DisplayStyle.None;
                }
            }
            else
            {
                this.input.style.display = (this.anchorModel.ValueDisplayed || this.anchorModel.ValueInteractable) ? DisplayStyle.Flex : DisplayStyle.None;
                this.input.SetEnabled(this.anchorModel.ValueInteractable && this.anchorModel.AnchorType == AnchorType.ValueIn);
            }
        }

        /// <summary>
        /// Updates all <see cref="GraphLinkElement"/> connected to this element.
        /// </summary>
        internal void DrawLinks()
        {
            if (this.LinkElements is not null)
                foreach (GraphLinkElement link in this.LinkElements)
                {
                    link.Draw();
                }
        }

        /// <summary>
        /// Displays a flow feedback showing a value is being passed by the anchor.
        /// </summary>
        internal void DisplayFlow()
        {
            foreach (GraphLinkElement link in this.LinkElements)
            {
                link.DisplayFlowFeedback();
            }
        }

        #endregion
    }

    public class PinAnchorElement : GraphAnchorElement
    {
        public PinAnchorElement(Graph graph, GraphAnchor anchorModel, bool isOutput = false) : base(graph, anchorModel, isOutput)
        {
            //this.anchor.style.marginRight = isOutput ? -5 : 0;
            //this.anchor.style.marginLeft = isOutput ? 0 : -5;
        }

        //protected override async void SetAnchorColor()
        //{
        //    aw

        //    this.anchor.AddToClassList(Common.GraphEditorColor.stringColor);
        //    this.anchor.AddToClassList(this.anchor.name);
        //    await Task.Yield();
        //    await Task.Yield();

        //    this.Color = this.anchor.resolvedStyle.backgroundColor;
        //}

        protected override void CreateLabel() { }
    }
}
