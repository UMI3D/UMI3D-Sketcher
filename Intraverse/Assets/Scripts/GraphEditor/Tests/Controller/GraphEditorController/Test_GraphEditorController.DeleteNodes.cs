using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Logic;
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
        public void DeleteNodes_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            IEnumerable<GraphNode> nodes = controller.CreateNodes(graph.Id,
                new List<string>()
                {
                    typeof(AndNode).AssemblyQualifiedName,
                    typeof(AndNode).AssemblyQualifiedName,
                },
                new List<Vector2>()
                {
                    Vector2.zero,
                    Vector2.zero
                });

            GraphLink link = controller.CreateLink(graph.Id, nodes.ElementAt(0).Outputs[0].Id, nodes.ElementAt(1).Inputs[0].Id);

            // WHEN
            (GraphNode[] deletedNodes, GraphLink[] deletedLinks) = controller.DeleteNodes(graph.Id, nodes.Select(n => n.Id).ToArray());

            // THEN
            Assert.AreEqual(nodes.Count(), deletedNodes.Length);
            for (int i = 0; i < deletedNodes.Length; i++)
            {
                Assert.AreEqual(nodes.ElementAt(i), deletedNodes[i]);
            }

            Assert.AreEqual(1, deletedLinks.Length);
            Assert.AreEqual(link, deletedLinks[0]);
        }
    }
}
