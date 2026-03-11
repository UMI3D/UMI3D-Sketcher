using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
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
        public void CreateSubGraphNode_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            Graph graphB = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            GraphNode node = controller.CreateSubGraphNode(graphB.Id, Vector2.right, graphA.Id);

            // THEN
            Assert.AreEqual(graphA.Id, node.Inputs[0].Value);
            Assert.IsNotNull(controller.GetGraph(2));
        }
    }
}