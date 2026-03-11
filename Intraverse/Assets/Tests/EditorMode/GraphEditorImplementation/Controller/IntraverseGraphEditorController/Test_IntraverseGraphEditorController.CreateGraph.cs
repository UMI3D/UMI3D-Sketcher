using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Debug;
using Intraverse.GraphEditor.Controller.Node.Umi3d.LifeCycle;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Intraverse.GraphEditor.Implementation;
using Intraverse.GraphEditor.Implementation.Controller;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller
{
    public partial class Test_IntraverseGraphEditorController
    {
        [Test]
        public void CreateGraph_RemoteGraph()
        {
            // GIVEN
            IGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object, this.serviceProviderMock.Object);

            // WHEN
            Graph graph = controller.CreateGraph(IntraverseGraphTypes.REMOTE_GRAPH_TYPE);

            // THEN
            Assert.AreEqual(2, graph.Variables.Count);
            Assert.AreEqual(GraphVariableType.Input, graph.Variables[0].GraphVariableType);
            Assert.IsFalse(graph.Variables[0].Editable);
            Assert.AreEqual(GraphVariableType.Output, graph.Variables[1].GraphVariableType);
            Assert.IsFalse(graph.Variables[1].Editable);

            Assert.AreEqual(3, graph.Nodes.Count);
            Assert.AreEqual(typeof(GetVariableNode).AssemblyQualifiedName, graph.Nodes[0].Type);
            Assert.AreEqual(typeof(SetVariableNode).AssemblyQualifiedName, graph.Nodes[1].Type);
            Assert.AreEqual(typeof(NoteNode).AssemblyQualifiedName, graph.Nodes[2].Type);

            Assert.AreEqual(1, graph.Links.Count);
        }

        [Test]
        public void CreateGraph_DefaultGraph()
        {
            // GIVEN
            IGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object, this.serviceProviderMock.Object);

            // WHEN
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // THEN
            Assert.AreEqual(0, graph.Variables.Count);
            Assert.AreEqual(2, graph.Nodes.Count);
            Assert.AreEqual(typeof(OnStartNode).AssemblyQualifiedName, graph.Nodes[0].Type);
            Assert.AreEqual(typeof(OnUpdateNode).AssemblyQualifiedName, graph.Nodes[1].Type);
        }
    }
}
