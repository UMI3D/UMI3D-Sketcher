using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void SaveAndLoad()
        {
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // Create context
            Graph graphA = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            Graph graphB = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            string varValue = "Test";
            GraphVariable variable = controller.CreateVariable(0, new()
            {
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = Intraverse.GraphEditor.Common.Interface.GraphVariableType.Variable,
            }, varValue);

            // Save
            string save = controller.SaveEditor();
            Assert.IsFalse(controller.IsLoading);

            // Reset
            controller.Reset(true);

            // Load
            int graphCreated = 0;
            controller.OnGraphCreated += (_) => graphCreated++;
            controller.LoadEditor(save);

            Assert.IsFalse(controller.IsLoading);
            Assert.IsNotNull(controller.GetGraph(graphA.Id));
            Assert.IsNotNull(controller.GetGraph(graphB.Id));
            Assert.IsNotNull(controller.GetVariable(0, variable.Id));
            Assert.AreEqual(varValue, controller.GetGlobalVariableValue(variable.Id));
            Assert.AreEqual(2, graphCreated);
        }
    }
}