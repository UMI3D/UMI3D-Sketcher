using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a controller, a graph with a function
        /// 
        /// WHEN : the function is modified with new data
        /// 
        /// THEN : the function is correctly set and an events are raised.
        /// </summary>
        [Test]
        public void SetFunction_NewData()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            GraphFunction baseFunction = controller.CreateGraphFunction(graph.Id, new GraphFunction()
            {
                Name = "Base",
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Tooltip = "Tooltip"
            }, string.Empty);

            GraphFunction templateBaseFunction = new(baseFunction);
            bool notified = false;
            controller.SubscribeOnGraphFunctionChanged((_, _, _) => notified = true);
            bool onFunctionChanged = false;
            controller.OnGraphFunctionModified += (_) => onFunctionChanged = true;

            // WHEN
            GraphFunction newData = new()
            {
                Id = baseFunction.Id,
                Name = "New",
                Filter = "NewFilter",
                Type = typeof(int).AssemblyQualifiedName,
                Data = "3",
                Tooltip = "New tooltip"
            };
            (GraphFunction oldFunction, GraphFunction newFunction) = controller.SetGraphFunction(graph.Id, newData);

            //THEN
            Assert.IsNotNull(oldFunction);
            Assert.IsTrue(oldFunction.ContentEquals(templateBaseFunction));
            Assert.IsNotNull(newFunction);
            Assert.IsTrue(newFunction.ContentEquals(newData));
            Assert.IsTrue(newFunction.ContentEquals(controller.GetGraphFunction(graph.Id, baseFunction.Id)));

            Assert.IsTrue(notified);
            Assert.IsTrue(onFunctionChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a function
        /// 
        /// WHEN : the function is modified with new inputs
        /// 
        /// THEN : the function is correctly set and an events are raised.
        /// </summary>
        [Test]
        public void SetFunction_NewInputs()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            GraphFunction baseFunction = controller.CreateGraphFunction(graph.Id, new GraphFunction()
            {
                Name = "Base",
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Tooltip = "Tooltip",
                awaitedInputValues = new(),
                awaitedOutputValues = new()
            }, string.Empty);

            GraphFunction templateBaseFunction = new(baseFunction);
            bool notified = false;
            controller.SubscribeOnGraphFunctionChanged((_, _, _) => notified = true);
            bool onFunctionChanged = false;
            controller.OnGraphFunctionModified += (_) => onFunctionChanged = true;

            // WHEN
            GraphFunction newData = new()
            {
                Id = baseFunction.Id,
                Name = baseFunction.Name,
                Filter = baseFunction.Filter,
                Type = baseFunction.Type,
                Data = baseFunction.Data,
                Tooltip = baseFunction.Tooltip,
                awaitedInputValues = new() { (typeof(int), "input") },
                awaitedOutputValues = baseFunction.awaitedOutputValues,
            };
            (GraphFunction oldFunction, GraphFunction newFunction) = controller.SetGraphFunction(graph.Id, newData);

            //THEN
            Assert.IsNotNull(oldFunction);
            Assert.IsTrue(oldFunction.ContentEquals(templateBaseFunction));
            Assert.IsNotNull(newFunction);
            Assert.IsTrue(newFunction.ContentEquals(newData));
            Assert.IsTrue(newFunction.ContentEquals(controller.GetGraphFunction(graph.Id, baseFunction.Id)));

            Assert.IsTrue(notified);
            Assert.IsTrue(onFunctionChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a function
        /// 
        /// WHEN : the function is modified with new outputs
        /// 
        /// THEN : the function is correctly set and an events are raised.
        /// </summary>
        [Test]
        public void SetFunction_NewOutputs()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            GraphFunction baseFunction = controller.CreateGraphFunction(graph.Id, new GraphFunction()
            {
                Name = "Base",
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Tooltip = "Tooltip",
                awaitedInputValues = new(),
                awaitedOutputValues = new()
            }, string.Empty);

            GraphFunction templateBaseFunction = new(baseFunction);
            bool notified = false;
            controller.SubscribeOnGraphFunctionChanged((_, _, _) => notified = true);
            bool onFunctionChanged = false;
            controller.OnGraphFunctionModified += (_) => onFunctionChanged = true;

            // WHEN
            GraphFunction newData = new()
            {
                Id = baseFunction.Id,
                Name = baseFunction.Name,
                Filter = baseFunction.Filter,
                Type = baseFunction.Type,
                Data = baseFunction.Data,
                Tooltip = baseFunction.Tooltip,
                awaitedInputValues = baseFunction.awaitedInputValues,
                awaitedOutputValues = new() { (typeof(int), "outputs") }
            };
            (GraphFunction oldFunction, GraphFunction newFunction) = controller.SetGraphFunction(graph.Id, newData);

            //THEN
            Assert.IsNotNull(oldFunction);
            Assert.IsTrue(oldFunction.ContentEquals(templateBaseFunction));
            Assert.IsNotNull(newFunction);
            Assert.IsTrue(newFunction.ContentEquals(newData));
            Assert.IsTrue(newFunction.ContentEquals(controller.GetGraphFunction(graph.Id, baseFunction.Id)));

            Assert.IsTrue(notified);
            Assert.IsTrue(onFunctionChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a function
        /// 
        /// WHEN : the function is modified with the same data
        /// 
        /// THEN : the function is not modified and no events are raised.
        /// </summary>
        [Test]
        public void SetFunction_SameData()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            GraphFunction baseFunction = controller.CreateGraphFunction(graph.Id, new GraphFunction()
            {
                Name = "Base",
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Tooltip = "Tooltip",
                awaitedInputValues = new(),
                awaitedOutputValues = new()
            }, string.Empty);

            GraphFunction templateBaseFunction = new(baseFunction);
            bool notified = false;
            controller.SubscribeOnGraphFunctionChanged((_, _, _) => notified = true);
            bool onFunctionChanged = false;
            controller.OnGraphFunctionModified += (_) => onFunctionChanged = true;

            // WHEN
            GraphFunction newData = new(baseFunction)
            {
                Id = baseFunction.Id,
            };
            (GraphFunction oldFunction, GraphFunction newFunction) = controller.SetGraphFunction(graph.Id, newData);

            //THEN
            Assert.IsNull(oldFunction);
            Assert.IsNull(newFunction);
            Assert.IsTrue(baseFunction.ContentEquals(controller.GetGraphFunction(graph.Id, baseFunction.Id)));

            Assert.IsFalse(notified);
            Assert.IsFalse(onFunctionChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph
        /// 
        /// WHEN : an non existing function is modified
        /// 
        /// THEN : a log error is displayed
        /// </summary>
        [Test]
        public void SetFunction_NonExistingFunction()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool notified = false;
            controller.SubscribeOnGraphFunctionChanged((_, _, _) => notified = true);
            bool onFunctionChanged = false;
            controller.OnGraphFunctionModified += (_) => onFunctionChanged = true;

            // WHEN
            GraphFunction newData = new()
            {
                Name = "Base",
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Tooltip = "Tooltip",
                awaitedInputValues = new(),
                awaitedOutputValues = new()
            };
            (GraphFunction oldFunction, GraphFunction newFunction) = controller.SetGraphFunction(graph.Id, newData);

            //THEN
            Assert.IsNull(oldFunction);
            Assert.IsNull(newFunction);
            Assert.IsNull(controller.GetGraphFunction(graph.Id, newData.Id));
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());

            Assert.IsFalse(notified);
            Assert.IsFalse(onFunctionChanged);
        }

        /// <summary>
        /// GIVEN : a controller
        /// 
        /// WHEN : a local variable of an non existing graph is modified
        /// 
        /// THEN : a log error is displayed
        /// </summary>
        [Test]
        public void SetFunction_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool notified = false;
            controller.SubscribeOnGraphFunctionChanged((_, _, _) => notified = true);
            bool onFunctionChanged = false;
            controller.OnGraphFunctionModified += (_) => onFunctionChanged = true;

            // WHEN
            GraphFunction newData = new()
            {
                Name = "New"
            };
            (GraphFunction oldFunction, GraphFunction newFunction) = controller.SetGraphFunction(99, newData);

            //THEN
            Assert.IsNull(oldFunction);
            Assert.IsNull(newFunction);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());

            Assert.IsFalse(notified);
            Assert.IsFalse(onFunctionChanged);
        }
    }
}