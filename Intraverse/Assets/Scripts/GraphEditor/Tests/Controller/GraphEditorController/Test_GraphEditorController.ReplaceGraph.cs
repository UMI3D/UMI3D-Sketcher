using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Event;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void ReplaceGraph_Valid()
        {
            // WHEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            graph.Data = "OLD_GUID";
            Graph newGraph = new()
            {
                Id = 1,
                Type = Graph.DEFAULT_GRAPH_TYPE,
                Name = "MainGraph",
                Data = "GUID",
                Nodes = new()
                {
                    new GraphNode() // Get variable
                    {
                        Id = 2,
                        Type = typeof(GetVariableNode).AssemblyQualifiedName,
                        Inputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 3,
                                Type = typeof(GraphVariable).AssemblyQualifiedName,
                                Data = "0;99"
                            }
                        },
                        Outputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 4,
                                Type = typeof(object).AssemblyQualifiedName,
                                Data = ""
                            }
                        }
                    },
                    new GraphNode() // Set Variable
                    {
                        Id = 5,
                        Type = typeof(SetVariableNode).AssemblyQualifiedName,
                        Inputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 6,
                                Type = typeof(TriggerType).AssemblyQualifiedName,
                            },
                            new GraphAnchor()
                            {
                                Id = 7,
                                Type = typeof(GraphVariable).AssemblyQualifiedName,
                                Data = "0;99"
                            },
                            new GraphAnchor()
                            {
                                Id = 8,
                                Type = typeof(object).AssemblyQualifiedName,
                                Data = ""
                            },
                        },
                        Outputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 9,
                                Type = typeof(GraphVariable).AssemblyQualifiedName,
                                Data = ""
                            },
                            new GraphAnchor()
                            {
                                Id = 10,
                                Type = typeof(object).AssemblyQualifiedName,
                                Data = ""
                            },
                        }
                    },
                    new GraphNode() // Received Event node
                    {
                        Id = 11,
                        Type = typeof(ReceivedEventNode).AssemblyQualifiedName,
                        Inputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 12,
                                Type = typeof(IntraverseEvent).AssemblyQualifiedName,
                                Data = "100"
                            }
                        },
                        Outputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 13,
                                Type = typeof(TriggerType).AssemblyQualifiedName,
                                Data = ""
                            }
                        }
                    },
                    new GraphNode() // Send Event node
                    {
                        Id = 14,
                        Type = typeof(SendEventNode).AssemblyQualifiedName,
                        Inputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 15,
                                Type = typeof(TriggerType).AssemblyQualifiedName,
                                Data = ""
                            },
                             new GraphAnchor()
                            {
                                Id = 16,
                                Type = typeof(IntraverseEvent).AssemblyQualifiedName,
                                Data = "100"
                            }
                        },
                        Outputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 17,
                                Type = typeof(TriggerType).AssemblyQualifiedName,
                                Data = ""
                            }
                        }
                    },
                    new GraphNode() // SubGraphNode
                    {
                        Id = 18,
                        Type = typeof(SubGraphNode).AssemblyQualifiedName,
                        Inputs = new()
                        {
                            new GraphAnchor()
                            {
                                                                Id = 19,
                                Type = typeof(Graph).AssemblyQualifiedName,
                                Data = "200"
                            }
                        },
                        Outputs = new()
                        {
                            new GraphAnchor()
                            {
                                Id = 20,
                                Type = typeof(Graph).AssemblyQualifiedName,
                                Data = "200"
                            }
                        }
                    }
                }
            };
            GraphSaveData save = new()
            {
                Graph = newGraph,
                GlobalVariables = new()
                {
                    new GraphVariable()
                    {
                        Id = 99,
                        Name = "GlobalVar",
                        GraphVariableType = Intraverse.GraphEditor.Common.Interface.GraphVariableType.Variable,
                        Type = typeof(int).AssemblyQualifiedName
                    }
                },
                Events = new()
                {
                    new("Event", null, new(), true, true)
                    {
                        Id = 100,
                    }
                },
                GraphDependencies = new()
                {
                    new Graph()
                    {
                        Id = 200,
                        Name = "DependencyGraph",
                        Type = "SomeType"
                    }
                }
            };

            IntraverseEvent evCreated = new("Event", null, new(), true, true) { Id = 400 };

            this.eventModuleControllerMock.Setup(e => e.CreateEvent(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(evCreated);
            this.eventModuleControllerMock.Setup(e => e.GetEvents()).Returns(new List<IntraverseEvent>());
            this.eventModuleControllerMock.Setup(e => e.GetEvent(400)).Returns(evCreated);

            // WHEN
            controller.ReplaceGraph(graph.Id, save);

            // THEN
            ulong createdId = graph.Id;

            // Check the graphs have been created
            System.Collections.Generic.List<Graph> allGraphs = controller.GetAllGraphs();
            Assert.AreEqual(3, allGraphs.Count); // The main graph + the dependency graph + the dependency instance graph
            Assert.AreEqual(2, allGraphs.Where(g => g.Name.Contains("DependencyGraph")).Count());

            // Check the global variable has been recreated
            Assert.AreEqual(1, controller.GetAllVariables(0).Count);
            (_, GraphVariable globalVar) = controller.GetAllVariables(0).First();
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, globalVar.Type);
            Assert.AreEqual("GlobalVar", globalVar.Name);

            // Check the event has been recreated
            this.eventModuleControllerMock.Verify(e => e.CreateEvent(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
            Assert.IsNotNull(evCreated);
            Assert.AreEqual("Event", evCreated.Name);

            // Check the graph controller has been created
            IGraphController graphController = controller.GetGraphController(createdId);
            Assert.AreEqual(createdId, graphController.Graph.Id);
            Assert.AreEqual(Graph.DEFAULT_GRAPH_TYPE, graphController.Graph.Type);
            var nodeControllers = graphController.NodeControllers.GetEntities().ToList();
            Assert.AreEqual(5, nodeControllers.Count);
            Assert.AreEqual("OLD_GUID", graph.Data);

            // Check the get variable node has been updated
            GetVariableNode getVariableNode = nodeControllers.Where(n => n.Node.Type == typeof(GetVariableNode).AssemblyQualifiedName).FirstOrDefault() as GetVariableNode;
            Assert.IsNotNull(getVariableNode);
            Assert.AreEqual((0UL, globalVar.Id), getVariableNode.VariableToObserve);

            // Check the set variable node has been updated
            SetVariableNode setVariableNode = nodeControllers.Where(n => n.Node.Type == typeof(SetVariableNode).AssemblyQualifiedName).FirstOrDefault() as SetVariableNode;
            Assert.IsNotNull(setVariableNode);
            Assert.AreEqual((0UL, globalVar.Id), setVariableNode.VariableToObserve);

            // Check the received event node has been updated
            ReceivedEventNode receivedEventNode = nodeControllers.Where(n => n.Node.Type == typeof(ReceivedEventNode).AssemblyQualifiedName).FirstOrDefault() as ReceivedEventNode;
            Assert.IsNotNull(receivedEventNode);
            Assert.AreEqual(evCreated, receivedEventNode.Inputs[0].Value);

            // Check the send event node has been updated
            SendEventNode sendEventNode = nodeControllers.Where(n => n.Node.Type == typeof(SendEventNode).AssemblyQualifiedName).FirstOrDefault() as SendEventNode;
            Assert.IsNotNull(sendEventNode);
            Assert.AreEqual(evCreated, sendEventNode.Inputs[1].Value);

            // Check the subgraph node has been updated
            SubGraphNode subGraphNode = nodeControllers.Where(n => n.Node.Type == typeof(SubGraphNode).AssemblyQualifiedName).FirstOrDefault() as SubGraphNode;
            Graph dependencyGraph = allGraphs.Where(g => g.Name == "DependencyGraph").First();
            Assert.IsNotNull(subGraphNode);
            Assert.AreEqual(dependencyGraph.Id, subGraphNode.Inputs[0].Value);
        }

        [Test]
        public void ReplaceGraph_NullData()
        {
            // WHEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // THEN
            bool success = controller.ReplaceGraph(1, null);

            // WHEN
            Assert.IsFalse(success);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void ReplaceGraph_InvalidGraphId()
        {
            // WHEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // THEN
            bool success = controller.ReplaceGraph(1, new());

            // WHEN
            Assert.IsFalse(success);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void ReplaceGraph_InvalidGraphType()
        {
            // WHEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph created = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // THEN
            bool success = controller.ReplaceGraph(created.Id, new() { Graph = new Graph() { Type = "OtherType" } });

            // WHEN
            Assert.IsFalse(success);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}
