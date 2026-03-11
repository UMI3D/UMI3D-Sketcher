#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement.CustomElement;
using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.CustomNode
{
    public class NoteNodeElement : GraphNodeElement
    {
        private TextField headerField;

        private GenericColorField colorField;

        private const float BACKGROUND_OPACITY = .25f;

        public NoteNodeElement(GraphElement graph, GraphNode nodeModel, IGraphWindow window) : base(graph, nodeModel, window)
        {
            this.MoveNodesInside = true;

            WaitToSendBack();
        }

        private async void WaitToSendBack()
        {
            await Task.Yield();

            SendToBack();
        }

        protected override void GenerateVisualElement()
        {
            AddToClassList(NODE_CONTAINER_CLASS);
            this.style.overflow = Overflow.Hidden;

            this.nodeHeader = new VisualElement { name = "node__header" };
            this.nodeHeader.style.flexDirection = FlexDirection.Row;
            this.nodeHeader.style.marginTop = 2;
            Add(this.nodeHeader);

            this.style.backgroundColor = new Color(1, 1, 1, .2f);
            this.style.minWidth = 150;
            this.style.minHeight = 50;
            this.style.maxWidth = StyleKeyword.Auto;

            this.headerField = new()
            {
                value = "Note",
                multiline = true
            };
            this.headerField.style.flexGrow = 1;
            this.headerField.RegisterCallback<FocusInEvent>(e =>
            {
                this.style.minHeight = this.resolvedStyle.height;
                this.style.height = StyleKeyword.Auto;
            });
            this.headerField.RegisterCallback<FocusOutEvent>(e =>
            {
                this.style.minHeight = 50;
                this.style.height = this.resolvedStyle.height;

                Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[0].Id, this.headerField.value);
                Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[1].Id, ObjectSerializer.Serialize(this.localBound.size));
            });
            this.nodeHeader.Add(this.headerField);

            this.colorField = new();
            this.colorField.style.maxWidth = this.colorField.style.minWidth = 25;
            this.colorField.style.maxHeight = 25;
            this.colorField.OnValueChanged += c =>
            {
                Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[2].Id, ObjectSerializer.Serialize(c));
            };
            this.nodeHeader.Add(this.colorField);

            var nodeSubContainer = new VisualElement { name = "node__subcontainer" };
            nodeSubContainer.style.marginBottom = 0;
            nodeSubContainer.style.minHeight = 15;
            nodeSubContainer.style.flexGrow = 1;
            nodeSubContainer.AddToClassList(nodeSubContainer.name);
            Add(nodeSubContainer);

            VisualElement arrowContainer = new();
            arrowContainer.style.position = Position.Absolute;
            arrowContainer.style.minWidth = 15;
            arrowContainer.style.minHeight = 15;
            arrowContainer.style.bottom = 0;
            arrowContainer.style.right = 0;
            arrowContainer.style.flexDirection = FlexDirection.ColumnReverse;
            arrowContainer.style.alignItems = Align.FlexEnd;
            arrowContainer.AddManipulator(new ResizeNoteNodeManipulator(this.graph, this, () =>
            {
                Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[1].Id, ObjectSerializer.Serialize(this.localBound.size));
            }, this.window));

            var arrowElement = new ArrowElement();
            arrowElement.AddToClassList("note-node__anchor");
            arrowElement.transform.rotation = Quaternion.Euler(0, 0, 45);
            arrowContainer.Add(arrowElement);

            nodeSubContainer.Add(arrowContainer);

            GenerateInputAndOutput();

            WaitToSendBack();
        }

        protected override void GenerateInputAndOutput()
        {
            foreach (GraphAnchor input in this.Model.Inputs)
            {
                if (!this.inputAnchors.ContainsKey(input.Id))
                {
                    GraphAnchorElement anchorElt = new(this.graph.Graph, input, this.window);
                    this.inputAnchors[input.Id] = anchorElt;
                    this.graph.RegisterEntity(input, anchorElt);
                }
            }
        }

        public override void SetData(GraphEntity entity)
        {
            if (entity is not GraphNode node)
                return;

            this.Model = node;
            this.transform.position = this.graph.LocalPositionFromCenterToLocal(this.Model.Position);

            string header = ObjectSerializer.Deserialize<string>(node.Inputs[0].SerializedValue);
            this.headerField.SetValueWithoutNotify(header);

            Vector2 size = ObjectSerializer.Deserialize<Vector2>(node.Inputs[1].SerializedValue);
            this.style.width = size.x;
            this.style.height = size.y;

            Color bck = ObjectSerializer.Deserialize<Color>(node.Inputs[2].SerializedValue);
            this.colorField.SetValueWithoutNotify(bck);
            bck.a = BACKGROUND_OPACITY;
            this.style.backgroundColor = bck;
        }

        protected override void UnSelectPositionFeedback() => SelectPositionFeedback();

        protected override void SelectPositionFeedback() => SendToBack();

        protected override void OnGeometryChanged(GeometryChangedEvent ev)
        {
        }

        private class ResizeNoteNodeManipulator : MouseManipulator
        {
            private bool isActive = false;

            private Vector2 start;

            private readonly Action onResize;

            private readonly VisualElement graph, node;

            private readonly IGraphWindow window;

            public ResizeNoteNodeManipulator(VisualElement graph, VisualElement node, Action onResize, IGraphWindow window)
            {
                this.graph = graph;
                this.window = window;
                this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
                this.node = node;
                this.onResize = onResize;
            }

            protected override void RegisterCallbacksOnTarget()
            {
                this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
                this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
                this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
            }

            protected override void UnregisterCallbacksFromTarget()
            {
                this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
                this.target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
                this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
            }

            private void OnMouseDown(MouseDownEvent e)
            {
                if (this.isActive)
                    return;

                if (CanStartManipulation(e))
                {
                    this.target.SendToBack();
                    this.target.CaptureMouse();

                    e.StopPropagation();

                    this.isActive = true;

                    this.start = this.graph.WorldToLocal(this.node.worldBound.position);
                }
            }

            private void OnMouseMove(MouseMoveEvent e)
            {
                if (this.isActive && this.target.HasMouseCapture())
                {
                    e.StopPropagation();

                    Vector2 mousePos = this.graph.WorldToLocal(e.mousePosition);

                    if (this.window.IsSnapModeEnabled)
                    {
                        this.node.style.width = ((int)((mousePos.x - this.start.x) / GraphWindow.SNAP_GRID_INCREMENT)) * GraphWindow.SNAP_GRID_INCREMENT;
                        this.node.style.height = ((int)((mousePos.y - this.start.y) / GraphWindow.SNAP_GRID_INCREMENT)) * GraphWindow.SNAP_GRID_INCREMENT;
                    }
                    else
                    {
                        this.node.style.width = mousePos.x - this.start.x;
                        this.node.style.height = mousePos.y - this.start.y;
                    }
                }
            }

            private void OnMouseUp(MouseUpEvent e)
            {
                if (!this.isActive)
                    return;

                this.onResize?.Invoke();

                this.isActive = false;

                this.target.ReleaseMouse();

                e.StopPropagation();
            }
        }
    }
}
#endif