using DigitalTwinMaker;
using DigitalTwinMaker.Component;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Portal;

#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.Common.Serialization;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node.Event;
using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.Controller.Node.Function;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Intraverse.GraphEditor.Implementation.Controller.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.edk;
using UnityEngine;
#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
#endif
using UnityEngine.Events;
using SendEventNode = Intraverse.GraphEditor.Controller.Node.Event.SendEventNode;
using Intraverse.GraphEditor.Controller.Node.Debug;

namespace Intraverse.GraphEditor.Implementation.Controller
{
    public class IntraverseGraphEditorController : GraphEditorController, IIntraverseGraphEditorController
    {
        /// <summary>
        /// Call one frame after server start.
        /// </summary>
        private UnityEvent onServerStart = new();

        /// <summary>
        /// Was modified since last diff ?
        /// </summary>
        private bool wasModified = false;

        /// <summary>
        /// Define default nodes created when a graph is created.
        /// </summary>
        private readonly Dictionary<string, List<(Type nodeType, Vector2 position)>> defaultNodesByType = new()
        {
            {
                Graph.DEFAULT_GRAPH_TYPE, new () {
                    (typeof(GraphEditor.Controller.Node.Umi3d.LifeCycle.OnStartNode), new(-200, -100)),
                    (typeof(GraphEditor.Controller.Node.Umi3d.LifeCycle.OnUpdateNode), new(-200, 100))
                }
            },
            {
                IntraverseGraphTypes.REMOTE_GRAPH_TYPE, new () {
                    (typeof(GetVariableNode), new(-400, 0)),
                    (typeof(SetVariableNode), new(300, 0)),
                    (typeof(NoteNode), new(-450, -100)),
                }
            }
        };

        private readonly IGraphEditorController.GraphType remoteGraphType = new()
        {
            Type = IntraverseGraphTypes.REMOTE_GRAPH_TYPE,
            Label = "Remote",
            NodeFilters = new List<string> { NodeFilters.CORE },
            InitGraph = null
        };

        private readonly ITransactionDispatcher transactionDispatcher;
        private readonly IPortalAuthenticator factoryAuthenticator;

        private GraphVariableParametersManager graphVariableParametersManager;

        #region Methods

        public IntraverseGraphEditorController(ITransactionDispatcher transactionDispatcher,
            IParametersManager parametersManager,
            IIntraverseLogger logger,
            IPortalAuthenticator factoryAuthenticator,
            IServiceProvider services) : base(logger, services)
        {
            if (Common.GraphEditor.controller is not null)
                throw new Exception();

            Common.GraphEditor.controller = this;
            this.transactionDispatcher = transactionDispatcher;
            this.factoryAuthenticator = factoryAuthenticator;
            this.graphVariableParametersManager = new(this.logger, this, parametersManager);
            AddGraphType(this.remoteGraphType);

            PlayAPI.onReset.AddListener(() => Reset(true));
            PlayAPI.onUMI3DStopped.AddListener(ResetScene);
            PlayAPI.onUMI3DLaunched.AddListener(OnServerStartWithDelay);

            this.GraphUpdater.AddConversionFromModule(new NodeUpdater());
            AgentNodesSetup.Setup();
        }

        protected override void LoadModules()
        {
            base.LoadModules();

            ObjectSerializer.AddModule(new IntraverseEntitySerializer());

            GraphObjectConverter.AddModule(new UMI3DNodeObjectConverter());
            GraphObjectConverter.AddModule(new UMI3DUserObjectConverter());
        }

        private void DefineEvents()
        {
#if UNITY_REFERENCES
            IInternalEventController eventController = this.ServiceProvider.GetService(typeof(IInternalEventController)) as IInternalEventController;

            eventController.ForceCreateEvent("On Server Start", this.onServerStart, 1);
            eventController.ForceCreateEvent("On Server Stop", PlayAPI.onUMI3DStopped, 2);

            if (UMI3DServer.Exists)
            {
                eventController.ForceCreateEvent("On User Active", UMI3DServer.Instance.OnUserActive, 3, "User");
                eventController.ForceCreateEvent("On User Leave", UMI3DServer.Instance.OnUserLeave, 4, "User");
                eventController.ForceCreateEvent("On User Is Talking", UMI3DServer.Instance.OnUserIsTalkingStatusChanged, 5, new[] { "User", "Is Talking" });
            }
#endif
        }

        private async void OnServerStartWithDelay()
        {
            await Task.Yield();
            this.onServerStart?.Invoke();
        }

        public void AddGraphToObject(AbstractAsset asset, ulong graphId)
        {
            if (asset is null)
                return;

            AbstractComponent component = new ComponentGraph();
            if (asset.AddComponent(component))
            {
                component.ReceiveMessage(new InformationComponentGraph { graphId = (int)graphId });
                //UndoRedoManager.AddUndo(new ComponentAddUndoRedoAction(asset, component, componentInfo));

                Debug.Log("TODO : undo redo");
            }
        }

        /// <summary>
        /// Reset all scene modifications when server stops.
        /// </summary>
        private async void ResetScene()
        {
            await Task.Yield();

            foreach (AbstractAsset asset in TwinPlayer.Instance.GetAllAssets())
            {
                ResetAssetProperties(asset);
            }

            foreach (GenericPart part in TwinPlayer.Instance.GetAllParts())
            {
                ResetAssetProperties(part);
            }

            ResetGlobalVariableValues();
            ResetGameObjectCreatedByTheGraph();
        }

        private void ResetAssetProperties(AbstractAsset asset)
        {
            asset.SetPositionRotationScale();

            if (asset.model is not null)
            {
                asset.model.isPartOfNavmesh = asset.PartOfNavMesh;
                asset.model.isTraversable = asset.Traversable;
                asset.model.isBlockingInteraction = asset.BlockingInteraction;
            }
            else if (asset.subModel is not null)
            {
                asset.subModel.isPartOfNavmesh = asset.PartOfNavMesh;
                asset.subModel.isTraversable = asset.Traversable;
                asset.subModel.isBlockingInteraction = asset.BlockingInteraction;
            }

            asset.object3D.objectActive.SetValue(asset.IsVisibleForMemory());
        }

        #region GraphEditorController

        #region Node

        /// <summary>
        /// Duplicates nodes with their data.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="nodeIds"></param>
        /// <param name="positions"></param>
        /// <returns></returns>
        public IEnumerable<GraphNode> DuplicateNodes(ulong graphId, IEnumerable<GraphNode> nodes, IEnumerable<Vector2> positions)
        {
            try
            {
                List<GraphNode> nodesToCopy = nodes.Select(node => this.graphControllers.GetEntity(node.GraphId).Entities.GetEntity<GraphNode>(node.Id)).ToList();
                List<GraphNode> nodesCreated = CreateNodes(graphId, nodesToCopy.Select(n => n.Type), positions, positions.Select(n => (GraphNode)null).ToList()).ToList();

                UnityEngine.Debug.Assert(nodesToCopy.Count == nodesCreated.Count, "Copied nodes count and created nodes count are differents. This might cause issues");

                for (int i = 0; i < nodesCreated.Count(); i++)
                {
                    if (i < nodesToCopy.Count())
                    {
                        GraphNode copy = nodesCreated.ElementAt(i), template = nodesToCopy.ElementAt(i);

                        for (int j = 0; j < template.Inputs.Count; j++)
                        {
                            if (j < copy.Inputs.Count)
                            {
                                GraphAnchor input = copy.Inputs[j];
                                GraphAnchor templateInput = template.Inputs[j];
                                base.SetNodeInputValue(graphId, copy.Id, input.Id, templateInput.Data); // use base not to create undo/redo
                                if ((templateInput.Links?.Count() ?? 0) > 0)
                                    foreach (GraphLink link in templateInput.Links)
                                    {
                                        int otherIndex = nodesToCopy.FindIndex(n => n.Outputs.Any(o => o.Id == link.From));
                                        if (otherIndex != -1)
                                        {
                                            GraphNode newOther = nodesCreated[otherIndex];
                                            int anchorIndex = nodesToCopy[otherIndex].Outputs.FindIndex(o => o.Id == link.From);
                                            if (anchorIndex != -1)
                                            {
                                                GraphAnchor output = newOther.Outputs[anchorIndex];
                                                if (!input.Links.Any(l => l.From == output.Id))
                                                {
                                                    GraphLink newLink = base.CreateLink(graphId, output.Id, input.Id);
                                                }
                                            }
                                        }
                                    }
                            }
                        }

                        for (int j = 0; j < template.Outputs.Count; j++)
                        {
                            if (j < copy.Outputs.Count)
                                base.SetNodeInputValue(graphId, copy.Id, copy.Outputs[j].Id, template.Outputs[j].Data); // use base not to create undo/redo
                        }
                    }
                }

                return nodesCreated;
            }
            catch (Exception ex)
            {
                PlayAPI.Log("Impossible to duplicate nodes", LOG_SEVERITY.High);
                Debug.LogException(ex);

                return new List<GraphNode>();
            }
        }

        /// <summary>
        /// Duplicates nodes with their data.
        /// </summary>
        /// <param name="graphId"></param>
        /// <param name="nodeIds"></param>
        /// <param name="positions"></param>
        /// <returns></returns>
        public IEnumerable<GraphNode> ExtractNodes(ulong graphId, string graphType, IEnumerable<GraphNode> nodes, string newGraphName)
        {
            try
            {
                List<GraphNode> nodesToCopy = nodes.Select(node => this.graphControllers.GetEntity(node.GraphId).Entities.GetEntity<GraphNode>(node.Id)).ToList();

                Vector2 centerOfMass = Vector2.zero;
                Vector2 top = nodesToCopy.First().Position;
                Vector2 bottom = top;

                foreach (GraphNode node in nodesToCopy)
                {
                    centerOfMass += node.Position;

                    if (top.x > node.Position.x)
                        top.x = node.Position.x;
                    if (top.y > node.Position.y)
                        top.y = node.Position.y;

                    if (bottom.x < node.Position.x)
                        bottom.x = node.Position.x;
                    if (bottom.y < node.Position.y)
                        bottom.y = node.Position.y;
                }

                centerOfMass /= nodesToCopy.Count;
                top -= centerOfMass;
                bottom -= centerOfMass;

                //Create new graph
                Graph created = base.CreateGraph(graphType);
                created.Name = newGraphName;

                IGraphController graphController = GetGraphController(graphId);
                IEnumerable<INodeController> nodeControllers = graphController.NodeControllers.GetEntities();

                //Add needed local variable
                Dictionary<ulong, GraphVariable> variableMaps = new();
                nodesToCopy.ForEach(n => CheckIfVariableNeeded(n, graphId, created.Id, variableMaps));

                //Create node in new graph
                List<GraphNode> nodesCreated = CreateNodes(created.Id, nodesToCopy.Select(n => n.Type), nodesToCopy.Select(n => (Vector2)n.Position - centerOfMass)).ToList();
                UnityEngine.Debug.Assert(nodesToCopy.Count == nodesCreated.Count, "Copied nodes count and created nodes count are different. This might cause issues");

                Dictionary<ulong, (ulong, GraphNode)> InputVariableMap = new();
                Dictionary<ulong, (ulong, GraphNode)> OutputVariableMap = new();
                List<(ulong, ulong)> InputLinks = new();
                List<(ulong, ulong)> OutputLinks = new();

                //Create link in new graph and apply data
                for (int i = 0; i < nodesCreated.Count(); i++)
                {
                    if (i < nodesToCopy.Count())
                    {
                        GraphNode copy = nodesCreated.ElementAt(i), template = nodesToCopy.ElementAt(i);

                        for (int j = 0; j < template.Inputs.Count; j++)
                        {
                            if (j < copy.Inputs.Count)
                            {
                                GraphAnchor input = copy.Inputs[j];
                                GraphAnchor templateInput = template.Inputs[j];
                                base.SetNodeInputValue(created.Id, copy.Id, input.Id, templateInput.Data); // use base not to create undo/redo

                                if ((templateInput.Links?.Count() ?? 0) > 0)
                                    foreach (GraphLink link in templateInput.Links)
                                    {
                                        int otherIndex = nodesToCopy.FindIndex(n => n.Outputs.Any(o => o.Id == link.From));
                                        if (otherIndex != -1)
                                        {
                                            GraphNode newOther = nodesCreated[otherIndex];
                                            int anchorIndex = nodesToCopy[otherIndex].Outputs.FindIndex(o => o.Id == link.From);
                                            if (anchorIndex != -1)
                                            {
                                                GraphAnchor output = newOther.Outputs[anchorIndex];
                                                if (!input.Links.Any(l => l.From == output.Id))
                                                {
                                                    GraphLink _ = base.CreateLink(created.Id, output.Id, input.Id);
                                                }
                                            }

                                            continue;
                                        }

                                        //Link is between extract nodes and not extracted nodes
                                        //Create input and link it inside the new graph
                                        ulong variableId;

                                        ExtractNodes_CreateInput(created.Id, link.To, input.Id, graphController, InputVariableMap, top, copy.Position, j, out variableId);

                                        //List input links to create in old graph
                                        InputLinks.Add((link.From, variableId));
                                    }
                            }
                        }

                        for (int j = 0; j < template.Outputs.Count; j++)
                        {
                            GraphAnchor output = copy.Outputs[j];
                            GraphAnchor templateOutput = template.Outputs[j];

                            if (j < copy.Outputs.Count)
                                base.SetNodeInputValue(created.Id, copy.Id, output.Id, templateOutput.Data); // use base not to create undo/redo

                            if ((templateOutput.Links?.Count() ?? 0) > 0)
                                foreach (GraphLink link in templateOutput.Links)
                                {
                                    int otherIndex = nodesToCopy.FindIndex(n => n.Inputs.Any(o => o.Id == link.To));
                                    if (otherIndex != -1)
                                    {
                                        //link handled by inputs
                                        continue;
                                    }
                                    //Link is between extract nodes and not extracted nodes
                                    //Create input and link it inside the new graph
                                    ulong variableId;

                                    ExtractNodes_CreateOutput(created.Id, link.From, output.Id, graphController, OutputVariableMap, bottom, copy.Position, j, out variableId);

                                    //List input links to create in old graph
                                    OutputLinks.Add((link.To, variableId));

                                }
                        }
                    }
                }

                //Create subGraph node in old graph
                GraphNode subGraphNode = CreateSubGraphNode(graphId, centerOfMass, created.Id);
                SubGraphNode subGraphController = graphController.NodeControllers.GetEntity<SubGraphNode>(subGraphNode.Id);

                foreach ((ulong outputId, ulong variableId) in InputLinks)
                {
                    ulong anchorId = subGraphController.MapsVariableInputId[variableId];
                    GraphLink newLink = base.CreateLink(graphId, outputId, anchorId);
                }

                foreach ((ulong inputId, ulong variableId) in OutputLinks)
                {
                    ulong anchorId = subGraphController.MapsVariableOutputId[variableId];
                    GraphLink newLink = base.CreateLink(graphId, anchorId, inputId);
                }

                //Delete nodes in old graph
                DeleteNodes(graphId, nodesToCopy.Select(n => n.Id).ToArray());

                return nodesCreated;
            }
            catch (Exception ex)
            {
                PlayAPI.Log("Impossible to duplicate nodes", LOG_SEVERITY.High);
                Debug.LogException(ex);

                return new List<GraphNode>();
            }
        }

        /// <summary>
        /// Auxiliary method of ExtractNodes.
        /// Create input if needed.
        /// </summary>
        private void ExtractNodes_CreateInput(ulong graphId, ulong anchorTo, ulong inputId, IGraphController graphController, Dictionary<ulong, (ulong, GraphNode)> InputVariableMap, Vector2 top, Vector2 position, int index, out ulong variableId)
        {
            GraphNode getNode;
            if (InputVariableMap.ContainsKey(anchorTo))
            {
                (variableId, getNode) = InputVariableMap[anchorTo];
            }
            else
            {
                GraphAnchor to = graphController.Entities.GetEntity<GraphAnchor>(anchorTo);

                string name = !string.IsNullOrEmpty(to.Name) ? to.Name : "Input " + (InputVariableMap.Count() + 1).ToString();

                GraphVariable inVariable = CreateVariable(graphId, new GraphVariable()
                {
                    Name = name,
                    Type = to.Type,
                    GraphVariableType = GraphVariableType.Input,
                    Editable = true
                }, string.Empty);

                variableId = inVariable.Id;
                getNode = CreateVariableNode(graphId, new Vector2(top.x - 300 + (index * 20), position.y + (index * 20)), (graphId, variableId), false);

                InputVariableMap.Add(anchorTo, (variableId, getNode));
            }

            GraphLink _ = base.CreateLink(graphId, getNode.Outputs.First().Id, inputId);
        }

        /// <summary>
        /// Auxiliary method of ExtractNodes.
        /// Create output if needed.
        /// </summary>
        private void ExtractNodes_CreateOutput(ulong graphId, ulong anchorFrom, ulong outputId, IGraphController graphController, Dictionary<ulong, (ulong, GraphNode)> OutputVariableMap, Vector2 bottom, Vector2 position, int index, out ulong variableId)
        {
            GraphNode onValueChangedNode;
            if (OutputVariableMap.ContainsKey(anchorFrom))
            {
                (variableId, _) = OutputVariableMap[anchorFrom];
            }
            else
            {
                GraphAnchor from = graphController.Entities.GetEntity<GraphAnchor>(anchorFrom);

                string name = !string.IsNullOrEmpty(from.Name) ? from.Name : "Output " + (OutputVariableMap.Count() + 1).ToString();

                GraphVariable outVariable = CreateVariable(graphId, new GraphVariable()
                {
                    Name = name,
                    Type = from.Type,
                    GraphVariableType = GraphVariableType.Output,
                    Editable = true
                }, string.Empty);

                variableId = outVariable.Id;

                GraphNode setNode = CreateVariableNode(graphId, new Vector2(bottom.x + 420 + (index * 20), position.y + (index * 20)), (graphId, variableId), true);
                onValueChangedNode = CreateOnValueChangedNode(graphId, new Vector2(bottom.x + 200 + (index * 20), position.y + (index * 20)));

                //First link on value change node 
                base.CreateLink(graphId, outputId, onValueChangedNode.Inputs[0].Id);

                //Then link Setter
                base.CreateLink(graphId, onValueChangedNode.Outputs[0].Id, setNode.Inputs[0].Id);
                if (setNode.Inputs.Count > 2)
                    base.CreateLink(graphId, onValueChangedNode.Outputs[1].Id, setNode.Inputs[2].Id);

                OutputVariableMap.Add(anchorFrom, (outVariable.Id, onValueChangedNode));
            }
        }

        /// <summary>
        /// Create A local variable if needed
        /// </summary>
        /// <param name="template"></param>
        /// <param name="graphId"></param>
        /// <param name="newGraphId"></param>
        /// <param name="variableMaps"></param>
        /// <returns></returns>
        private void CheckIfVariableNeeded(GraphNode template, ulong graphId, ulong newGraphId, Dictionary<ulong, GraphVariable> variableMaps)
        {
            IGraphController gController = GetGraphController(graphId);
            INodeController nodeController = gController.GetNodeController(template.Id);

            (ulong graphId, ulong varId) variable;

            switch (nodeController)
            {
                case GetVariableNode getVariableNode:
                    variable = getVariableNode.VariableToObserve;
                    break;
                case SetVariableNode setVariableNode:
                    variable = setVariableNode.VariableToObserve;
                    break;
                default:
                    return;
            }

            if (variable.graphId != 0 && !variableMaps.ContainsKey(variable.varId))
            {
                GraphVariable variableData = new(GetVariable(variable.graphId, variable.varId));
                CreateVariableFromSave(newGraphId, variableData);
                variableMaps[variable.varId] = variableData;
            }
        }

        public override GraphNode CreateGetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable)
            => CreateVariableNode(graphId, position, variable, false);

        public override GraphNode CreateSetVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable)
            => CreateVariableNode(graphId, position, variable, true);

        public override GraphNode CreateGetEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id)
        {
            return CreateEventNode(graphId, position, id, false);
        }

        public override GraphNode CreateSetEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id)
        {
            return CreateEventNode(graphId, position, id, true);
        }

        public override GraphNode CreateStartFunctionNode(ulong graphId, Vector2 position, ulong function)
            => CreateFunctionNode(graphId, position, function, true);

        public override GraphNode CreateEndFunctionNode(ulong graphId, Vector2 position, ulong function)
            => CreateFunctionNode(graphId, position, function, false);

        private GraphNode CreateEventNode(ulong graphId, Vector2 position, EventModule.Common.IntraverseEvent id, bool isSetter)
        {
            List<GraphNode> nodes = CreateNodes(graphId,
                new List<string> { isSetter ? typeof(SendEventNode).AssemblyQualifiedName : typeof(ReceivedEventNode).AssemblyQualifiedName },
                new List<Vector2> { position }).ToList();

            GraphNode node = nodes.FirstOrDefault();

            if (node is not null)
            {
                base.SetNodeInputValue(graphId, node.Id, node.Inputs[isSetter ? 1 : 0].Id, ObjectSerializer.Serialize(id));
            }

            return nodes.FirstOrDefault();
        }

        private GraphNode CreateVariableNode(ulong graphId, Vector2 position, (ulong graphId, ulong id) variable, bool isSetter)
        {
            List<GraphNode> nodes = CreateNodes(graphId,
                new List<string> { isSetter ? typeof(SetVariableNode).AssemblyQualifiedName : typeof(GetVariableNode).AssemblyQualifiedName },
                new List<Vector2> { position }).ToList();

            GraphNode node = nodes.FirstOrDefault();

            if (node is not null)
            {
                base.SetNodeInputValue(graphId, node.Id, node.Inputs[isSetter ? 1 : 0].Id, ObjectSerializer.Serialize(variable));
            }

            return nodes.FirstOrDefault();
        }

        private GraphNode CreateFunctionNode(ulong graphId, Vector2 position, ulong function, bool isStart)
        {
            List<GraphNode> nodes = CreateNodes(graphId,
                new List<string> { isStart ? typeof(StartFunctionNode).AssemblyQualifiedName : typeof(EndFunctionNode).AssemblyQualifiedName },
                new List<Vector2> { position }).ToList();

            GraphNode node = nodes.FirstOrDefault();

            if (node is not null)
            {
                base.SetNodeInputValue(graphId, node.Id, node.Inputs[0].Id, ObjectSerializer.Serialize((graphId, function)));
            }

            return nodes.FirstOrDefault();
        }

        private GraphNode CreateOnValueChangedNode(ulong graphId, Vector2 position)
        {
            List<GraphNode> nodes = CreateNodes(graphId,
                new List<string> { typeof(OnValueChangedNode).AssemblyQualifiedName },
                new List<Vector2> { position }).ToList();

            return nodes.FirstOrDefault();
        }

        /// <inheritdoc/>
        public override IEnumerable<GraphNode> CreateNodes(ulong graphId, IEnumerable<string> nodeTypes, IEnumerable<Vector2> positions, IEnumerable<GraphNode> templates)
        {
            GraphNode[] res = base.CreateNodes(graphId, nodeTypes, positions, templates) as GraphNode[];

            if (UndoRedoManager.CanUndoOrRedo && res.Length > 0)
            {
                CreateDeleteNodeUndoRedoAction action = new(graphId, true, res, null);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return res;
        }

        /// <inheritdoc/>
        public override (GraphNode[], GraphLink[]) DeleteNodes(ulong graphId, params ulong[] nodeIds)
        {
            (GraphNode[] deletedNodes, GraphLink[] deletedLinks) = base.DeleteNodes(graphId, nodeIds);

            if (UndoRedoManager.CanUndoOrRedo)
            {
                CreateDeleteNodeUndoRedoAction action = new(graphId, false, deletedNodes, deletedLinks);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return (deletedNodes, deletedLinks);
        }

        /// <inheritdoc/>
        public override (string, string) SetNodeInputValue(ulong graphId, ulong nodeId, ulong anchorId, string value)
        {
            (string oldValue, string newValue) = base.SetNodeInputValue(graphId, nodeId, anchorId, value);

            if (UndoRedoManager.CanUndoOrRedo && (!string.IsNullOrEmpty(oldValue) || !string.IsNullOrEmpty(newValue)))
            {
                SetNodeInputUndoRedoAction action = new(graphId, anchorId, nodeId, oldValue, newValue);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return (oldValue, newValue);
        }

        /// <inheritdoc/>
        public override List<(ulong, Vector2, Vector2)> MoveNodes(ulong graphId, List<(ulong, Vector2)> positions)
        {
            List<(ulong, Vector2, Vector2)> res = base.MoveNodes(graphId, positions);

            if (UndoRedoManager.CanUndoOrRedo && res.Count > 0)
            {
                MoveNodeUndoRedoAction action = new(graphId, res);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return res;
        }

        /// <inheritdoc/>
        public override List<(ulong, Vector2, Vector2, string)> MoveNodesWithArg(ulong graphId, List<(ulong, Vector2, string)> positions)
        {
            List<(ulong, Vector2, Vector2, string)> res = base.MoveNodesWithArg(graphId, positions);

            if (UndoRedoManager.CanUndoOrRedo && res.Count > 0)
            {
                MoveNodeWithArgUndoRedoAction action = new(graphId, res);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return res;
        }

        #endregion

        #region Link

        /// <inheritdoc/>
        public override GraphLink CreateLink(ulong graphId, ulong fromAnchorId, ulong toAnchorId)
        {
            GraphLink res = base.CreateLink(graphId, fromAnchorId, toAnchorId);

            if (res is not null && UndoRedoManager.CanUndoOrRedo)
            {
                CreateDeleteLinkUndoRedoAction action = new(graphId, res, true);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return res;
        }

        /// <inheritdoc/>
        public override GraphLink DeleteLink(ulong graphId, ulong linkId)
        {
            GraphLink deletedLink = base.DeleteLink(graphId, linkId);

            if (deletedLink is not null && UndoRedoManager.CanUndoOrRedo)
            {
                CreateDeleteLinkUndoRedoAction action = new(graphId, deletedLink, false);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return deletedLink;
        }

        #endregion

        #region Graph

        /// <inheritdoc/>
        public override Graph CreateGraph(string graphType)
        {
            Graph created = base.CreateGraph(graphType);

            if (UndoRedoManager.CanUndoOrRedo && created is not null)
            {
                CreateDeleteGraphUndoRedoAction action = new(created, true);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            List<(Type nodeType, Vector2 position)> defaultNodes;
            if (!this.defaultNodesByType.TryGetValue(graphType, out defaultNodes))
                defaultNodes = new List<(Type nodeType, Vector2 position)>();
            defaultNodes ??= new();

            IEnumerable<string> defaultNodeTypes = defaultNodes.Select(e => e.nodeType.AssemblyQualifiedName);
            IEnumerable<Vector2> defaultNodePositions = defaultNodes.Select(e => e.position);

            IEnumerable<GraphNode> nodes = base.CreateNodes(created.Id, defaultNodeTypes, defaultNodePositions);

            switch (graphType)
            {
                case Graph.DEFAULT_GRAPH_TYPE:
                    break;
                case IntraverseGraphTypes.REMOTE_GRAPH_TYPE:
                    InitRemoteGraph(created.Id, nodes);

                    break;
                default:
                    break;
            }

            return created;
        }

        private void InitRemoteGraph(ulong graphId, IEnumerable<GraphNode> nodes)
        {
            GraphVariable inVar = base.CreateVariable(graphId, new GraphVariable()
            {
                Name = "In",
                GraphVariableType = GraphVariableType.Input,
                Type = typeof(TriggerType).AssemblyQualifiedName,
                Editable = false
            }, string.Empty);
            GraphVariable outVar = base.CreateVariable(graphId, new GraphVariable()
            {
                Name = "Out",
                GraphVariableType = GraphVariableType.Output,
                Type = typeof(TriggerType).AssemblyQualifiedName,
                Editable = false
            }, string.Empty);

            GraphNode getVariableNode = nodes.ElementAt(0);
            GraphNode setVariableNode = nodes.ElementAt(1);
            GraphNode noteNode = nodes.ElementAt(2);

            base.SetNodeInputValue(graphId, getVariableNode.Id, getVariableNode.Inputs[0].Id, ObjectSerializer.Serialize((graphId, inVar.Id)));
            base.SetNodeInputValue(graphId, setVariableNode.Id, setVariableNode.Inputs[1].Id, ObjectSerializer.Serialize((graphId, outVar.Id)));

            base.SetNodeInputValue(graphId, noteNode.Id, noteNode.Inputs[0].Id, "Remote graph :\nThe \"In\" trigger input is the entry point.\nThe \"Out\" trigger output is the exit point and must be triggered.");
            base.SetNodeInputValue(graphId, noteNode.Id, noteNode.Inputs[1].Id, ObjectSerializer.Serialize(new Vector2(1000, 300)));

            base.CreateLink(graphId, getVariableNode.Outputs[0].Id, setVariableNode.Inputs[0].Id);
        }

        /// <inheritdoc/>
        public override Graph DuplicateGraph(ulong templateId)
        {
            Graph duplicate = base.DuplicateGraph(templateId);

            if (UndoRedoManager.CanUndoOrRedo && duplicate is not null)
            {
                CreateDeleteGraphUndoRedoAction action = new(duplicate, true);
                UndoRedoManager.AddUndo(action);
            }

            return duplicate;
        }

        /// <inheritdoc/>
        public override Graph DeleteGraph(ulong graphId)
        {
            Graph deleted = base.DeleteGraph(graphId);

            if (UndoRedoManager.CanUndoOrRedo && deleted is not null)
            {
                CreateDeleteGraphUndoRedoAction action = new(deleted, false);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return deleted;
        }

        /// <inheritdoc/>
        public override (Graph oldGraph, Graph newGraph) SetGraphProperties(Graph graph)
        {
            (Graph oldValue, Graph newValue) res = base.SetGraphProperties(graph);

            if (UndoRedoManager.CanUndoOrRedo && res is not (null, null))
            {
                SetGraphPropertiesUndoRedoAction action = new(res.oldValue, res.newValue);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return res;
        }

        #endregion

        #region Variable

        /// <inheritdoc/>
        public override GraphVariable CreateVariable(ulong graphId, GraphVariable template, string defaultValue)
        {
            GraphVariable created = base.CreateVariable(graphId, template, defaultValue);

            if (UndoRedoManager.CanUndoOrRedo && created is not null)
            {
                CreateDeleteVariableUndoRedoAction action = new(graphId, created, true);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return created;
        }

        /// <inheritdoc/>
        public override GraphVariable DeleteVariable(ulong graphId, ulong variableId)
        {
            GraphVariable deleted = base.DeleteVariable(graphId, variableId);

            if (UndoRedoManager.CanUndoOrRedo && deleted is not null)
            {
                CreateDeleteVariableUndoRedoAction action = new(graphId, deleted, false);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return deleted;
        }

        /// <inheritdoc/>
        public override (GraphVariable, GraphVariable) SetVariable(ulong graphId, GraphVariable copy)
        {
            if (graphId != 0)
            {
                Graph graph = GetGraph(graphId);

                if (graph.Type == IntraverseGraphTypes.REMOTE_GRAPH_TYPE && copy.Type == typeof(TriggerType).AssemblyQualifiedName)
                {
                    this.logger.LogError("Impossible to create new input/output of type trigger in remote graphs.", true);

                    return (copy, null);
                }
            }

            (GraphVariable oldVar, GraphVariable newVar) = base.SetVariable(graphId, copy);

            if (UndoRedoManager.CanUndoOrRedo && oldVar is not null && newVar is not null)
            {
                SetVariableUndoRedoAction action = new(graphId, oldVar, newVar);
                UndoRedoManager.AddUndo(action);
            }

            if (graphId == 0 && oldVar is not null && newVar is not null)
            {
                this.graphVariableParametersManager.SetVariable(copy);
            }

            this.wasModified = true;

            return (oldVar, newVar);
        }

        private List<RemoteGraphDescription> lastPullRemoteGraphDescriptions = new();

        /// <inheritdoc/>
        public async Task<List<RemoteGraphDescription>> PullRemoteGraphDescription()
        {
            if (!this.factoryAuthenticator.IsConnected())
                return null;

            bool wait = true;

            void onSuccess(List<RemoteGraphDescription> list) { this.lastPullRemoteGraphDescriptions = list; wait = false; }

            void onFailure(string f) { this.lastPullRemoteGraphDescriptions = null; wait = false; }

            TwinPlayer.Instance.factoryAuthenticator.GetRemoteGraphList(onSuccess, onFailure);

            while (wait)
                await UMI3DAsyncManager.Yield();

            return this.lastPullRemoteGraphDescriptions;
        }

        public override void CreateVariableFromSave(ulong graphId, GraphVariable variable)
        {
            base.CreateVariableFromSave(graphId, variable);

            if (graphId == 0)
                this.graphVariableParametersManager.SetVariable(variable);
        }

        #endregion

        #region function
        ///// <inheritdoc/>
        public override GraphFunction CreateGraphFunction(ulong graphId, GraphFunction template, string defaultValue)
        {
            GraphFunction created = base.CreateGraphFunction(graphId, template, defaultValue);

            if (UndoRedoManager.CanUndoOrRedo && created is not null)
            {
                CreateDeleteFunctionUndoRedoAction action = new(graphId, created, true);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return created;
        }

        /// <inheritdoc/>
        public override GraphFunction DeleteGraphFunction(ulong graphId, ulong functionId)
        {
            GraphFunction deleted = base.DeleteGraphFunction(graphId, functionId);

            if (UndoRedoManager.CanUndoOrRedo && deleted is not null)
            {
                CreateDeleteFunctionUndoRedoAction action = new(graphId, deleted, false);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return deleted;
        }

        internal void CreateGraphFunctionFromSave(ulong graphId, GraphFunction function)
        {
            if (graphId == 0)
            {
                throw new Exception("Functions cannot be global");
            }
            else
            {
                IGraphController controller = this.graphControllers.GetEntity(graphId);

                if (controller is null)
                {
                    Debug.Log("Impossible to create a variable from save, no graph found with id " + graphId);
                    return;
                }

                controller.RegisterEntity(function.Id, function);
                controller.Graph.Functions.Add(function);

                NotifyViewSetEntity(graphId, function);
            }
        }

        /// <inheritdoc/>
        public override (GraphFunction, GraphFunction) SetGraphFunction(ulong graphId, GraphFunction copy)
        {
            if (graphId == 0)
            {
                throw new Exception("Functions cannot be global");
            }

            (GraphFunction oldVar, GraphFunction newVar) = base.SetGraphFunction(graphId, copy);

            if (UndoRedoManager.CanUndoOrRedo && oldVar is not null && newVar is not null)
            {
                SetFunctionUndoRedoAction action = new(graphId, oldVar, newVar);
                UndoRedoManager.AddUndo(action);
            }

            this.wasModified = true;

            return (oldVar, newVar);
        }
        #endregion

        #region Load and Save

        internal void SetCurrentState()
        {
            this.wasModified = false;
        }

        private const string DIFF_SAVE_NAME = "graph-editor";

        internal TwinMemoryDiffModification GetDiffSave()
        {
            if (this.wasModified)
            {
                TwinMemoryDiffModification diffJson = new() { Type = DiffType.GraphEditor };

                diffJson.SetField(DIFF_SAVE_NAME, SaveEditor(false));

                return diffJson;
            }
            else
            {
                return null;
            }
        }

        internal List<Operation> ReceiveDiff(TwinMemoryDiffModification json)
        {
            try
            {
                if (json.HasField(DIFF_SAVE_NAME))
                {
                    LoadEditor(json.GetField<string>(DIFF_SAVE_NAME));
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to load Graph Editor from diff");
                Debug.LogException(ex);

                Reset(true);
            }

            return new();
        }

        public override void Reset(bool resetGraphUpdater)
        {
            base.Reset(resetGraphUpdater);

            this.wasModified = false;

            DefineEvents();
#if UNITY_REFERENCES
            LabelEnumMapper.ClearMapping();
#endif

            this.graphVariableParametersManager.Reset();
            AgentNodesSetup.Clear();
            AgentNodesSetup.Setup();
            AddGraphType(this.remoteGraphType);

            if (resetGraphUpdater)
            {
                this.GraphUpdater.AddConversionFromModule(new NodeUpdater());
            }
        }

        public override void LoadEditor(string save)
        {
            base.LoadEditor(save);

            foreach (GraphVariable variable in this.variables.GetEntities())
            {
                this.graphVariableParametersManager.SetVariable(variable);
            }
        }

        #endregion

        public override void NotifyError(string message)
        {
            DigitalTwinMaker.Console.Log(message, LOG_SEVERITY.High, true);
        }

        #endregion

        public override INodeController InstantiateNode(Type type, IGraphController graphController)
        {
            if (typeof(AbstractUMI3DNodeController).IsAssignableFrom(type))
            {
                return Activator.CreateInstance(type, new object[] { graphController, this.transactionDispatcher }) as INodeController;
            }
            else
            {
                return base.InstantiateNode(type, graphController);
            }
        }

        #region IIntraverseGraphEditorController

        /// <inheritdoc/>
        async Task<bool> IIntraverseGraphEditorController.UploadRemoteGraph(ulong graphId)
        {
            Graph graph = GetGraph(graphId);

            if (graph == null)
            {
                this.logger.LogError($"Impossible to upload graph, no graph found with id {graphId}", true);
                return false;
            }

            if (graph.Type == Graph.DEFAULT_GRAPH_TYPE)
            {
                this.logger.LogError($"Impossible to upload graph, the graph is a scripting graph", true);
                return false;
            }

            const string label = "Upload graph";
            PlayAPI.OnLoadingProgress(label, 0f);

            string path = System.IO.Path.GetTempFileName();
            try
            {
                await ExportGraphAsync(graphId, path, null);

                await this.factoryAuthenticator.UploadGraph(path, this.graphControllers.GetEntity(graphId)?.Graph);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            finally
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            PlayAPI.OnLoadingProgress(label, 100f);

            return true;
        }

        #endregion

        #endregion
    }
}
