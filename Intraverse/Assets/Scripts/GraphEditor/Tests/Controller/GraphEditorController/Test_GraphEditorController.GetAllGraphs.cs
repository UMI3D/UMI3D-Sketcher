using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void GetAllGraphs()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Dictionary<ulong, Graph> created = new();
            int nbGraphs = 2;

            for (int i = 0; i < nbGraphs; i++)
            {
                Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
                created.Add(graph.Id, graph);
            }

            // THEN
            List<Graph> graphs = controller.GetAllGraphs();

            // THEN
            Assert.AreEqual(nbGraphs, graphs.Count);
            foreach (Graph graph in graphs)
            {
                Assert.IsTrue(created.ContainsKey(graph.Id));
                Assert.AreEqual(created[graph.Id], graph);
            }
        }
    }
}