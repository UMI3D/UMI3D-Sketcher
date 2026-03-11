using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void GetAllFunction_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            Graph graphB = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            GraphFunction localAVariable = controller.CreateGraphFunction(graphA.Id, new()
            {
                Name = "Local A",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);
            _ = controller.CreateGraphFunction(graphB.Id, new()
            {
                Name = "Local B",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);

            // WHEN
            IReadOnlyList<(ulong graphId, GraphFunction function)> variablesAvailable = controller.GetAllFunctions(graphA.Id);

            // THEN
            Assert.AreEqual(1, variablesAvailable.Count);
            Assert.AreEqual(graphA.Id, variablesAvailable[0].graphId);
            Assert.AreEqual(localAVariable, variablesAvailable[0].function);
        }

        [Test]
        public void GetAllFunction_NotValid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            IReadOnlyList<(ulong graphId, GraphFunction variable)> variablesAvailable = controller.GetAllFunctions(99);

            // THEN
            Assert.AreEqual(0, variablesAvailable.Count);
        }
    }
}
