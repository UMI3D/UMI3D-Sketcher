using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class MenuNodeView : AbstractXRStoriesNodeView
    {
        #region Fields

        private int nodeNumber;

        private string header;

        protected List<MenuOptionInformation> options = new List<MenuOptionInformation>();

        private bool showPreviousAnswers;
        private Label nodeTitleLabel;
        private Label headerPreview;
        private VisualElement optionPreviewContainer;
        private VisualElement outputPortContainer;

        #endregion

        #region Methods

        public MenuNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);

            if (information is MenuNodeInformation nodeInformation)
            {
                nodeNumber = nodeInformation.number;
                header = nodeInformation.currentHeaderSentence;
                options = nodeInformation.options;
                showPreviousAnswers = nodeInformation.showPreviousAnswers;

                headerPreview.text = header.Length > 40 ? header.Substring(0, 40) + "..." : header;

                optionPreviewContainer.Clear();

                //1. Remove ports which no longer exist.
                var tmp = new List<NodePortView>(outputPorts);
                for (int i = 0; i < tmp.Count; i++)
                {
                    MenuOptionInformation op = options.Find(op => System.Convert.ToUInt64(op.associatedPortId) == tmp[i].Id);
                    if (op == null)
                    {
                        tmp[i].DeleteAllConnections();
                        tmp[i].GetElement().RemoveFromHierarchy();
                        outputPorts.Remove(tmp[i]);
                    }
                }

                for (int i = 0; i < options.Count; i++)
                {
                    MenuOptionInformation op = options[i];

                    optionPreviewContainer.Add(new Label
                    {
                        text = i + ". " + (op.currentText.Length > 20 ? op.currentText.Substring(0, 20) + "..." : op.currentText),
                        style = { color = Color.white, height = 25
                        }
                    });

                    if (i >= outputPorts.Count)
                    {
                        VisualElement portElement = CreatePortElement();
                        outputPortContainer.Add(portElement);

                        outputPorts.Add(new NodePortView(System.Convert.ToUInt64(options[i].associatedPortId), this, portElement, NodePortType.Output));
                    }
                }

                if (outputPorts.Count > options.Count)
                {
                    for (int i = outputPorts.Count; i < options.Count; i++)
                    {
                        outputPorts.RemoveAt(i);
                    }
                }

                SetNodeHeight(options.Count);

                nodeTitleLabel.text = (this is QuizzNodeView ? "Quizz" : "Menu") + (string.IsNullOrEmpty(nodeInformation.currentTitleValue) ? "" : " - ") + nodeInformation.currentTitleValue;
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(MenuNodeView), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView>();

            headerPreview = element.Q<Label>("header-preview");

            optionPreviewContainer = element.Q<VisualElement>("option-preview-container");

            outputPortContainer = element.Q<VisualElement>("output-port-container");
            outputPortContainer.Clear();

            nodeTitleLabel = element.Q<Label>("node-title-label");

            if (information is MenuNodeInformation menuNodeInformation)
            {
                for (int i = 0; i < menuNodeInformation.options.Count; i++)
                {
                    VisualElement portElement = CreatePortElement();
                    outputPortContainer.Add(portElement);

                    outputPorts.Add(new NodePortView(0, this, portElement, NodePortType.Output));
                }

                SetNodeHeight(menuNodeInformation.options.Count);
            }
        }

        private void SetNodeHeight(int optionCount)
        {
            float baseHeight = 75 + optionCount * 25f;
            nodeContainer.style.height = baseHeight;
            element.style.height = baseHeight + 20;

            for (int i = 0; i < outputPortContainer.childCount; i++)
            {
                outputPortContainer.ElementAt(i).style.top = i * 25;
                outputPortContainer.ElementAt(i).style.right = 2;
            }
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="inspectorElement"></param>
        public override void BindInspectorElementToData(VisualElement inspectorElement)
        {
            base.BindInspectorElementToData(inspectorElement);

            var nodeNumber = new CustomFloatField(inspectorElement.Q<TextField>("node-number-field"));
            nodeNumber.SetValue(this.nodeNumber);
            nodeNumber.OnValueChanged += (v, addUndoAction) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetMenuNodeNumberMessage { number = (int)v });

            TextField headerField = inspectorElement.Q<TextField>("header-field");
            headerField.SetValueWithoutNotify(header);
            headerField.RegisterCallback<FocusOutEvent>(e => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetMenuNodeHeadingMessage { heading = headerField.value }));

            if (inspectorElement.Q<Toggle>("show-answer-toggle") != null)
            {
                var showAnswerToggle = new CustomToggleField(inspectorElement.Q<Toggle>("show-answer-toggle"));
                showAnswerToggle.SetValue(showPreviousAnswers);
                showAnswerToggle.OnValueChanged += (val) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetMenuNodeShowPreviousAnswers { show = val });
            }

            VisualElement optionContainer = inspectorElement.Q<VisualElement>("option-container");
            optionContainer.Clear();

            for (int i = 0; i < options.Count; i++)
            {
                optionContainer.Add(CreateInspectorOptionEntry(options[i], i));
            }

            Button addNewOptionBtn = inspectorElement.Q<Button>("add-new-option-btn");
            addNewOptionBtn.clickable.clicked += () => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new AddOptionMenuNodeMessage());
        }

        protected virtual VisualElement CreateInspectorOptionEntry(MenuOptionInformation op, int id)
        {
            var entry = new VisualElement();
            entry.style.flexDirection = FlexDirection.Row;
            entry.style.alignItems = Align.Center;

            var optionText = new TextField { value = op.currentText };
            optionText.RegisterCallback<FocusOutEvent>(e =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new EditMenuNodeOption
                {
                    option = new MenuOptionInformation
                    {
                        number = id,
                        textId = op.textId,
                        currentText = optionText.value,
                        associatedPortId = op.associatedPortId
                    }
                });
            });
            optionText.AddToClassList("node-text-field-inspector");
            optionText.style.flexGrow = 1;
            entry.style.paddingRight = 25;
            entry.style.marginBottom = 5;
            entry.Add(optionText);

            var removeOptionBtn = new Button { text = System.Convert.ToChar(215).ToString() };
            removeOptionBtn.style.width = 20;
            removeOptionBtn.style.height = 20;
            removeOptionBtn.style.position = Position.Absolute;
            removeOptionBtn.style.right = 0;
            removeOptionBtn.AddToClassList("default-button");
            removeOptionBtn.clickable.clicked += () => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new RemoveOptionMenuNodeMessage { optionNumber = id });

            entry.Add(removeOptionBtn);

            return entry;
        }

        private VisualElement CreatePortElement()
        {
            var elt = new VisualElement();
            elt.AddToClassList("node-port");
            elt.AddToClassList("node-port-output");

            return elt;
        }

        #endregion
    }
}
