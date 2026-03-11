using DigitalTwinMaker.Connector;
using dtm.graph;
using dtm.process.localization;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Quizz node")]
    public class QuizzNode : MenuNode
    {
        #region Fields

        private bool randomAnswer = false;

        private bool doNotRepeatWrongAnswers = false;

        private bool showCorrection = false;

        private LocalizedString validationLabel;

        #endregion

        #region Methods

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public QuizzNode(GraphModel graph, Vector2 position, bool sendNodeCreatedEvent) : base(graph, position, sendNodeCreatedEvent)
        {
            validationLabel = new LocalizedString("Quizz_" + Id + "_validation_label");

            PlayAPI.onResourceDeleted.AddListener(OnResourceDeleted);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        public QuizzNode(GraphModel graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            PlayAPI.onResourceDeleted.AddListener(OnResourceDeleted);
        }

        private void OnResourceDeleted(ResourceInformation info)
        {
            bool found = false;

            foreach (MenuOption op in options)
            {
                if ((op as QuizzOption).thumbnail == info)
                {
                    (op as QuizzOption).thumbnail = null;
                    found = true;
                }
            }

            if (found)
            {
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var info = new QuizzNodeInformation
            {
                randomAnswer = randomAnswer,
                doNotRepeatWrongAnswers = doNotRepeatWrongAnswers,
                showCorrection = showCorrection,
                validationLabelId = validationLabel != null ? validationLabel.Id : -1,
            };

            SetNodeInformation(info, false);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformationForUI()
        {
            var info = GetInformation() as QuizzNodeInformation;

            SetNodeInformation(info, true);

            info.currentValidationLabel = validationLabel != null ? validationLabel.GetValue(LocalizedStringManager.GetCurrentLanguage()) : string.Empty;

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);

            if (information is QuizzNodeInformation quizzNodeInformation)
            {
                randomAnswer = quizzNodeInformation.randomAnswer;
                doNotRepeatWrongAnswers = quizzNodeInformation.doNotRepeatWrongAnswers;
                showCorrection = quizzNodeInformation.showCorrection;
                validationLabel = LocalizedStringManager.GetLocalizedString(quizzNodeInformation.validationLabelId);
                Debug.Assert(validationLabel != null);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            base.ReceiveMessage(message);

            switch (message)
            {
                case SetQuizzNodeRandomAnswer setQuizzNodeRandomAnswer:
                    randomAnswer = setQuizzNodeRandomAnswer.randomAnswer;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetQuizzNodeDoNotRepeatWrongAnswers setQuizzNodeDoNotRepeatWrongAnswers:
                    doNotRepeatWrongAnswers = setQuizzNodeDoNotRepeatWrongAnswers.doNotRepeatWrongAnswers;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetQuizzNodeShowCorrection setQuizzNodeShowCorrection:
                    showCorrection = setQuizzNodeShowCorrection.showCorrection;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetQuizzNodeValidationLabel setQuizzNodeValidationLabel:
                    validationLabel.SetValue(LocalizedStringManager.GetCurrentLanguage(), setQuizzNodeValidationLabel.value);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                default:
                    break;
            }
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new QuizzNode(this.graph as GoalGraphModel, this.position, false);
            clone.title.Clear();
            clone.headerSentence.Clear();
            clone.validationLabel.Clear();

            clone.SetParametersFromInformation(GetInformation());
            clone.InitPorts(GetInformation());

            for (int i = 0; i < options.Count; i++)
            {
                clone.options[i].SetAssociatedPort(clone.outputPorts[i]);
                clone.options[i].text = options[i].text.Clone("Quizz_" + clone.Id + "_answer_" + i);
            }


            clone.title = this.title.Clone("QuizzNode_" + clone.Id + "_title");
            clone.headerSentence = this.headerSentence.Clone("Quizz_" + clone.Id + "_header");
            clone.validationLabel = this.validationLabel.Clone("Quizz_" + clone.Id + "_validation_label");

            return clone;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            base.Clear();

            validationLabel?.Clear();

            PlayAPI.onResourceDeleted.RemoveListener(OnResourceDeleted);
        }

        #endregion
    }

    public class QuizzNodeInformation : MenuNodeInformation
    {
        public bool randomAnswer = false;

        public bool doNotRepeatWrongAnswers = false;

        public bool showCorrection = false;

        public int validationLabelId;

        public string currentValidationLabel;
    }

    public class SetQuizzNodeRandomAnswer : ProcessNodeMessage
    {
        public bool randomAnswer = false;
    }

    public class SetQuizzNodeDoNotRepeatWrongAnswers : ProcessNodeMessage
    {
        public bool doNotRepeatWrongAnswers = false;
    }

    public class SetQuizzNodeShowCorrection : ProcessNodeMessage
    {
        public bool showCorrection = false;
    }

    public class SetQuizzNodeValidationLabel : ProcessNodeMessage
    {
        public string value;
    }
}