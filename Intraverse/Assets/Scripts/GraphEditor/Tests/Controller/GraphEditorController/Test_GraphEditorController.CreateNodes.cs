using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        private class TestNode : AbstractNodeController
        {
            public TestNode(IGraphController controller) : base(controller)
            {
            }

            protected override void DefineInputsAndOutputs()
            {
                this.InternalInputs = new();
                this.InternalOutputs = new();
            }
        }

        [Test]
        public void CreateNodes_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            List<GraphNode> createdNodes = controller.CreateNodes(graph.Id,
                new List<string>()
                {
                    typeof(TestNode).AssemblyQualifiedName,
                    typeof(TestNode).AssemblyQualifiedName,
                    typeof(TestNode).AssemblyQualifiedName,
                },
                new List<Vector2>()
                {
                    Vector2.zero,
                    Vector2.one,
                    Vector2.right
                }).ToList();

            // THEN
            Assert.AreEqual(3, createdNodes.Count);

            foreach (GraphNode node in createdNodes)
                Assert.AreEqual(typeof(TestNode).AssemblyQualifiedName, node.Type);

            Assert.AreEqual(Vector2.zero, (Vector2)createdNodes[0].Position);
            Assert.AreEqual(Vector2.one, (Vector2)createdNodes[1].Position);
            Assert.AreEqual(Vector2.right, (Vector2)createdNodes[2].Position);
        }

        [Test]
        public void CreateNodes_NotValid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            List<GraphNode> createdNodes = controller.CreateNodes(99,
                new List<string>()
                {
                    typeof(TestNode).AssemblyQualifiedName,
                    typeof(TestNode).AssemblyQualifiedName,
                    typeof(TestNode).AssemblyQualifiedName,
                },
                new List<Vector2>()
                {
                    Vector2.zero,
                    Vector2.one,
                    Vector2.right
                }).ToList();

            // THEN
            Assert.AreEqual(0, createdNodes.Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        [Test]
        public void CreateNodes_NotValid_NonValidParameters()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            List<GraphNode> createdNodes = controller.CreateNodes(99,
                new List<string>()
                {
                    typeof(TestNode).AssemblyQualifiedName,
                    typeof(TestNode).AssemblyQualifiedName,
                    typeof(TestNode).AssemblyQualifiedName,
                },
                new List<Vector2>()
                {
                    Vector2.zero,
                }).ToList();

            // THEN
            Assert.AreEqual(0, createdNodes.Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}
