using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using System;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : CreateGraph is called with a valid graph type
        /// 
        /// THEN : a new graph is returned correctly initialized 
        /// </summary>
        [Test]
        public void CreateGraph_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            string type = "Graph Type";
            Graph graph = controller.CreateGraph(type);

            Assert.IsNotNull(graph);
            Assert.AreEqual(type, graph.Type);
            Assert.NotNull(controller.GetGraph(graph.Id));
            Assert.NotNull(controller.GetGraphController(graph.Id));
            Assert.AreEqual(graph, controller.GetGraphController(graph.Id).Graph);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : CreateGraph is called with an empty type
        /// 
        /// THEN : an argument exception is thrown 
        /// </summary>
        [Test]
        public void CreateGraph_EmptyType()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            TestDelegate action = () => controller.CreateGraph("");

            // THEN
            Assert.Throws<ArgumentException>(action);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : CreateGraph is called with a null type
        /// 
        /// THEN : an argument exception is thrown 
        /// </summary>
        [Test]
        public void CreateGraph_NullType()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            TestDelegate action = () => controller.CreateGraph(null);

            // THEN
            Assert.Throws<ArgumentException>(action);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : CreateGraph is called with a valid graph type with an init callback
        /// 
        /// THEN : a new graph is returned correctly initialized and the callback is called
        /// </summary>
        [Test]
        public void CreateGraph_Valid_WIthInitCallback()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            string type = "Graph Type";
            bool init = false;
            controller.AddGraphType(new()
            {
                Type = type,
                InitGraph = g =>
                {
                    init = true;
                }
            });

            // WHEN 
            Graph graph = controller.CreateGraph(type);

            Assert.IsNotNull(init);
            Assert.IsNotNull(graph);
            Assert.AreEqual(type, graph.Type);
            Assert.NotNull(controller.GetGraph(graph.Id));
            Assert.NotNull(controller.GetGraphController(graph.Id));
            Assert.AreEqual(graph, controller.GetGraphController(graph.Id).Graph);
        }
    }
}
