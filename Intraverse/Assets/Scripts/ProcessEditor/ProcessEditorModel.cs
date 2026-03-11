using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using dtm.graph;
using dtm.process.localization;
using dtm.process.manager;
using dtm.process.nodes;
using dtm.process.variable;
using Gfi.Utils.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace dtm.process
{
    /// <summary>
    /// This class stores all data about <see cref="GoalGraphModel"/> and their simulations.
    /// </summary>
    public class ProcessEditorModel : inetum.unityUtils.Singleton<ProcessEditorModel>, IDiffSave
    {
        #region Fields

        /// <summary>
        /// Stores all <see cref="GoalGraphModel"/> created in the current project.
        /// </summary>
        private readonly Dictionary<ulong, GoalGraphModel> goalGraphs = new Dictionary<ulong, GoalGraphModel>();

        public bool IsLoaded { get; private set; } = false;

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a ProcessEditorModel, must be called once.
        /// </summary>
        public ProcessEditorModel() : base()
        {
            PlayAPI.onReset.AddListener(() => Reset(true));
            PlayAPI.onReset.AddListener(LocalizedStringManager.Reset);

            new xrstories.XRStoriesServer();
        }


        #region Goal CRUD

        /// <summary>
        /// Creates a new <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <returns></returns>
        public GoalGraphModel CreateGoal()
        {
            if (!IsLoaded)
                IsLoaded = true;

            string name = TwinPlayer.Instance.projectType == ProjectType.VR ? "Goal_0" : "Story_0";

            var graph = new GoalGraphModel(name + goalGraphs.Count.ToString(), new Vector2(10000, 10000));
            goalGraphs.Add(graph.Id, graph);

            return graph;
        }

        /// <summary>
        /// Creates a new <see cref="GoalGraphModel"/> from a <see cref="GoalGraphInformation"/> (for a save loading or an undo/redo).
        /// </summary>
        /// <param name="information"></param>
        /// <returns></returns>
        public GoalGraphModel CreateGoal(GoalGraphInformation information)
        {
            var graph = new GoalGraphModel(information);
            goalGraphs.Add(graph.Id, graph);

            return graph;
        }

        /// <summary>
        /// Deletes a goal from the from the project.
        /// </summary>
        /// <param name="goalId"></param>
        public void DeleteGoalGraph(ulong goalId)
        {
            GoalGraphModel graphToDelete = GetGoalGraph(goalId);
            if (graphToDelete != null)
                DeleteGoalGraph(graphToDelete);
            else
                Debug.LogError("Impossible to remove this goal, because no goal with id " + goalId + " is registered");
        }

        /// <summary>
        /// Deletes a <see cref="GoalGraphModel"/> from the project.
        /// </summary>
        /// <param name="goal"></param>
        private void DeleteGoalGraph(GoalGraphModel goal)
        {
            if (goalGraphs.ContainsKey(goal.Id))
            {
                goal.Delete();
                goalGraphs.Remove(goal.Id);
            }
            else
            {
                Debug.LogError("Impossible to remove this goal, because no goal with id " + goal.Id + " is registered");
            }
        }

        /// <summary>
        /// Sets the name of a <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="name"></param>
        public void SetGoalProcessName(ulong goalId, string name)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);
            if (goal != null)
            {
                goal.Name = name;
            }
            else
                Debug.LogError("Impossible to modify this goal, because no goal with id " + goalId + " is registered");
        }

        /// <summary>
        /// Sets the display guides of a <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="name"></param>
        public void SetGoalDisplayGuides(ulong goalId, bool displayGuides)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);
            if (goal != null)
            {
                goal.DisplayOperationGuides = displayGuides;
            }
            else
                Debug.LogError("Impossible to modify this goal, because no goal with id " + goalId + " is registered");
        }

        /// <summary>
        /// Sets the estimated duration of a <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="name"></param>
        public void SetGoalProcessDuration(ulong goalId, string duration)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);
            if (goal != null)
            {
                goal.Duration = duration;
            }
            else
                Debug.LogError("Impossible to modify this goal, because no goal with id " + goalId + " is registered");
        }


        /// <summary>
        /// Sets the thumbnail of a <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="name"></param>
        public void SetGoalProcessThumbnail(ulong goalId, string thumbnailId)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);
            if (goal != null)
            {
                if (LocalLibrary.Instance.resources.TryGetValue(thumbnailId, out ResourceInformation thumbnail))
                {
                    goal.Thumbnail = thumbnail;
                }
                else
                {
                    goal.Thumbnail = null;
                }
            }
            else
                Debug.LogError("Impossible to modify this goal, because no goal with id " + goalId + " is registered");
        }

        /// <summary>
        /// Sets the scoreType of a <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="name"></param>
        public void SetGoalProcessScoreType(ulong goalId, ScoreType type)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);
            if (goal != null)
            {
                goal.ScoreType = type;
            }
            else
                Debug.LogError("Impossible to modify this goal, because no goal with id " + goalId + " is registered");
        }


        /// <summary>
        /// Sets the requiredScore of a <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="requiredScore"></param>
        public void SetGoalProcessRequiredScore(ulong goalId, float requiredScore)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);
            if (goal != null)
            {
                goal.RequiredScore = requiredScore;
            }
            else
                Debug.LogError("Impossible to modify this goal, because no goal with id " + goalId + " is registered");
        }

        /// <summary>
        /// Returns (if exists) a <see cref="GoalGraphModel"/> thanks to its id.
        /// </summary>
        /// <param name="goalId"></param>
        /// <returns></returns>
        public GoalGraphModel GetGoalGraph(ulong goalId)
        {
            if (goalGraphs.ContainsKey(goalId))
                return goalGraphs[goalId];
            return null;
        }

        /// <summary>
        /// Returns all existing <see cref="GoalGraphModel"/>.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<GoalGraphModel> GetGoalGraphs()
        {
            return goalGraphs.Values;
        }

        /// <summary>
        /// Returns (if exists) a <see cref="AbstractProcessNode"/> thanks to its id and the id of its goal.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="nodeId"></param>
        /// <returns></returns>
        public AbstractProcessNode GetNode(ulong goalId, ulong nodeId)
        {
            AbstractProcessNode res = null;

            GoalGraphModel graph = GetGoalGraph(goalId);
            if (graph != null)
            {
                res = graph.GetNode(nodeId) as AbstractProcessNode;
            }

            return res;
        }

        public void EditProperties(ProcessProperties processProperties)
        {
            //PlayAPI.onProcessPropertiesModified.Invoke(GetProcessProperties());
        }

        #endregion

        #region Node CRUD 

        /// <summary>
        /// Creates a new node.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="type"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public AbstractProcessNode CreateNewNode(ulong goalId, string type, Vector2 position)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);

            AbstractProcessNode node = null;

            if (goal == null)
            {
                Debug.Log("Impossible to create a node because no goal exists with id : " + goalId);
                return null;
            }

            try
            {
                var nodeType = Type.GetType(type);
                node = (AbstractProcessNode)Activator.CreateInstance(nodeType, goal, position, true);
                goal.AddNode(node);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }

            return node;
        }

        /// <summary>
        /// Creates a new <see cref="OperationNode"/>.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="operationId">Id of the associated <see cref="AbstractProcessOperation"/></param>
        /// <param name="spawnPosition"></param>
        /// <returns></returns>
        public OperationNode CreateNewOperationNodeProcess(ulong goalId, string operationId, Vector2 spawnPosition)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);

            if (goal == null)
            {
                Debug.Log("Impossible to create a node because no goal exists with id : " + goalId);
                return null;
            }

            var operationNode = new OperationNode(goal, spawnPosition, operationId);
            goal.AddNode(operationNode);

            return operationNode;
        }


        /// <summary>
        /// Creates a new <see cref="VideoNode"/> with a default video.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="videoResourceId">Id of the associated <see cref="ResourceInformation"/></param>
        /// <param name="spawnPosition"></param>
        /// <returns></returns>
        public VideoNode CreateNewVideoNodeProcess(ulong goalId, string videoResourceId, Vector2 spawnPosition)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);

            if (goal == null)
            {
                Debug.Log("Impossible to create a node because no goal exists with id : " + goalId);
                return null;
            }

            var videoNode = new VideoNode(goal, spawnPosition, true);
            goal.AddNode(videoNode);
            videoNode.SetVideoResource(videoResourceId);

            return videoNode;
        }

        /// <summary>
        /// Deletes <see cref="AbstractProcessNode"/> ith id <paramref name="nodeId"/>.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="nodeId"></param>
        /// <returns></returns>
        public AbstractProcessNode DeleteNode(ulong goalId, ulong nodeId)
        {
            AbstractProcessNode node = GetNode(goalId, nodeId);

            if (node == null)
            {
                Debug.Log("Impossible to delete node because no node exists with id : " + nodeId);
                return null;
            }
            node.Delete();

            return node;
        }

        /// <summary>
        /// Sends a <see cref="ProcessNodeMessage"/> to <see cref="AbstractProcessNode"/> with id <paramref name="nodeId"/>.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="nodeId"></param>
        /// <param name="message"></param>
        public void SendMessageToProcessNode(ulong goalId, ulong nodeId, ProcessNodeMessage message)
        {
            AbstractProcessNode node = GetNode(goalId, nodeId);

            if (node == null)
            {
                Debug.Log("Impossible to send message to this node because no node exists with id : " + nodeId);
                return;
            }
            node.ReceiveMessage(message);
        }

        /// <summary>
        /// Sets the position of several <see cref="AbstractProcessNode"/>.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="positions">List of (node.Id, position)</param>
        public void SetProcessNodePosition(ulong goalId, List<(ulong, Vector2)> positions)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);

            if (goal == null)
            {
                Debug.Log("Impossible to create a node because no goal exists with id : " + goalId);
                return;
            }
            var res = new List<(ulong, Vector2)>();

            foreach ((ulong nodeId, Vector2 nodePosition) in positions)
            {
                AbstractGraphNode node = goal.GetNode(nodeId);
                if (node != null)
                {
                    node.SetPosition(nodePosition);
                    res.Add((nodeId, node.position));
                }
            }

            PlayAPI.onProcessNodeMoved.Invoke(goalId, res);
        }

        /// <summary>
        /// Creates a connection between two <see cref="AbstractProcessNode"/> if it is authorized.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="nodeAId">Id of the first node</param>
        /// <param name="portAId">Id of the port of the first node</param>
        /// <param name="nodeBId">Id of the second node</param>
        /// <param name="portBId">Id of the port of the second node</param>
        /// <returns></returns>
        public NodeConnection ConnectNodeProcess(ulong goalId, ulong nodeAId, ulong portAId, ulong nodeBId, ulong portBId)
        {
            NodeConnection connection = null;
            var connectionsRemoved = new List<NodeConnection>();

            AbstractProcessNode nodeA = GetNode(goalId, nodeAId);
            AbstractProcessNode nodeB = GetNode(goalId, nodeBId);

            if (nodeA != null && nodeB != null)
            {
                NodePort portA = nodeA.GetPort(portAId);
                NodePort portB = nodeB.GetPort(portBId);

                if (portA != null && portB != null)
                {
                    try
                    {
                        (connection, connectionsRemoved) = nodeA.ConnectTo(portA, portB);
                        if (connection != null)
                        {
                            PlayAPI.onProcessConnectionCreated.Invoke(goalId, connection.Id, connection.GetInformation());
                        }

                        foreach (NodeConnection co in connectionsRemoved)
                        {
                            PlayAPI.onProcessConnectionDeleted.Invoke(co.startPort.Node.Graph.Id, co.Id, co.GetInformation());
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogError(e);
                    }
                }
                else
                {
                    Debug.LogError("Impossible to create a node connection because no node ports found with these ids : " + portAId + " and " + portBId + ".");
                }
            }
            else
            {
                Debug.LogError("Impossible to create a node connection because no nodes found with these ids : " + nodeAId + " and " + nodeBId + ".");
            }

            return connection;
        }

        /// <summary>
        /// Removes a connection between two nodes.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the node</param>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        public NodeConnection RemoveNodeConnection(ulong goalId, ulong connectionId)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);

            if (goal == null)
            {
                Debug.Log("Impossible to delete a node connection because no goal exists with id : " + goalId);
                return null;
            }

            NodeConnection connection = goal.GetNodeConnection(connectionId);

            if (connection != null)
            {
                connection.Delete();
                PlayAPI.onProcessConnectionDeleted.Invoke(goalId, connection.Id, connection.GetInformation());
            }
            else
            {
                Debug.LogError("Impossible to remove node connection.");
            }

            return connection;
        }

        /// <summary>
        /// Sends a <see cref="ProcessNodeConnectionMessage"/> from the SkethAPI to a <see cref="NodeConnection"/>.
        /// </summary>
        /// <param name="goalId"></param>
        /// <param name="nodeConnectionId"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public NodeConnection SendMessageToProcessNodeConnection(ulong goalId, ulong nodeConnectionId, ProcessNodeConnectionMessage message)
        {
            GoalGraphModel goal = GetGoalGraph(goalId);

            if (goal == null)
            {
                Debug.Log("Impossible to send a message to node connection because no goal exists with id : " + goalId);
                return null;
            }

            NodeConnection connection = goal.GetNodeConnection(nodeConnectionId);

            if (connection != null)
            {
                connection.ReceiveMessage(message);
            }
            else
            {
                Debug.Log("Impossible to send a message to node connection because no connection exists with id : " + nodeConnectionId);
            }

            return connection;
        }

        /// <summary>
        /// Clones the different <see cref="AbstractProcessNode"/> associated to <paramref name="nodeIds"/> around <paramref name="spawnPosition"/>.
        /// </summary>
        /// <param name="goalId">Id of the goal which has the nodes</param>
        /// <param name="nodeIds"></param>
        /// <param name="spawnPosition"></param>
        public List<AbstractProcessNode> CloneProcessNodes(ulong goalId, List<ulong> nodeIds, Vector2 spawnPosition)
        {
            if (nodeIds.Count == 0)
                return new List<AbstractProcessNode>();

            GoalGraphModel goal = GetGoalGraph(goalId);

            if (goal == null)
            {
                Debug.Log("Impossible to create a node because no goal exists with id : " + goalId);
            }

            var nodesCreated = new List<AbstractProcessNode>();

            AbstractProcessNode firstNode = null;
            AbstractProcessNode clone;

            foreach (ulong id in nodeIds)
            {
                var baseNode = goal.GetNode(id) as AbstractProcessNode;

                if (baseNode != null)
                {
                    if (firstNode == null)
                    {
                        firstNode = baseNode;
                    }

                    clone = baseNode.Clone() as AbstractProcessNode;

                    if (clone != null)
                    {
                        goal.AddNode(clone);
                        nodesCreated.Add(clone);
                        clone.SetPosition(spawnPosition + baseNode.position - firstNode.position);
                    }
                }
            }

            foreach (AbstractProcessNode node in nodesCreated)
                PlayAPI.onProcessNodeCreated?.Invoke(goalId, node.GetInformationForUI() as ProcessNodeInformation);

            return nodesCreated;
        }

        #endregion

        #region Save/Open

        /// <summary>
        /// Returns a serializable object wich saves the current state of the process editor.
        /// </summary>
        /// <returns></returns>
        public ProcessInformation GetInformation()
        {
            var info = new List<GoalGraphInformation>();

            foreach (GoalGraphModel goal in goalGraphs.Values)
            {
                info.Add(goal.GetInformation() as GoalGraphInformation);
            }

            var variables = new List<ProcessVariableInformation>();

            foreach (IAbstractProcessVariable variable in ProcessVariablesManager.Variables.Values)
            {
                variables.Add(variable.GetInformation());
            }

            var processInformation = new ProcessInformation
            {
                goals = info,
                variables = variables,
                properties = GetProcessProperties()
            };

            return processInformation;
        }

        public ProcessProperties GetProcessProperties()
        {
            return new ProcessProperties();
        }

        /// <summary>
        /// Clears all data for a new project.
        /// </summary>
        public void Reset(bool resetDiff)
        {
            IsLoaded = false;

            foreach (GoalGraphModel graph in goalGraphs.Values)
                graph.Delete();

            goalGraphs.Clear();

            ProcessVariablesManager.Clear();
            ProcessEventManager.Clear();

            LocalizedStringManager.ClearDeletedCache();

            if (resetDiff)
            {
                currentState = null;
                needDeleteDiff = false;
            }
        }

        /// <summary>
        /// Loads all nodes and connections from a save.
        /// </summary>
        /// <param name="information"></param>
        public void LoadFromSave(JsonEntity information)
        {
            if (information is ProcessInformation processInformation)
            {
                this.save = processInformation;

                if (loadingCoroutine == null)
                    loadingCoroutine = TwinPlayer.StartCoroutine(LoadFromSave());
            }
            else if (information != null && information.GetType().IsSubclassOf(typeof(JsonEntity)))
            {
                Debug.Log("Impossible to load a process from a " + information.GetType() + " json.");
            }
        }

        private IEnumerator LoadFromSave()
        {
            IsLoaded = false;

            while (TwinPlayer.Instance.IsSceneDiffLoading() || TwinPlayer.Instance.IsSceneLoading())
                yield return null;

            if (this.save != null)
            {
                Type variableType;
                foreach (ProcessVariableInformation variableInfo in this.save.variables)
                {
                    variableType = Type.GetType(variableInfo.variableType);
                    if (variableType != null)
                        Activator.CreateInstance(variableType, variableInfo);
                    else
                        DigitalTwinMaker.Console.LogError("Impossible to recreate ProcessVariable " + variableInfo.name + " from save because of unkonwn type " + variableInfo.variableType, LOG_SEVERITY.High);
                }

                foreach (GraphModelInformation info in this.save.goals)
                {
                    CreateGoal(info as GoalGraphInformation);
                }

                PlayAPI.onProcessPropertiesModified.Invoke(GetProcessProperties());
            }

            ProcessEventManager.ProjectLoaded();

            this.save = null;
            this.loadingCoroutine = null;
            IsLoaded = true;
        }

        #endregion

        #region Diff

        public JSONObject currentState = null;
        public JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }

        private ProcessInformation save;
        private Coroutine loadingCoroutine;

        public virtual JSONObject GetDiffSave()
        {
            var diffJson = new JSONObject();
            int diffs = 0;

            diffJson.AddField("type", DiffType.ProcessEditor.ToString());

            JSONObject currentInformation = Gfi.Utils.Json.JsonUtility.PreSerialize(GetInformation());
            string currentStateInformation = currentState?.GetField("information")?.ToString() ?? string.Empty;

            if (currentInformation.ToString().CompareTo(currentStateInformation) != 0 && ++diffs >= 0)
                diffJson.AddField("information", currentInformation);

            return (diffs > 0) ? diffJson : null;
        }

        public virtual JSONObject GetDiffDelete()
        {
            JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new JSONObject();
                deleteJson.AddField("type", DiffType.ProcessEditor.ToString());
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(JSONObject diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("information"))
            {
                this.save = Gfi.Utils.Json.JsonUtility.Deserialize(diff.GetField("information")) as ProcessInformation;

                if (loadingCoroutine == null)
                    loadingCoroutine = TwinPlayer.StartCoroutine(LoadFromSave());

            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new JSONObject();

            currentState.SetField("information", Gfi.Utils.Json.JsonUtility.PreSerialize(GetInformation()));

            needDeleteDiff = true;
        }

        #endregion

        #endregion
    }

    /// <summary>
    ///  Serializable class to save data about a <see cref="ProcessEditorModel"/>.
    /// </summary>
    public class ProcessInformation : JsonEntity
    {
        public List<GoalGraphInformation> goals = new List<GoalGraphInformation>();

        public List<ProcessVariableInformation> variables = new List<ProcessVariableInformation>();

        public ProcessProperties properties = new ProcessProperties();
    }

    public class ProcessProperties : JsonEntity
    {
    }
}
