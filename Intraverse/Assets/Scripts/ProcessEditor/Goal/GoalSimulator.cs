using DigitalTwinMaker;
using dtm.process.manager;
using dtm.process.nodes;
using dtm.process.variable;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace dtm.process
{

    public class GoalSimulator
    {
        #region Fields

        /// <summary>
        /// Last node which was triggered by the process, it could be <see cref="EventReceivedNode"/> or <see cref="OperationNode"/>.
        /// Could be several in case of <see cref="EventReceivedNode"/> if there are multiple <see cref="EventReceivedNode"/> nodes in the graph linked to the same event.
        /// </summary>
        private List<AbstractProcessNode> currentNodes;

        /// <summary>
        /// Store all nodes triggered with multiple output (they are removed once an <see cref="OperationNode"/> with an input condition AND or OR is met) with the paths already used.
        /// </summary>
        private List<(AbstractProcessNode, List<AbstractProcessNode>)> junctionStackNode = new List<(AbstractProcessNode, List<AbstractProcessNode>)>();

        /// <summary>
        /// Reference to the graph which represents the goal.
        /// </summary>
        private readonly GoalGraphModel goalGraph;

        /// <summary>
        /// Can be null if users decided to delete it from the goal.
        /// </summary>
        private readonly AbstractProcessNode startNode;

        /// <summary>
        /// Contains the lasts <see cref="OperationNode"/> which was not allowed by the simulator.
        /// </summary>
        private readonly List<OperationNode> lastUnexpectedOperations = new List<OperationNode>();

        private OperationNode lastOperationDone;

        private bool hasStarted = false;

        /// <summary>
        /// Counts the number of iteraion of this goal, each time a goal success or goal fail event is triggered,
        /// this number is increased.
        /// </summary>
        public int IterationCount { get; private set; } = 0;

        /// <summary>
        /// Progress of the goal.
        /// </summary>
        public float Progress { get; private set; } = 0.0f;

        #region Log table names

        public static string[] GoalLogHeaders = { "Id", "Goal Name", "Goal Id", "Progress", "State", "User Id", "Time", "Iteration Id" };
        public const string GoalLogFileName = "Goal";
        public const string GoalLogPrefix = "G-";
        public static int GoalLogCount = 0;

        public static string[] ScoreLogHeaders = { "Id", "Score Name", "Score Id", "Value", "Min", "Max", "User Id", "Time", "Weight" };
        public const string ScoreLogFileName = "Score";
        public const string ScoreLogPrefix = "Sc-";
        public static int ScoreLogCount = 0;

        public static string[] TimerLogHeaders = { "Id", "Timer Name", "Value", "Action", "Time" };
        public const string TimerLogFileName = "Timer";
        public const string TimerLogPrefix = "Ti-";
        public static int TimerLogCount = 0;

        public static string[] EventLogHeaders = { "Id", "Event Name", "Event Id", "Type", "Time" };
        public const string EventLogFileName = "ProcessEvent";
        public const string EventLogPrefix = "Pe-";
        public static int EventLogCount = 0;

        public static string[] AchievementLogHeaders = { "Id", "Achievement Name", "Achievement Id", "Message", "Icon", "Score Name", "Score Id", "User Id", "Time", "Positive" };
        public const string AchievementLogFileName = "Achievement";
        public const string AchievementLogPrefix = "Ac-";
        public static int AchievementLogCount = 0;

        public static string[] ProcessTestLogHeaders = { "Id", "Trigger Id", "Operation Name", "Error Message", "Error Level", "Time" };
        public const string ProcessTestLogFileName = "ProcessTest";
        public const string ProcessTestLogPrefix = "Pt-";
        public static int ProcessTestLogCount = 0;

        #endregion

        #endregion

        #region Methods

        public GoalSimulator(AbstractProcessNode startNode, GoalGraphModel goalGraph)
        {
            UnityEngine.Debug.Assert(startNode != null, "Start node can not be null");

            this.junctionStackNode = new List<(AbstractProcessNode, List<AbstractProcessNode>)>();
            this.goalGraph = goalGraph;

            this.currentNodes = new List<AbstractProcessNode> { startNode };
            this.startNode = startNode;

            this.Progress = 0.0f;

            ProcessEventManager.OnEventReceived += OnEventReceived;
            ProcessOperationManager.OnOperationDoneEvent += OnOperationDone;

            PlayAPI.onUMI3DLaunched.AddListener(() => ResetSimulation());

            // For batchmode
            if (UMI3DCollaborationServer.Instance.isRunning)
            {
                ResetSimulation();
            }
        }

        /// <summary>
        /// Clear the simulator before being destroyed.
        /// </summary>
        public void Clear()
        {
            ProcessEventManager.OnEventReceived -= OnEventReceived;
            ProcessOperationManager.OnOperationDoneEvent -= OnOperationDone;
        }

        #region Simulation

        /// <summary>
        /// Resets all the data store to start the simulation again.
        /// </summary>
        public async void ResetSimulation()
        {
            while (!ProcessEditorModel.Instance.IsLoaded)
                await UMI3DAsyncManager.Yield();

            await UMI3DAsyncManager.Yield();

            this.junctionStackNode = new List<(AbstractProcessNode, List<AbstractProcessNode>)>();

            this.lastUnexpectedOperations.Clear();
            this.lastOperationDone = null;

            foreach (AbstractProcessNode node in goalGraph.GetNodes())
            {
                (node as OperationNode)?.ClearPreviousNodeReached();
                (node as OperationNode)?.HideNotif();
                (node as EventReceivedNode)?.StopWaitingAnimation();
            }

            this.currentNodes = new List<AbstractProcessNode> { this.startNode };

            this.Progress = 0.0f;

            ExecuteNextNodes(0);
            DisplayNextNodesHelper();
        }

        /// <summary>
        /// If an operation is done and authorized by the goal, sets it as the new currentNode.
        /// </summary>
        /// <param name="node"></param>
        private void SetNewCurrentNode(OperationNode node, ulong userId)
        {
            DisplayNextNodesHelper();

            foreach (AbstractProcessNode n in node.GetNextNodes())
            {
                if (n is OperationNode op)
                    op.AddPreviousNodeReached(node);
            }

            var previousNodes = new List<AbstractProcessNode>(node.GetRealPreviousNodes());

            //A junction is detected
            if (node.GetNextNodes().Count > 1)
            {
                junctionStackNode.Add((node, new List<AbstractProcessNode>()));
            }

            if (node.HasRealInputCondition())
            {
                if (node.IsConditionVerified())
                {
                    if (junctionStackNode.Count > 0 && AreAllPreviousNodesPartOfTheSameCycle(node))
                    {
                        junctionStackNode.RemoveAt(junctionStackNode.Count - 1);
                    }
                }
                else
                {
                    UnityEngine.Debug.LogError("Unexpected situation : error, contact a " + UnityEngine.Application.productName + " expert.");
                    return;
                }
            }
            node.ClearPreviousNodeReached();


            //Hide previous notifs
            foreach (AbstractProcessNode n in currentNodes)
            {
                (n as OperationNode)?.HideNotif();
            }
            foreach (OperationNode n in lastUnexpectedOperations)
            {
                n?.HideNotif();
            }
            lastUnexpectedOperations.Clear();

            //If all previous nodes from currentNodes.

            foreach (AbstractProcessNode n in currentNodes.ToList())
            {
                if (previousNodes.Contains(n) || lastOperationDone == n || n == startNode)
                {
                    if (n is EventReceivedNode eventReceived)
                        eventReceived.StopWaitingAnimation();
                    currentNodes.Remove(n);
                }
            }

            this.currentNodes.Add(node);
            this.lastOperationDone = node;
            node.ShowValidatedNotif();

            HideAllHelpers();
            DisplayNextNodesHelper();
        }

        /// <summary>
        /// This is not a real cycle check, this method only checks if all previous nodes of <paramref name="node"/> have at least a common ancestor.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private bool AreAllPreviousNodesPartOfTheSameCycle(AbstractProcessNode node)
        {
            List<AbstractProcessNode> intersection = null;
            foreach (AbstractProcessNode n in node.GetRealPreviousNodes())
            {
                if (intersection == null)
                    intersection = n.FindAllFirstAncestors();
                else
                    intersection = intersection.Intersect(n.FindAllFirstAncestors()).ToList();
            }

            return intersection.Count > 0;
        }

        /// <summary>
        /// Calls <see cref="IExecutableNode.Execute()"/> method for all next nodes's <see cref="currentNodes"/> if they are <see cref="IExecutableNode"/>.
        /// </summary>
        private void ExecuteNextNodes(ulong userId)
        {
            foreach (AbstractProcessNode currentNode in currentNodes.ToList())
            {
                foreach (AbstractProcessNode nextNode in currentNode.GetRealNextNodes())
                {
                    ExecuteNextNodesRecursively(nextNode, userId);
                }
            }
        }

        private void ExecuteNextNodesRecursively(AbstractProcessNode node, ulong userId)
        {
            if (node is IExecutableNode executableNode)
                executableNode.Execute(userId);

            if (node is ISwitchNode)
            {
                foreach (AbstractProcessNode nextNode in node.GetRealNextNodes())
                {
                    ExecuteNextNodesRecursively(nextNode, userId);
                }
            }
        }

        /// <summary>
        /// Displays user guides toward the next <see cref="AbstractManipulationOperation"/> possible.
        /// </summary>
        private void DisplayNextNodesHelper()
        {
            if (!goalGraph.DisplayOperationGuides)
                return;

            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractProcessNode currentNode in currentNodes.ToList())
            {
                foreach (AbstractProcessNode nextNode in currentNode.GetNextNodes())
                {
                    if (nextNode is OperationNode operationNode)
                    {
                        transaction.AddIfNotNull(operationNode.operation?.DisplayHelper());
                    }
                }
            }

            TransactionHelper.Dispatch(transaction);
        }

        /// <summary>
        /// Hides all displayers shown to user guides toward <see cref="AbstractManipulationOperation"/>.
        /// </summary>
        private void HideAllHelpers()
        {
            Transaction transaction = TransactionHelper.Create(true);

            foreach (AbstractProcessNode n in goalGraph.GetNodes())
            {
                if (n is OperationNode operationNode)
                    transaction.AddIfNotNull(operationNode.operation?.HideHelper());
            }

            TransactionHelper.Dispatch(transaction);
        }

        /// <summary>
        /// Returns a copy of the current <see cref="AbstractProcessNode"/> which was triggered and are waiting for one of their next nodes to be triggered.
        /// </summary>
        /// <returns></returns>
        public List<AbstractProcessNode> GetCurrentNodes()
        {
            return new List<AbstractProcessNode>(currentNodes);
        }

        #endregion

        #region Event handler

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventID">Id of the event.</param>
        /// <param name="userId">Id of the user who triggered the event.</param>
        /// <param name="isFailOrSucess">Is the event a goal sucess or a goal fail ?</param>
        private void OnEventReceived(ulong eventID, ulong userId, bool isFailOrSuccess)
        {
            if (isFailOrSuccess)
                IterationCount++;

            var receivers = new HashSet<AbstractProcessNode>();

            foreach (graph.AbstractGraphNode node in goalGraph.GetNodes())
            {
                if (node is EventReceivedNode receiver && receiver.AssociatedEvent?.Id == eventID)
                {
                    receivers.Add(receiver);
                    receiver.StartWaitingAnimation();
                }
            }

            if (receivers.Count > 0)
            {
                foreach (AbstractProcessNode receiver in receivers)
                {
                    currentNodes.Add(receiver);

                    if (receiver is FailReceivedNode)
                        Progress = 0.0f;

                    ProcessEvent ev = ProcessEventManager.ProcessEvents.Find(e => e.Id == (receiver as EventReceivedNode).EventId);

                    if (ev != null)
                    {
                        LogProcessEvent(this.goalGraph, ev.Name, ev.Id.ToString(), receiver as EventReceivedNode, Progress, userId); ;
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("Event not found : " + eventID);
                    }

                    foreach (AbstractProcessNode n in receiver.GetNextNodes())
                    {
                        if (n is OperationNode op)
                            op.AddPreviousNodeReached(receiver);
                    }

                    foreach (AbstractProcessNode nextNode in receiver.GetRealNextNodes())
                    {
                        ExecuteNextNodesRecursively(nextNode, userId);
                    }
                }

                DisplayNextNodesHelper();

                if (!hasStarted)
                    LogStart(receivers.First());
            }
        }

        /// <summary>
        /// When an <see cref="OperationNode"/> is done, checks if it is allowed by the simulator.
        /// </summary>
        /// <param name="operationId"></param>
        /// <param name="triggerId"></param>
        /// <param name="time"></param>
        /// <param name="userId"></param>
        private void OnOperationDone(string operationId, string triggerId, ulong userId)
        {
            DateTime time = DateTime.Now;

            if (currentNodes.Count == 1 && currentNodes[0] is GoalStartNode && currentNodes[0].GetNextNodes().Count > 1)
                junctionStackNode.Add((currentNodes[0], new List<AbstractProcessNode>()));

            var operationsAllowed = new List<OperationNode>();
            var operationsNotAllowed = new List<OperationNode>();

            foreach (AbstractProcessNode node in goalGraph.GetNodes())
            {
                if (node is OperationNode operationNode && operationNode.OperationId == operationId)
                {
                    if (IsOperationAllowed(operationNode, triggerId, time, userId))
                        operationsAllowed.Add(operationNode);
                    else
                        operationsNotAllowed.Add(operationNode);
                }
            }

            if (operationsAllowed.Count == 0 && operationsNotAllowed.Count == 0)
            {
                UnityEngine.Debug.LogWarning("[GOAL " + goalGraph.Name + "] Operation done not used in this goal.");
                LogProcessTest(triggerId, goalGraph, null, "Operation not used in this goal", "Valid", time, userId, GoalState.Update, Progress);
            }
            else if (operationsAllowed.Count > 1)
            {
                UnityEngine.Debug.Log("Situation not expected for the moment.");
            }
            else if (operationsAllowed.Count == 1)
            {
                OperationNode operationNode = operationsAllowed[0];

                if (!hasStarted)
                    LogStart(operationNode);

                UnityEngine.Debug.Log("<color=green>[GOAL " + goalGraph.Name + " UPDATE] Operation " + operationNode.OperationName + " done by " + userId + ".</color>");
                Progress += operationNode.ImpactOnProgress;

                SetNewCurrentNode(operationNode, userId);
                LogProcessTest(triggerId, goalGraph, operationNode, "Operation allowed", "Valid", time, userId, GoalState.Update, Progress);
                ExecuteNextNodes(userId);
            }
            else
            {
                foreach (OperationNode n in lastUnexpectedOperations)
                    n.HideNotif();
                lastUnexpectedOperations.Clear();

                foreach (OperationNode operationNode in operationsNotAllowed)
                {
                    UnityEngine.Debug.Log("<color=red> [GOAL " + goalGraph.Name + "] Operation " + operationNode.OperationName + " not expected at this moment.</color>");
                    LogProcessTest(triggerId, goalGraph, operationNode, "Operation not expected at this moment", "High", time, userId, GoalState.OperationNotAllowed, Progress);
                    goalGraph.GoalErrorEvent.RaiseEvent(userId, false);

                    lastUnexpectedOperations.Add(operationNode);
                    operationNode.ShowErrorNotif();
                }
            }
        }

        /// <summary>
        /// Checks if the operation is allowed according to the current state of the simulator.
        /// </summary>
        /// <param name="operationNode"></param>
        /// <returns></returns>
        private bool IsOperationAllowed(OperationNode operationNode, string triggerId, DateTime time, ulong userId)
        {
            bool isAllowed = false;

            if (!operationNode.IsConditionVerified())
            {
                return false;
            }
            else if (operationNode.GetNextNodes().Find(n => n is OperationNode op && op.IsConditionVerified() && op.ConditionType == OperationPortType.Xor) != null)
            {
                return false;
            }

            //Try to find if a node among currentNodes is a node directly before operationNode
            AbstractProcessNode previousNode = currentNodes.Find(n => n.GetNextNodes().Contains(operationNode));

            if (previousNode != null)
            {
                isAllowed = true;

                if (junctionStackNode.Count > 0)
                {
                    (AbstractProcessNode, List<AbstractProcessNode>) lastJunction = junctionStackNode[junctionStackNode.Count - 1];
                    if (lastJunction.Item1 == previousNode)
                    {
                        lastJunction.Item2.Add(operationNode);
                    }
                }
            }
            else if (junctionStackNode.Count > 0)
            {
                //Because we do not authorize parallel path, we must check that the previous path is completed.
                bool isCompleted = currentNodes.Find(n =>
                {
                    if (n is OperationNode op)
                    {
                        return op.GetNextNodes().Find(next => next is OperationNode op && op.HasRealInputCondition()) != null;
                    }
                    return false;
                }) != null;

                if (isCompleted)
                {
                    (AbstractProcessNode, List<AbstractProcessNode>) lastJunction = junctionStackNode[junctionStackNode.Count - 1];
                    if (lastJunction.Item1.GetNextNodes().Contains(operationNode) && !lastJunction.Item2.Contains(operationNode))
                    {
                        isAllowed = true;
                        lastJunction.Item2.Add(operationNode);
                    }
                }
            }

            return isAllowed;
        }

        #endregion

        #region Logging

        /// <summary>
        /// Logs a <see cref="ScoreNode"/> triggered.
        /// </summary>
        /// <param name="score"></param>
        /// <param name="goal"></param>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="userId"></param>
        /// <param name="weight"></param>
        /// <param name="progress"></param>
        public static void LogScore(ProcessScore score, GoalGraphModel goal, float value, float min, float max, ulong userId, float weight, float progress, AbstractProcessNode scoreNode)
        {
            string id = ScoreLogPrefix + ScoreLogCount.ToString();
            ScoreLogCount++;

            string time = GetTimeString();

            ActionLog.Log(ScoreLogFileName, ref ScoreLogHeaders,
                id,
                ActionLog.PrepareString(score.Name, false, true),
                ActionLog.PrepareString(score.Id.ToString(), false, true),
                ActionLog.PrepareFloat(value),
                ActionLog.PrepareFloat(min),
                ActionLog.PrepareFloat(max),
                ActionLog.PrepareString(userId, true, true),
                time,
                ActionLog.PrepareFloat(weight)
                );

            LogGoalUpdate(id, goal, time, userId, GoalState.Update, progress, scoreNode);
        }

        /// <summary>
        /// Logs a <see cref="TimerNode"/> triggered.
        /// </summary>
        /// <param name="timer"></param>
        /// <param name="timerName"></param>
        /// <param name="goal"></param>
        /// <param name="value"></param>
        /// <param name="mode"></param>
        /// <param name="userId"></param>
        /// <param name="progress"></param>
        public static void LogTimer(TimerNode timer, string timerName, GoalGraphModel goal, float value, TimerNodeMode mode, ulong userId, float progress)
        {
            string id = TimerLogPrefix + TimerLogCount.ToString();
            TimerLogCount++;

            string time = GetTimeString();

            ActionLog.Log(TimerLogFileName, ref TimerLogHeaders,
                id,
                ActionLog.PrepareString(timerName, true, true),
                ActionLog.PrepareFloat(value),
                ActionLog.PrepareString(mode.ToString(), true, true),
                time);

            LogGoalUpdate(id, goal, time, userId, GoalState.Update, progress, timer);
        }

        /// <summary>
        /// Logs an achievement for a specific user.
        /// </summary>
        /// <param name="achivementNode"></param>
        /// <param name="goal"></param>
        /// <param name="message"></param>
        /// <param name="icon"></param>
        /// <param name="score"></param>
        /// <param name="userId"></param>
        /// <param name="isPositive"></param>
        /// <param name="progress"></param>
        public static void LogAchievement(AchievementNode achivementNode, GoalGraphModel goal, string message, string icon, ProcessScore score, ulong userId, bool isPositive, float progress)
        {
            string time = GetTimeString();

            LogAchievement(achivementNode, goal, message, icon, score, userId, isPositive, progress, time);
        }

        /// <summary>
        /// Logs an achievement for all users.
        /// </summary>
        /// <param name="achivementNode"></param>
        /// <param name="goal"></param>
        /// <param name="message"></param>
        /// <param name="icon"></param>
        /// <param name="score"></param>
        /// <param name="userId"></param>
        /// <param name="isPositive"></param>
        /// <param name="progress"></param>
        /// <param name="logGoal"></param>
        public static void LogAchievementForAllUsers(AchievementNode achivementNode, GoalGraphModel goal, string message, string icon, ProcessScore score, ulong userId, bool isPositive, float progress, bool logGoal = true)
        {
            string time = GetTimeString();

            foreach (UMI3DUser user in UMI3DServer.Instance.Users())
            {
                LogAchievement(achivementNode, goal, message, icon, score, user.Id(), isPositive, progress, time);
            }
        }

        /// <summary>
        /// Log an achievement.
        /// </summary>
        /// <param name="achivementNode"></param>
        /// <param name="goal"></param>
        /// <param name="message"></param>
        /// <param name="icon"></param>
        /// <param name="score"></param>
        /// <param name="userId"></param>
        /// <param name="isPositive"></param>
        /// <param name="progress"></param>
        /// <param name="time"></param>
        private static void LogAchievement(AchievementNode achivementNode, GoalGraphModel goal, string message, string icon, ProcessScore score, ulong userId, bool isPositive, float progress, string time)
        {
            string id = AchievementLogPrefix + AchievementLogCount.ToString();
            AchievementLogCount++;

            string scoreName = string.Empty;
            string scoreId = string.Empty;

            if (score != null)
            {
                scoreName = score.Name;
                scoreId = score.Id.ToString();
            }

            if (icon == null)
                icon = string.Empty;

            ActionLog.Log(AchievementLogFileName, ref AchievementLogHeaders,
                id,
                ActionLog.PrepareString(achivementNode.achievementName, false, true),
                ActionLog.PrepareString(achivementNode.Id.ToString(), false, true),
                ActionLog.PrepareString(message, false, false),
                ActionLog.PrepareString(icon, false, false),
                ActionLog.PrepareString(scoreName, true, true),
                ActionLog.PrepareString(scoreId, true, true),
                ActionLog.PrepareString(userId, true, true),
                time,
                ActionLog.PrepareBool(isPositive)
                );


            LogGoalUpdate(id, goal, time, userId, GoalState.Update, progress, achivementNode);
        }

        /// <summary>
        /// Logs a <see cref="EventReceivedNode"/> or <see cref=" SendEventNode"/> triggered.
        /// </summary>
        /// <param name="goal"></param>
        /// <param name="eventName"></param>
        /// <param name="eventId"></param>
        /// <param name="eventNode"></param>
        /// <param name="progress"></param>
        /// <param name="userId"></param>
        public static void LogProcessEvent(GoalGraphModel goal, string eventName, string eventId, AbstractEventNode eventNode, float progress, ulong userId)
        {
            string id = EventLogPrefix + EventLogCount.ToString();
            EventLogCount++;

            string time = GetTimeString();

            string type = string.Empty;
            if (eventNode is EventReceivedNode)
                type = "in";
            else if (eventNode is SendEventNode)
                type = "out";
            else
                UnityEngine.Debug.LogError("Event node not supported : " + eventNode.GetType());

            ActionLog.Log(EventLogFileName, ref EventLogHeaders,
                id,
                ActionLog.PrepareString(eventName, false, true),
                ActionLog.PrepareString(eventId, false, true),
                ActionLog.PrepareString(type, false, false),
                time
            );

            GoalState state = GoalState.Update;

            if (eventNode is GoalFailNode)
                state = GoalState.Fail;
            else if (eventNode is GoalSuccessNode)
                state = GoalState.Success;

            LogGoalUpdate(id, goal, time, userId, state, progress, eventNode);
        }


        public static void LogProcessTest(string triggerId, GoalGraphModel goal, OperationNode operationNode, string errorMessage, string errorLevel, DateTime time, ulong userId, GoalState state, float progress)
        {
            string id = ProcessTestLogPrefix + ProcessTestLogCount.ToString();
            ProcessTestLogCount++;

            ActionLog.Log(ProcessTestLogFileName, ref ProcessTestLogHeaders,
                id,
                ActionLog.PrepareString(triggerId, true, true),
                ActionLog.PrepareString(operationNode?.OperationName ?? string.Empty, true, true),
                ActionLog.PrepareString(errorMessage, true, true),
                ActionLog.PrepareString(errorLevel, true, true),
                GetTimeString(time)
            );

            if (operationNode != null)
                LogGoalUpdate(id, goal, GetTimeString(time), userId, state, progress, operationNode);
        }

        private void LogStart(AbstractProcessNode nodeTriggeredStart)
        {
            string id = GoalLogPrefix + GoalLogCount.ToString();
            GoalLogCount++;
            LogGoalUpdate(id, this.goalGraph, GetTimeString(), 0, GoalState.Start, Progress, nodeTriggeredStart);

            hasStarted = true;
        }

        private static void LogGoalUpdate(string logId, GoalGraphModel goal, string time, ulong userId, GoalState state, float progress, AbstractProcessNode nodeTriggeredUpdate)
        {
            goal.NotifyUpdate(state, nodeTriggeredUpdate);

            if (state == GoalState.OperationNotAllowed)
                goal.GoalFailEvent.RaiseEvent(userId, true);

            ActionLog.Log(GoalLogFileName, ref GoalLogHeaders,
                logId,
                ActionLog.PrepareString(goal.Name, false, true),
                ActionLog.PrepareString(goal.Id, false, true),
                ActionLog.PrepareFloat(progress),
                ActionLog.PrepareString(state.ToString(), false, false),
                ActionLog.PrepareString(userId, true, true),
                time,
                goal.IterationCount.ToString()
            );
        }

        public static string GetTimeString()
        {
            return ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(DateTime.Now));
        }

        public static string GetTimeString(DateTime dateTime)
        {
            return ActionLog.PrepareDouble(ActionLog.ConvertToUnixTimestamp(dateTime));
        }

        public enum GoalState
        {
            Start,
            Update,
            OperationNotAllowed,
            Success,
            Fail,
        }

        #endregion

        #endregion
    }

}