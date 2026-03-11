using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void GetVariable_Valid_Global()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            GraphVariable globalVariable = controller.CreateVariable(0, new()
            {
                GraphVariableType = GraphVariableType.Variable,
                Name = "Global",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);

            // WHEN
            GraphVariable variable = controller.GetVariable(0, globalVariable.Id);

            // THEN
            Assert.IsNotNull(variable);
            Assert.AreEqual(globalVariable, variable);
        }

        [Test]
        public void GetVariable_Valid_Local()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            GraphVariable localVariable = controller.CreateVariable(graph.Id, new()
            {
                GraphVariableType = GraphVariableType.Variable,
                Name = "Local",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);

            // WHEN
            GraphVariable variable = controller.GetVariable(graph.Id, localVariable.Id);

            // THEN
            Assert.IsNotNull(variable);
            Assert.AreEqual(localVariable, variable);
        }

        [Test]
        public void GetVariable_NotValid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            GraphVariable variable = controller.GetVariable(99, 99);

            // THEN
            Assert.IsNull(variable);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}
