using Intraverse.Common.Logging;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Controller
{
    [TestOf(typeof(GraphUpdater))]
    public class Test_GraphUpdater
    {
        private Mock<IGenericLogger> loggerMock;
        private GraphUpdater graphUpdater;

        [SetUp]
        public void Setup()
        {
            this.loggerMock = new Mock<IGenericLogger>();
            this.graphUpdater = new GraphUpdater(this.loggerMock.Object);
        }

        private readonly string defaultNodeType = typeof(string).AssemblyQualifiedName;

        private static Graph DefaultGraph()
        {
            return new()
            {
                Variables = new()
                {
                    new GraphVariable
                    {
                        Name = "Var1",
                        Type = typeof(int).AssemblyQualifiedName,
                        Data = "10"
                    },
                    new GraphVariable
                    {
                        Name = "Var2",
                        Type = typeof(string).AssemblyQualifiedName,
                        Data = "Test"
                    },
                },
                Nodes = new()
                {
                    new GraphNode
                    {
                        Type = typeof(string).AssemblyQualifiedName,
                        Inputs = new()
                        {
                            new GraphAnchor
                            {
                                Id = 1,
                                Type = typeof(int).AssemblyQualifiedName,
                                Data = "1"
                            },
                            new GraphAnchor
                            {
                                Id = 2,
                                Type = typeof(string).AssemblyQualifiedName,
                                Data = "2"
                            },
                        },
                        Outputs = new()
                        {
                            new GraphAnchor
                            {
                                Id = 3,
                                Type = typeof(float).AssemblyQualifiedName,
                                Data = "3.0"
                            },
                            new GraphAnchor
                            {
                                Id = 4,
                                Type = typeof(bool).AssemblyQualifiedName,
                                Data = "true"
                            },
                        },
                    },
                    new GraphNode()
                    {
                        Type = typeof(float).AssemblyQualifiedName,
                    }
                }
            };
        }

        #region AddNodeAction

        [Test]
        public void AddNodeAction_Valid()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            bool res = this.graphUpdater.AddNodeAction(typeof(string), (inputs, outputs) =>
            {
                foreach (GraphAnchor input in inputs)
                {
                    input.Data = "Modified";
                }

                foreach (GraphAnchor output in outputs)
                {
                    output.Data = "Modified";
                }
            });

            // WHEN
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            Assert.IsTrue(res);
            GraphNode node = graph.Nodes[0];
            Assert.AreEqual("Modified", node.Inputs[0].Data);
            Assert.AreEqual("Modified", node.Inputs[1].Data);
            Assert.AreEqual("Modified", node.Outputs[0].Data);
            Assert.AreEqual("Modified", node.Outputs[1].Data);
        }

        [Test]
        public void AddNodeAction_TypeAlreadyAdded()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            this.graphUpdater.AddNodeAction(typeof(string), (inputs, outputs) => { });

            // WHEN
            bool res = this.graphUpdater.AddNodeAction(typeof(string), (inputs, outputs) => { });

            // THEN
            Assert.IsFalse(res);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void AddNodeAction_ThrowException()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            this.graphUpdater.AddNodeAction(typeof(string), (inputs, outputs) =>
            {
                throw new Exception("Test exception");
            });

            // WHEN
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            this.loggerMock.Verify(l => l.LogException(It.IsAny<Exception>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region RemoveNodeAction

        [Test]
        public void RemoveNodeAction_Valid()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            this.graphUpdater.AddNodeAction(typeof(string), (inputs, outputs) =>
            {
                foreach (GraphAnchor input in inputs)
                {
                    input.Data = "Modified";
                }

                foreach (GraphAnchor output in outputs)
                {
                    output.Data = "Modified";
                }
            });

            // WHEN
            bool res = this.graphUpdater.RemoveNodeAction(typeof(string));
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            Assert.IsTrue(res);
            GraphNode node = graph.Nodes[0];
            Assert.AreNotEqual("Modified", node.Inputs[0].Data);
            Assert.AreNotEqual("Modified", node.Inputs[1].Data);
            Assert.AreNotEqual("Modified", node.Outputs[0].Data);
            Assert.AreNotEqual("Modified", node.Outputs[1].Data);
        }

        [Test]
        public void RemoveNodeAction_TypeNotAdded()
        {
            // WHEN
            bool res = this.graphUpdater.RemoveNodeAction(typeof(string));

            // ASSERT
            Assert.IsFalse(res);
        }

        #endregion

        #region AddNodeTypeConversion

        [Test]
        public void AddNodeTypeConversion_Valid()
        {
            {
                // GIVEN
                Graph graph = DefaultGraph();
                bool res = this.graphUpdater.AddNodeTypeConversion(this.defaultNodeType, typeof(int));

                // WHEN
                this.graphUpdater.UpdateGraph(graph);

                // THEN
                Assert.IsTrue(res);
                Assert.AreEqual(typeof(int).AssemblyQualifiedName, graph.Nodes[0].Type);
                Assert.AreEqual(typeof(float).AssemblyQualifiedName, graph.Nodes[1].Type);
            }
        }

        [Test]
        public void AddNodeTypeConversion_AlreadyAdded()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            this.graphUpdater.AddNodeTypeConversion(this.defaultNodeType, typeof(int));

            // WHEN
            bool res = this.graphUpdater.AddNodeTypeConversion(this.defaultNodeType, typeof(int));

            // THEN
            Assert.IsFalse(res);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region RemoveNodeTypeConversion

        [Test]
        public void RemoveNodeTypeConversion_Valid()
        {
            {
                // GIVEN
                Graph graph = DefaultGraph();
                this.graphUpdater.AddNodeTypeConversion(this.defaultNodeType, typeof(int));

                // WHEN
                bool res = this.graphUpdater.RemoveNodeTypeConversion(this.defaultNodeType);
                this.graphUpdater.UpdateGraph(graph);

                // THEN
                Assert.IsTrue(res);
                Assert.AreEqual(typeof(string).AssemblyQualifiedName, graph.Nodes[0].Type);
                Assert.AreEqual(typeof(float).AssemblyQualifiedName, graph.Nodes[1].Type);
            }
        }

        [Test]
        public void RemoveNodeTypeConversion_TypeNotAdded()
        {
            // WHEN
            bool res = this.graphUpdater.RemoveNodeTypeConversion(this.defaultNodeType);

            // THEN
            Assert.IsFalse(res);
        }

        #endregion

        #region AddVariableTypeConversion

        [Test]
        public void AddVariableTypeConversion_Valid()
        {
            {
                // GIVEN
                Graph graph = DefaultGraph();
                bool res = this.graphUpdater.AddVariableTypeConversion(typeof(int).AssemblyQualifiedName, typeof(float));

                // WHEN
                this.graphUpdater.UpdateGraph(graph);

                // THEN
                Assert.IsTrue(res);
                Assert.AreEqual(typeof(float).AssemblyQualifiedName, graph.Variables[0].Type);
                Assert.AreEqual(typeof(string).AssemblyQualifiedName, graph.Variables[1].Type);
                Assert.AreEqual(typeof(float).AssemblyQualifiedName, graph.Nodes[0].Inputs[0].Type);
            }
        }

        [Test]
        public void AddVariableTypeConversion_TypeAlreadyAdded()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            this.graphUpdater.AddVariableTypeConversion(typeof(int).AssemblyQualifiedName, typeof(float));

            // WHEN
            bool res = this.graphUpdater.AddVariableTypeConversion(typeof(int).AssemblyQualifiedName, typeof(float));

            // THEN
            Assert.IsFalse(res);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region RemoveVariableTypeConversion

        [Test]
        public void RemoveVariableTypeConversion_Valid()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            this.graphUpdater.AddVariableTypeConversion(typeof(int).AssemblyQualifiedName, typeof(float));

            // WHEN
            bool res = this.graphUpdater.RemoveVariableTypeConversion(typeof(int).AssemblyQualifiedName);
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            Assert.IsTrue(res);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, graph.Variables[0].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, graph.Variables[1].Type);
        }

        [Test]
        public void RemoveVariableTypeConversion_TypeNotAdded()
        {
            // WHEN
            bool res = this.graphUpdater.RemoveVariableTypeConversion(typeof(int).AssemblyQualifiedName);

            // THEN
            Assert.IsFalse(res);
        }

        #endregion

        #region AddConversionFromModule

        private class Converter : IGraphUpdaterModule
        {
            public IReadOnlyDictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>> ConvertNodeData()
            {
                return new Dictionary<Type, Action<IEnumerable<GraphAnchor>, IEnumerable<GraphAnchor>>>
                {
                    {
                        typeof(int), // All nodes are converted to int
                        (inputs, outputs) =>
                        {
                            foreach (GraphAnchor input in inputs)
                            {
                                input.Data = "Modified";
                            }

                            foreach (GraphAnchor output in outputs)
                            {
                                output.Data = "Modified";
                            }
                        }
                    }
                };
            }

            public IReadOnlyDictionary<string, Type> ConvertNodeTypes()
            {
                return new Dictionary<string, Type>
                {
                    { typeof(string).AssemblyQualifiedName, typeof(int) },
                    { typeof(float).AssemblyQualifiedName, typeof(int) },
                };
            }
            public IReadOnlyDictionary<string, Type> ConvertVariableTypes()
            {
                return new Dictionary<string, Type>
                {
                    { typeof(int).AssemblyQualifiedName, typeof(float) },
                    { typeof(string).AssemblyQualifiedName, typeof(float) },
                };
            }
        }

        [Test]
        public void AddConversionFromModule()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            Converter converter = new();
            this.graphUpdater.AddConversionFromModule(converter);

            // WHEN
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            GraphNode node1 = graph.Nodes[0];
            GraphNode node2 = graph.Nodes[1];
            Assert.AreEqual("Modified", node1.Inputs[0].Data);
            Assert.AreEqual("Modified", node1.Inputs[1].Data);
            Assert.AreEqual("Modified", node1.Outputs[0].Data);
            Assert.AreEqual("Modified", node1.Outputs[1].Data);

            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node1.Type);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node2.Type);

            Assert.AreEqual(typeof(float).AssemblyQualifiedName, graph.Variables[0].Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, graph.Variables[1].Type);
        }

        [Test]
        public void RemoveConversionFromModule()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            Converter converter = new();
            this.graphUpdater.AddConversionFromModule(converter);

            // WHEN
            this.graphUpdater.RemoveConversionFromModule(converter);
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            GraphNode node1 = graph.Nodes[0];
            GraphNode node2 = graph.Nodes[1];
            Assert.AreNotEqual("Modified", node1.Inputs[0].Data);
            Assert.AreNotEqual("Modified", node1.Inputs[1].Data);
            Assert.AreNotEqual("Modified", node1.Outputs[0].Data);
            Assert.AreNotEqual("Modified", node1.Outputs[1].Data);

            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node1.Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, node2.Type);

            Assert.AreEqual(typeof(int).AssemblyQualifiedName, graph.Variables[0].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, graph.Variables[1].Type);
        }

        #endregion

        #region Clear

        [Test]
        public void Clear()
        {
            // GIVEN
            Graph graph = DefaultGraph();
            Converter converter = new();
            this.graphUpdater.AddConversionFromModule(converter);

            // WHEN
            this.graphUpdater.Clear();
            this.graphUpdater.UpdateGraph(graph);

            // THEN
            GraphNode node1 = graph.Nodes[0];
            GraphNode node2 = graph.Nodes[1];
            Assert.AreNotEqual("Modified", node1.Inputs[0].Data);
            Assert.AreNotEqual("Modified", node1.Inputs[1].Data);
            Assert.AreNotEqual("Modified", node1.Outputs[0].Data);
            Assert.AreNotEqual("Modified", node1.Outputs[1].Data);

            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node1.Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, node2.Type);

            Assert.AreEqual(typeof(int).AssemblyQualifiedName, graph.Variables[0].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, graph.Variables[1].Type);
        }

        #endregion
    }
}
