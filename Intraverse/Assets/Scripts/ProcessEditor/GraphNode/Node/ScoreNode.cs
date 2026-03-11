using dtm.graph;
using dtm.process.variable;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    [NodeLabel("Score")]
    public class ScoreNode : AbstractProcessNode, IExecutableNode, ISwitchNode
    {
        #region Fields

        /// <summary>
        /// Does <see cref="scoreImpact"/> decrease, increase or set the score ?
        /// </summary>
        private ScoreNodeMode mode = ScoreNodeMode.Add;

        /// <summary>
        /// Impact on score, will be an increase or decrease according to <see cref="isScorePositive"/>.
        /// </summary>
        private float scoreImpact = 0;

        /// <summary>
        /// Id to associated <see cref="ProcessScore"/>.
        /// </summary>
        private ulong scoreId = 0;

        #endregion

        #region Methods

        /// <summary>
        /// Creates a new score node.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        public ScoreNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            PlayAPI.onProcessVariableDeleted.AddListener(OnProcessVariableDeleted);
        }

        /// <summary>
        /// Creates a new score node from a <see cref="ScoreNodeInformation"/>.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public ScoreNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            if (information is ScoreNodeInformation)
            {
                PlayAPI.onProcessVariableDeleted.AddListener(OnProcessVariableDeleted);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(ScoreNodeInformation), information.GetType());
            }
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is ScoreNodeInformation scoreNodeInformation)
            {
                this.mode = scoreNodeInformation.mode;
                this.scoreImpact = scoreNodeInformation.scoreImpact;
                this.scoreId = System.Convert.ToUInt64(scoreNodeInformation.scoreId);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(ScoreNodeInformation), information.GetType());
            }
        }

        private void OnProcessVariableDeleted(ProcessVariableInformation information)
        {
            if (scoreId == System.Convert.ToUInt64(information.id))
            {
                scoreId = 0;
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        public void Execute(ulong userId)
        {
            ProcessScore score = ProcessVariablesManager.GetProcessScore(scoreId);
            if (score != null)
            {
                string symbol = "";
                switch (mode)
                {
                    case ScoreNodeMode.Add:
                        score.SetValue(score.GetValue() + scoreImpact);
                        symbol = " + ";
                        break;
                    case ScoreNodeMode.Soustract:
                        score.SetValue(score.GetValue() - scoreImpact);
                        symbol = " - ";
                        break;
                    case ScoreNodeMode.Set:
                        score.SetValue(scoreImpact);
                        symbol = " = ";
                        break;
                    default:
                        break;
                }

                Debug.Log("<color=purple>[SCORE " + score.Name + "]" + symbol + "" + scoreImpact + ". New value : " + score.GetValue() + "</color>");
                GoalSimulator.LogScore(score, (graph as GoalGraphModel), score.GetValue(),
                    score.min, score.max, userId, score.weight,
                    (graph as GoalGraphModel).Progress, this);
            }
            else
            {
                Debug.LogError("Error : not able to find a score with this id " + scoreId);
            }

        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort> { new NodePort(this, NodePortType.Output, true) };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            PlayAPI.onProcessVariableDeleted.RemoveListener(OnProcessVariableDeleted);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new ScoreNodeInformation
            {
                mode = mode,
                scoreImpact = scoreImpact,
                scoreId = scoreId.ToString()
            };
            SetNodeInformation(information, false);

            return information;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetScoreNodeModeMessage setScorNodeModeMessage:
                    if (mode != setScorNodeModeMessage.mode)
                    {
                        mode = setScorNodeModeMessage.mode;
                        PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    }
                    break;
                case SetScoreMessage setScoreMessage:
                    if (scoreId != setScoreMessage.scoreId)
                    {
                        scoreId = setScoreMessage.scoreId;
                        PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    }
                    break;
                case SetScoreImpactMessage setScoreImpactMessage:
                    if (scoreImpact != setScoreImpactMessage.scoreImpact)
                    {
                        scoreImpact = setScoreImpactMessage.scoreImpact;
                        PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string symbol = "";
            switch (mode)
            {
                case ScoreNodeMode.Add:
                    symbol = " + ";
                    break;
                case ScoreNodeMode.Soustract:
                    symbol = " - ";
                    break;
                case ScoreNodeMode.Set:
                    symbol = " = ";
                    break;
                default:
                    break;
            }

            return "[Score node | scoreId : " + scoreId + "; impact : " + symbol + "" + +scoreImpact + "]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new ScoreNode(this.graph as GoalGraphModel, this.position, false);
            clone.SetParametersFromInformation(GetInformation());

            return clone;
        }

        #endregion
    }

    public enum ScoreNodeMode { Add, Soustract, Set }

    #region Messages 

    public class ScoreNodeInformation : ProcessNodeInformation
    {
        public ScoreNodeMode mode = ScoreNodeMode.Add;

        public float scoreImpact = 0;

        public string scoreId = string.Empty;
    }

    public class SetScoreNodeModeMessage : ProcessNodeMessage
    {
        public ScoreNodeMode mode = ScoreNodeMode.Add;
    }

    public class SetScoreMessage : ProcessNodeMessage
    {
        public ulong scoreId = 0;
    }

    public class SetScoreImpactMessage : ProcessNodeMessage
    {
        public float scoreImpact;
    }

    #endregion
}

