using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using dtm.graph;
using dtm.process.manager;
using dtm.process.nodes;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

namespace dtm.process
{
    /// <summary>
    /// This class stores all data about a goal : all its <see cref="AbstractProcessNode"/> and its <see cref="GoalSimulator"/>.
    /// </summary>
    public class GoalGraphModel : GraphModel
    {
        #region Fields

        /// <summary>
        /// Name of the graph.
        /// </summary>
        private string graphName;

        /// <summary>
        /// Simulator which checks if operations of this goal are done in the expected order.
        /// </summary>
        private readonly GoalSimulator simulator;

        /// <summary>
        /// Start of the goal, is unique and can not be deleted.
        /// </summary>
        private readonly GoalStartNode startNode;

        /// <summary>
        /// Gets the progress of the simulation of this goal.
        /// </summary>
        public float Progress => simulator.Progress;

        /// <summary>
        /// Gets the number of run of this goal/
        /// </summary>
        public int IterationCount => simulator.IterationCount;

        /// <summary>
        /// Getters for <see cref="graphName"/>.
        /// </summary>
        public string Name
        {
            get => graphName;
            set
            {
                if (graphName != value)
                {
                    graphName = value;
                    GoalSuccessEvent.Name = value + " success";
                    GoalFailEvent.Name = value + " fail";
                    PlayAPI.onGoalNameModified.Invoke(GetInformation() as GoalGraphInformation);
                }
            }
        }

        /// <summary>
        /// If true, <see cref="AbstractProcessOperation"/> will display users guides to show they should be done.
        /// </summary>
        private bool displayOperationGuides = false;

        /// <summary>
        /// Getters for <see cref="displayOperationGuides"/>.
        /// </summary>
        public bool DisplayOperationGuides
        {
            get => displayOperationGuides;
            set
            {
                if (displayOperationGuides != value)
                {
                    displayOperationGuides = value;
                    PlayAPI.onGoalDisplayGuidesModified.Invoke(GetInformation() as GoalGraphInformation);
                }
            }
        }

        /// <summary>
        /// List of entities which listen to this goal updates.
        /// </summary>
        private readonly HashSet<IGoalObserver> observers = new HashSet<IGoalObserver>();

        /// <summary>
        /// Event associated to a success of this goal.
        /// </summary>
        public ProcessEvent GoalSuccessEvent { get; protected set; }

        /// <summary>
        /// Event associated to a fail of this goal.
        /// </summary>
        public ProcessFailEvent GoalFailEvent { get; protected set; }

        /// <summary>
        /// Event associated to an error (an operation of the goal is triggered but not a the expected moment) of this goal.
        /// </summary>
        public ProcessEvent GoalErrorEvent { get; protected set; }

        #region Fields only relevant for XRStories 

        /// <summary>
        /// Preview thumbnail of the story;
        /// </summary>
        private ResourceInformation thumbnail = null;

        /// <summary>
        /// Property for <see cref="thumbnail"/>.
        /// </summary>
        public ResourceInformation Thumbnail
        {
            get => thumbnail;

            set
            {
                if (thumbnail != value)
                {
                    thumbnail = value;
                    PlayAPI.onGoalThumbnailModified.Invoke(Id, value);
                }
            }
        }

        /// <summary>
        /// Describes how score will be displayed.
        /// </summary>
        private ScoreType scoreType;

        /// <summary>
        /// Property for <see cref="scoreType"/>.
        /// </summary>
        public ScoreType ScoreType
        {
            get => scoreType;

            set
            {
                if (scoreType != value)
                {
                    scoreType = value;
                    PlayAPI.onGoalScoreTypeModified.Invoke(Id, value);
                }
            }
        }

        /// <summary>
        /// Estimated duration of the story.
        /// </summary>
        private string duration;

        /// <summary>
        /// Property for <see cref="duration"/>.
        /// </summary>
        public string Duration
        {
            get => duration;

            set
            {
                if (duration != value)
                {
                    duration = value;
                    PlayAPI.onGoalDurationModified.Invoke(Id, value);
                }
            }
        }

        /// <summary>
        /// Required score (%) to consider the story as passed.
        /// </summary>
        private float requiredScore = 0;

        /// <summary>
        /// Property for <see cref="requiredScore"/>.
        /// </summary>
        public float RequiredScore
        {
            get => requiredScore;
            set
            {
                float val = Mathf.Clamp(value, 0, 100);
                if (requiredScore != val)
                {
                    requiredScore = val;
                    PlayAPI.onGoalRequiredScoreModified.Invoke(Id, val);
                }
            }
        }

        #endregion

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new goal with its default nodes.
        /// </summary>
        /// <param name="graphName"></param>
        /// <param name="graphSize"></param>
        public GoalGraphModel(string graphName, Vector2 graphSize) : base(graphSize)
        {
            this.graphName = graphName;
            GoalSuccessEvent = ProcessEventManager.CreateNewEvent(graphName + " success");
            GoalErrorEvent = ProcessEventManager.CreateNewEvent(graphName + " error");
            GoalFailEvent = ProcessEventManager.CreateNewEvent(graphName + " fail", true) as ProcessFailEvent;

            PlayAPI.onGoalCreated?.Invoke(GetInformation() as GoalGraphInformation);

            startNode = new GoalStartNode(this, graphSize / 2 - Vector2.right * 400 - Vector2.up * 50);
            AddNode(startNode);

            var endNode = new GoalSuccessNode(this, graphSize / 2 + Vector2.right * 400 - Vector2.up * 50);
            AddNode(endNode);

            this.simulator = new GoalSimulator(startNode, this);
        }

        /// <summary>
        /// Constructs a goal from a <see cref="GoalGraphInformation"/>.
        /// </summary>
        /// <param name="information"></param>
        public GoalGraphModel(GoalGraphInformation information) : base(information, false)
        {
            if (information is GoalGraphInformation goal)
            {
                graphName = goal.graphName;

                GoalSuccessEvent = ProcessEventManager.CreateNewEvent(System.Convert.ToUInt64(goal.goalSuccessEventId), graphName + " success", false);
                GoalFailEvent = ProcessEventManager.CreateNewEvent(System.Convert.ToUInt64(goal.goalFailEventId), graphName + " fail", true) as ProcessFailEvent;

                try // To support old saves
                {
                    GoalErrorEvent = ProcessEventManager.CreateNewEvent(System.Convert.ToUInt64(goal.goalErrorEventId), graphName + " error", false);
                }
                catch
                {
                    GoalErrorEvent = ProcessEventManager.CreateNewEvent(graphName + " error");
                }
                scoreType = goal.scoreType;
                SetThumbnail(goal.thumbnailId);
                duration = goal.duration;
                requiredScore = goal.requiredScore;
                displayOperationGuides = goal.displayOperationGuides;

                PlayAPI.onGoalCreated?.Invoke(GetInformation() as GoalGraphInformation);

                List<NodeConnection> connections = RecreateNodesAndConnectionFromSave(information);
                this.startNode = GetNode(System.Convert.ToUInt64(goal.startNodeId)) as GoalStartNode;
                this.simulator = new GoalSimulator(startNode, this);

                foreach (NodeConnection co in connections)
                    PlayAPI.onProcessConnectionCreated.Invoke(Id, co.Id, co.GetInformation());
            }
            else
            {
                Debug.LogError("Impossible to recreate the goal graph.");
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override GraphModelInformation GetInformation()
        {
            GraphModelInformation tmp = base.GetInformation();
            List<AbstractGraphNode> sortedNodes = GetNodes();

            //AbstractEventNode (an particulary SendEventNode must be saved first to be loaded first.
            sortedNodes.Sort(delegate (AbstractGraphNode x, AbstractGraphNode y)
            {
                if (x is AbstractEventNode && !(y is AbstractEventNode))
                    return -1;
                else if (y is AbstractEventNode && !(x is AbstractEventNode))
                    return 1;
                else
                {
                    if (x is SendEventNode && !(y is SendEventNode))
                        return -1;
                    else if (y is SendEventNode && !(x is SendEventNode))
                        return 1;
                    else
                        return 0;
                }
            });

            var nodesData = new List<AbstractGraphNodeInformation>();

            foreach (AbstractGraphNode node in sortedNodes)
            {
                nodesData.Add(node.GetInformation());
            }

            var information = new GoalGraphInformation
            {
                id = tmp.id,
                graphSize = tmp.graphSize,
                connections = tmp.connections,
                graphName = graphName,
                nodes = nodesData,
                startNodeId = startNode == null ? "" : startNode.Id.ToString(),
                goalSuccessEventId = GoalSuccessEvent.Id.ToString(),
                goalFailEventId = GoalFailEvent.Id.ToString(),
                goalErrorEventId = GoalErrorEvent.Id.ToString(),
                scoreType = scoreType,
                thumbnailId = thumbnail != null ? thumbnail.id : string.Empty,
                duration = duration,
                requiredScore = RequiredScore,
                displayOperationGuides = DisplayOperationGuides
            };

            return information;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Delete()
        {
            GoalSuccessEvent.Delete();
            GoalFailEvent.Delete();
            GoalErrorEvent.Delete();

            foreach (AbstractProcessNode node in GetNodes())
                node.canBeDeleted = true;

            base.Delete();
            PlayAPI.onGoalDeleted?.Invoke(this.Id);
        }

        /// <summary>
        /// Adds a suscriber to simulation updates about this goal.
        /// </summary>
        /// <param name="observer"></param>
        public void SuscribeToUpdate(IGoalObserver observer)
        {
            if (!observers.Add(observer))
            {
                Console.Log("Impossible to suscribe to " + Name + " process goal more than once", LOG_SEVERITY.Medium);
            }
        }

        /// <summary>
        /// Removes a suscriber from simulation updates about this goal.
        /// </summary>
        /// <param name="observer"></param>
        public void UnsuscribeToUpdate(IGoalObserver observer)
        {
            if (!observers.Remove(observer))
            {
                Console.Log("Impossible to unsuscribe to " + Name + " process goal because this entity did not suscribe previously", LOG_SEVERITY.Medium);
            }
        }

        public void NotifyUpdate(GoalSimulator.GoalState state, AbstractProcessNode nodeTriggeredUpdate)
        {
            foreach (IGoalObserver observer in observers)
            {
                observer.OnGoalUpdate(this, state, nodeTriggeredUpdate);
            }
        }

        /// <summary>
        /// Returns all current suscribers to this goal updates.
        /// </summary>
        /// <returns></returns>
        public HashSet<IGoalObserver> GetSuscribers()
        {
            return observers;
        }

        /// <summary>
        /// Returns a copy of the current <see cref="AbstractProcessNode"/> which was triggered and are waiting for one of their next nodes to be triggered.
        /// </summary>
        /// <returns></returns>
        public List<AbstractProcessNode> GetCurrentNodes()
        {
            return simulator.GetCurrentNodes();
        }

        /// <summary>
        /// Setter for <see cref="thumbnail"/>.
        /// </summary>
        /// <param name="resourceId"></param>
        private void SetThumbnail(string resourceId)
        {
            if (string.IsNullOrEmpty(resourceId))
                return;

            TwinPlayer.StartCoroutine(SetThumbnailCoroutine(resourceId));
        }

        private IEnumerator SetThumbnailCoroutine(string resourceId)
        {
            bool hadToWait = false;

            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
            {
                hadToWait = true;
                yield return null;
            }

            if (LocalLibrary.Instance.resources.TryGetValue(resourceId, out ResourceInformation info))
            {
                thumbnail = info;

                if (hadToWait)
                    PlayAPI.onGoalThumbnailModified.Invoke(Id, thumbnail);
            }
            else
            {
                DigitalTwinMaker.Console.LogError("Impossible to set story thumbnail: no picture found with id " + resourceId, DigitalTwinMaker.LOG_SEVERITY.High);
                thumbnail = null;
            }
        }

        #endregion
    }

    public class GoalGraphInformation : GraphModelInformation
    {
        public string graphName = string.Empty;

        public string startNodeId = string.Empty;

        public string goalSuccessEventId = string.Empty;

        public string goalErrorEventId = string.Empty;

        public string goalFailEventId = string.Empty;

        public string thumbnailId = string.Empty;

        public ScoreType scoreType;

        public string duration;

        public float requiredScore;

        public bool displayOperationGuides = false;
    }

    public enum ScoreType { Number, Percentage, None }
}