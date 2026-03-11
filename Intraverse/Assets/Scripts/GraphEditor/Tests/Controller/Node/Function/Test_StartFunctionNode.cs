using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Function;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Controller.Node.Function
{
    [TestOf(typeof(StartFunctionNode))]
    public class Test_StartFunctionNode : AbstractNodeTester
    {
        #region SetFunction

        [Test]
        public void SetFunction_Valid()
        {
            // GIVEN
            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);

            // WHEN
            node.Inputs[0].Trigger(function);

            // THEN
            Assert.AreEqual((DEFAULT_GRAPH_ID, 2ul), node.Inputs[0].Value);
            Assert.AreEqual((DEFAULT_GRAPH_ID, 2ul), node.FunctionToObserve);
            Assert.AreEqual(2, node.Outputs.Count);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual("input1", node.Outputs[1].Name);
        }

        [Test]
        public void SetFunction_GraphInstance()
        {
            // GIVEN
            this.graphControllerMock.Setup(g => g.Graph).Returns(new Graph() { Id = DEFAULT_GRAPH_ID, GraphTemplateId = 10 });
            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);

            // WHEN
            node.Inputs[0].Trigger(function);

            // THEN
            Assert.AreEqual((10UL, 2UL), node.Inputs[0].Value);
            Assert.AreEqual((10UL, 2UL), node.FunctionToObserve);
            Assert.AreEqual(2, node.Outputs.Count);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual("input1", node.Outputs[1].Name);
        }

        [Test]
        public void SetFunction_NotSameGraph()
        {
            // GIVEN
            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (99ul, 2ul);

            // WHEN
            node.Inputs[0].Trigger(function);

            // THEN
            Assert.AreEqual(1, node.Outputs.Count);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region OnFunctionTriggered

        [Test]
        public void OnFunctionTriggered_Valid()
        {
            // GIVEN
            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "input1"),
                    (typeof(bool), "input2"),
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);
            string expectedString = "";
            bool expectedBool = false;
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);
            node.Outputs[1].AddValueOutputListener((v) => expectedString = v as string);
            node.Outputs[2].AddValueOutputListener((v) => expectedBool = (bool)v);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnFunctionTriggered += null, graphFunction, new object[] { "string", true });

            // THEN
            Assert.IsTrue(triggered);
            Assert.AreEqual("string", expectedString);
            Assert.AreEqual(true, expectedBool);
        }

        [Test]
        public void OnFunctionTriggered_NotFunctionListened()
        {
            // GIVEN
            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            this.graphControllerMock.Raise(g => g.OnFunctionTriggered += null, new GraphFunction() { Id = 3 }, new List<object>());

            // THEN
            Assert.IsFalse(triggered);
        }

        #endregion

        #region OnDelete

        [Test]
        public void OnDelete()
        {
            // GIVEN
            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.OnDelete();
            this.graphControllerMock.Raise(g => g.OnFunctionTriggered += null, graphFunction, new object[] { "string", true });

            // THEN
            Assert.IsFalse(triggered);
        }

        #endregion

        #region OnGraphFunctionChanged

        [Test]
        public void OnGraphFunctionChanged_FunctionListenedChanged()
        {
            // GIVEN
            Action<ulong, ulong, GraphFunction> listener = null;
            this.controllerMock.Setup(c => c.SubscribeOnGraphFunctionChanged(It.IsAny<Action<ulong, ulong, GraphFunction>>()))
                .Callback<Action<ulong, ulong, GraphFunction>>(l => listener = l);

            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            graphFunction.awaitedInputValues = new List<(Type valueType, string name)> {
                (typeof(string), "input1"),
                (typeof(float), "input2"),
            };
            listener(DEFAULT_GRAPH_ID, function.Item2, graphFunction);

            // THEN
            Assert.AreEqual(3, node.Outputs.Count);
            Assert.AreEqual(AnchorType.ValueOut, node.Outputs[1].AnchorType);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual("input1", node.Outputs[1].Name);
            Assert.AreEqual(AnchorType.ValueOut, node.Outputs[2].AnchorType);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, node.Outputs[2].Type);
            Assert.AreEqual("input2", node.Outputs[2].Name);
        }

        [Test]
        public void OnGraphFunctionChanged_OtherFunctionChanged()
        {
            // GIVEN
            Action<ulong, ulong, GraphFunction> listener = null;
            this.controllerMock.Setup(c => c.SubscribeOnGraphFunctionChanged(It.IsAny<Action<ulong, ulong, GraphFunction>>()))
                .Callback<Action<ulong, ulong, GraphFunction>>(l => listener = l);

            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            listener(99, 56, graphFunction);

            // THEN
            Assert.AreEqual(2, node.Outputs.Count);
        }

        #endregion

        #region OnGraphFunctionDeleted

        [Test]
        public void OnGraphFunctionDeleted_FunctionListenedDeleted()
        {
            // GIVEN
            Action<ulong, ulong> listener = null;
            this.controllerMock.Setup(c => c.SubscribeOnGraphFunctionDeleted(It.IsAny<Action<ulong, ulong>>()))
                .Callback<Action<ulong, ulong>>(l => listener = l);

            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            listener(DEFAULT_GRAPH_ID, function.Item2);

            // THEN
            Assert.AreEqual(1, node.Outputs.Count);
        }

        [Test]
        public void OnGraphFunctionDeleted_OtherFunctionDeleted()
        {
            // GIVEN
            Action<ulong, ulong> listener = null;
            this.controllerMock.Setup(c => c.SubscribeOnGraphFunctionDeleted(It.IsAny<Action<ulong, ulong>>()))
                .Callback<Action<ulong, ulong>>(l => listener = l);

            StartFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new List<(Type valueType, string name)> {
                    (typeof(int), "input1")
                },
                awaitedOutputValues = new()
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            listener(99, 56);

            // THEN
            Assert.AreEqual(2, node.Outputs.Count);
        }

        #endregion
    }
}

