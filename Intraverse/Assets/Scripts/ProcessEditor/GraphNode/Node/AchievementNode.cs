using dtm.graph;
using dtm.process.variable;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Achievement")]
    public class AchievementNode : AbstractProcessNode, IExecutableNode
    {
        #region 

        /// <summary>
        /// Name of teh achievement.
        /// </summary>
        public string achievementName;

        /// <summary>
        /// Medal associated to this achievement.
        /// </summary>
        public MedalType medal;

        /// <summary>
        /// If a <see cref="ProcessScore"/> is associated to this achievement, stores its id.
        /// </summary>
        private ulong associatedScoreId = 0;

        /// <summary>
        /// If true, this achievement will be given to all users of the session when it will be triggered.
        /// </summary>
        private bool forAllUsers = true;


        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new Achievement node.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        public AchievementNode(GoalGraphModel graph, Vector2 position, bool sendNodeCreatedEvent = true) : base(graph, position, sendNodeCreatedEvent)
        {
            SetMedal(MedalType.Gold);
        }

        /// <summary>
        /// Constructs a new Achievement node from <see cref="AchievementNodeInformation"/>.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        public AchievementNode(GoalGraphModel graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is AchievementNodeInformation achievement)
            {
                SetAchievementName(achievement.achievementName);
                SetMedal(achievement.medal);
                this.associatedScoreId = System.Convert.ToUInt64(achievement.associatedScoreId);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(AchievementNode), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetAchievementNameMessage setAchievementNameMessage:
                    SetAchievementName(setAchievementNameMessage.achievementName);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetAchievementMedalTypeMessage setAchievementMedalType:
                    SetMedal(setAchievementMedalType.medalType);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetAchievementScoreIdMessage setAchievementScoreIdMessage:
                    this.associatedScoreId = setAchievementScoreIdMessage.associatedScoreId;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetAchievementForAllUsersMessage setAchievementForAllUsersMessage:
                    this.forAllUsers = setAchievementForAllUsersMessage.forAllUsers;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public void Execute(ulong userId)
        {
            Debug.Log("<color=orange>[ACHIEVEMENT] " + achievementName + "</color>");
            ProcessScore associatedScore = ProcessVariablesManager.GetProcessScore(associatedScoreId);

            if (forAllUsers)
                GoalSimulator.LogAchievementForAllUsers(this, (graph as GoalGraphModel), "New achievement : " + medal,
                    "", associatedScore, userId, medal != MedalType.Error, (graph as GoalGraphModel).Progress);
            else
                GoalSimulator.LogAchievement(this, (graph as GoalGraphModel), "New achievement : " + medal,
                    "", associatedScore, userId, medal != MedalType.Error, (graph as GoalGraphModel).Progress);
        }

        /// <summary>
        /// Sets <see cref="medal"/>.
        /// </summary>
        /// <param name="medal"></param>
        private void SetMedal(MedalType medal)
        {
            this.medal = medal;
        }

        /// <summary>
        /// Sets <see cref="achievementName"/>.
        /// </summary>
        /// <param name="name"></param>
        private void SetAchievementName(string name)
        {
            this.achievementName = name;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new AchievementNodeInformation
            {
                achievementName = achievementName,
                associatedScoreId = associatedScoreId.ToString(),
                medal = medal,
                forAllUsers = forAllUsers
            };
            SetNodeInformation(information, false);

            return information;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort>();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new AchievementNode(this.graph as GoalGraphModel, this.position, false);
            clone.SetParametersFromInformation(this.GetInformation());

            return clone;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Achievement node | name : " + achievementName + "; medal : " + medal + "; score Id : " + associatedScoreId + "]";
        }

        #endregion
    }

    public enum MedalType
    {
        Gold,
        Silver,
        Bronze,
        Error
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public class AchievementNodeInformation : ProcessNodeInformation
    {
        public string achievementName = string.Empty;

        public string associatedScoreId = string.Empty;

        public MedalType medal = MedalType.Gold;

        public bool forAllUsers = true;
    }

    public class SetAchievementNameMessage : ProcessNodeMessage
    {
        public string achievementName = string.Empty;
    }

    public class SetAchievementScoreIdMessage : ProcessNodeMessage
    {
        public ulong associatedScoreId = 0;
    }

    public class SetAchievementMedalTypeMessage : ProcessNodeMessage
    {
        public MedalType medalType = MedalType.Gold;
    }

    public class SetAchievementForAllUsersMessage : ProcessNodeMessage
    {
        public bool forAllUsers = true;
    }
}
