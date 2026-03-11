using dtm.graph;
using dtm.process.localization;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Menu node")]
    public class MenuNode : AbstractXRStoriesNode
    {
        #region Fields

        /// <summary>
        /// NUmber of the menu/quizz.
        /// </summary>
        private int number;

        /// <summary>
        /// Heading of the node;
        /// </summary>
        protected LocalizedString headerSentence;

        protected List<MenuOption> options = new List<MenuOption>();

        private bool showPreviousAnswers = true;

        #endregion

        #region Methods

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public MenuNode(GraphModel graph, Vector2 position, bool sendNodeCreatedEvent) : base(graph, position, sendNodeCreatedEvent)
        {
            headerSentence = new LocalizedString((this is QuizzNode ? "Quizz" : "Menu") + "_" + Id + "_header");
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        public MenuNode(GraphModel graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        protected override void SetNodeInformation(AbstractGraphNodeInformation information, bool isForUI)
        {
            base.SetNodeInformation(information, isForUI);

            if (information is MenuNodeInformation menuNodeInformation)
            {
                menuNodeInformation.number = number;
                if (isForUI)
                {
                    menuNodeInformation.currentHeaderSentence = headerSentence != null ? headerSentence.GetValue(LocalizedStringManager.GetCurrentLanguage()) : string.Empty;
                }

                menuNodeInformation.headerSentenceId = headerSentence != null ? headerSentence.Id : -1;
                menuNodeInformation.showPreviousAnswers = showPreviousAnswers;

                var optionsInfo = new List<MenuOptionInformation>();

                foreach (MenuOption op in options)
                {
                    optionsInfo.Add(op.GetInformation(isForUI));
                }

                menuNodeInformation.options = optionsInfo;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);

            if (information is MenuNodeInformation menuNodeInformation)
            {
                if (menuNodeInformation.headerSentenceId != -1)
                {
                    headerSentence = LocalizedStringManager.GetLocalizedString(menuNodeInformation.headerSentenceId);
                    Debug.Assert(headerSentence != null);
                }
                else
                {
                    headerSentence = new LocalizedString((this is QuizzNode ? "Quizz" : "Menu") + "_" + Id + "_header");
                }

                SetOptions(menuNodeInformation.options);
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
                case SetXRStoriesNodeTitleMessage msg:
                    UpdateOptionNames();
                    break;
                case SetMenuNodeNumberMessage setMenuNodeNumberMessage:
                    this.number = setMenuNodeNumberMessage.number;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetMenuNodeHeadingMessage setMenuNodeHeadingMessage:
                    this.headerSentence.SetValue(LocalizedStringManager.GetCurrentLanguage(), setMenuNodeHeadingMessage.heading);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case EditMenuNodeOption editMenuNodeOption:
                    options[editMenuNodeOption.option.number].SetParameterFromData(editMenuNodeOption.option, false);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetMenuNodeShowPreviousAnswers setMenuNodeShowPreviousAnswers:
                    showPreviousAnswers = setMenuNodeShowPreviousAnswers.show;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case AddOptionMenuNodeMessage addOptionMEnuNodeMessage:
                    var port = new NodePort(this, NodePortType.Output, false);
                    outputPorts.Add(port);

                    MenuOption option;

                    string name = (this is QuizzNode ? "Quizz" : "Menu") + "_" + Id + "_answer_" + options.Count;

                    if (this is QuizzNode)
                    {
                        option = new QuizzOption(this, name, port);
                    }
                    else
                    {
                        option = new MenuOption(this, name, port);
                    }

                    options.Add(option);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case RemoveOptionMenuNodeMessage removeOptionMenuNode:
                    outputPorts[removeOptionMenuNode.optionNumber].DeleteAllConnections();

                    outputPorts.RemoveAt(removeOptionMenuNode.optionNumber);
                    options[removeOptionMenuNode.optionNumber].Clear();
                    options.RemoveAt(removeOptionMenuNode.optionNumber);

                    UpdateOptionNames();

                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                default:
                    break;
            }
        }

        private void SetOptions(List<MenuOptionInformation> optionsInfo)
        {
            options.Clear();
            foreach (MenuOptionInformation op in optionsInfo)
            {
                if (op is QuizzOptionInformation quizzInfo)
                    options.Add(new QuizzOption(this, quizzInfo));
                else
                    options.Add(new MenuOption(this, op));
            }
        }

        private void UpdateOptionNames()
        {
            for (int i = 0; i < options.Count; i++)
            {
                options[i].text.Name = (this is QuizzNode ? "Quizz" : "Menu") + "_" + Id + "_answer_" + i;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort>();

            if (information is MenuNodeInformation menuNodeInformation)
            {
                foreach (MenuOptionInformation op in menuNodeInformation.options)
                {
                    outputPorts.Add(new NodePort(this, NodePortType.Output, false));
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new MenuNode(this.graph as GoalGraphModel, this.position, false);
            clone.title.Clear();
            clone.headerSentence.Clear();

            clone.SetParametersFromInformation(GetInformation());
            clone.InitPorts(GetInformation());

            for (int i = 0; i < options.Count; i++)
            {
                clone.options[i].SetAssociatedPort(clone.outputPorts[i]);
                clone.options[i].text = options[i].text.Clone("Menu_" + clone.Id + "_answer_" + i);
            }


            clone.title = this.title.Clone("QuizzNode_" + clone.Id + "_title");
            clone.headerSentence = this.headerSentence.Clone("Quizz_" + clone.Id + "_header");

            return clone;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var info = new MenuNodeInformation();
            SetNodeInformation(info, false);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformationForUI()
        {
            var info = new MenuNodeInformation();
            SetNodeInformation(info, true);

            return info;
        }

        protected override void Clear()
        {
            base.Clear();

            headerSentence?.Clear();

            foreach (MenuOption op in options)
                op.Clear();
        }

        #endregion
    }

    #region Message 

    public class MenuNodeInformation : XRStoriesNodeInformation
    {
        public int number = 0;

        public int headerSentenceId = -1;

        public string currentHeaderSentence = string.Empty;

        public List<MenuOptionInformation> options = new List<MenuOptionInformation>();

        public bool showPreviousAnswers = true;
    }

    public class SetMenuNodeNumberMessage : ProcessNodeMessage
    {
        public int number = 0;
    }

    public class SetMenuNodeHeadingMessage : ProcessNodeMessage
    {
        public string heading = string.Empty;
    }

    public class EditMenuNodeOption : ProcessNodeMessage
    {
        public MenuOptionInformation option;
    }

    public class AddOptionMenuNodeMessage : ProcessNodeMessage
    {

    }

    public class RemoveOptionMenuNodeMessage : ProcessNodeMessage
    {
        public int optionNumber;
    }

    public class SetMenuNodeShowPreviousAnswers : ProcessNodeMessage
    {
        public bool show = false;
    }

    #endregion
}