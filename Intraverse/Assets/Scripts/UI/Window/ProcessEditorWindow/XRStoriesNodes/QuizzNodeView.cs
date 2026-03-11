using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class QuizzNodeView : MenuNodeView
    {
        #region Fields

        public override string selectionClassName { get; } = "node-selected-green-random";

        private bool randomAnswser;

        private bool doNotRepeatWrongAnswers = false;

        private bool showCorrection = false;

        private bool showPreviousAnswers = false;

        private string validationLabel;

        #endregion

        #region Methods

        public QuizzNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);

            if (information is QuizzNodeInformation nodeInformation)
            {
                randomAnswser = nodeInformation.randomAnswer;
                doNotRepeatWrongAnswers = nodeInformation.doNotRepeatWrongAnswers;
                showCorrection = nodeInformation.showCorrection;
                showPreviousAnswers = nodeInformation.showPreviousAnswers;

                validationLabel = nodeInformation.currentValidationLabel;
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(QuizzNodeView), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            base.InitViewAndParameters(information);

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="inspectorElement"></param>
        public override void BindInspectorElementToData(VisualElement inspectorElement)
        {
            base.BindInspectorElementToData(inspectorElement);

            var randownAnswerToggle = new CustomToggleField(inspectorElement.Q<Toggle>("random-answer-toggle"));
            randownAnswerToggle.SetValue(randomAnswser);
            randownAnswerToggle.OnValueChanged += (val) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetQuizzNodeRandomAnswer { randomAnswer = val });

            var doNotRepeat = new CustomToggleField(inspectorElement.Q<Toggle>("do-not-repeat-toggle"));
            doNotRepeat.SetValue(doNotRepeatWrongAnswers);
            doNotRepeat.OnValueChanged += (val) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetQuizzNodeDoNotRepeatWrongAnswers { doNotRepeatWrongAnswers = val });


            var showCorrectionToggle = new CustomToggleField(inspectorElement.Q<Toggle>("show-correction-toggle"));
            showCorrectionToggle.SetValue(showCorrection);
            showCorrectionToggle.OnValueChanged += (val) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetQuizzNodeShowCorrection { showCorrection = val });

            TextField validationLabelField = inspectorElement.Q<TextField>("validation-label-field");
            validationLabelField.SetValueWithoutNotify(validationLabel);
            validationLabelField.RegisterCallback<FocusOutEvent>(e => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetQuizzNodeValidationLabel { value = validationLabelField.value }));
        }

        protected override VisualElement CreateInspectorOptionEntry(MenuOptionInformation op, int id)
        {
            var quizzInfo = op as QuizzOptionInformation;
            Debug.Assert(quizzInfo != null);

            var entry = new VisualElement();
            entry.style.flexDirection = FlexDirection.Column;
            entry.style.alignItems = Align.Center;
            entry.AddToClassList("option-entry");

            var firstSubEntry = new VisualElement();
            firstSubEntry.style.flexDirection = FlexDirection.Row;
            firstSubEntry.style.alignItems = Align.Center;
            firstSubEntry.style.flexGrow = 1;
            entry.Add(firstSubEntry);

            //Text input
            var optionText = new TextField { value = op.currentText };
            optionText.RegisterCallback<FocusOutEvent>(e =>
            {
                quizzInfo.currentText = optionText.value;
                quizzInfo.number = id;
                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new EditMenuNodeOption
                {
                    option = quizzInfo
                });
            });


            optionText.AddToClassList("node-text-field-inspector");
            optionText.style.flexGrow = 1;
            firstSubEntry.style.paddingRight = 25;
            firstSubEntry.Add(optionText);

            // Remove input
            var removeOptionBtn = new Button { text = System.Convert.ToChar(215).ToString() };
            removeOptionBtn.style.width = 20;
            removeOptionBtn.style.height = 20;
            removeOptionBtn.style.position = Position.Absolute;
            removeOptionBtn.style.right = 0;
            removeOptionBtn.AddToClassList("default-button");
            removeOptionBtn.clickable.clicked += () => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new RemoveOptionMenuNodeMessage { optionNumber = id });
            firstSubEntry.Add(removeOptionBtn);


            var secondSubEntry = new VisualElement();
            secondSubEntry.style.flexGrow = 1;
            secondSubEntry.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
            entry.Add(secondSubEntry);

            // Is good answer toggle
            var isCorrectToggle = new Toggle("Correct");
            isCorrectToggle.style.marginLeft = 0;
            Label toggeLabel = isCorrectToggle.Q<Label>();
            toggeLabel.style.width = new StyleLength(new Length(40, LengthUnit.Percent));
            toggeLabel.style.minWidth = 0;
            toggeLabel.style.paddingLeft = 0;
            isCorrectToggle.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
            isCorrectToggle.Q<Label>().style.color = new Color(0.69f, 0.69f, 0.69f);
            secondSubEntry.Add(isCorrectToggle);
            var isCorrectCustomToggle = new CustomToggleField(isCorrectToggle);
            isCorrectCustomToggle.SetValue(quizzInfo.isCorrect);
            isCorrectCustomToggle.OnValueChanged += val =>
            {
                quizzInfo.isCorrect = val;
                quizzInfo.number = id;
                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new EditMenuNodeOption
                {
                    option = quizzInfo
                });
            };

            //Score input
            var scoreInput = new TextField("Score");
            scoreInput.style.width = new StyleLength(new Length(100, LengthUnit.Percent));
            scoreInput.AddToClassList("node-text-field-inspector");
            secondSubEntry.Add(scoreInput);
            var scoreCustomInput = new CustomFloatField(scoreInput);
            scoreCustomInput.SetValue(quizzInfo.score);
            scoreCustomInput.OnValueChanged += (val, addUndo) =>
            {
                quizzInfo.score = val;
                quizzInfo.number = id;
                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new EditMenuNodeOption
                {
                    option = quizzInfo
                });
            };

            //Thumbnail input
            CustomAssetInput thumbnailInput = (Resources.Load("CustomElements/customAssetInputNode") as VisualTreeAsset).Instantiate().Q<CustomAssetInput>();
            thumbnailInput.style.marginTop = 5;
            entry.Add(thumbnailInput);
            thumbnailInput.SetUp("Thumbnail", CheckIResourceAllowed);
            var resourceThumbnail = AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
            {
                if (asset is ResourceItem item)
                    if (item.Id == quizzInfo.thumbnailId)
                        return true;
                    else
                        return false;
                else
                    return false;
            }) as ResourceItem;

            thumbnailInput.SetValueWithoutNotify(resourceThumbnail);
            thumbnailInput.OnValueChanged += (resource) =>
            {
                quizzInfo.thumbnailId = (resource as ResourceItem)?.Id ?? "";
                quizzInfo.number = id;

                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new EditMenuNodeOption
                {
                    option = quizzInfo
                });
            };


            return entry;
        }


        private bool CheckIResourceAllowed(IDragForAssetInput item)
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

        #endregion
    }
}
