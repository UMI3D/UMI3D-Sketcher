using DigitalTwinMaker;
using dtm.graph;
using dtm.process.variable;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{

    [NodeLabel("Condition")]
    public class ConditionNode : AbstractProcessNode, ISwitchNode
    {

        #region Fields

        private IAbstractProcessVariable variable = null;

        #region If variable stores a float value

        /// <summary>
        ///  Evaluation in this order : <see cref="firstValueToCompareTo"/> > <see cref="firstComparator"/> > variable.GetValue().
        /// </summary>
        private float firstValueToCompareTo = 0;

        /// <summary>
        /// Evaluation in this order : <see cref="firstValueToCompareTo"/> > <see cref="firstComparator"/> > variable.GetValue().
        /// </summary>
        private IOTTestComparator firstComparator = IOTTestComparator.None;

        /// <summary>
        /// Evaluation in this order : variable.GetValue() > <see cref="secondComparator"/> > <see cref="secondValueToCompareTo"/>.
        /// </summary>
        private float secondValueToCompareTo = 0;

        /// <summary>
        /// Evaluation in this order : variable.GetValue() > <see cref="secondComparator"/> > <see cref="secondValueToCompareTo"/>.
        /// </summary>
        private IOTTestComparator secondComparator = IOTTestComparator.None;

        #endregion

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new Condition node.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public ConditionNode(GoalGraphModel goalGraph, Vector2 position, bool sendNodeCreatedEvent = true) : base(goalGraph, position, sendNodeCreatedEvent)
        {
            PlayAPI.onProcessVariableDeleted.AddListener(ResetVariable);
        }

        /// <summary>
        /// Constricts a new Condition node from an ProcessNodeInformation.
        /// </summary>
        /// <param name="goalGraph"></param>
        /// <param name="information"></param>
        public ConditionNode(GoalGraphModel goalGraph, AbstractGraphNodeInformation information) : base(goalGraph, information)
        {
            PlayAPI.onProcessVariableDeleted.AddListener(ResetVariable);
        }

        private void ResetVariable(ProcessVariableInformation info)
        {
            if (variable?.Id == Convert.ToUInt64(info.id))
            {
                variable = null;
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is ConditionNodeInformation conditionNodeInformation)
            {
                if (!string.IsNullOrEmpty(conditionNodeInformation.variableId))
                    TwinPlayer.StartCoroutine(SetVariable(Convert.ToUInt64(conditionNodeInformation.variableId)));
                firstComparator = conditionNodeInformation.firstComparator;
                firstValueToCompareTo = conditionNodeInformation.firstValueToCompareTo;
                secondComparator = conditionNodeInformation.secondComparator;
                secondValueToCompareTo = conditionNodeInformation.secondValueToCompareTo;
            }
        }

        private IEnumerator SetVariable(ulong id)
        {
            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading() || !ProcessEditorModel.Instance.IsLoaded)
            {
                yield return null;
            }

            variable = ProcessVariablesManager.GetProcessVariable(id);
            if (variable == null)
                DigitalTwinMaker.Console.LogError("Impossible to set up condition variable.", LOG_SEVERITY.High);
            else
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override List<AbstractProcessNode> GetNextNodes()
        {
            var res = new List<AbstractProcessNode>();

            NodePort choosenPort;

            if (EvaluateCondition())
            {
                choosenPort = outputPorts[0];
            }
            else
            {
                choosenPort = outputPorts[1];
            }

            foreach (NodeConnection connection in choosenPort.GetConnections())
            {
                if (connection.endPort.Node is ISwitchNode switchNode)
                    res.AddRange(switchNode.GetNextNodes());
                else if (connection.endPort.Node is AbstractProcessNode processNode)
                    res.Add(processNode);
                else
                    Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
            }

            return res;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override List<AbstractProcessNode> GetRealNextNodes()
        {
            var res = new List<AbstractProcessNode>();

            NodePort choosenPort;

            if (EvaluateCondition())
            {
                choosenPort = outputPorts[0];
            }
            else
            {
                choosenPort = outputPorts[1];
            }

            foreach (NodeConnection connection in choosenPort.GetConnections())
            {
                if (connection.endPort.Node is AbstractProcessNode processNode)
                    res.Add(processNode);
                else
                    Debug.LogError("AbstractProcessNode are only made to work with other AbstractProcessNodes, not with AbstractGraphNode in general like " + connection.endPort.Node.GetType());
            }

            return res;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void Clear()
        {
            PlayAPI.onProcessVariableDeleted.RemoveListener(ResetVariable);
        }

        /// <summary>
        /// Evaluates the condition of the node to decide which output must be used.
        /// </summary>
        /// <returns></returns>
        protected virtual bool EvaluateCondition()
        {
            if (variable == null)
                return true;
            else if (variable is ProcessFloatVariable f)
            {
                return PerformSingleTest(f, firstComparator, firstValueToCompareTo) && PerformSingleTest(f, secondComparator, secondValueToCompareTo, true);
            }
            else
            {
                DigitalTwinMaker.Console.LogError("Condition node error : variable not supported " + variable.GetType(), LOG_SEVERITY.High);
                return false;
            }
        }

        private bool PerformSingleTest(ProcessFloatVariable f, IOTTestComparator comparator, float valueToCompareTo, bool reverseOrder = false)
        {
            if (reverseOrder)
            {
                switch (comparator)
                {
                    case IOTTestComparator.Greater:
                        comparator = IOTTestComparator.Less;
                        break;
                    case IOTTestComparator.Less:
                        comparator = IOTTestComparator.Greater;
                        break;
                    case IOTTestComparator.GreaterOrEqual:
                        comparator = IOTTestComparator.LessOrEqual;
                        break;
                    case IOTTestComparator.LessOrEqual:
                        comparator = IOTTestComparator.GreaterOrEqual;
                        break;
                }
            }

            switch (comparator)
            {
                case IOTTestComparator.Greater:
                    return valueToCompareTo > f.GetValue();
                case IOTTestComparator.Less:
                    return valueToCompareTo < f.GetValue(); ;
                case IOTTestComparator.GreaterOrEqual:
                    return valueToCompareTo >= f.GetValue(); ;
                case IOTTestComparator.LessOrEqual:
                    return valueToCompareTo <= f.GetValue(); ;
                case IOTTestComparator.Different:
                    return f.GetValue() != valueToCompareTo;
                case IOTTestComparator.Equal:
                    return f.GetValue() == valueToCompareTo;
                case IOTTestComparator.None:
                    return true;
                default:
                    UnityEngine.Debug.Log(comparator + " is not an operator supported");
                    return false;
            }
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            ProcessNodeInformation information = new ConditionNodeInformation
            {
                variableId = variable != null ? variable.Id.ToString() : string.Empty,
                firstComparator = firstComparator,
                firstValueToCompareTo = firstValueToCompareTo,
                secondComparator = secondComparator,
                secondValueToCompareTo = secondValueToCompareTo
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

            outputPorts = new List<NodePort> {
                new NodePort(this, NodePortType.Output, true),
                new NodePort(this, NodePortType.Output, true)
            };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetConditionNodeVariable setVariableMessage:
                    TwinPlayer.StartCoroutine(SetVariable(Convert.ToUInt64(setVariableMessage.variableId)));
                    break;
                case SetConditionNodeFirstComparatorMessage setConditionNodeFirstComparatorMessage:
                    firstComparator = setConditionNodeFirstComparatorMessage.comparator;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetConditionNodeSecondComparatorMessage setConditionNodeSecondComparatorMessage:
                    secondComparator = setConditionNodeSecondComparatorMessage.comparator;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetConditionNodeFirstValueToCompareToMessage setConditionNodeFirstValueToCompareToMessage:
                    firstValueToCompareTo = setConditionNodeFirstValueToCompareToMessage.v;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetConditionNodeSecondValueToCompareToMessage conditionNodeSecondValueToCompareToMessage:
                    secondValueToCompareTo = conditionNodeSecondValueToCompareToMessage.v;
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
            var clone = new ConditionNode(this.graph as GoalGraphModel, this.position, false)
            {
                firstComparator = firstComparator,
                firstValueToCompareTo = firstValueToCompareTo,
                secondComparator = secondComparator,
                secondValueToCompareTo = secondValueToCompareTo,
                variable = variable
            };

            return clone;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[Condition node]";
        }

        #endregion
    }

    #region Message 

    public class ConditionNodeInformation : ProcessNodeInformation
    {
        public string variableId;

        public float firstValueToCompareTo;
        public IOTTestComparator firstComparator;

        public float secondValueToCompareTo;
        public IOTTestComparator secondComparator;
    }

    public class SetConditionNodeVariable : ProcessNodeMessage
    {
        public string variableId;
    }

    public class SetConditionNodeFirstComparatorMessage : ProcessNodeMessage
    {
        public IOTTestComparator comparator;
    }

    public class SetConditionNodeSecondComparatorMessage : ProcessNodeMessage
    {
        public IOTTestComparator comparator;
    }

    public class SetConditionNodeFirstValueToCompareToMessage : ProcessNodeMessage
    {
        public float v;
    }

    public class SetConditionNodeSecondValueToCompareToMessage : ProcessNodeMessage
    {
        public float v;
    }

    #endregion
}
