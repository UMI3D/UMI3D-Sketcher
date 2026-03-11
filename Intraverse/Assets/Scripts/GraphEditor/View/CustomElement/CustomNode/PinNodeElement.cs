using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.CustomNode
{
    public class PinNodeElement : GraphNodeElement
    {
        private VisualElement inputContainer, outputContainer;

        public static readonly string nodeType = "Intraverse.GraphEditor.Controller.Node.PinNode";

        const string PIN_USS = "node-pin";
        const string PIN_LEFT_USS = "node-pin__Left";
        const string PIN_RIGHT_USS = "node-pin__Right";
        const string PIN_SELECTED_USS = "node-pin--selected";
        const string PIN_SPLIT_USS = "node-pin-split";

        public VisualElement Left { get; protected set; }
        public VisualElement Right { get; protected set; }

        public Vector3 tempLeft;
        public Vector3 tempRight;

        public override Vector3 SelectedPosition
        {
            get
            {
                if (this.LeftSlectedOnly)
                    return this.Left.transform.position;// this.tempLeft;
                if (this.RightSlectedOnly)
                    return this.Right.transform.position;// this.tempRight;
                return base.SelectedPosition;
            }
            set
            {
                if (this.LeftSlectedOnly)
                {
                    this.Left.transform.position = value;

                    Draw();
                }
                else if (this.RightSlectedOnly)
                {
                    this.Right.transform.position = value;

                    Draw();
                }
                else
                    base.SelectedPosition = value;
            }
        }

        public GraphAnchorElement LeftAnchor { get; protected set; }
        public GraphAnchorElement RightAnchor { get; protected set; }

        private MovePartManipulator leftManip;
        private MovePartManipulator rightManip;

        private LinkElement link;

        protected long minTimeStamp;

        private Color color;
        bool inited;
        public bool Split { get; protected set; }

        public bool LeftSlectedOnly { get; protected set; }
        public bool RightSlectedOnly { get; protected set; }

        public PinNodeElement(GraphElement graph, GraphNode nodeModel, IGraphWindow window) : base(graph, nodeModel, window)
        {
            this.style.position = Position.Absolute;
            this.style.maxWidth = StyleKeyword.Auto;

            this.link = new(20, false);
            this.link.style.display = DisplayStyle.None;
            this.link.DefaultColor = this.color;
            Insert(0, this.link);
        }

        protected override void GenerateVisualElement()
        {
            this.color = Color.HSVToRGB(UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0.5f, 0.8f));
            AddToClassList(PIN_USS);
            this.Left = GenerateContainer(true);
            this.Right = GenerateContainer(false);

            this.style.overflow = Overflow.Visible;
            this.style.flexDirection = FlexDirection.Row;
            this.style.width = 0;
            this.style.height = 0;
            this.style.backgroundColor = new Color(1, 0, 0, .5f);
        }

        VisualElement GenerateContainer(bool left)
        {
            var result = new VisualElement();

            var sub = new VisualElement();

            sub.style.backgroundColor = this.color;

            result.AddToClassList(left ? PIN_LEFT_USS : PIN_RIGHT_USS);

            Add(result);
            result.Add(sub);
            if (left)
                this.inputContainer = sub;
            else
                this.outputContainer = sub;
            return result;
        }

        protected override (VisualElement inputContainer, VisualElement outputContainer, VisualElement container) GenerateInputAndOutputContainer()
        {
            return (this.inputContainer, this.outputContainer, null);
        }

        protected override async void GenerateAnchors(List<GraphAnchor> modelAnchors, Dictionary<ulong, GraphAnchorElement> localAnchors, VisualElement anchorContainer, bool isOutput)
        {
            GraphAnchorElement element;
            bool isfirst = true;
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
                    element = isfirst
                        ? new PinAnchorElement(this.graph.Graph, anchor, this.window, isOutput)
                        : new GraphAnchorElement(this.graph.Graph, anchor, this.window);

                    if (isOutput)
                        element.AddToClassList("node-anchor--output");

                    this.graph.RegisterEntity(anchor, element);
                    localAnchors.Add(anchor.Id, element);

                    if (element is PinAnchorElement pin)
                    {
                        if (isOutput)
                            this.RightAnchor = pin;
                        else
                            this.LeftAnchor = pin;
                    }
                    else if (!isOutput)
                    {
                        element.OnSetData += OnSetData;
                        Action later = async () =>
                        {
                            await Task.Yield();
                            OnSetData(anchor);
                        };
                        later();
                    }
                }

                if (isfirst)
                    anchorContainer.Add(element);
                isfirst = false;
            }

            await Task.Yield();
            await Task.Yield();
            DrawLinks();

            // 2. Check if some anchors were deleted.
            foreach (ulong id in localAnchors.Keys.ToArray())
            {
                if (modelAnchors.Find(input => input.Id == id) is null)
                {
                    this.graph.UnregisterEntity(id);
                    localAnchors[id].Delete();
                    localAnchors.Remove(id);
                }
            }
        }

        /// <summary>
        /// Generates <see cref="VisualElement"/> for anchor and output anchors.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="nodeModel"></param>
        protected override void GenerateInputAndOutput()
        {
            GenerateAnchors(this.Model.Inputs, this.inputAnchors, this.inputContainer, false);
            GenerateAnchors(this.Model.Outputs, this.outputAnchors, this.outputContainer, true);

            CleanAnchors(this.Model.Inputs, this.inputAnchors);
            CleanAnchors(this.Model.Outputs, this.outputAnchors);
        }

        private void OnSetData(GraphEntity obj)
        {
            if (obj is GraphAnchor anchor)
            {
                switch (anchor.Name)
                {
                    case "split":
                        if (anchor.Value is bool b)
                        {
                            SwitchToSplit(b);
                        }

                        break;
                    case "left":
                        if (anchor.Value is Vector2 vl)
                        {
                            this.Left.transform.position = vl;
                            Draw();
                        }

                        break;
                    case "right":
                        if (anchor.Value is Vector2 vr)
                        {
                            this.Right.transform.position = vr;
                            Draw();
                        }

                        break;
                }
            }
        }

        public void Draw()
        {
            Vector3 left = this.Left.transform.position;
            Vector3 right = this.Right.transform.position;

            this.link.StartPoint = left;
            this.link.EndPoint = right;
        }

        public override void UnSelect()
        {
            if (!this.IsSelected)
                return;

            this.window.RemoveNodeFromSelection(this);
            this.IsSelected = false;
            this.LeftSlectedOnly = false;
            this.RightSlectedOnly = false;

            RemoveFromClassList(PIN_SELECTED_USS);

            this.link.style.display = DisplayStyle.None;
        }

        public void SelectOnSide(bool selectLeft, bool unselectAllOthers = true)
        {
            Select(unselectAllOthers);
            this.LeftSlectedOnly = selectLeft;
            this.RightSlectedOnly = !selectLeft;

            this.tempRight = this.Right.transform.position;
            this.tempLeft = this.Left.transform.position;
        }

        public override void Select(bool unselectAllOthers = true)
        {
            if (this.IsSelected)
                return;

            this.window.AddNodeToSelection(this, unselectAllOthers);
            this.IsSelected = true;
            this.LeftSlectedOnly = false;
            this.RightSlectedOnly = false;

            BringToFront();

            AddToClassList(PIN_SELECTED_USS);

            if (this.Split)
                this.link.style.display = DisplayStyle.Flex;
        }

        void Init()
        {
            if (this.inited && (this.leftManip != null || this.rightManip != null))
                return;

            UnityEngine.Debug.Assert(this.LeftAnchor != null);
            UnityEngine.Debug.Assert(this.RightAnchor != null);

            Action<bool> onMoved(VisualElement side, bool LeftSlectedOnly)
            {
                return (isComplete) =>
                {
                    if (!isComplete)
                    {
                        Draw();
                        return;
                    }

                    var positions = new List<(ulong, Vector2, string)>() { ((this.Model.Id, side.transform.position, LeftSlectedOnly ? "Left" : "Right")) };
#if UNITY_REFERENCES
                    Common.GraphEditor.controller.MoveNodesWithArg(this.graph.Id, positions);
#endif
                    Draw();
                };
            }

            ulong leftId = this.Model.Inputs[2].Id;
            ulong rightId = this.Model.Inputs[3].Id;

            this.leftManip = new MovePartManipulator(this.graph, this.Left, this.Right, this.LeftAnchor, onMoved(this.Left, true), CanManipulate);
            this.rightManip = new MovePartManipulator(this.graph, this.Right, this.Left, this.RightAnchor, onMoved(this.Right, false), CanManipulate);

            this.Left.AddManipulator(this.leftManip);
            this.Right.AddManipulator(this.rightManip);

            this.inited = true;
        }

        void SwitchToSplit(bool split)
        {
            if (!split)
                this.LeftSlectedOnly = this.RightSlectedOnly = false;

            this.Split = split;

            if (this.Split && this.IsSelected)
                this.link.style.display = DisplayStyle.Flex;
            else
                this.link.style.display = DisplayStyle.None;

            Init();

            this.leftManip.SetCanPerform(split);
            this.rightManip.SetCanPerform(split);

            if (split)
            {
                AddToClassList(PIN_SPLIT_USS);
                UnregisterCallback<PointerDownEvent>(OnPointerDown);
            }
            else
            {
                RemoveFromClassList(PIN_SPLIT_USS);
                RegisterCallback<PointerDownEvent>(OnPointerDown);
            }
        }

        private bool CanManipulate()
        {
            if (this.Split)
                Select();
            return this.Split;
        }

        private bool Onclick(int clickcount, long timeStamp, bool nextState)
        {
            if (clickcount == 2 && timeStamp > this.minTimeStamp)
            {
                this.minTimeStamp = timeStamp + 500;
                SetSplit(nextState);
                return true;
            }

            return false;
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.button == (int)MouseButton.LeftMouse)
            {
                Onclick(evt.clickCount, evt.timestamp, true);
            }
        }

        private async void SetSplit(bool split)
        {
            await Task.Yield();
            Common.GraphEditor.controller.SetNodeInputValue(this.graph.Id, this.Id, this.Model.Inputs[1].Id, ObjectSerializer.Serialize(split));
        }

        protected override void OnGeometryChanged(GeometryChangedEvent ev)
        {
        }

        protected override void AddManipulator() => this.AddManipulator(new PinManipulator(this.graph, this, this.window));

    }
}