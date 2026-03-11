using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a controller with a global variable
        /// 
        /// WHEN : the global variable is modified with new data
        /// 
        /// THEN : the global variable is correctly set and an event is raised.
        /// </summary>
        [Test]
        public void SetVariable_GlobalVariable_NewData()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            GraphVariable baseVariable = controller.CreateVariable(0, new GraphVariable()
            {
                Name = "Base",
                GraphVariableType = GraphVariableType.Variable,
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Editable = false,
                Tooltip = "Tooltip"
            }, string.Empty);
            GraphVariable templateBaseVariable = new(baseVariable);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;

            // WHEN
            GraphVariable newData = new()
            {
                Id = baseVariable.Id,
                Name = "New",
                GraphVariableType = GraphVariableType.Input,
                Filter = "NewFilter",
                Type = typeof(int).AssemblyQualifiedName,
                Data = "3",
                Editable = true,
                Tooltip = "New tooltip"
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(0, newData);

            //THEN
            Assert.IsNotNull(oldVar);
            Assert.IsTrue(oldVar.ContentEquals(templateBaseVariable));
            Assert.IsNotNull(newVar);
            Assert.IsTrue(newVar.ContentEquals(newData));
            Assert.AreEqual(3, controller.GetGlobalVariableValue(newVar.Id));

            Assert.IsTrue(notified);
            Assert.IsTrue(onVariableChanged);
        }

        /// <summary>
        /// GIVEN : a controller with a global variable
        /// 
        /// WHEN : the global variable is modified with the same data
        /// 
        /// THEN : the global variable is not modified and no event is raised.
        /// </summary>
        [Test]
        public void SetVariable_GlobalVariable_SameData()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            GraphVariable baseVariable = controller.CreateVariable(0, new GraphVariable()
            {
                Name = "Base",
                GraphVariableType = GraphVariableType.Variable,
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Editable = false,
                Tooltip = "Tooltip"
            }, string.Empty);
            GraphVariable templateBaseVariable = new(baseVariable);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;

            // WHEN
            GraphVariable newData = new(baseVariable) { Id = baseVariable.Id };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(0, newData);

            //THEN
            Assert.IsNull(oldVar);
            Assert.IsNull(newVar);
            Assert.IsTrue(templateBaseVariable.ContentEquals(controller.GetVariable(0, baseVariable.Id)));

            Assert.IsFalse(notified);
            Assert.IsFalse(onVariableChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a local variable
        /// 
        /// WHEN : the local variable is modified with new data
        /// 
        /// THEN : the variable is correctly set and an events are raised.
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_NewData()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            GraphVariable baseVariable = controller.CreateVariable(graph.Id, new GraphVariable()
            {
                Name = "Base",
                GraphVariableType = GraphVariableType.Variable,
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Editable = false,
                Tooltip = "Tooltip"
            }, string.Empty);
            GraphVariable templateBaseVariable = new(baseVariable);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;
            bool onGraphControllerNotified = false;
            graphController.OnVariableModified += (_) => onGraphControllerNotified = true;
            bool onLocalVariableChanged = false;
            graphController.OnLocalVariableChanged += (_, _) => onLocalVariableChanged = true;

            // WHEN
            GraphVariable newData = new()
            {
                Id = baseVariable.Id,
                Name = "New",
                GraphVariableType = GraphVariableType.Input,
                Filter = "NewFilter",
                Type = typeof(int).AssemblyQualifiedName,
                Data = "3",
                Editable = true,
                Tooltip = "New tooltip"
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(graph.Id, newData);

            //THEN
            Assert.IsNotNull(oldVar);
            Assert.IsTrue(oldVar.ContentEquals(templateBaseVariable));
            Assert.IsNotNull(newVar);
            Assert.IsTrue(newVar.ContentEquals(newData));
            Assert.IsTrue(newVar.ContentEquals(controller.GetVariable(graph.Id, baseVariable.Id)));

            Assert.IsFalse(notified);
            Assert.IsTrue(onVariableChanged);
            Assert.IsTrue(onGraphControllerNotified);
            Assert.IsTrue(onLocalVariableChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a local variable
        /// 
        /// WHEN : the local variable is modified with teh same data
        /// 
        /// THEN : the variable is not modified and no events are raised.
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_SameData()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            GraphVariable baseVariable = controller.CreateVariable(graph.Id, new GraphVariable()
            {
                Name = "Base",
                GraphVariableType = GraphVariableType.Variable,
                Filter = "Filter",
                Type = typeof(string).AssemblyQualifiedName,
                Data = "Data",
                Editable = false,
                Tooltip = "Tooltip"
            }, string.Empty);
            GraphVariable templateBaseVariable = new(baseVariable);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;
            bool onGraphControllerNotified = false;
            graphController.OnVariableModified += (_) => onGraphControllerNotified = true;

            // WHEN
            GraphVariable newData = new(baseVariable)
            {
                Id = baseVariable.Id,
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(graph.Id, newData);

            //THEN
            Assert.IsNull(oldVar);
            Assert.IsNull(newVar);
            Assert.IsTrue(templateBaseVariable.ContentEquals(controller.GetVariable(graph.Id, baseVariable.Id)));

            Assert.IsFalse(notified);
            Assert.IsFalse(onVariableChanged);
            Assert.IsFalse(onGraphControllerNotified);
        }

        /// <summary>
        /// GIVEN : a controller
        /// 
        /// WHEN : an non existing variable is modified
        /// 
        /// THEN : a log error is displayed
        /// </summary>
        [Test]
        public void SetVariable_GlobalVariable_NonExistingVariable()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;

            // WHEN
            GraphVariable newData = new()
            {
                Id = 99,
                Name = "New",
                GraphVariableType = GraphVariableType.Input,
                Filter = "NewFilter",
                Type = typeof(int).AssemblyQualifiedName,
                Data = "3",
                Editable = true,
                Tooltip = "New tooltip"
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(0, newData);

            //THEN
            Assert.IsNull(oldVar);
            Assert.IsNull(newVar);
            Assert.IsNull(controller.GetVariable(0, newData.Id));
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());

            Assert.IsFalse(notified);
            Assert.IsFalse(onVariableChanged);
        }

        /// <summary>
        /// GIVEN : a controller, a graph
        /// 
        /// WHEN : an non existing local variable is modified
        /// 
        /// THEN : a log error is displayed
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_NonExistingVariable()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;
            bool onGraphControllerNotified = false;
            graphController.OnVariableModified += (_) => onGraphControllerNotified = true;

            // WHEN
            GraphVariable newData = new()
            {
                Id = 99,
                Name = "New",
                GraphVariableType = GraphVariableType.Input,
                Filter = "NewFilter",
                Type = typeof(int).AssemblyQualifiedName,
                Data = "3",
                Editable = true,
                Tooltip = "New tooltip"
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(graph.Id, newData);

            //THEN
            Assert.IsNull(oldVar);
            Assert.IsNull(newVar);
            Assert.IsNull(controller.GetVariable(graph.Id, newData.Id));
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());

            Assert.IsFalse(notified);
            Assert.IsFalse(onVariableChanged);
            Assert.IsFalse(onGraphControllerNotified);
        }

        /// <summary>
        /// GIVEN : a controller
        /// 
        /// WHEN : a local variable of an non existing graph is modified
        /// 
        /// THEN : a log error is displayed
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool notified = false;
            controller.SubscribeOnGlobalVariableChanged((graphId, var) => notified = true);
            bool onVariableChanged = false;
            controller.OnGraphVariableModified += (_) => onVariableChanged = true;

            // WHEN
            GraphVariable newData = new()
            {
                Name = "New"
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(99, newData);

            //THEN
            Assert.IsNull(oldVar);
            Assert.IsNull(newVar);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());

            Assert.IsFalse(notified);
            Assert.IsFalse(onVariableChanged);
        }

        /// <summary>
        /// GIVEN : a controller with a global variable
        /// 
        /// WHEN : the variable type is modified
        /// 
        /// THEN : a specific event is raised
        /// </summary>
        [Test]
        public void SetVariable_GlobalVariable_TypeChanged()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            GraphVariable baseVariable = controller.CreateVariable(0, new GraphVariable()
            {
                Type = typeof(string).AssemblyQualifiedName,

            }, string.Empty);
            bool notified = false;
            string newType = string.Empty;
            controller.SubscribeOnVariableTypeChanged((graphId, variableId, type) => { notified = true; newType = type; });

            // WHEN
            GraphVariable newData = new()
            {
                Id = baseVariable.Id,
                Type = typeof(int).AssemblyQualifiedName,
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(0, newData);

            //THEN
            Assert.IsTrue(notified);
            Assert.AreEqual(newData.Type, newType);
        }

        /// <summary>
        /// GIVEN : a controller with a global variable
        /// 
        /// WHEN : the variable type is modified with the same data
        /// 
        /// THEN : the specific event is not raised
        /// </summary>
        [Test]
        public void SetVariable_GlobalVariable_TypeDoNotChanged()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            GraphVariable baseVariable = controller.CreateVariable(0, new GraphVariable()
            {
                Type = typeof(string).AssemblyQualifiedName,

            }, string.Empty);
            bool notified = false;
            string newType = string.Empty;
            controller.SubscribeOnVariableTypeChanged((graphId, variableId, type) => { notified = true; newType = type; });

            // WHEN
            GraphVariable newData = new()
            {
                Id = baseVariable.Id,
                Type = baseVariable.Type,
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(0, newData);

            //THEN
            Assert.IsFalse(notified);
            Assert.IsEmpty(newType);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a local variable
        /// 
        /// WHEN : the variable type is modified
        /// 
        /// THEN : the specific event is raised
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_TypeChanged()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            GraphVariable baseVariable = controller.CreateVariable(graph.Id, new GraphVariable()
            {
                Type = typeof(string).AssemblyQualifiedName,
            }, string.Empty);
            bool controllerNotified = false;
            string newType = string.Empty;
            ulong graphId = 0;
            controller.SubscribeOnVariableTypeChanged((id, variableId, type) => { controllerNotified = true; newType = type; graphId = id; });

            // WHEN
            GraphVariable newData = new()
            {
                Id = baseVariable.Id,
                Type = typeof(int).AssemblyQualifiedName,
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(graph.Id, newData);

            //THEN
            Assert.IsTrue(controllerNotified);
            Assert.AreEqual(newData.Type, newType);
            Assert.AreEqual(graph.Id, graphId);
        }

        /// <summary>
        /// GIVEN : a controller, a graph with a local variable
        /// 
        /// WHEN : the variable type is modified with the same data
        /// 
        /// THEN : the specific event is not raised
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_TypeDoNotChanged()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            GraphVariable baseVariable = controller.CreateVariable(graph.Id, new GraphVariable()
            {
                Type = typeof(string).AssemblyQualifiedName,
            }, string.Empty);
            bool controllerNotified = false;
            controller.SubscribeOnVariableTypeChanged((id, variableId, type) => { controllerNotified = true; });

            // WHEN
            GraphVariable newData = new()
            {
                Id = baseVariable.Id,
                Type = baseVariable.Type,
            };
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(graph.Id, newData);

            //THEN
            Assert.IsFalse(controllerNotified);
        }

        /// <summary>
        /// GIVEN : a controller, an instance graph
        /// 
        /// WHEN : teh variable type is modified with the same data
        /// 
        /// THEN : a log error is displayed
        /// </summary>
        [Test]
        public void SetVariable_LocalVariable_GraphInstance()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            graph.IsInstance = true;
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool controllerNotified = false;
            controller.SubscribeOnVariableTypeChanged((id, variableId, type) => { controllerNotified = true; });

            // WHEN
            (GraphVariable oldVar, GraphVariable newVar) = controller.SetVariable(graph.Id, new());

            //THEN
            Assert.IsFalse(controllerNotified);
            Assert.IsNull(oldVar);
            Assert.IsNull(newVar);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}