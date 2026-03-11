using DigitalTwinMaker;
using dtm.graph;
using dtm.process.variable;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    /// <summary>
    /// This node can start, stop or reset a <see cref="ProcessTimer"/>.
    /// </summary>
    [NodeLabel("Timer")]
    public class TimerNode : AbstractProcessNode, ISwitchNode, IExecutableNode
    {
        #region Fields

        /// <summary>
        /// TYpe of action of this node.
        /// </summary>
        private TimerNodeMode mode;

        /// <summary>
        /// <see cref="AbstractProcessVariable{T}"/> which stores the time in seconds.
        /// </summary>
        private ProcessTimer timer;

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new Condition node.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public TimerNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            PlayAPI.onProcessVariableDeleted.AddListener(ResetTimer);
        }

        /// <summary>
        /// Constricts a new Condition node from an ProcessNodeInformation.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public TimerNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            PlayAPI.onProcessVariableDeleted.AddListener(ResetTimer);
        }

        /// <summary>
        /// If <see cref="timer"/> is deleted by an entity, resets the field.
        /// </summary>
        /// <param name="info"></param>
        private void ResetTimer(ProcessVariableInformation info)
        {
            if (timer?.Id == System.Convert.ToUInt64(info.id))
            {
                timer = null;
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new TimerNodeInformation
            {
                mode = mode,
                timerId = (timer == null) ? string.Empty : timer.Id.ToString()
            };

            SetNodeInformation(information, false);

            return information;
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
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetTimerNodeTimerMessage timerNodeTimerMessage:
                    TwinPlayer.StartCoroutine(SetTimer(System.Convert.ToUInt64(timerNodeTimerMessage.timerId)));
                    break;
                case SetTimerNodeModeMessage setTimerNodeModeMessage:
                    if (mode != setTimerNodeModeMessage.mode)
                    {
                        mode = setTimerNodeModeMessage.mode;
                        PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Sets <see cref="timer"/> from a <see cref="ProcessTimer"/> id.
        /// </summary>
        /// <param name="timerId"></param>
        /// <returns></returns>
        private IEnumerator SetTimer(ulong timerId)
        {
            if (timer != null && timer.Id == timerId)
                yield break;

            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading() || !ProcessEditorModel.Instance.IsLoaded)
            {
                yield return null;
            }

            timer = ProcessVariablesManager.GetProcessTimer(timerId);
            if (timer == null)
                Console.LogError("Impossible to set up timer.", LOG_SEVERITY.High);
            else
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is TimerNodeInformation timerNodeInformation)
            {
                mode = timerNodeInformation.mode;

                if (!string.IsNullOrEmpty(timerNodeInformation.timerId))
                    TwinPlayer.StartCoroutine(SetTimer(System.Convert.ToUInt64(timerNodeInformation.timerId)));
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(TimerNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            PlayAPI.onProcessVariableDeleted.RemoveListener(ResetTimer);
        }

        /// <summary>
        /// Starts, stops or resets the timer according to <see cref="mode"/>.
        /// </summary>
        /// <param name="userId"></param>
        public void Execute(ulong userId)
        {
            if (timer == null)
                return;

            switch (mode)
            {
                case TimerNodeMode.Start:
                    timer.Start();
                    break;
                case TimerNodeMode.Stop:
                    timer.Stop();
                    break;
                case TimerNodeMode.Reset:
                    timer.ResetValue();
                    break;
                default:
                    break;
            }

            Debug.Log("<color=grey>[TIMER " + timer.Name + "] Value : " + timer?.GetValue() + ". Mode : " + mode + "</color>");
            GoalSimulator.LogTimer(this, timer?.Name, (graph as GoalGraphModel), timer?.GetValue() ?? 0, mode, userId, (graph as GoalGraphModel).Progress);
        }

        public override AbstractGraphNode Clone()
        {
            var clone = new TimerNode(this.graph as GoalGraphModel, this.position, false)
            {
                mode = this.mode,
                timer = this.timer
            };

            return clone;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Timer node | name : " + timer?.Name + "; mode : " + mode + "]";
        }

        #endregion
    }

    public enum TimerNodeMode
    {
        Start, Stop, Reset
    }

    #region Message

    public class TimerNodeInformation : ProcessNodeInformation
    {
        public string timerId = string.Empty;

        public TimerNodeMode mode = TimerNodeMode.Start;
    }

    public class SetTimerNodeTimerMessage : ProcessNodeMessage
    {
        public string timerId = string.Empty;
    }

    public class SetTimerNodeModeMessage : ProcessNodeMessage
    {
        public TimerNodeMode mode = TimerNodeMode.Start;
    }

    #endregion
}

