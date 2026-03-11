using dtm.process.nodes;
using dtm.process;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.Controller.Node.Event;
using Intraverse.GraphEditor.Implementation.Controller;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Intraverse.EventModule.Common;
using dtm.process.variable;
using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using dtm.process.manager;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common.Serializer;

namespace Intraverse.GraphEditor.Controller
{
    public static class ProcessToGraphConverter 
    {
        static Dictionary<string, IntraverseEvent> processEventsToIntraverseEvents = new();
        static Dictionary<string, GraphVariable> processVarToGraphVar = new();
        static Dictionary<string, Queue<ulong>> processPortIdToMergeOutputId = new();

        static string errorReport;

        public static void TryConvert(ProcessInformation processSave)
        {
            errorReport = "---------- TRY CONVERT PROCESS TO GRAPH ----------\n";

            CreateAllVariables(processSave.variables);

            processEventsToIntraverseEvents = CreateAllEvents(processSave.goals);

            AbstractAsset empty = PlayAPI.CreateNewAsset();
            empty.Label = "Process Management";

            foreach (GoalGraphInformation process in processSave.goals)
            {
                Graph graph = Common.GraphEditor.controller.CreateGraph();
                graph.Name = process.graphName;
                Common.GraphEditor.controller.SetGraphProperties(graph);

                Dictionary<string, ulong> processNodeIdToGraphNodeId = new();
                Dictionary<string, ulong> processPortIdToGraphAnchorId = new();
                processPortIdToMergeOutputId = new();

                Dictionary<string, dtm.graph.AbstractGraphNodeInformation> processNodes = new();

                foreach (dtm.graph.AbstractGraphNodeInformation nodeInformation in process.nodes)
                {
                    processNodes[nodeInformation.id] = nodeInformation;

                    string nodeType = string.Empty;

                    Vector2 factor = Vector2.one;
                    Vector2 offset = new(5000, 5000);

                    switch (nodeInformation.nodeType)
                    {
                        case "dtm.process.nodes.AchievementNode":
                            break;
                        case "dtm.process.nodes.ConditionNode":
                            nodeType = typeof(IfNode).AssemblyQualifiedName.ToString();
                            break;
                        case "dtm.process.nodes.GoalStartNode":
                            nodeType = "Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle.OnStartNode";
                            break;
                        case "dtm.process.nodes.GoalFailNode":
                        case "dtm.process.nodes.GoalSuccessNode":
                        case "dtm.process.nodes.SendEventNode":
                            nodeType = typeof(Node.Event.SendEventNode).AssemblyQualifiedName.ToString();
                            factor = new Vector2(1.3f, 1.5f);
                            break;
                        case "dtm.process.nodes.FailReceivedNode":
                        case "dtm.process.nodes.EventReceivedNode":
                            nodeType = typeof(Node.Event.ReceivedEventNode).AssemblyQualifiedName.ToString();
                            factor = new Vector2(1.3f, 1.5f);
                            break;
                        case "dtm.process.nodes.MergeNode":
                            nodeType = typeof(SequenceNode).AssemblyQualifiedName.ToString();
                            break;
                        case "dtm.process.nodes.OperationNode":
                            nodeType = typeof(ProcessOperationNode).AssemblyQualifiedName.ToString();
                            factor = new Vector2(1.3f, 1.7f);
                            break;
                        case "dtm.process.nodes.RandomLoopNode":
                            break;
                        case "dtm.process.nodes.RandomNode":
                            break;
                        case "dtm.process.nodes.ScoreNode":
                            nodeType = typeof(SetVariableNode).AssemblyQualifiedName.ToString();
                            break;
                        case "dtm.process.nodes.TimerNode":
                            if (nodeInformation is TimerNodeInformation timerInfo)
                            {
                                if (timerInfo.mode == TimerNodeMode.Start)
                                    nodeType = typeof(Node.Flow.TimerNode).AssemblyQualifiedName.ToString();
                            }

                            break;
                        default:
                            break;
                    }

                    IEnumerable<GraphNode> nodes = null;

                    if (!string.IsNullOrWhiteSpace(nodeType))
                    {
                        nodes = Common.GraphEditor.controller.CreateNodes(graph.Id,
                            new List<string> { nodeType },
                            new List<Vector2>() { Vector2.Scale((nodeInformation.position - offset), factor) });
                    } else
                    {
                        errorReport += $"This node was not handled  {nodeInformation.nodeType} in graph { process.graphName }\n";
                    }

                    if (nodes is null || nodes.Count() != 1)
                        continue;

                    GraphNode nodeCreated = nodes.First();
                    switch (nodeInformation.nodeType)
                    {
                        case "dtm.process.nodes.AchievementNode":
                            break;
                        case "dtm.process.nodes.ConditionNode":
                            processPortIdToGraphAnchorId[nodeInformation.inputPortIds[0]] = nodeCreated.Inputs[0].Id;
                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[0]] = nodeCreated.Outputs[0].Id;
                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[1]] = nodeCreated.Outputs[1].Id;

                            ConvertConditionNode(graph.Id, nodeInformation as ConditionNodeInformation, nodeCreated);
                            break;
                        case "dtm.process.nodes.GoalStartNode":
                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[0]] = nodeCreated.Outputs[0].Id;
                            break;
                        case "dtm.process.nodes.GoalFailNode":
                        case "dtm.process.nodes.GoalSuccessNode":
                        case "dtm.process.nodes.SendEventNode":
                            processPortIdToGraphAnchorId[nodeInformation.inputPortIds[0]] = nodeCreated.Inputs[0].Id;

                            EventNodeInformation sendEventInfo = nodeInformation as EventNodeInformation;

                            if (processEventsToIntraverseEvents.ContainsKey(sendEventInfo.eventId))
                            {
                                Common.GraphEditor.controller.SetNodeInputValue(graph.Id, nodeCreated.Id, nodeCreated.Inputs[1].Id, GraphObjectSerializer.TrySerialize(processEventsToIntraverseEvents[sendEventInfo.eventId]));
                            }
                            else
                            {
                                Debug.LogError("SendEventNode : impossible to set event");
                            }

                            break;
                        case "dtm.process.nodes.FailReceivedNode":
                        case "dtm.process.nodes.EventReceivedNode":
                            EventNodeInformation eventNodeInfo = nodeInformation as EventNodeInformation;

                            IntraverseEvent ev = null;
                            if (processEventsToIntraverseEvents.ContainsKey(eventNodeInfo.eventId))
                            {
                                ev = processEventsToIntraverseEvents[eventNodeInfo.eventId];

                            } else if (ev is null)
                            {
                                ev = EventModuleController.GetEvents().Where(e => e.Name == eventNodeInfo.eventName).FirstOrDefault();
                            }

                            if (ev is not null)
                            {
                                Common.GraphEditor.controller.SetNodeInputValue(graph.Id, nodeCreated.Id, nodeCreated.Inputs[0].Id, GraphObjectSerializer.TrySerialize(ev));
                            } else
                            {
                                Debug.LogError($"EventReceivedNode impossible to set event {graph.Name} {eventNodeInfo.eventName}");
                            }

                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[0]] = nodeCreated.Outputs[0].Id;
                            break;
                        case "dtm.process.nodes.MergeNode":
                            Common.GraphEditor.controller.SetNodeInputValue(graph.Id, nodeCreated.Id, nodeCreated.Inputs[1].Id, GraphObjectSerializer.TrySerialize(10));
                            
                            processPortIdToGraphAnchorId[nodeInformation.inputPortIds[0]] = nodeCreated.Inputs[0].Id;
                            processPortIdToMergeOutputId[nodeInformation.outputPortIds[0]] = new Queue<ulong>();
                            
                            for (int i = 0; i < nodeCreated.Outputs.Count; i++)
                            {
                                processPortIdToMergeOutputId[nodeInformation.outputPortIds[0]].Enqueue(nodeCreated.Outputs[i].Id);
                            }

                            break;
                        case "dtm.process.nodes.OperationNode":
                            ProcessOperationEvent opEvent = ProcessOperationManager.GetOperationWithId((nodeInformation as OperationNodeInformation).operationId).OperationEvent;

                            Common.GraphEditor.controller.SetNodeInputValue(graph.Id, nodeCreated.Id, nodeCreated.Inputs[2].Id, GraphObjectSerializer.TrySerialize(opEvent));
                            Common.GraphEditor.controller.SetNodeInputValue(graph.Id, nodeCreated.Id, nodeCreated.Inputs[3].Id, GraphObjectSerializer.TrySerialize(process.displayOperationGuides));

                            processNodeIdToGraphNodeId[nodeInformation.id] = nodeCreated.Id;

                            processPortIdToGraphAnchorId[nodeInformation.inputPortIds[0]] = nodeCreated.Inputs[0].Id;
                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[0]] = nodeCreated.Outputs[0].Id;

                            break;
                        case "dtm.process.nodes.RandomLoopNode":
                            break;
                        case "dtm.process.nodes.RandomNode":
                            break;
                        case "dtm.process.nodes.ScoreNode":
                            processPortIdToGraphAnchorId[nodeInformation.inputPortIds[0]] = nodeCreated.Inputs[0].Id;
                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[0]] = nodeCreated.Outputs[0].Id;

                            ConvertSetScoreNode(graph.Id, nodeInformation as ScoreNodeInformation, nodeCreated);
                            break;
                        case "dtm.process.nodes.TimerNode":
                            processPortIdToGraphAnchorId[nodeInformation.inputPortIds[0]] = nodeCreated.Inputs[0].Id;
                            processPortIdToGraphAnchorId[nodeInformation.outputPortIds[0]] = nodeCreated.Outputs[0].Id;
                            break;
                        default:
                            break;
                    }
                }

                ReCreateLinks(graph.Id, graph.Name, process.connections, processPortIdToGraphAnchorId, processNodes);

                (Common.GraphEditor.controller as IntraverseGraphEditorController).AddGraphToObject(empty, graph.Id);

                ProcessEditorModel.Instance.Reset(true);
            }

            int nbOfLine = errorReport.Split('\n').Length - 1;

            errorReport += "Number of errors " + nbOfLine + ".";

            Debug.LogError(errorReport);
        }

        /// <summary>
        /// Creates a unique graph to gather all ProcessEvent nodes and convert them to Create Event Node in one graph.
        /// </summary>
        private static Dictionary<string, IntraverseEvent> CreateAllEvents(IEnumerable<GoalGraphInformation> processes)
        {
            Dictionary<string, IntraverseEvent> processEventNameToIntrarseEvent = new();

            Graph graph = Common.GraphEditor.controller.CreateGraph();
            graph.Name = "Global Events";
            Common.GraphEditor.controller.SetGraphProperties(graph);

            int i = 0;

            foreach (GoalGraphInformation process in processes)
            {
                foreach (dtm.graph.AbstractGraphNodeInformation nodeInformation in process.nodes)
                {
                    switch (nodeInformation.nodeType)
                    {
                        case "dtm.process.nodes.GoalFailNode":
                        case "dtm.process.nodes.GoalSuccessNode":
                        case "dtm.process.nodes.SendEventNode":

                            if (nodeInformation is EventNodeInformation eventNodeInfo)
                            {
                                if (processEventNameToIntrarseEvent.ContainsKey(eventNodeInfo.eventName))
                                    continue;

                                IEnumerable<GraphNode> nodes = Common.GraphEditor.controller.CreateNodes(graph.Id,
                                    new List<string> { typeof(Node.Event.CreateEventNode).AssemblyQualifiedName.ToString() },
                                    new List<Vector2> { new(0, -4000 + i * 75) });

                                Debug.Assert(nodes.Count() == 1);

                                GraphNode node = nodes.First();

                                Common.GraphEditor.controller.SetNodeInputValue(graph.Id, node.Id, node.Inputs[0].Id, eventNodeInfo.eventName);
                                //node.Inputs[0].OnTrigger(node.Inputs[0], eventNodeInfo.eventName);

                                processEventNameToIntrarseEvent.Add(eventNodeInfo.eventId, (IntraverseEvent) node.Outputs[0].Value);

                                i++;
                            }
                            else
                            {
                                Debug.LogError("NOOOO");
                            }

                            break;
                    }
                }
            }

            if (i == 0)
                Common.GraphEditor.controller.DeleteGraph(graph.Id);

            return processEventNameToIntrarseEvent;
        }

        private static void CreateAllVariables(IEnumerable<ProcessVariableInformation> variables)
        {
            processVarToGraphVar = new();

            foreach (ProcessVariableInformation variable in variables)
            {
                float value = 0;
                if (variable is ProcessScoreInformation scoreInfo)
                    value = scoreInfo.startValue;

                GraphVariable graphVar = Common.GraphEditor.controller.CreateVariable(0, variable.name, typeof(float).AssemblyQualifiedName, value.ToString(), Common.Interface.GraphVariableType.Variable);

                processVarToGraphVar[variable.id] = graphVar;
            }
        }

        private static void ConvertConditionNode(ulong graphId, ConditionNodeInformation conditionInformation, GraphNode ifNode)
        {
            GraphNode comparatorNode = Common.GraphEditor.controller.CreateNodes(graphId,
                new List<string> { typeof(ComparatorNode).AssemblyQualifiedName.ToString() },
                new List<Vector2> { ifNode.Position - new Vector2(300, -150) }).First();

            ComparatorNode.ComparatorMode mode = default;

            switch (conditionInformation.secondComparator)
            {
                case IOTTestComparator.Equal:
                    mode = ComparatorNode.ComparatorMode.Equal;
                    break;
                case IOTTestComparator.Greater:
                    mode = ComparatorNode.ComparatorMode.Greater;
                    break;
                case IOTTestComparator.Less:
                    mode = ComparatorNode.ComparatorMode.Lower;
                    break;
                case IOTTestComparator.GreaterOrEqual:
                    mode = ComparatorNode.ComparatorMode.GreaterOrEqual;
                    break;
                case IOTTestComparator.LessOrEqual:
                    mode = ComparatorNode.ComparatorMode.LowerOrEqual;
                    break;
                case IOTTestComparator.Different:
                    mode = ComparatorNode.ComparatorMode.Different;
                    break;
                case IOTTestComparator.None:
                    break;
                default:
                    break;
            }

            Common.GraphEditor.controller.SetNodeInputValue(graphId, comparatorNode.Id, comparatorNode.Inputs[0].Id, GraphObjectSerializer.TrySerialize(mode));
            Common.GraphEditor.controller.SetNodeInputValue(graphId, comparatorNode.Id, comparatorNode.Inputs[2].Id, GraphObjectSerializer.TrySerialize(conditionInformation.secondValueToCompareTo));
            //comparatorNode.Inputs[0].OnTrigger(comparatorNode.Inputs[0], mode);
            //comparatorNode.Inputs[2].OnTrigger(comparatorNode.Inputs[2], conditionInformation.secondValueToCompareTo);

            GraphNode node = Common.GraphEditor.controller.CreateNodes(graphId,
                new List<string> { typeof(GetVariableNode).AssemblyQualifiedName.ToString() },
                new List<Vector2> { ifNode.Position - new Vector2(600, -150) }).First();

            Common.GraphEditor.controller.SetNodeInputValue(graphId, node.Id, node.Inputs[0].Id, GraphObjectSerializer.TrySerialize(((ulong)0, processVarToGraphVar[conditionInformation.variableId].Id)));
            //node.Inputs[0].OnTrigger(node.Inputs[0], ((ulong) 0, processVarToGraphVar[conditionInformation.variableId].Id));

            Common.GraphEditor.controller.CreateLink(graphId, comparatorNode.Outputs[0].Id, ifNode.Inputs[1].Id);

            Common.GraphEditor.controller.CreateLink(graphId, node.Outputs[0].Id, comparatorNode.Inputs[1].Id);
        }
    
        private static void ConvertSetScoreNode(ulong graphId, ScoreNodeInformation scoreNodeInformation, GraphNode setVariableNode)
        {
            Common.GraphEditor.controller.SetNodeInputValue(graphId, setVariableNode.Id, setVariableNode.Inputs[1].Id, GraphObjectSerializer.TrySerialize(((ulong)0, processVarToGraphVar[scoreNodeInformation.scoreId].Id)));
            //setVariableNode.Inputs[1].OnTrigger(setVariableNode.Inputs[1], ((ulong)0, processVarToGraphVar[scoreNodeInformation.scoreId].Id));

            switch (scoreNodeInformation.mode)
            {
                case ScoreNodeMode.Add:
                case ScoreNodeMode.Soustract:
                    GraphNode operationNode = Common.GraphEditor.controller.CreateNodes(graphId,
                new List<string> { typeof(Node.Math.Calculus.OperationNode).AssemblyQualifiedName.ToString() },
                new List<Vector2> { setVariableNode.Position - new Vector2(600, 0) }).First();

                    GraphNode getVariableNode = Common.GraphEditor.controller.CreateNodes(graphId,
               new List<string> { typeof(GetVariableNode).AssemblyQualifiedName.ToString() },
               new List<Vector2> { setVariableNode.Position - new Vector2(800, 0) }).First();

                    Common.GraphEditor.controller.SetNodeInputValue(graphId, getVariableNode.Id, getVariableNode.Inputs[0].Id, GraphObjectSerializer.TrySerialize(((ulong)0, processVarToGraphVar[scoreNodeInformation.scoreId].Id)));
                    Common.GraphEditor.controller.SetNodeInputValue(graphId, operationNode.Id, operationNode.Inputs[2].Id, GraphObjectSerializer.TrySerialize(scoreNodeInformation.scoreImpact));
                    Common.GraphEditor.controller.SetNodeInputValue(graphId, operationNode.Id, operationNode.Inputs[0].Id, GraphObjectSerializer.TrySerialize(
                        (scoreNodeInformation.mode == ScoreNodeMode.Add) ? Node.Math.Calculus.OperationNode.OperationMode.Addition : Node.Math.Calculus.OperationNode.OperationMode.Subtraction)
                        );

                    //getVariableNode.Inputs[0].OnTrigger(getVariableNode.Inputs[0], ((ulong)0, processVarToGraphVar[scoreNodeInformation.scoreId].Id));
                    //operationNode.Inputs[2].OnTrigger(operationNode.Inputs[2], scoreNodeInformation.scoreImpact);
                    //operationNode.Inputs[0].OnTrigger(operationNode.Inputs[0],
                        //(scoreNodeInformation.mode == ScoreNodeMode.Add) ? Node.Math.Calculus.OperationNode.OperationMode.Addition : Node.Math.Calculus.OperationNode.OperationMode.Subtraction);
                    

                    Common.GraphEditor.controller.CreateLink(graphId, operationNode.Outputs[0].Id, setVariableNode.Inputs[2].Id);
                    Common.GraphEditor.controller.CreateLink(graphId, getVariableNode.Outputs[0].Id, operationNode.Inputs[1].Id);
                    break;
                case ScoreNodeMode.Set:
                    //setVariableNode.Inputs[2].OnTrigger(setVariableNode.Inputs[2], scoreNodeInformation.scoreImpact);
                    Common.GraphEditor.controller.SetNodeInputValue(graphId, setVariableNode.Id, setVariableNode.Inputs[2].Id, GraphObjectSerializer.TrySerialize(scoreNodeInformation.scoreImpact));
                    break;
                default:
                    break;
            }
        }

        private static void ReCreateLinks(ulong graphId, string graphName, IEnumerable<dtm.graph.NodeConnectionInformation> connections, Dictionary<string, ulong> processPortIdToGraphAnchorId, Dictionary<string, dtm.graph.AbstractGraphNodeInformation> processNodes)
        {
            Dictionary<string, List<dtm.graph.NodeConnectionInformation>> connectionByInputs = new();
            foreach (dtm.graph.NodeConnectionInformation connectionInfo in connections)
            {
                if (connectionByInputs.ContainsKey(connectionInfo.startPortId))
                {
                    connectionByInputs[connectionInfo.startPortId].Add(connectionInfo);
                } else
                {
                    connectionByInputs.Add(connectionInfo.startPortId, new List<dtm.graph.NodeConnectionInformation>() { connectionInfo });
                }
            }

            foreach ((string startPortId, List<dtm.graph.NodeConnectionInformation> cos) in connectionByInputs)
            {
                if (cos.Count > 1)
                {
                    if (processPortIdToGraphAnchorId.ContainsKey(cos[0].endPortId))
                    {
                        if (processPortIdToMergeOutputId.ContainsKey(startPortId))
                        {
                            for (int i = 0; i < cos.Count; i++)
                            {
                                Common.GraphEditor.controller.CreateLink(graphId, processPortIdToMergeOutputId[startPortId].Dequeue(), processPortIdToGraphAnchorId[cos[i].endPortId]);
                            }
                        }
                        else if (processPortIdToGraphAnchorId.ContainsKey(startPortId))
                        {
                            GraphNode sequenceNode = Common.GraphEditor.controller.CreateNodes(graphId,
                            new List<string> { typeof(SequenceNode).AssemblyQualifiedName.ToString() },
                            new List<Vector2> { Vector2.zero }).First();

                            Common.GraphEditor.controller.SetNodeInputValue(graphId, sequenceNode.Id, sequenceNode.Inputs[1].Id, GraphObjectSerializer.TrySerialize(cos.Count));
                            //sequenceNode.Inputs[1].OnTrigger(sequenceNode.Inputs[1], cos.Count);

                            Common.GraphEditor.controller.CreateLink(graphId, processPortIdToGraphAnchorId[startPortId], sequenceNode.Inputs[0].Id);

                            for (int i = 0; i < cos.Count; i++)
                            {
                                Common.GraphEditor.controller.CreateLink(graphId, sequenceNode.Outputs[i].Id, processPortIdToGraphAnchorId[cos[i].endPortId]);
                            }
                        }
                        else
                        {
                            errorReport += $"Impossible to create a link from {processNodes[cos[0].startNodeId].nodeType} and {processNodes[cos[0].endNodeId].nodeType} in graph {graphName} \n";
                            continue;
                        }
                    }
                    else
                    {
                        errorReport += $"Impossible to create a link from {processNodes[cos[0].startNodeId].nodeType} and {processNodes[cos[0].endNodeId].nodeType} in graph {graphName} \n";
                    }
                }
                else if (cos.Count == 1)
                {
                    if (processPortIdToGraphAnchorId.ContainsKey(startPortId) && processPortIdToGraphAnchorId.ContainsKey(cos[0].endPortId))
                    {
                        GraphLink link = Common.GraphEditor.controller.CreateLink(graphId,
                            processPortIdToGraphAnchorId[startPortId],
                             processPortIdToGraphAnchorId[cos[0].endPortId]);

                        Debug.Assert(link is not null);
                    } else
                    {
                        errorReport += $"Impossible to create a link from { processNodes[cos[0].startNodeId].nodeType } and { processNodes[cos[0].endNodeId].nodeType } in graph { graphName } \n";
                    }
                }
                else
                {
                    errorReport += $"Impossible to create a link from {processNodes[cos[0].startNodeId].nodeType} and {processNodes[cos[0].endNodeId].nodeType} in graph {graphName} \n";
                }
            }
        }

        public static IntraverseEvent? GetIntraverseEventFromProcessEvent(string processEventId)
        {
            if (processEventsToIntraverseEvents.ContainsKey(processEventId))
            {
                return processEventsToIntraverseEvents[processEventId];
            }

            ProcessEvent processEvent = ProcessEventManager.GetEvent(ulong.Parse(processEventId));

            if (processEvent is not null)
            {
                IntraverseEvent ev = EventModule.Common.EventModuleController.GetEvents().FirstOrDefault(ev => ev.Name == processEvent.Name);
                return ev;
            }
         
            return null;
        }

        public static IntraverseEvent? GetIntraverseEventFromOperation(string operationId)
        {
            AbstractProcessOperation op = ProcessOperationManager.GetOperationWithId(operationId);

            if (op is not null)
                return op.OperationEvent;
            else
                return null;

        }
    }
}

