using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a controller, a graph containing a function.
        /// 
        /// WHEN : the function is triggered
        /// 
        /// THEN : the function is executed and the outputs are returned.
        /// </summary>
        [Test]
        public async Task FunctionCallingManger_TriggerFunctionAsync()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            IEnumerable<object> expectedOutputs = new List<object>()
            {
                5,
                "Hello"
            };

            bool onFunctionTriggeredCalled = false;

            graphController.OnFunctionTriggered += (func, _) =>
            {
                onFunctionTriggeredCalled = true;
                graphController.NotifyLocalFunctionEnd(func.Id, expectedOutputs);
            };

            GraphFunction function = controller.CreateGraphFunction(graph.Id, new()
            {
                Name = "MyFunction",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            }
            , string.Empty);

            Assert.AreEqual(1, graph.Functions.Count());//Should not be needed but just to be sure

            // WHEN
            FunctionCallingManager.FunctionCallOutputs res = await graphController.TriggerFunction(function.Id, new List<object>());

            //THEN
            Assert.IsTrue(onFunctionTriggeredCalled);
            Assert.IsTrue(res.Success);

            Assert.AreEqual(expectedOutputs.Count(), res.Outputs.Count());
            foreach ((object a, object b) in expectedOutputs.Zip(res.Outputs, (a, b) => (a, b)))
                Assert.AreEqual(a, b);
        }

        /// <summary>
        /// GIVEN : a controller, a graph containing without function.
        /// 
        /// WHEN : a function is triggered
        /// 
        /// THEN : no function is executed and success is false.
        /// </summary>
        [Test]
        public async Task FunctionCallingManger_TriggerFunctionAsync_NoFunction()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            bool onFunctionTriggeredCalled = false;

            graphController.OnFunctionTriggered += (func, _) =>
            {
                onFunctionTriggeredCalled = true;
                graphController.NotifyLocalFunctionEnd(func.Id, new List<object>() { "Never" });
            };

            // WHEN
            FunctionCallingManager.FunctionCallOutputs res = await graphController.TriggerFunction(66, new List<object>());

            //THEN
            Assert.IsFalse(onFunctionTriggeredCalled);
            Assert.IsFalse(res.Success);
            Assert.IsNull(res.Outputs);
        }

        /// <summary>
        /// GIVEN : a controller, a graph containing a function.
        /// 
        /// WHEN : the function is triggered multiple times in parallel
        /// 
        /// THEN : the function calls are serialized and executed in the right order.
        /// </summary>
        [Test]
        public async Task FunctionCallingManger_TriggerFunctionAsync_IsSerialized()
        {
            int testCount = 100;

            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            IEnumerable<object> expectedOutputs = new List<object>()
            {
                5,
                "Hello"
            };

            List<bool> onFunctionTriggeredCalled = new();
            List<int> onFunctionTriggeredCalledOrder = new();

            for (int i = 0; i < testCount; i++)
                onFunctionTriggeredCalled.Add(false);

            graphController.OnFunctionTriggered += async (func, inputs) =>
            {
                int index = (int)inputs.First();

                // Just to make sure that some calls could overlap is not serialized
                await Task.Yield();

                if (index % 2 == 0)
                    await Task.Yield();

                if (index % 3 == 0)
                    await Task.Yield();

                if (index % 5 == 0)
                    await Task.Yield();

                onFunctionTriggeredCalled[index] = true;
                onFunctionTriggeredCalledOrder.Add(index);
                graphController.NotifyLocalFunctionEnd(func.Id, expectedOutputs);
            };

            GraphFunction function = controller.CreateGraphFunction(graph.Id, new()
            {
                Name = "MyFunction",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            }
            , string.Empty);

            Assert.AreEqual(1, graph.Functions.Count());//Should not be needed but just to be sure

            // WHEN
            List<Task<FunctionCallingManager.FunctionCallOutputs>> tasks = new();

            for (int i = 0; i < testCount; i++)
            {
                tasks.Add(graphController.TriggerFunction(function.Id, new List<object>() { i }));
            }

            await Task.WhenAll(tasks);

            //THEN
            Assert.AreEqual(testCount, onFunctionTriggeredCalled.Count);

            for (int i = 0; i < testCount; i++)
            {
                Assert.AreEqual(true, onFunctionTriggeredCalled[i], $"Function {i} was not called");
                Assert.AreEqual(i, onFunctionTriggeredCalledOrder[i], $"Function {i} was not called in the right order");
            }

            foreach (Task<FunctionCallingManager.FunctionCallOutputs> task in tasks)
            {
                Assert.IsTrue(task.Result.Success);
                Assert.AreEqual(expectedOutputs.Count(), task.Result.Outputs.Count());
                foreach ((object a, object b) in expectedOutputs.Zip(task.Result.Outputs, (a, b) => (a, b)))
                    Assert.AreEqual(a, b);
            }
        }

        /// <summary>
        /// GIVEN : a controller, a graph containing a function.
        /// 
        /// WHEN : the function is triggered multiple times in parallel and then deleted
        /// 
        /// THEN : the first function is executed and the others failed.
        /// </summary>
        [Test]
        public async Task FunctionCallingManger_TriggerFunctionAsync_Dequeue()
        {
            int testCount = 100;

            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            IEnumerable<object> expectedOutputs = new List<object>()
            {
                5,
                "Hello"
            };
            bool wait = true;

            graphController.OnFunctionTriggered += async (func, _) =>
            {
                while (wait)
                    await Task.Yield();
                graphController.NotifyLocalFunctionEnd(func.Id, expectedOutputs);
            };

            GraphFunction function = controller.CreateGraphFunction(graph.Id, new()
            {
                Name = "MyFunction",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            }
            , string.Empty);

            Assert.AreEqual(1, graph.Functions.Count());//Should not be needed but just to be sure

            // WHEN
            Task<FunctionCallingManager.FunctionCallOutputs> task = graphController.TriggerFunction(function.Id, new List<object>());
            List<Task<FunctionCallingManager.FunctionCallOutputs>> tasks = new();

            for (int i = 0; i < testCount; i++)
            {
                tasks.Add(graphController.TriggerFunction(function.Id, new List<object>() { i }));
            }

            controller.DeleteGraphFunction(graph.Id, function.Id);

            wait = false;

            await Task.WhenAny(task, Task.Delay(1000));

            //THEN
            Assert.IsTrue(task.IsCompleted);

            Assert.IsFalse(task.Result.Success);
            Assert.IsNull(task.Result.Outputs);

            await Task.WhenAny(Task.WhenAll(tasks), Task.Delay(1000));

            foreach (Task<FunctionCallingManager.FunctionCallOutputs> eTask in tasks)
            {
                Assert.IsFalse(eTask.Result.Success);
                Assert.IsNull(eTask.Result.Outputs);
            }
        }

        /// <summary>
        /// GIVEN : a controller, a graph containing a function.
        /// 
        /// WHEN : the function is triggered multiple times in parallel and then cleared
        /// 
        /// THEN : all functions failed.
        /// </summary>
        [Test]
        public async Task FunctionCallingManger_ClearFunctionCalling()
        {
            int testCount = 100;

            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            IEnumerable<object> expectedOutputs = new List<object>()
            {
                5,
                "Hello"
            };

            bool executeFunction = false;
            int anyFunctionTriggered = 0;

            graphController.OnFunctionTriggered += async (func, inputs) =>
            {
                while (!executeFunction)
                    await Task.Yield();

                anyFunctionTriggered++;
                graphController.NotifyLocalFunctionEnd(func.Id, expectedOutputs);
            };

            GraphFunction function = controller.CreateGraphFunction(graph.Id, new()
            {
                Name = "MyFunction",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            }
            , string.Empty);

            Assert.AreEqual(1, graph.Functions.Count());//Should not be needed but just to be sure

            List<Task<FunctionCallingManager.FunctionCallOutputs>> tasks = new();

            for (int i = 0; i < testCount; i++)
            {
                tasks.Add(graphController.TriggerFunction(function.Id, new List<object>() { i }));
            }

            Assert.AreEqual(0, anyFunctionTriggered);

            // WHEN
            graphController.ClearFunctionCalling(function.Id);

            executeFunction = true;

            // THEN
            await Task.WhenAll(tasks);

            Assert.AreEqual(1, anyFunctionTriggered);//expected only one function to be executed

            foreach (Task<FunctionCallingManager.FunctionCallOutputs> task in tasks)
            {
                Assert.IsFalse(task.Result.Success);
                Assert.IsNull(task.Result.Outputs);
            }
        }

        /// <summary>
        /// GIVEN : a controller, a graph containing a function.
        /// 
        /// WHEN : the function is triggered multiple times in parallel and then cleared with null
        /// 
        /// THEN : all functions failed.
        /// </summary>
        [Test]
        public async Task FunctionCallingManger_ClearFunctionCalling_Null()
        {
            int testCount = 100;

            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            IEnumerable<object> expectedOutputs = new List<object>()
            {
                5,
                "Hello"
            };

            bool executeFunction = false;
            int anyFunctionTriggered = 0;

            graphController.OnFunctionTriggered += async (func, inputs) =>
            {
                while (!executeFunction)
                    await Task.Yield();

                anyFunctionTriggered++;
                graphController.NotifyLocalFunctionEnd(func.Id, expectedOutputs);
            };

            GraphFunction function = controller.CreateGraphFunction(graph.Id, new()
            {
                Name = "MyFunction",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            }
            , string.Empty);

            Assert.AreEqual(1, graph.Functions.Count());//Should not be needed but just to be sure

            List<Task<FunctionCallingManager.FunctionCallOutputs>> tasks = new();

            for (int i = 0; i < testCount; i++)
            {
                tasks.Add(graphController.TriggerFunction(function.Id, new List<object>() { i }));
            }

            Assert.AreEqual(0, anyFunctionTriggered);

            // WHEN
            graphController.ClearFunctionCalling(null);

            executeFunction = true;

            // THEN
            await Task.WhenAll(tasks);

            Assert.AreEqual(1, anyFunctionTriggered);//expected only one function to be executed

            foreach (Task<FunctionCallingManager.FunctionCallOutputs> task in tasks)
            {
                Assert.IsFalse(task.Result.Success);
                Assert.IsNull(task.Result.Outputs);
            }
        }
    }
}