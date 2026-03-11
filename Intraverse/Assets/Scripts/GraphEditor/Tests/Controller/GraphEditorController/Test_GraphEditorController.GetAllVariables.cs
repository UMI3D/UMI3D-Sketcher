using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void GetAllVariables_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            Graph graphB = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            GraphVariable globalVariable = controller.CreateVariable(0, new()
            {
                GraphVariableType = GraphVariableType.Variable,
                Name = "Global",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);
            GraphVariable localAVariable = controller.CreateVariable(graphA.Id, new()
            {
                GraphVariableType = GraphVariableType.Variable,
                Name = "Local A",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);
            _ = controller.CreateVariable(graphB.Id, new()
            {
                GraphVariableType = GraphVariableType.Variable,
                Name = "Local B",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);

            // WHEN
            IReadOnlyList<(ulong graphId, GraphVariable variable)> variablesAvailable = controller.GetAllVariables(graphA.Id);

            // THEN
            Assert.AreEqual(2, variablesAvailable.Count);
            Assert.AreEqual(0, variablesAvailable[0].graphId);
            Assert.AreEqual(globalVariable, variablesAvailable[0].variable);
            Assert.AreEqual(graphA.Id, variablesAvailable[1].graphId);
            Assert.AreEqual(localAVariable, variablesAvailable[1].variable);
        }

        [Test]
        public void GetAllVariables_NotValid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            IReadOnlyList<(ulong graphId, GraphVariable variable)> variablesAvailable = controller.GetAllVariables(99);

            // THEN
            Assert.AreEqual(0, variablesAvailable.Count);
        }
    }
}
