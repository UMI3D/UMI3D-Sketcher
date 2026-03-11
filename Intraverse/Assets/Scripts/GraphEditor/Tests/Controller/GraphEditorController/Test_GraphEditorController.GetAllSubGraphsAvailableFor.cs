using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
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
        [Test]
        public void GetAllSubGraphsAvailableFor_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            Graph graphB = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN
            Assert.AreEqual(1, available.Count);
            Assert.AreEqual(graphB, available[0]);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_Valid_SubGraphNodesIncludeParentNodes()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Label = "A",
                Type = "A",
                NodeFilters = new List<string>() { "Filter1", "Filter2", "Filter3" },
            });
            controller.AddGraphType(new()
            {
                Label = "B",
                Type = "B",
                NodeFilters = new List<string>() { "Filter1", "Filter2" },
            });
            Graph graphA = controller.CreateGraph("A");
            Graph graphB = controller.CreateGraph("B");

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN
            Assert.AreEqual(1, available.Count);
            Assert.AreEqual(graphB, available[0]);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_ParentAcceptAllNodes()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Label = "A",
                Type = "A",
                NodeFilters = new List<string>(),
            });
            controller.AddGraphType(new()
            {
                Label = "B",
                Type = "B",
                NodeFilters = new List<string>() { "Filter1", "Filter2" },
            });
            Graph graphA = controller.CreateGraph("A");
            Graph graphB = controller.CreateGraph("B");

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN
            Assert.AreEqual(1, available.Count);
            Assert.AreEqual(graphB, available[0]);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_Valid_SubGraphNodesBiggerThanParentNodes()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Label = "A",
                Type = "A",
                NodeFilters = new List<string>() { "Filter1", "Filter2" },
            });
            controller.AddGraphType(new()
            {
                Label = "B",
                Type = "B",
                NodeFilters = new List<string>() { "Filter1", "Filter2", "Filter3" },
            });
            Graph graphA = controller.CreateGraph("A");
            _ = controller.CreateGraph("B");

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN
            Assert.AreEqual(0, available.Count);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_Valid_SubGraphAcceptAllNodes()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Label = "A",
                Type = "A",
                NodeFilters = new List<string>() { "Filter1", "Filter2" },
            });
            controller.AddGraphType(new()
            {
                Label = "B",
                Type = "B",
                NodeFilters = new List<string>(),
            });
            Graph graphA = controller.CreateGraph("A");
            _ = controller.CreateGraph("B");

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN
            Assert.AreEqual(0, available.Count);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_Valid_Dependency()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            Graph graphB = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            GraphNode node = controller.CreateNodes(graphB.Id, new List<string>()
            {
                typeof(SubGraphNode).AssemblyQualifiedName
            },
            new List<Vector2>()
            {
                Vector2.zero
            }).First();
            controller.SetNodeInputValue(graphB.Id, node.Id, node.Inputs[0].Id, graphA.Id.ToString());

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN

            Assert.AreEqual(0, available.Count);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_Valid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(99);

            // THEN
            Assert.AreEqual(0, available.Count);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_NotValidTypes()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            _ = controller.CreateGraph("Other type");

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(graphA.Id);

            // THEN
            Assert.AreEqual(0, available.Count);
        }

        [Test]
        public void GetAllSubGraphsAvailableFor_NotValidId()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            ulong id = 100;

            // WHEN
            List<Graph> available = controller.GetAllSubGraphsAvailableFor(id);

            // THEN
            Assert.AreEqual(0, available.Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}