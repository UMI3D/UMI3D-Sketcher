using dtm.graph;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace dtm.process.nodes
{

    [NodeLabel("Operation")]
    public class OperationNode : AbstractProcessNode
    {
        #region Fields

        /// <summary>
        /// Id of the associated operation.
        /// </summary>
        public string OperationId => operation?.Id;

        public string OperationName => operation?.name;

        public AbstractProcessOperation operation;

        /// <summary>
        /// Condition type for the input of this node.
        /// </summary>
        public OperationPortType ConditionType { get; private set; }

        /// <summary>
        /// Impact of this node on its <see cref="GoalGraphModel.Progress"/>.
        /// </summary>
        public float ImpactOnProgress { get; private set; } = 0.0f;


        /// <summary>
        /// Stores all direct previous nodes reached.
        /// </summary>
        private readonly HashSet<AbstractProcessNode> previousNodeReached = new HashSet<AbstractProcessNode>();

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new Operation node.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        /// <param name="operationName"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public OperationNode(GoalGraphModel goalGraph, Vector2 position, string operationId, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            this.operation = ProcessOperationManager.GetOperationWithId(operationId);
            if (operation == null)
                Debug.LogError("Error you try to create an operation node but impossible to find an operation with id " + operationId);

            if (sendNodeCreatedEvent)
                PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
        }

        /// <summary>
        /// Constructs a new Operation node from <see cref="OperationNodeInformation"/>.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public OperationNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {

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
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is OperationNodeInformation operationInformation)
            {
                DigitalTwinMaker.TwinPlayer.StartCoroutine(SetOperation(operationInformation.operationId));
                this.ImpactOnProgress = operationInformation.impactOnProgress;

                SetConditionType(operationInformation.conditionType);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(OperationNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// Sets <see cref="operation"/>.
        /// </summary>
        /// <param name="operationId"></param>
        /// <returns></returns>
        private IEnumerator SetOperation(string operationId)
        {
            if (string.IsNullOrEmpty(operationId))
                yield break;

            while (DigitalTwinMaker.TwinPlayer.Instance.IsSceneLoading() || DigitalTwinMaker.TwinPlayer.Instance.IsSceneDiffLoading() || !ProcessEditorModel.Instance.IsLoaded)
                yield return null;

            this.operation = ProcessOperationManager.GetOperationWithId(operationId);

            if (this.operation == null)
                DigitalTwinMaker.Console.LogError("Impossible to create an operation node from save : impossible to find associated operation with id " + operationId, DigitalTwinMaker.LOG_SEVERITY.High);
            else
                PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);

        }

        /// <summary>
        /// Sets <see cref="ConditionType"/>.
        /// </summary>
        /// <param name="type"></param>
        private void SetConditionType(OperationPortType type)
        {
            ConditionType = type;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {

        }

        /// <summary>
        /// If <see cref="ConditionType"/> is equal to OR or AND, checks if this operation can be done regarding this condition.
        /// </summary>
        /// <returns></returns>
        public bool IsConditionVerified()
        {
            bool res = false;

            switch (ConditionType)
            {
                case OperationPortType.None:
                    res = true;
                    break;
                case OperationPortType.And:
                    res = true;
                    foreach (NodePort port in inputPorts)
                    {
                        foreach (NodeConnection connection in port.GetConnections().Where(c => c.startPort.Node is OperationNode || c.startPort.Node is ConditionNode || c.startPort.Node is EventReceivedNode))
                        {
                            if (!previousNodeReached.Contains(connection.startPort.Node as AbstractProcessNode))
                            {
                                res = false;
                                break;
                            }
                        }
                    }
                    break;
                case OperationPortType.Or:
                    foreach (NodePort port in inputPorts)
                    {
                        foreach (NodeConnection connection in port.GetConnections())
                        {
                            if (previousNodeReached.Contains(connection.startPort.Node as AbstractProcessNode))
                            {
                                res = true;
                                break;
                            }
                        }
                    }
                    break;
                case OperationPortType.Xor:
                    int i = 0;
                    foreach (NodePort port in inputPorts)
                    {
                        foreach (NodeConnection connection in port.GetConnections())
                        {
                            if (previousNodeReached.Contains(connection.startPort.Node as AbstractProcessNode))
                            {
                                i++;
                            }
                        }
                    }

                    res = i == 1;
                    break;
                default:
                    break;
            }

            return res;
        }

        public bool HasRealInputCondition()
        {
            return ConditionType != OperationPortType.None && inputPorts[0].GetConnections().Count > 1;
        }

        /// <summary>
        /// Notifies this node, that a direct previous node is reached.
        /// </summary>
        /// <param name="node"></param>
        public void AddPreviousNodeReached(AbstractProcessNode node)
        {
            previousNodeReached.Add(node);
        }

        /// <summary>
        /// Clears all previous nodes reached.
        /// </summary>
        public void ClearPreviousNodeReached()
        {
            previousNodeReached.Clear();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new OperationNodeInformation
            {
                operationId = OperationId,
                operationName = OperationName,
                conditionType = ConditionType,
                impactOnProgress = ImpactOnProgress,
            };
            SetNodeInformation(information, false);

            return information;
        }

        /// <summary>
        /// Asks the view to hide a notification.
        /// </summary>
        public void HideNotif()
        {
            PlayAPI.SendMessageToNodeView(graph.Id, Id, new HideNotifOperationNodeNotification());
        }

        /// <summary>
        /// Asks the view to display an error notification.
        /// </summary>
        public void ShowErrorNotif()
        {
            PlayAPI.SendMessageToNodeView(graph.Id, Id, new ShowErrorNotifOperationNodeNotification());
        }

        /// <summary>
        /// Asks the view to display a validation notification.
        /// </summary>
        internal void ShowValidatedNotif()
        {
            PlayAPI.SendMessageToNodeView(graph.Id, Id, new ShowValidatedNotifOperationNodeNotification());
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetOperationConditionTypeMessage conditionMessage:
                    if (ConditionType != conditionMessage.inputPortType)
                    {
                        ConditionType = conditionMessage.inputPortType;
                        PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    }
                    break;
                case SetOperationImpactOnProgressMessage impactOnProgressMessage:
                    if (ImpactOnProgress != impactOnProgressMessage.impactOnProgress)
                    {
                        ImpactOnProgress = impactOnProgressMessage.impactOnProgress;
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
            return "[Operation node | name : " + OperationName + "; impact on progress : " + ImpactOnProgress + "]";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new OperationNode(this.graph as GoalGraphModel, this.position, this.operation.Id, false)
            {
                ConditionType = ConditionType,
                ImpactOnProgress = ImpactOnProgress,
                operation = operation
            };

            return clone;
        }

        #endregion
    }

    #region Messages 

    public class OperationNodeInformation : ProcessNodeInformation
    {
        public string operationId = string.Empty;

        public string operationName = string.Empty; // Only to send the name to the Sketcher

        public OperationPortType conditionType = OperationPortType.None;

        public float impactOnProgress = 0.0f;
    }

    public class SetOperationConditionTypeMessage : ProcessNodeMessage
    {
        public OperationPortType inputPortType = OperationPortType.None;
    }

    public class SetOperationImpactOnProgressMessage : ProcessNodeMessage
    {
        public float impactOnProgress = 0;
    }

    public class HideNotifOperationNodeNotification : ProcessNodeNotification
    {

    }

    public class ShowErrorNotifOperationNodeNotification : ProcessNodeNotification
    {

    }

    public class ShowValidatedNotifOperationNodeNotification : ProcessNodeNotification
    {

    }

    #endregion

    public enum OperationPortType
    {
        None,
        And,
        Or,
        Xor
    }
}
