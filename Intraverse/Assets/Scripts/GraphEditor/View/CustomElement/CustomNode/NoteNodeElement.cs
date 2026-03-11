using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.CustomNode
{
    public class NoteNodeElement : GraphNodeElement
    {
        private TextField headerField;

        public NoteNodeElement(GraphElement graph, GraphNode nodeModel) : base(graph, nodeModel)
        {
            WaitToSendBack();
        }

        private async void WaitToSendBack()
        {
            await Task.Yield();

            SendToBack();
        }

        protected override void GenerateVisualElement()
        {
            this.AddToClassList(NODE_CONTAINER_CLASS);
            this.style.overflow = Overflow.Hidden;

            this.nodeHeader = new VisualElement { name = "node__header" };
            this.Add(this.nodeHeader);

            this.style.backgroundColor = new Color(1, 1, 1, .1f);
            this.style.minWidth = 150;
            this.style.minHeight = 50;

            this.headerField = new()
            {
                value = "Note",
                multiline = true
            };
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
                Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[1].Id, GraphObjectSerializer.TrySerialize(this.localBound.size));
            });
            this.nodeHeader.Add(this.headerField);

            var nodeSubContainer = new VisualElement { name = "node__subcontainer" };
            nodeSubContainer.style.marginBottom = 0;
            nodeSubContainer.style.minHeight = 15;
            nodeSubContainer.style.flexGrow = 1;
            nodeSubContainer.AddToClassList(nodeSubContainer.name);
            this.Add(nodeSubContainer);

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
                Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[1].Id, GraphObjectSerializer.TrySerialize(this.localBound.size));
            }));

            var arrowElement = new ArrowElement();
            arrowElement.style.color = new Color(42 / 255f, 42 / 255f, 42 / 255f);
            arrowElement.transform.rotation = Quaternion.Euler(0, 0, 45);
            arrowElement.style.width = 8;
            arrowElement.style.height = 10;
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
                    GraphAnchorElement anchorElt = new(this.graph.Graph, input);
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

            string header = GraphObjectSerializer.TryDeserialize<string>(node.Inputs[0].Type, node.Inputs[0].SerializedValue);
            this.headerField.SetValueWithoutNotify(header);

            Vector2 size = GraphObjectSerializer.TryDeserialize<Vector2>(node.Inputs[1].Type, node.Inputs[1].SerializedValue);
            this.style.width = size.x;
            this.style.height = size.y;
        }

        public override void UnSelect()
        {
            base.UnSelect();
            SendToBack();
        }

        public override void Select(bool unselectAllOthers = true)
        {
            base.Select(unselectAllOthers);
            SendToBack();
        }

        protected override void OnGeometryChanged(GeometryChangedEvent ev)
        {
        }

        private class ResizeNoteNodeManipulator : MouseManipulator
        {
            private bool isActive = false;

            private Vector2 start;

            private Action onResize;

            private VisualElement graph, node;

            public ResizeNoteNodeManipulator(VisualElement graph, VisualElement node, Action onResize)
            {
                this.graph = graph;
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

                    if (GraphWindow.Instance.IsSnapModeEnabled)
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