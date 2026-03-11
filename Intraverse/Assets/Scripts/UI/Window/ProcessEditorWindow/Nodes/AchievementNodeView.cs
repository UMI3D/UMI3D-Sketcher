using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using dtm.process.variable;
using System.Collections.Generic;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class AchievementNodeView : AbstractProcessNodeView, IEditableInInspector
    {
        #region Fields

        private string achievementName;
        private TextField achivementNameField;
        private MedalType medal;
        private VisualElement medalPreview;
        private CustomDropdownMenu<ulong> associatedScoreDropdown;
        private ulong associatedScoreId = 0;
        private CustomToggleField forAllUsersToggle;
        private bool forAllUsers;
        private bool isMenuOpen = false;

        public override string selectionClassName { get; } = "node-selected-yellow";
        public VisualTreeAsset InspectorTreeAsset { get; set; }

        #endregion

        public AchievementNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            if (information is AchievementNodeInformation)
            {
                SetParametersFromInformation(information);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(AchievementNode), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView>();

            medalPreview = element.Q<VisualElement>("medal-preview");
            Button chooseMedalButton = element.Q<Button>("choose-medal-button");
            VisualElement chooseMedalContainer = element.Q<VisualElement>("choose-medal-container");
            chooseMedalContainer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.button == 0)
                {
                    chooseMedalContainer.Hide();
                    isMenuOpen = false;
                    e.StopPropagation();
                }
            });

            Button chooseGoldButton = element.Q<Button>("choose-gold-medal-btn");
            chooseGoldButton.clickable.clicked += () =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementMedalTypeMessage { medalType = MedalType.Gold });
                chooseMedalContainer.Hide();
                isMenuOpen = false;
            };

            Button chooseSilverButton = element.Q<Button>("choose-silver-medal-btn");
            chooseSilverButton.clickable.clicked += () =>
            {
                if (medal != MedalType.Silver)
                    SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementMedalTypeMessage { medalType = MedalType.Silver });
                chooseMedalContainer.Hide();
                isMenuOpen = false;
            };

            Button chooseBronzeButton = element.Q<Button>("choose-bronze-medal-btn");
            chooseBronzeButton.clickable.clicked += () =>
            {
                if (medal != MedalType.Bronze)
                    SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementMedalTypeMessage { medalType = MedalType.Bronze });
                chooseMedalContainer.Hide();
                isMenuOpen = false;
            };

            Button chooseErrorButton = element.Q<Button>("choose-error-medal-btn");
            chooseErrorButton.clickable.clicked += () =>
            {
                if (medal != MedalType.Error)
                    SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementMedalTypeMessage { medalType = MedalType.Error });
                chooseMedalContainer.Hide();
                isMenuOpen = false;
            };

            chooseMedalButton.clickable.clicked += () =>
            {
                if (!isMenuOpen)
                {
                    chooseMedalContainer.Display();
                }
                else
                {
                    chooseMedalContainer.Hide();
                }

                isMenuOpen = !isMenuOpen;
            };

            chooseMedalContainer.Hide();
            isMenuOpen = false;


            achivementNameField = element.Q<TextField>("achievement-name-field");

            achivementNameField.RegisterCallback<FocusOutEvent>(e =>
            {
                if (achivementNameField.value != achievementName)
                    SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementNameMessage { achievementName = achivementNameField.value });
            });
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            var achievementInfo = information as AchievementNodeInformation;
            if (achievementInfo != null)
            {
                this.achievementName = achievementInfo.achievementName;
                this.achivementNameField.SetValueWithoutNotify(string.IsNullOrEmpty(this.achievementName) ? "Name" : this.achievementName);
                SetMedal(achievementInfo.medal);

                this.associatedScoreId = System.Convert.ToUInt64(achievementInfo.associatedScoreId);
                this.forAllUsers = achievementInfo.forAllUsers;
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(AchievementNode), information.GetType());
            }
        }

        private void SetMedal(MedalType medal)
        {
            this.medal = medal;
            medalPreview.ClearClassList();
            switch (medal)
            {
                case MedalType.Gold:
                    medalPreview.AddToClassList("gold-medal-bck");
                    break;
                case MedalType.Silver:
                    medalPreview.AddToClassList("silver-medal-bck");
                    break;
                case MedalType.Bronze:
                    medalPreview.AddToClassList("bronze-medal-bck");
                    break;
                case MedalType.Error:
                    medalPreview.AddToClassList("error-medal-bck");
                    break;
                default:
                    break;
            }
        }

        public void BindInspectorElementToData(VisualElement inspectorElement)
        {
            associatedScoreDropdown = new CustomDropdownMenu<ulong>("", inspectorElement.Q<VisualElement>("associated-score-dropdown"), true, UpdateDropdownChoices);
            UpdateDropdownChoices();
            associatedScoreDropdown.SetValue(associatedScoreId);
            associatedScoreDropdown.OnValueChanged += id =>
            {
                associatedScoreId = id;
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementScoreIdMessage { associatedScoreId = associatedScoreId });
            };

            forAllUsersToggle = new CustomToggleField(inspectorElement.Q<Toggle>("for-all-users-toggle"));
            forAllUsersToggle.SetValue(forAllUsers);
            forAllUsersToggle.OnValueChanged += b =>
            {
                forAllUsers = b;
                SketchAPI.SendMessageToProcessNode(graph.Id, Id, new SetAchievementForAllUsersMessage { forAllUsers = forAllUsers });
            };
        }

        private void UpdateDropdownChoices()
        {
            associatedScoreDropdown?.ClearChoices(false);
            associatedScoreDropdown.AddChoice("None", 0);
            foreach ((ulong scoreId, string scoreName) in SketchAPI.GetAllProcessVariablesOfType(typeof(ProcessScore)))
                associatedScoreDropdown?.AddChoice(scoreName, scoreId);
        }

        public override void ReceiveNotification(ProcessNodeNotification notification)
        {
        }
    }
}
