
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Function;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controller.Node.Function
{
    [TestOf(typeof(EndFunctionNode))]
    internal class Test_EndFunctionNode : AbstractNodeTester
    {
        #region SetFunction

        [Test]
        public void SetFunction_Valid()
        {
            // GIVEN
            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(bool), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);

            // WHEN
            node.Inputs[0].Trigger(function);

            // THEN
            Assert.AreEqual((DEFAULT_GRAPH_ID, 2ul), node.Inputs[0].Value);
            Assert.AreEqual((DEFAULT_GRAPH_ID, 2ul), node.FunctionToObserve);
            Assert.AreEqual(4, node.Inputs.Count);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual("output1", node.Inputs[2].Name);
            Assert.AreEqual(typeof(bool).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual("output2", node.Inputs[3].Name);
        }

        [Test]
        public void SetFunction_GraphInstance()
        {
            // GIVEN
            this.graphControllerMock.Setup(g => g.Graph).Returns(new Graph() { Id = DEFAULT_GRAPH_ID, GraphTemplateId = 10 });
            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(bool), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);

            // WHEN
            node.Inputs[0].Trigger(function);

            // THEN
            Assert.AreEqual((10UL, 2UL), node.Inputs[0].Value);
            Assert.AreEqual((10UL, 2UL), node.FunctionToObserve);
            Assert.AreEqual(4, node.Inputs.Count);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual("output1", node.Inputs[2].Name);
            Assert.AreEqual(typeof(bool).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual("output2", node.Inputs[3].Name);
        }

        [Test]
        public void SetFunction_NotSameGraph()
        {
            // GIVEN
            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (99ul, 2ul);

            // WHEN
            node.Inputs[0].Trigger(function);

            // THEN
            Assert.AreEqual(2, node.Inputs.Count);
            this.loggerMock.Verify(l => l.LogWarning(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region OnEnd

        [Test]
        public void OnEnd_Valid()
        {
            // GIVEN
            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(float), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);
            string output1Value = "test";
            float output2Value = 42f;
            node.Inputs[2].Trigger(output1Value);
            node.Inputs[3].Trigger(output2Value);

            // WHEN
            node.Inputs[1].Trigger(null);

            // THEN
            this.graphControllerMock.Verify(g => g.NotifyLocalFunctionEnd(function.Item2,
                It.Is<IEnumerable<object>>(l =>
                l.Count() == 2
                && l.ElementAt(0).Equals(output1Value)
                && l.ElementAt(1).Equals(output2Value))), Times.Once);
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

            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(bool), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            graphFunction.awaitedOutputValues = new List<(Type valueType, string name)> {
                (typeof(int), "output_new"),
            };
            listener(DEFAULT_GRAPH_ID, function.Item2, graphFunction);

            // THEN
            Assert.AreEqual(3, node.Inputs.Count);
            Assert.AreEqual(AnchorType.ValueIn, node.Inputs[2].AnchorType);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual("output_new", node.Inputs[2].Name);
        }

        [Test]
        public void OnGraphFunctionChanged_OtherFunctionChanged()
        {
            // GIVEN
            Action<ulong, ulong, GraphFunction> listener = null;
            this.controllerMock.Setup(c => c.SubscribeOnGraphFunctionChanged(It.IsAny<Action<ulong, ulong, GraphFunction>>()))
                .Callback<Action<ulong, ulong, GraphFunction>>(l => listener = l);

            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(bool), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            graphFunction.awaitedOutputValues = new List<(Type valueType, string name)> {
                (typeof(int), "output_new"),
            };
            listener(99, 56, graphFunction);

            // THEN
            Assert.AreEqual(4, node.Inputs.Count);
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

            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(bool), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            listener(DEFAULT_GRAPH_ID, function.Item2);

            // THEN
            Assert.AreEqual(2, node.Inputs.Count);
        }

        [Test]
        public void OnGraphFunctionDeleted_OtherFunctionDeleted()
        {
            // GIVEN
            Action<ulong, ulong> listener = null;
            this.controllerMock.Setup(c => c.SubscribeOnGraphFunctionDeleted(It.IsAny<Action<ulong, ulong>>()))
                .Callback<Action<ulong, ulong>>(l => listener = l);

            EndFunctionNode node = new(this.graphControllerMock.Object);
            (ulong, ulong) function = (DEFAULT_GRAPH_ID, 2ul);
            GraphFunction graphFunction = new()
            {
                Id = function.Item2,
                awaitedInputValues = new(),
                awaitedOutputValues = new List<(Type valueType, string name)> {
                    (typeof(string), "output1"),
                    (typeof(bool), "output2"),
                }
            };
            this.controllerMock.Setup(g => g.GetGraphFunction(DEFAULT_GRAPH_ID, function.Item2)).Returns(graphFunction);
            node.Inputs[0].Trigger(function);

            // WHEN
            listener(99, 56);

            // THEN
            Assert.AreEqual(4, node.Inputs.Count);
        }

        #endregion
    }
}

